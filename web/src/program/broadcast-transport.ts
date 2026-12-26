import {
  Inbox, NEW_GAME, PortTaken, isThisComputer,
  type Connection, type Listener, type OpenGame, type Transport,
} from "./transport.ts";

/**
 * Several tabs of one browser. Every tab hears every frame and keeps the ones meant for it.
 * There is no real network behind it, so the only computer that exists is this one.
 */
type Frame =
  | { k: "who"; port: number }
  | { k: "here"; port: number }
  | { k: "games" }
  | { k: "game"; game: OpenGame }
  | { k: "connect"; port: number; id: string }
  | { k: "accept"; id: string }
  | { k: "data"; id: string; to: Side; message: object }
  | { k: "bye"; id: string; to: Side };
type Side = "server" | "player";

export class BroadcastTransport implements Transport {
  constructor(private name = "multimine", private patience = { listen: 200, connect: 2000 }) {}

  async listen(port: number, accept: (c: Connection) => void): Promise<Listener> {
    const channel = new BroadcastChannel(this.name);
    const post = (f: Frame) => channel.postMessage(f);
    const taken = await new Promise<boolean>((done) => {
      channel.onmessage = ({ data }: MessageEvent<Frame>) => {
        if (data.k === "here" && data.port === port) done(true);
      };
      post({ k: "who", port });
      setTimeout(() => done(false), this.patience.listen);
    });
    if (taken) {
      channel.close();
      throw new PortTaken();
    }
    let info = NEW_GAME;
    channel.onmessage = ({ data }: MessageEvent<Frame>) => {
      if (data.k === "who" && data.port === port) post({ k: "here", port });
      if (data.k === "games") post({ k: "game", game: { port, ...info } });
      if (data.k === "connect" && data.port === port) {
        const connection = new BroadcastEnd(this.name, data.id, "server");
        void connection.held.then(() => {
          connection.watch();
          post({ k: "accept", id: data.id });
          accept(connection);
        });
      }
    };
    return { describe: (now) => void (info = now), close: () => channel.close() };
  }

  /** Every tab that hosts answers for itself. */
  async games(): Promise<OpenGame[]> {
    const channel = new BroadcastChannel(this.name);
    const found = new Map<number, OpenGame>();
    channel.onmessage = ({ data }: MessageEvent<Frame>) => {
      if (data.k === "game") found.set(data.game.port, data.game);
    };
    channel.postMessage({ k: "games" } satisfies Frame);
    await new Promise((done) => setTimeout(done, this.patience.listen));
    channel.close();
    return [...found.values()].sort((a, b) => a.port - b.port);
  }

  async connect(host: string, port: number): Promise<Connection> {
    if (!isThisComputer(host)) throw new Error("Host not found");
    const id = crypto.randomUUID();
    const connection = new BroadcastEnd(this.name, id, "player");
    await connection.held;
    const channel = new BroadcastChannel(this.name);
    const accepted = await new Promise<boolean>((done) => {
      channel.onmessage = ({ data }: MessageEvent<Frame>) => {
        if (data.k === "accept" && data.id === id) done(true);
      };
      channel.postMessage({ k: "connect", port, id } satisfies Frame);
      setTimeout(() => done(false), this.patience.connect);
    });
    channel.close();
    if (!accepted) {
      connection.close();
      throw new Error("Could not connect to server");
    }
    connection.watch();
    return connection;
  }
}

/**
 * A closed or crashed tab can't always say goodbye. So each end holds a browser lock while it
 * lives, and waits for the other end's lock, which the browser frees when that tab is gone.
 */
class BroadcastEnd implements Connection {
  /** Resolves when this end's lock is held, or at once where there are no locks. */
  readonly held: Promise<void>;
  private inbox = new Inbox();
  private channel: BroadcastChannel;
  private open = true;
  private finished = new AbortController();

  constructor(private name: string, private id: string, private side: Side) {
    this.channel = new BroadcastChannel(name);
    this.channel.onmessage = ({ data }: MessageEvent<Frame>) => {
      if (!("to" in data) || data.id !== id || data.to !== side) return;
      if (data.k === "data") this.inbox.message(data.message);
      else this.end("closed");
    };
    this.held = new Promise((held) => {
      if (!navigator.locks) return held();
      void navigator.locks.request(this.lockName(side), () => {
        held();
        return new Promise<void>((free) => {
          if (!this.open) free();
          this.finished.signal.addEventListener("abort", () => free());
        });
      });
    });
  }
  private lockName(side: Side): string {
    return `${this.name} ${this.id} ${side}`;
  }
  /** Notices when the other tab disappears. The other end must already hold its lock. */
  watch(): void {
    if (!navigator.locks || !this.open) return;
    navigator.locks
      .request(this.lockName(this.far), { signal: this.finished.signal }, () => {
        // A goodbye may still be on its way.
        setTimeout(() => this.end("broken"), 300);
      })
      .catch(() => {}); // this end finished first
  }
  private end(how: "closed" | "broken"): void {
    if (!this.open) return;
    this.shut();
    this.inbox.closed(how);
  }
  private shut(): void {
    this.open = false;
    this.channel.close();
    this.finished.abort();
  }
  private get far(): Side {
    return this.side === "server" ? "player" : "server";
  }
  send(message: object): void {
    if (this.open) this.channel.postMessage({ k: "data", id: this.id, to: this.far, message } satisfies Frame);
  }
  close(): void {
    if (!this.open) return;
    this.inbox.stop();
    this.channel.postMessage({ k: "bye", id: this.id, to: this.far } satisfies Frame);
    this.shut();
  }
  start(handlers: Parameters<Connection["start"]>[0]): void {
    this.inbox.start(handlers);
  }
}
