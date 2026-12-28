import {
  Inbox, NEW_GAME, PortTaken, isThisComputer,
  type Connection, type GameInfo, type Handlers, type Listener, type OpenGame, type Transport,
} from "./transport.ts";

/** A network inside one program, for tests. Nothing moves until `settle` is called. */
export class MemoryNetwork implements Transport {
  private listeners = new Map<number, (c: Connection) => void>();
  private described = new Map<number, GameInfo>();
  private pending: (() => void)[] = [];

  async listen(port: number, accept: (c: Connection) => void): Promise<Listener> {
    if (this.listeners.has(port)) throw new PortTaken();
    this.listeners.set(port, accept);
    this.described.set(port, NEW_GAME);
    return {
      describe: (info) => void this.described.set(port, info),
      close: () => {
        this.listeners.delete(port);
        this.described.delete(port);
      },
    };
  }
  async games(): Promise<OpenGame[]> {
    return [...this.described].map(([port, info]) => ({ port, ...info })).sort((a, b) => a.port - b.port);
  }

  async connect(host: string, port: number): Promise<Connection> {
    if (!isThisComputer(host)) throw new Error("Host not found");
    const accept = this.listeners.get(port);
    if (!accept) throw new Error("Connection refused");
    const [a, b] = pair((run) => void this.pending.push(run));
    accept(b);
    return a;
  }

  /** Delivers everything, including what the deliveries cause. */
  async settle(): Promise<void> {
    for (let quiet = 0; quiet < 10; ) {
      const next = this.pending.shift();
      if (next) {
        next();
        quiet = 0;
      } else {
        await Promise.resolve();
        quiet++;
      }
    }
  }
}

/** Two joined ends. `later` runs each delivery, in order, but never at once. */
export function pair(later: (run: () => void) => void): [Connection, Connection] {
  const a = new MemoryEnd(later);
  const b = new MemoryEnd(later);
  a.other = b;
  b.other = a;
  return [a, b];
}

class MemoryEnd implements Connection {
  other!: MemoryEnd;
  readonly inbox = new Inbox();
  private open = true;
  constructor(private later: (run: () => void) => void) {}

  send(message: object): void {
    if (!this.open) return;
    const copy = structuredClone(message);
    this.later(() => this.other.inbox.message(copy));
  }
  close(): void {
    if (!this.open) return;
    this.open = false;
    this.inbox.stop();
    this.later(() => {
      this.other.open = false;
      this.other.inbox.closed("closed");
    });
  }
  start(handlers: Handlers): void {
    this.inbox.start(handlers);
  }
}
