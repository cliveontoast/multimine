import { cleanName, type Identity } from "./messages.ts";

/** The part of localStorage that is needed. */
export interface Store {
  getItem(key: string): string | null;
  setItem(key: string, value: string): void;
}

/** Player.nfo and Servers.nfo, kept in browser storage with the same contents. */
export class Files {
  /** `home` is offered first when joining. */
  constructor(private store: Store, private folder = "", readonly home = "localhost") {}

  /** Lets this browser in again without asking for the password. */
  readPass(): string {
    return this.read("Pass.nfo");
  }
  writePass(token: string): void {
    this.write("Pass.nfo", token);
  }

  private read(name: string): string {
    try {
      return this.store.getItem(this.folder + name) ?? "";
    } catch {
      return "";
    }
  }
  private write(name: string, text: string): boolean {
    try {
      this.store.setItem(this.folder + name, text);
      return true;
    } catch {
      return false;
    }
  }

  readPlayer(ticks: number): Identity {
    const [name = "", colour = ""] = this.read("Player.nfo").split(/\r?\n/);
    const value = parseInt(colour, 16) & 0xffffff; // NaN becomes 0
    return { name: cleanName(name) || `Player ${ticks}`, colour: value || randomColour() };
  }
  writePlayer(p: Identity): boolean {
    return this.write("Player.nfo", `${p.name}\n${p.colour.toString(16).toUpperCase()}`);
  }

  /** The list offered when joining. */
  places(): string[] {
    const saved = this.read("Servers.nfo").split(/\r?\n/).filter((s) => s !== "");
    return [...new Set([this.home, ...saved, "toast.hopto.org"])];
  }
  rememberPlace(chosen: string): boolean {
    const list = this.places();
    // At the top of the list the chosen place is written twice, which v27 does too.
    const rest = list.filter((p, i) => p !== chosen || i === 0);
    return this.write("Servers.nfo", [chosen, ...rest].join("\n"));
  }
}

const randomColour = () => 1 + Math.floor(Math.random() * 0xffffff);
