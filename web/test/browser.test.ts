import { afterAll, afterEach, beforeAll, expect, test } from "bun:test";
import { existsSync, mkdtempSync, rmSync } from "node:fs";
import { tmpdir } from "node:os";
import { join } from "node:path";
import { fileURLToPath } from "node:url";
import { bundle } from "../build.ts";

/**
 * The real page in a real browser, without a window: the menus, dialogs and mouse that the other
 * tests can't reach. BROWSER names the program to use. Without any browser these are skipped.
 */
const program = [
  process.env.BROWSER,
  "C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe",
  "C:/Program Files/Google/Chrome/Application/chrome.exe",
  "/opt/pw-browsers/chromium",
  "/usr/bin/chromium",
  "/usr/bin/google-chrome",
  "/Applications/Google Chrome.app/Contents/MacOS/Google Chrome",
].find((p) => p && existsSync(p));
const inBrowser = test.skipIf(!program);

/** Runs inside the page. `$` finds an element by its label, `press` clicks the button with that text. */
const HELPERS = `
  const $ = (label) => [...document.querySelectorAll('[aria-label="' + label + '"]')].pop();
  const button = (text) => [...document.querySelectorAll("button")].filter((b) => b.textContent.trim() === text).pop();
  const press = (text) => { const b = button(text); if (!b) throw new Error("no button " + text); b.click(); };
  const set = (label, value) => { const e = $(label); e.value = value; e.dispatchEvent(new Event("input", { bubbles: true })); };
  const choose = (label, text) => { const e = $(label); e.selectedIndex = [...e.options].findIndex((o) => o.textContent === text); e.dispatchEvent(new Event("change", { bubbles: true })); };
  const canvas = () => $("Minefield");
  const sum = (x, y, w, h) => { let s = 0; for (const v of canvas().getContext("2d").getImageData(x, y, w, h).data) s = (Math.imul(s, 31) + v) >>> 0; return s; };
`;

let browser: Bun.Subprocess;
let site: ReturnType<typeof Bun.serve>;
let profile: string;
let address = "";

beforeAll(async () => {
  if (!program) return;
  const built = await bundle();
  const code = await built.outputs[0]!.text();
  const folder = fileURLToPath(new URL("../public", import.meta.url));
  site = Bun.serve({
    hostname: "127.0.0.1",
    port: 0,
    async fetch(request) {
      const { pathname } = new URL(request.url);
      if (pathname === "/main.js") return new Response(code, { headers: { "content-type": "text/javascript" } });
      const file = Bun.file(join(folder, pathname === "/" ? "index.html" : pathname));
      return (await file.exists()) ? new Response(file) : new Response("Not found", { status: 404 });
    },
  });
  profile = mkdtempSync(join(tmpdir(), "multimine-test-"));
  browser = Bun.spawn([program, "--headless=new", "--no-first-run", "--no-sandbox", "--remote-debugging-port=0", `--user-data-dir=${profile}`, "about:blank"], { stdout: "ignore", stderr: "pipe" });
  // It says where it listens.
  let said = "";
  for await (const part of browser.stderr as ReadableStream<Uint8Array>) {
    said += new TextDecoder().decode(part);
    const found = said.match(/ws:\/\/([\d.:]+)\//);
    if (found) {
      address = found[1]!;
      break;
    }
  }
}, 30_000);

afterAll(async () => {
  if (!program) return;
  site.stop(true);
  const { webSocketDebuggerUrl } = (await (await fetch(`http://${address}/json/version`)).json()) as any;
  const ws = new WebSocket(webSocketDebuggerUrl);
  await new Promise((r) => (ws.onopen = r));
  ws.send(JSON.stringify({ id: 1, method: "Browser.close" }));
  await browser.exited;
  try {
    rmSync(profile, { recursive: true, force: true, maxRetries: 5, retryDelay: 200 });
  } catch {} // the browser may still hold a file; it is in the temporary folder
}, 20_000);

/** Edge doesn't draw a tab behind another one, and then holds back its touches and mouse buttons. */
const tabs: string[] = [];
afterEach(async () => {
  for (const id of tabs.splice(0)) await fetch(`http://${address}/json/close/${id}`);
});

async function open(folder: string) {
  const target: any = await (await fetch(`http://${address}/json/new?about:blank`, { method: "PUT" })).json();
  tabs.push(target.id);
  const ws = new WebSocket(target.webSocketDebuggerUrl);
  await new Promise((r) => (ws.onopen = r));
  const answers = new Map<number, (m: any) => void>();
  const errors: string[] = [];
  ws.onmessage = (e) => {
    const m = JSON.parse(e.data as string);
    if (m.method === "Runtime.exceptionThrown") errors.push(m.params.exceptionDetails.exception?.description ?? "error");
    answers.get(m.id)?.(m);
  };
  let last = 0;
  const send = (method: string, params: object = {}) =>
    new Promise<any>((r) => {
      answers.set(++last, r);
      ws.send(JSON.stringify({ id: last, method, params }));
    });
  const js = async (code: string): Promise<any> => {
    const { result } = await send("Runtime.evaluate", { expression: `(async () => {${HELPERS}${code}})()`, awaitPromise: true, returnByValue: true });
    if (result.exceptionDetails) throw new Error(result.exceptionDetails.exception?.description);
    return result.result.value;
  };
  const until = async (what: string, ms = 9000) => {
    for (const end = Date.now() + ms; !(await js(`return !!(${what})`)); ) {
      if (Date.now() > end) throw new Error(`Never happened: ${what}`);
      await Bun.sleep(50);
    }
  };
  const mouse = async (type: "Pressed" | "Released" | "Moved", x: number, y: number, name = "left", buttons = 0) =>
    void (await send("Input.dispatchMouseEvent", { type: `mouse${type}`, x, y, button: name, buttons, clickCount: 1 }));
  await send("Runtime.enable");
  await send("Page.enable");
  await send("Emulation.setDeviceMetricsOverride", { width: 1000, height: 700, deviceScaleFactor: 1, mobile: false });
  const load = async () => {
    await send("Page.navigate", { url: `${site.url}?folder=${folder}` });
    await until(`document.querySelector("canvas")?.width > 100 && document.querySelector(".note a")`);
  };
  await load();
  /** The middle of a cell on the page. The field is 3 in from its corner, which is 9 from the left. */
  const cell = (x: number, y: number, rows: number) =>
    js(`const r = canvas().getBoundingClientRect(); return [r.left + 20 + 16 * ${x}, r.top + canvas().height - 11 - 16 * ${rows - y} + 5]`) as Promise<[number, number]>;
  const front = async () => {
    for (let i = 0; i < 20; i++) {
      await send("Page.bringToFront");
      await Bun.sleep(100);
      if (await js(`return document.visibilityState === "visible"`)) return;
    }
    throw new Error("The tab won't come to the front");
  };
  return { send, js, until, mouse, cell, front, errors, load };
}

inBrowser("the menus and their dialogs, Luigi, and the player's settings (UI-8, 9, 10, 12)", async () => {
  const p = await open("7");
  expect(await p.js(`return [canvas().width, canvas().height]`)).toEqual([255, 240]); // the 10x10 practice board
  await p.js(`press("About Multi-mine")`);
  const about = await p.js(`return $("About Multimine").textContent`);
  expect(about).toContain("Version 29");
  expect(about).toMatch(/\(Build 0000: Service Pack -0 ([0-9a-f]{7}\+?|unknown)\)/);
  expect(about).toContain("Copyright (C) 2003-2026 Clivesoft Corp.");
  expect(await p.js(`return getComputedStyle($("Multimine").querySelector('[title="Minimise"]')).color`)).toBe("rgb(0, 0, 0)");
  await p.js(`press("OK"); press("Find other Multiminers")`);
  expect(await p.js(`return [!!$("About Multimine"), !!$("Multimine around the world")]`)).toEqual([false, true]);
  await p.js(`$("Multimine around the world").querySelector("button").click()`);

  await p.js(`$("Multimine").focus(); for (const key of "luxigi") $("Multimine").dispatchEvent(new KeyboardEvent("keydown", { key }))`);
  expect(await p.js(`return !!$("Have you seen this man?")`)).toBe(true);
  await p.js(`press("Yes, luigi created multimine!")`);
  expect(await p.js(`return !!$("Have you seen this man?")`)).toBe(false);

  await p.js(`press("Player Settings...")`);
  expect(await p.js(`return $("Colour").options.length`)).toBe(48);
  await p.js(`set("Name", ""); press("OK")`);
  expect(await p.js(`return document.body.textContent.includes("Your chosen name... is so small!")`)).toBe(true);
  await p.js(`press("OK"); set("Name", "Zoe"); $("Colour").selectedIndex = 47; press("OK")`);
  expect(await p.js(`return [!!$("Player Settings"), localStorage["7/Player.nfo"]]`)).toEqual([false, "Zoe\nFFFFFF"]);
  await p.load();
  await p.js(`press("Player Settings...")`);
  expect(await p.js(`return $("Name").value`)).toBe("Zoe"); // remembered
  expect(p.errors).toEqual([]);
}, 30_000);

inBrowser("a right click flags on the practice board, with a mouse and on a phone (NEW-12)", async () => {
  const p = await open("5");
  const counter = `sum(107, 17, 41, 25)`;
  const picture = `sum(12 + 16 * 2, canvas().height - 8 - 16 * 7, 16, 16)`; // cell 2, 3
  const look = () => p.js(`return [${counter}, ${picture}]`) as Promise<[number, number]>;
  await p.front();
  const before = await look();
  const flagged = `${counter} !== ${before[0]} && ${picture} !== ${before[1]}`;
  const clear = `${counter} === ${before[0]} && ${picture} === ${before[1]}`;
  const [x, y] = await p.cell(2, 3, 10);
  const right = async () => {
    await p.mouse("Pressed", x, y, "right", 2);
    await p.mouse("Released", x, y, "right");
  };
  await right();
  await p.until(flagged);
  const withFlag = await look();
  await right();
  await p.until(clear);

  await p.send("Emulation.setDeviceMetricsOverride", { width: 412, height: 780, deviceScaleFactor: 1, mobile: true });
  await p.send("Emulation.setTouchEmulationEnabled", { enabled: true, maxTouchPoints: 5 });
  const tap = async (x: number, y: number) => {
    await p.send("Input.dispatchTouchEvent", { type: "touchStart", touchPoints: [{ x, y }] });
    await p.send("Input.dispatchTouchEvent", { type: "touchEnd", touchPoints: [] });
  };
  const middle = (what: string) => p.js(`const r = ${what}.getBoundingClientRect(); return [r.left + r.width / 2, r.top + r.height / 2]`) as Promise<[number, number]>;
  await tap(200, 700); // the first touch turns the buttons on
  const button = `[...document.querySelectorAll(".bar button")].find((b) => b.textContent.startsWith("Right click"))`;
  await p.until(button);
  await tap(...(await middle(button)));
  const onCell = () => p.js(`const r = canvas().getBoundingClientRect(), s = r.width / canvas().width; return [r.left + 52 * s, r.top + (canvas().height - 112) * s]`) as Promise<[number, number]>;
  await tap(...(await onCell()));
  await p.until(flagged);
  expect(await look()).toEqual(withFlag);
  await tap(...(await onCell()));
  await p.until(clear);
  expect(p.errors).toEqual([]);
}, 30_000);

inBrowser("the Join window lists the open games, on a computer and on a phone", async () => {
  const p = await open("1");
  await p.front();
  await p.js(`press("Join Server...")`);
  await p.until(`$("Open games").textContent.startsWith("No open games.")`);
  expect(await p.js(`return $("Location").value`)).toBe("localhost");

  const serve = async (folder: string, name: string, limit: string) => {
    const host = await open(folder);
    await host.front(); // a tab at the back has slow timers
    await host.js(`press("Create Server..."); set("Server name", ${JSON.stringify(name)}); set("Maximum Players", "${limit}"); press("Start Server")`);
    await host.until(`document.body.textContent.includes("This client successfully connected")`);
    await host.js(`press("OK")`);
    await host.until(`$("Chat history")`);
    return host;
  };
  const one = await serve("2", "Only me", "1");
  const two = await serve("3", "<b>Come in</b>", "4");
  expect([await one.js(`return $("Port").value`), await two.js(`return $("Port").value`)]).toEqual(["14988", "14989"]);

  await p.front();
  const rows = `[...document.querySelectorAll(".games button")]`;
  await p.until(`${rows}.length === 2 && ${rows}[1].textContent.includes("1 of 4")`);
  expect(await p.js(`return ${rows}.map((r) => [...r.children].map((c) => c.textContent))`)).toEqual([
    ["Only me", "1 of 1 players, full"],
    ["<b>Come in</b>", "1 of 4 players, waiting"],
  ]);
  // Choosing one puts it in the box, and what is typed stays there.
  await p.js(`${rows}[1].click()`);
  expect(await p.js(`return [$("Location").value, ...${rows}.map((r) => r.getAttribute("aria-pressed"))]`)).toEqual(["localhost:14989", "false", "true"]);
  await p.js(`set("Location", "elsewhere")`);
  await two.js(`press("Start game")`);
  await p.until(`${rows}[1].textContent.includes("playing")`);
  expect(await p.js(`return $("Location").value`)).toBe("elsewhere");
  await p.js(`$("Client Settings").querySelector('[title="Close"]').click()`);

  // On a phone: tap a game, then Join.
  await p.send("Emulation.setDeviceMetricsOverride", { width: 412, height: 780, deviceScaleFactor: 1, mobile: true });
  await p.send("Emulation.setTouchEmulationEnabled", { enabled: true, maxTouchPoints: 5 });
  const tap = async (x: number, y: number) => {
    await p.send("Input.dispatchTouchEvent", { type: "touchStart", touchPoints: [{ x, y }] });
    await p.send("Input.dispatchTouchEvent", { type: "touchEnd", touchPoints: [] });
  };
  const middle = (what: string) => p.js(`const r = ${what}.getBoundingClientRect(); return [r.left + r.width / 2, r.top + r.height / 2]`) as Promise<[number, number]>;
  await tap(200, 700);
  await p.until(`document.body.classList.contains("phone")`);
  await p.js(`press("Join Server...")`);
  await p.until(`${rows}.length === 2`);
  await tap(...(await middle(`${rows}[1]`)));
  await p.until(`$("Location").value === "localhost:14989" && ${rows}[1].getAttribute("aria-pressed") === "true"`);
  await tap(...(await middle(`button("Join")`)));
  await p.until(`document.body.textContent.includes("press OK") || button("OK")`);
  await p.js(`press("OK")`);
  await two.until(`$("Chat history").value.length > 0`);
  await p.until(`$("Connected to -= <b>Come in</b> =-")`);
  expect(await p.js(`return localStorage["1/Servers.nfo"] ?? ""`)).toBe(""); // the port is no use another day
  expect([...p.errors, ...one.errors, ...two.errors]).toEqual([]);
}, 45_000);

inBrowser("two windows play a game with the mouse: settings, get ready, clicks, the smiley and the end", async () => {
  const host = await open("8");
  const joiner = await open("9");
  await host.js(`localStorage["8/Player.nfo"] = "Ann\\nFF"; localStorage["9/Player.nfo"] = "Bob\\nFF0000"`);
  await Promise.all([host.load(), joiner.load()]);

  // The server window (NET-2, 9, 13, 14).
  await host.js(`press("Create Server...")`);
  expect(await host.js(`return [$("Maximum Players").value, $("Port").value, $("Server name").value, button("Start game").disabled]`)).toEqual(["4", "14988", "A nameless server", true]);
  await host.js(`set("Server name", "Ours"); press("Start Server")`);
  await host.until(`document.body.textContent.includes("This client successfully connected")`);
  await host.js(`press("OK")`);
  await host.until(`$("Chat history")?.value.includes("5 pts for flagging")`);
  expect(await host.js(`return [button("Stop Server") !== undefined, !!$("Connected to -= Ours =-"), $("Port").readOnly, $("Flagged Cell").readOnly]`)).toEqual([true, true, true, false]);
  await host.js(`choose("Game Type", "Tournament"); choose("Game Type", "Death match")`);
  expect(await host.js(`return $("Flagged Cell").readOnly`)).toBe(true);

  await joiner.js(`press("Join Server...")`);
  expect(await joiner.js(`return [...$("Places").options].map((o) => o.textContent)`)).toEqual(["localhost", "toast.hopto.org"]);
  await joiner.js(`press("Join")`);
  await joiner.until(`document.body.textContent.includes("This client successfully connected")`);
  await joiner.js(`press("OK")`);
  await joiner.until(`$("Connected to -= Ours =-")`);
  expect(await joiner.js(`return [button("Ready") !== undefined, $("Preset Size").disabled, $("Height").readOnly]`)).toEqual([true, true, true]);
  await host.js(`choose("Game Type", "3BV"); choose("Preset Size", "Intermediate"); choose("Preset Size", "Beginner")`);
  await joiner.until(`$("Game Type").selectedIndex === 2`);
  expect(await host.js(`return document.body.textContent.includes("Score for each 3BV")`)).toBe(true);
  expect(await joiner.js(`return document.body.textContent.includes("Multiplier For Neighbouring Mines")`)).toBe(true);
  await host.js(`choose("Game Type", "Tournament"); set("Flagged Cell", "4")`);
  await joiner.until(`$("Flagged Cell").value === "4"`);

  // Chat, with Enter.
  await joiner.js(`$("Chat").value = "hello"; $("Chat").onkeydown(new KeyboardEvent("keydown", { key: "Enter" }))`);
  await host.until(`$("Chat history").value.endsWith("Bob: hello")`);

  await host.js(`press("Start game")`);
  await joiner.until(`document.body.textContent.includes("Get ready...")`);
  expect(await host.js(`return [$("Game Type").disabled, $("Flagged Cell").readOnly, button("Stop game") !== undefined]`)).toEqual([true, true, true]);
  await joiner.until(`document.body.textContent.includes("Game On!")`);
  await host.until(`document.body.textContent.includes("Game On!")`);
  expect(await joiner.js(`return document.body.textContent.includes("Get ready...")`)).toBe(false);

  // Real button presses. The smiley is at 77, 17, and the field is the last 150 pixels.
  const smiley = `sum(77, 17, 24, 24)`;
  const field = `sum(9, canvas().height - 155, 150, 150)`;
  await host.front();
  const [smile, empty] = await host.js(`return [${smiley}, ${field}]`);
  const [x, y] = await host.cell(4, 4, 9);
  await host.mouse("Pressed", x, y, "left", 1);
  const [scared, held] = await host.js(`return [${smiley}, ${field}]`);
  expect(scared).not.toBe(smile);
  expect(held).not.toBe(empty);
  expect(await joiner.js(`return ${field}`)).toBe(empty); // nobody else sees a held cell
  await host.mouse("Released", x, y, "left", 0);
  await host.until(`![${held}, ${empty}].includes(${field})`); // closed again until the host answers
  const opened = await host.js(`return ${field}`);
  await joiner.until(`${field} === ${opened}`);
  expect(await host.js(`return ${smiley}`)).toBe(smile);

  // A flag goes down with the right button, on a cell that is still closed.
  const closed = await host.js(`
    const g = canvas().getContext("2d"), top = canvas().height - 152;
    for (let y = 0; y < 9; y++) for (let x = 0; x < 9; x++) if (g.getImageData(12 + 16 * x, top + 16 * y, 1, 1).data[0] === 255) return [x, y];`);
  if (closed) {
    const at = await host.cell(closed[0], closed[1], 9);
    await host.mouse("Pressed", at[0], at[1], "right", 2);
    await host.until(`${field} !== ${opened}`);
    await host.mouse("Released", at[0], at[1], "right", 0);
    const flagged = await host.js(`return ${field}`);
    await joiner.until(`${field} === ${flagged}`);
    await host.js(`press("Stop game")`);
  }

  // Everyone gets the same sunglasses, and the chat names the winner (NEW-3, 6, 10).
  await joiner.until(`/ wins with | shares first place with /.test($("Chat history").value)`);
  await joiner.until(`${smiley} !== ${smile}`);
  const shades = await host.js(`return ${smiley}`);
  expect([smile, scared]).not.toContain(shades);
  expect(await joiner.js(`return ${smiley}`)).toBe(shades);
  expect(await host.js(`return [$("Flagged Cell").readOnly, document.body.textContent.includes("Game On!")]`)).toEqual([false, false]);

  // Closing the host's window ends it for everyone (NET-7).
  await host.js(`$("Connected to -= Ours =-").querySelector('[title="Close"]').click()`);
  await joiner.until(`document.body.textContent.includes("Server closed")`);
  await joiner.until(`${smiley} === ${smile}`);
  expect([...host.errors, ...joiner.errors]).toEqual([]);
}, 40_000);

inBrowser("the numbers' words fit under them (NEW-11)", async () => {
  const p = await open("7");
  const words = () =>
    p.js(`
      const c = canvas().getBoundingClientRect();
      return [...document.querySelectorAll(".word")].map((w) => {
        const r = w.getBoundingClientRect();
        return { text: w.textContent, left: r.left - c.left, right: r.right - c.left, top: r.top - c.top, bottom: r.bottom - c.top, room: c.width };
      })`);
  const check = async () => {
    const all = await words();
    expect(all.map((w: any) => w.text)).toEqual(["flagged", "timer", "remaining"]);
    all.forEach((w: any, i: number) => {
      expect(Math.abs((w.left + w.right) / 2 - (w.room - 14 - [134, 87, 40][i]! + 20.5))).toBeLessThan(0.6);
      expect(w.right - w.left).toBeLessThanOrEqual(51);
      expect(w.top).toBeGreaterThanOrEqual(42); // under the number
      expect(w.bottom).toBeLessThanOrEqual(60); // above the edge of the bar
      if (i) expect(w.left).toBeGreaterThan(all[i - 1].right);
    });
    return all[0].room;
  };
  const narrow = await check();
  // They move along when the board gets wider.
  await p.js(`press("Create Server..."); press("Start Server")`);
  await p.until(`document.body.textContent.includes("This client successfully connected")`);
  await p.js(`press("OK")`);
  await p.until(`$("Connected to -= A nameless server =-")`);
  await p.js(`choose("Preset Size", "Expert"); press("Start game")`);
  await p.until(`canvas().width > 480`);
  expect(await check()).toBeGreaterThan(narrow);
}, 20_000);

inBrowser("the server window stays clear of the board, on a computer and on a phone", async () => {
  const p = await open("6");
  const size = (width: number, height: number, mobile = false) => p.send("Emulation.setDeviceMetricsOverride", { width, height, deviceScaleFactor: 1, mobile });
  const windows = async () => {
    const [board, server] = (await p.js(`
      return ["Multimine", "Connected to -= A nameless server =-"].map((n) => { const r = $(n).getBoundingClientRect(); return [r.left, r.top, r.right, r.bottom].map(Math.round); })`)) as number[][];
    return { board: board!, server: server! };
  };
  await size(1366, 650);
  await p.js(`press("Create Server..."); press("Start Server")`);
  await p.until(`document.body.textContent.includes("This client successfully connected")`);
  await p.js(`press("OK")`);
  await p.until(`$("Connected to -= A nameless server =-")`);
  await p.js(`choose("Preset Size", "Expert"); press("Start game")`);
  await p.until(`canvas().width > 480`);
  await p.until(`$("Multimine").getBoundingClientRect().right <= $("Connected to -= A nameless server =-").getBoundingClientRect().left`);
  expect((await windows()).server[2]).toBeLessThanOrEqual(1366);

  // Too narrow for both: below, and the page scrolls.
  await size(1000, 620);
  await p.until(`$("Multimine").getBoundingClientRect().bottom <= $("Connected to -= A nameless server =-").getBoundingClientRect().top`);
  expect(await p.js(`return document.documentElement.scrollHeight`)).toBeGreaterThanOrEqual((await windows()).server[3]! - 1);

  // Dragged by its title: it stays there when the screen changes.
  await p.front();
  const [x, y] = [(await windows()).server[0]! + 200, (await windows()).server[1]! + 12];
  await p.mouse("Pressed", x, y, "left", 1);
  await p.mouse("Moved", x + 60, y + 30, "left", 1);
  await p.mouse("Released", x + 60, y + 30);
  const dragged = (await windows()).server;
  expect(dragged.slice(0, 2)).toEqual([x - 140, y + 18]);
  await size(1366, 650);
  await Bun.sleep(200);
  expect((await windows()).server).toEqual(dragged);
  await p.until(`document.body.textContent.includes("Game On!")`);

  // A phone shows one of them, and a button shows the other.
  await size(412, 780, true);
  await p.send("Emulation.setTouchEmulationEnabled", { enabled: true, maxTouchPoints: 5 });
  const tap = async (x: number, y: number) => {
    await p.send("Input.dispatchTouchEvent", { type: "touchStart", touchPoints: [{ x, y }] });
    await p.send("Input.dispatchTouchEvent", { type: "touchEnd", touchPoints: [] });
  };
  await p.front();
  await tap(200, 400);
  const swap = `[...document.querySelectorAll(".bar > button")][0]`;
  await p.until(`${swap}?.textContent === "Showserver"`);
  const at = (await p.js(`const r = ${swap}.getBoundingClientRect(); return [r.left + r.width / 2, r.top + r.height / 2]`)) as [number, number];
  await tap(...at);
  await p.until(`${swap}.textContent === "Showgame"`);
  const { server } = await windows();
  expect(server[0]).toBeGreaterThanOrEqual(0);
  expect(server[2]).toBeLessThanOrEqual(412);
  await tap(...at);
  await p.until(`${swap}.textContent === "Showserver"`);
  expect((await windows()).board[0]).toBeGreaterThanOrEqual(0);
  expect(p.errors).toEqual([]);
}, 40_000);
