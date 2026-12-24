import { BroadcastTransport } from "../program/broadcast-transport.ts";
import { Files } from "../program/files.ts";
import { Host } from "../program/host.ts";
import { Player } from "../program/player.ts";
import { RelayTransport } from "../program/relay-transport.ts";
import { ChatWindow } from "./chat-window.ts";
import { JoinWindow, about, askPassword, contact, getReady, luigi, playerSettings } from "./dialogs.ts";
import { Painter, Pictures } from "./draw.ts";
import { cellAt } from "./layout.ts";
import { LuigiKeys } from "./luigi-keys.ts";
import { translate, type MouseFacts } from "./mouse.ts";
import { nextSmiley, type Smiley } from "./smiley.ts";
import { Win, make, messageBox, type Dialog } from "./windows.ts";

// The original kept its files in the folder it was started from. ?folder=x is that folder.
const folder = new URLSearchParams(location.search).get("folder") ?? "";
// With a server behind the page, players can be anywhere. Without one, they are tabs of this browser.
const online = await RelayTransport.offered();
const files = new Files(localStorage, folder && `${folder}/`, online ? location.hostname : undefined);
// The password is for the whole browser, whichever folder is used.
const passes = new Files(localStorage);
const relay = online ? new RelayTransport(() => passes.readPass()) : null;
const transport = relay ?? new BroadcastTransport();

let smiley: Smiley = "smile";
let host: Host | null = null;
let chat: ChatWindow | null = null;
let join: JoinWindow | null = null;
let ready: Dialog | null = null;

const main = new Win({
  title: "Multimine",
  at: [20, 40],
  onClose: exit,
  onMinimise: () => main.element.classList.toggle("minimised"),
});
const menuBar = make("div", { className: "menu" }, main.content);
const canvas = make("canvas", {}, main.content);
canvas.setAttribute("aria-label", "Minefield");
const painter = new Painter(canvas, await Pictures.load("pictures"));

const player = new Player(transport, files, {
  message: messageBox,
  changed: refresh,
  accepted() {
    chat ??= new ChatWindow(player, null, closeChat);
    join?.close();
    join = null;
  },
  getReady() {
    ready ??= getReady(() => player.leave());
  },
  play() {
    closeReady();
    smiley = "smile";
    main.raise();
    main.element.focus();
  },
  end() {
    smiley = "shades";
  },
  cancelled: closeReady,
  left: closeReady,
  otherLeft: () => chat?.raise(),
});

function closeReady(): void {
  ready?.close();
  ready = null;
}

function closeChat(): void {
  host?.stop();
  player.leave();
  host = null;
  chat?.close();
  chat = null;
  refresh();
}

function refresh(): void {
  painter.paint(player, smiley);
  chat?.refresh();
  join?.refresh();
  joinItem.disabled = createItem.disabled = chat !== null;
}

function exit(): void {
  closeChat();
  document.body.replaceChildren(
    make("p", { className: "closed", textContent: "Multimine is closed. Reload the page to start it again." }),
  );
}

// Menu -----------------------------------------------------------------------------------

function menu(name: string): HTMLElement {
  const holder = make("div", { className: "menu-name" }, menuBar);
  const items = make("div", { className: "menu-items", hidden: true });
  make("button", { textContent: name, onclick: () => (items.hidden = !items.hidden) }, holder);
  holder.append(items);
  document.addEventListener("mousedown", (e) => {
    if (!holder.contains(e.target as Node)) items.hidden = true;
  });
  return items;
}
function item(parent: HTMLElement, text: string, run?: () => void): HTMLButtonElement {
  return make(
    "button",
    {
      textContent: text,
      disabled: !run,
      onclick: () => {
        parent.hidden = true;
        run?.();
      },
    },
    parent,
  );
}
const game = menu("Game");
const joinItem = item(game, "Join Server...", () => (join = new JoinWindow(player, files)));
const createItem = item(game, "Create Server...", () => {
  host = new Host(transport, { message: messageBox, changed: refresh });
  chat = new ChatWindow(player, host, closeChat);
  refresh();
});
item(game, "Player Settings...", () => playerSettings(player));
item(game, "Exit", exit);
const help = menu("Help");
item(help, "Help topics...");
item(help, "About Multi-mine", about);
item(help, "Find other Multiminers", contact);

// Mouse and keys -------------------------------------------------------------------------

let captured = false;
function mouse(e: MouseEvent): void {
  if (e.type === "mousedown") captured = true;
  const m = translate(e as unknown as MouseFacts);
  if (m) {
    const box = canvas.getBoundingClientRect();
    const [x, y] = [Math.floor(e.clientX - box.left), Math.floor(e.clientY - box.top)];
    const l = painter.layout;
    const inside = x >= l.smileyX && x < l.smileyX + 24 && y >= l.smileyY && y < l.smileyY + 24;
    const event = m.smiley(inside);
    if (event) smiley = nextSmiley(smiley, event);
    player.mouse(cellAt(x, l.fieldX), cellAt(y, l.fieldY), m.action, m.buttons);
    refresh();
  }
  if (e.buttons === 0) captured = false;
}
canvas.addEventListener("mousedown", (e) => {
  e.preventDefault(); // no text selection, no scrolling with the middle button
  main.raise();
  main.element.focus();
  mouse(e);
});
for (const type of ["mousemove", "mouseup"] as const)
  window.addEventListener(type, (e) => {
    if (captured || e.target === canvas) mouse(e);
  });
canvas.addEventListener("contextmenu", (e) => e.preventDefault());
window.addEventListener("contextmenu", (e) => {
  if (captured) e.preventDefault();
});

const luigiKeys = new LuigiKeys();
main.element.addEventListener("keydown", (e) => {
  if (luigiKeys.press(e.key)) luigi();
});

// ----------------------------------------------------------------------------------------

window.addEventListener("pagehide", () => {
  relay?.leave();
  host?.stop();
  player.leave();
});
setInterval(refresh, 200); // the timer
const next = make("p", { className: "note" }, document.body);
if (relay) next.append("One person: Game, Create Server, Start Server. Everyone else: Game, Join Server, Join. Then press Start game. ");
const other = folder === "" ? "2" : String((parseInt(folder, 10) || 1) + 1);
next.append("To play against yourself, ");
make("a", { href: `?folder=${other}`, target: "_blank", textContent: "open another player" }, next);
next.append(" in a new tab.");
refresh();
if (relay && !(await relay.allowed()))
  await askPassword(async (password) => passes.writePass(await RelayTransport.enter(password)));
main.element.focus();
