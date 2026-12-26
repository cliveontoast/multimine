import type { Host } from "../program/host.ts";
import { BOXES, type Box, type Boxes, type Details } from "../program/messages.ts";
import type { Player } from "../program/player.ts";
import { MODES, PRESETS, TRUSTS } from "../program/texts.ts";
import { cssColour } from "./draw.ts";
import { Dialog, make } from "./windows.ts";

const SCORE_BOXES: Box[] = ["minePenalty", "wrongFlagPenalty", "multiplier", "flagPoints", "endPenalty"];

/** The server and chat window. `host` is null in a joiner's window. */
export class ChatWindow {
  readonly d: Dialog;
  private boxes = {} as Record<Box, HTMLInputElement>;
  private startServer: HTMLButtonElement;
  private startGame: HTMLButtonElement;
  private limit: HTMLInputElement;
  private port: HTMLInputElement;
  private name: HTMLInputElement;
  private preset: HTMLSelectElement;
  private mode: HTMLSelectElement;
  private trust: HTMLSelectElement;
  private trustText: HTMLElement;
  private multiplierLabel: HTMLElement;
  private list: HTMLElement;
  private history: HTMLTextAreaElement;
  private chat: HTMLInputElement;
  private gameOn: HTMLElement;
  private details: Details | null = null;

  constructor(private player: Player, private host: Host | null, onClose: () => void) {
    this.d = new Dialog({ title: "Chatty Window", onClose }, 328, 245);
    const { d } = this;
    d.frame("Game Options", [5, 5, 135, 75]);
    d.frame("Minefield Options", [145, 5, 120, 75]);
    d.right("Maximum Players", [10, 15, 55, 8]);
    this.limit = d.box("Maximum Players", [70, 15, 25, 12], 2, true);
    d.right("Port", [50, 30, 14, 8]);
    this.port = d.box("Port", [70, 30, 40, 12], 5, true);
    d.right("Name", [45, 46, 20, 8]);
    this.name = d.box("Server name", [70, 46, 65, 12], 31);
    this.startServer = d.button("Start Server", [85, 60, 50, 14], () => void this.serverButton());

    d.right("Preset Size", [150, 15, 35, 8]);
    this.preset = d.dropDown("Preset Size", [190, 15, 70, 85], PRESETS.map((p) => p.name));
    d.right("Game Type", [147, 30, 38, 8]);
    this.mode = d.dropDown("Game Type", [190, 30, 70, 96], MODES);
    d.right("Height", [151, 50, 20, 8]);
    this.boxes.height = d.box("Height", [180, 50, 20, 12], 3, true);
    d.right("Width", [150, 65, 20, 8]);
    this.boxes.width = d.box("Width", [180, 65, 20, 12], 3, true);
    d.right("Mines", [210, 50, 20, 8]);
    this.boxes.mines = d.box("Mines", [235, 50, 20, 12], 3, true);
    this.startGame = d.button("Start game", [271, 10, 50, 14], () => this.host?.pressStart());
    this.gameOn = d.text("", [277, 26, 36, 10]);

    this.history = d.place(make("textarea", { readOnly: true }), [5, 85, 260, 75]);
    this.history.setAttribute("aria-label", "Chat history");
    this.list = d.place(make("div", { className: "list" }), [266, 85, 55, 75]);
    this.chat = d.box("Chat", [5, 160, 316, 15], 99);
    this.chat.onkeydown = (e) => {
      if (e.key !== "Enter") return;
      this.player.chat(this.chat.value);
      this.chat.value = "";
    };

    const score = (box: Box, label: string, labelY: number, y: number) => {
      const text = d.right(label, [7, labelY, 156, 8]);
      this.boxes[box] = d.box(label, [171, y, 20, 12], 3, box !== "multiplier");
      return text;
    };
    score("wrongFlagPenalty", "Previous Player Incorrectly Flagged Cell Penalty", 178, 175);
    score("minePenalty", "Revealed Mine Cell", 189, 187);
    this.multiplierLabel = score("multiplier", "Multiplier For Neighbouring Mines", 202, 200);
    score("flagPoints", "Flagged Cell", 215, 212);
    score("endPenalty", "Incorrectly Flagged Cell at End of Game", 226, 225);

    d.right("Trust", [200, 178, 25, 8]);
    this.trust = d.dropDown("Trust", [230, 176, 91, 60], TRUSTS.map((t) => t.name));
    this.trustText = d.text("", [205, 193, 116, 48]);

    if (host) {
      this.trust.onchange = () => host.pickTrust(this.trust.selectedIndex);
      this.limit.value = host.maximumPlayers;
      this.port.value = host.port;
      this.name.value = host.name;
      this.preset.onchange = () => host.pickPreset(this.preset.selectedIndex);
      this.mode.onchange = () => {
        host.pickMode(this.mode.selectedIndex);
        if (host.mode === 1) this.multiplierLabel.textContent = "Multiplier For Neighbouring Mines";
        if (host.mode === 2) this.multiplierLabel.textContent = "Score for each 3BV";
      };
      for (const b of BOXES) this.boxes[b].addEventListener("input", () => host.setBox(b, this.boxes[b].value));
    }
    this.refresh();
  }

  private async serverButton(): Promise<void> {
    const { host } = this;
    if (!host) return;
    if (host.running) {
      host.stop();
      return;
    }
    host.name = this.name.value;
    host.port = this.port.value;
    host.maximumPlayers = this.limit.value;
    this.startServer.disabled = true;
    const started = await host.start();
    this.refresh();
    if (started) await this.player.join(`localhost:${host.port}`, false);
  }

  refresh(): void {
    const { host, player } = this;
    this.details = player.details ?? this.details;
    const { details } = this;
    if (details) this.d.title = `Connected to -= ${details.serverName} =-`;

    const running = host?.running ?? false;
    this.startServer.textContent = running ? "Stop Server" : "Start Server";
    this.startServer.disabled = !host || player.connecting;
    this.limit.readOnly = this.port.readOnly = this.name.readOnly = !host || running;
    this.startGame.textContent = host ? host.startLabel : "Ready";
    this.startGame.disabled = host !== null && !running;
    this.gameOn.textContent = player.gameOn ? "Game On!" : "";

    const locked = host?.settingsLocked ?? true;
    this.preset.disabled = this.mode.disabled = this.trust.disabled = locked;
    for (const b of BOXES)
      this.boxes[b].readOnly = locked || (SCORE_BOXES.includes(b) && (host?.scoresLocked ?? true));

    let values: Boxes | null = null;
    if (host?.running) {
      values = host.boxes;
      this.port.value = host.port; // another one, when the typed one was taken
      this.preset.selectedIndex = host.preset;
      this.mode.selectedIndex = host.mode;
      this.trust.selectedIndex = host.trust;
    } else if (!host && details) {
      values = details.boxes;
      this.preset.selectedIndex = details.preset;
      this.mode.selectedIndex = details.mode;
      this.trust.selectedIndex = details.trust;
      this.name.value = details.serverName;
      this.port.value = String(details.port);
      this.limit.value = String(player.joined ? player.game.playerLimit : this.limit.value);
    }
    this.trustText.textContent = TRUSTS[this.trust.selectedIndex]?.text ?? "";
    if (values) for (const b of BOXES) if (this.boxes[b].value !== values[b]) this.boxes[b].value = values[b];

    this.chat.readOnly = !player.joined;
    if (this.history.value !== player.history) {
      this.history.value = player.history;
      this.history.scrollTop = this.history.scrollHeight;
    }
    const people = player.joined ? [player.me, ...player.others.values()] : [];
    people.sort((a, b) => a.name.localeCompare(b.name));
    this.list.replaceChildren(
      ...people.map((p) => {
        const e = make("div", { textContent: p.name });
        e.style.color = cssColour(p.colour);
        return e;
      }),
    );
  }

  raise(): void {
    this.d.raise();
  }
  close(): void {
    this.d.close();
  }
}
