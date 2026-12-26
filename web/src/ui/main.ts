import { BroadcastTransport } from "../program/broadcast-transport.ts";
import { Files } from "../program/files.ts";
import { Host } from "../program/host.ts";
import { Player } from "../program/player.ts";
import { Action } from "../rules/game.ts";
import { RelayTransport } from "../program/relay-transport.ts";
import { besideOrBelow, outOfReach } from "./arrange.ts";
import { ChatWindow } from "./chat-window.ts";
import { JoinWindow, about, askPassword, contact, getReady, luigi, playerSettings } from "./dialogs.ts";
import { Painter, Pictures } from "./draw.ts";
import { cellAt } from "./layout.ts";
import { LuigiKeys } from "./luigi-keys.ts";
import { translate, type MouseFacts } from "./mouse.ts";
import { Phone } from "./phone.ts";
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
const board = make("div", { className: "board" }, main.content);
const canvas = make("canvas", {}, board);
canvas.setAttribute("aria-label", "Minefield");
const painter = new Painter(canvas, await Pictures.load("pictures"));
/** Text on the page and not in the picture, so that it stays sharp when zoomed (NEW-11). */
const words = painter.layout.words.map(({ text }) => make("span", { className: "word", textContent: text }, board));

const player = new Player(transport, files, {
  message: messageBox,
  changed: refresh,
  accepted() {
    if (!chat) openChat(null);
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
    refresh();
    phone.look();
    main.element.focus();
  },
  end() {
    smiley = "shades"; // for everyone, not only the winner (NEW-10)
  },
  cancelled: closeReady,
  left() {
    closeReady();
    smiley = "smile";
  },
  otherLeft: () => chat?.raise(),
});

function closeReady(): void {
  ready?.close();
  ready = null;
}

function openChat(host: Host | null): void {
  chat = new ChatWindow(player, host, closeChat);
  arrange();
  phone.other = chat.d;
}

/** Keeps the server window clear of the board, which grows and shrinks with each game. */
function arrange(): void {
  if (!chat || main.element.classList.contains("minimised")) return;
  const { d } = chat;
  if (d.dragged && !outOfReach(d.area, main.area)) return;
  d.dragged = false;
  // A phone shows one of the two at a time.
  d.moveTo(besideOrBelow(main.area, d.area.width, phone.on ? 0 : document.documentElement.clientWidth));
}

function closeChat(): void {
  host?.stop();
  player.leave();
  host = null;
  chat?.close();
  chat = null;
  phone.other = null;
  phone.look();
  refresh();
}

function refresh(): void {
  painter.paint(player, smiley);
  painter.layout.words.forEach(({ middle }, i) => (words[i]!.style.left = `${middle}px`));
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
const joinItem = item(game, "Join Server...", () => (join = new JoinWindow(player, files, transport)));
const createItem = item(game, "Create Server...", () => {
  host = new Host(transport, { message: messageBox, changed: refresh });
  openChat(host);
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
function mouse(e: MouseFacts & { clientX: number; clientY: number }): void {
  const m = translate(e);
  if (m) {
    const box = canvas.getBoundingClientRect();
    // On a phone the picture may be shown larger or smaller.
    const scale = box.width / canvas.width;
    const [x, y] = [Math.floor((e.clientX - box.left) / scale), Math.floor((e.clientY - box.top) / scale)];
    const l = painter.layout;
    const inside = x >= l.smileyX && x < l.smileyX + 24 && y >= l.smileyY && y < l.smileyY + 24;
    const event = m.smiley(inside);
    if (event) smiley = nextSmiley(smiley, event);
    player.mouse(cellAt(x, l.fieldX), cellAt(y, l.fieldY), m.action, m.buttons);
    refresh();
  }
}
function realMouse(e: MouseEvent): void {
  if (e.type === "mousedown") captured = true;
  mouse(e as MouseEvent & MouseFacts);
  if (e.buttons === 0) captured = false;
}
canvas.addEventListener("mousedown", (e) => {
  e.preventDefault(); // no text selection, no scrolling with the middle button
  main.raise();
  main.element.focus();
  realMouse(e);
});
for (const type of ["mousemove", "mouseup"] as const)
  window.addEventListener(type, (e) => {
    if (captured || e.target === canvas) realMouse(e);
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

const HELD = [1, 4, 2]; // what `buttons` says while that button is down
let smileyBefore: Smiley = smiley;
const phone = new Phone(main, next, {
  over: (target) => target === canvas,
  press(button, clientX, clientY) {
    smileyBefore = smiley;
    main.raise();
    mouse({ type: "mousedown", button, buttons: HELD[button]!, shiftKey: false, ctrlKey: false, clientX, clientY });
  },
  cancel() {
    smiley = smileyBefore;
    player.mouse(-1, -1, Action.Move, 0);
    refresh();
  },
  release(button, clientX, clientY) {
    mouse({ type: "mouseup", button, buttons: 0, shiftKey: false, ctrlKey: false, clientX, clientY });
  },
});
new ResizeObserver(() => {
  arrange();
  if (chat && phone.shown === chat.d) phone.look(chat.d); // it may have moved
}).observe(main.element);
window.addEventListener("resize", arrange);
refresh();
if (relay && !(await relay.allowed()))
  await askPassword(async (password) => passes.writePass(await RelayTransport.enter(password)));
main.element.focus();
