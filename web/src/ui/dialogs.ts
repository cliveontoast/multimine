import type { Player } from "../program/player.ts";
import type { Files } from "../program/files.ts";
import { cssColour } from "./draw.ts";
import { VERSION } from "../program/texts.ts";
import { Dialog, make } from "./windows.ts";

/** Red-green-blue. The first is replaced by the current colour. */
const COLOURS = `000000 400000 800000 804040 FF0000 FF8080 FFFF80 FFFF00
FF8040 FF8000 804000 808000 808040 004000 008000 00FF00
80FF00 80FF80 00FF80 00FF40 008080 008040 004040 808080
408080 000080 0000FF 004080 00FFFF 80FFFF 0080FF 0080C0
8080FF 0000A0 000040 C0C0C0 400040 400040 800080 800040
8080C0 FF80C0 FF80FF FF00FF FF0080 8000FF 400080 FFFFFF`
  .split(/\s+/)
  .map((hex) => {
    const rgb = parseInt(hex, 16);
    return ((rgb & 255) << 16) | (rgb & 0xff00) | (rgb >> 16);
  });

/** The key is used up here, or it would also press OK in a message box that opens at once. */
function onEnter(box: HTMLInputElement, run: () => void): void {
  box.onkeydown = (e) => {
    if (e.key !== "Enter") return;
    e.preventDefault();
    run();
  };
}

export function playerSettings(player: Player): void {
  const close = () => d.close();
  const d = new Dialog({ title: "Player Settings", modal: true, onClose: close }, 181, 54);
  d.text("Name", [7, 7, 21, 12]);
  d.text("Colour", [7, 25, 24, 11]);
  const name = d.box("Name", [34, 7, 84, 12], 31);
  name.value = player.me.name;
  const colours = [player.me.colour, ...COLOURS.slice(1)];
  const list = d.dropDown("Colour", [35, 24, 85, 101], colours.map((c) => cssColour(c)));
  // Each entry is a block of its colour.
  [...list.options].forEach((o, i) => (o.style.background = o.style.color = cssColour(colours[i]!)));
  const show = () => (list.style.background = list.style.color = cssColour(colours[list.selectedIndex]!));
  list.onchange = show;
  show();
  const ok = () => {
    if (player.changeSettings(name.value, colours[list.selectedIndex]!)) close();
  };
  d.button("OK", [130, 7, 44, 13], ok);
  d.button("Cancel", [130, 24, 44, 13], close);
  onEnter(name, ok);
  name.select();
}

/** Stays until the right password is given. `enter` fails with a message to show. */
export function askPassword(enter: (password: string) => Promise<void>): Promise<void> {
  return new Promise((done) => {
    const d = new Dialog({ title: "Multimine", modal: true }, 181, 66);
    d.text("This game is private. Type the 12 letter password.", [7, 7, 168, 8]);
    const box = d.box("Password", [7, 22, 111, 13], 40);
    Object.assign(box, { autocapitalize: "off", spellcheck: false });
    const problem = d.text("", [7, 42, 168, 18]);
    const ok = async () => {
      if (button.disabled) return;
      button.disabled = true;
      problem.textContent = "Checking...";
      try {
        await enter(box.value);
        d.close();
        done();
      } catch (e) {
        problem.textContent = e instanceof TypeError ? "The server is not answering. Try again." : (e as Error).message;
        button.disabled = false;
        box.select();
      }
    };
    const button = d.button("OK", [130, 22, 44, 13], () => void ok());
    button.classList.add("default");
    onEnter(box, () => void ok());
    box.focus();
  });
}

export class JoinWindow {
  private d: Dialog;
  private join: HTMLButtonElement;
  open = true;

  constructor(private player: Player, files: Files) {
    this.d = new Dialog({ title: "Client Settings", modal: true, onClose: () => this.close() }, 202, 74);
    const { d } = this;
    d.right("Location", [5, 5, 30, 8]);
    d.frame("Lan Games", [5, 20, 190, 50]);
    d.place(make("div", { className: "list" }), [10, 30, 180, 35]);
    const places = files.places();
    const list = d.dropDown("Places", [41, 5, 90, 65], places);
    list.tabIndex = -1;
    const place = d.box("Location", [41, 5, 79, 13], 100);
    place.value = places[0]!;
    list.onchange = () => (place.value = places[list.selectedIndex]!);
    const go = () => void player.join(place.value);
    this.join = d.button("Join", [145, 5, 50, 15], go);
    this.join.classList.add("default");
    onEnter(place, () => !this.join.disabled && go());
    place.select();
    this.refresh();
  }
  refresh(): void {
    this.join.disabled = this.player.connecting;
  }
  close(): void {
    this.open = false;
    this.d.close();
  }
}

export function getReady(cancel: () => void): Dialog {
  const d = new Dialog({ title: null, at: [120, 160] }, 186, 66);
  d.text("The server will begin in a few moments.\n\nGet ready...", [24, 7, 138, 28], "center");
  d.button("Cancel", [67, 40, 50, 14], cancel);
  return d;
}

export function about(): void {
  const close = () => d.close();
  const d = new Dialog({ title: "About Multimine", modal: true, onClose: close }, 275, 140);
  d.place(make("img", { src: "pictures/icon1.ico", alt: "" }), [20, 7, 20, 20]).className = "icon";
  const year = make("img", { src: "pictures/year1.bmp", alt: "", className: "year" }, d.content);
  year.style.left = "25px"; // pixels, not dialog units
  year.style.top = "50px";
  d.text("Clivesoft (R) Multimine", [70, 10, 73, 8]);
  d.text(`Version ${VERSION}`, [70, 20, 45, 8]);
  d.text("Copyright (C) 2003-2026 Clivesoft Corp.", [70, 30, 125, 8]);
  d.text("by Clive Gout - Boy genius", [70, 40, 84, 8]);
  d.text("This product is licensed to:", [70, 60, 85, 8]);
  d.text("No one", [70, 70, 24, 8]);
  d.text("Mental recollection to porthole: Obscene amount of Terabytes", [70, 100, 195, 8]);
  d.text(`(Build 0000: Service Pack -0 ${process.env.COMMIT})`, [115, 20, 150, 8]); // build.ts fills it in
  d.button("OK", [218, 119, 50, 14], close).focus();
}

/** The two buttons opened a web page that no longer needs visiting. Here they only close the box. */
export function luigi(): void {
  const close = () => d.close();
  const d = new Dialog({ title: "Have you seen this man?", modal: true, onClose: close }, 192, 138);
  make("img", { src: "pictures/luigi.bmp", alt: "Luigi" }, d.content);
  d.text(
    "This man claims partial credit to the creation of multimine because the real author made a Visual Basic version of minesweeper for a second year project in his BCM degree.\n\nLuigi can claim credit for the first easter egg.",
    [105, 0, 85, 95],
  );
  d.text("Does Luigi deserve credit?", [105, 95, 85, 8]);
  d.button("Yes, luigi created multimine!", [105, 105, 40, 30], close);
  d.button("No, he couldn't make this!", [150, 105, 40, 30], close);
}

export function contact(): void {
  const d = new Dialog({ title: "Multimine around the world", modal: true, onClose: () => d.close() }, 174, 110);
  d.text(
    "Visit the Multimine webpage at http://clive.id.au/multimine\n\nOne day when it becomes popular, find other Multimine enthusiasts at the multimine IRC channel on\n#multimine@irc.austnet.org\n\nSend praise to the author at multimine@clive.id.au",
    [7, 5, 160, 98],
  );
}
