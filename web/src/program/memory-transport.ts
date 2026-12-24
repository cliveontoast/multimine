import { Inbox, isThisComputer, type Connection, type Handlers, type Listener, type Transport } from "./transport.ts";

/** A network inside one program, for tests. Nothing moves until `settle` is called. */
export class MemoryNetwork implements Transport {
  private listeners = new Map<number, (c: Connection) => void>();
  private pending: (() => void)[] = [];

  async listen(port: number, accept: (c: Connection) => void): Promise<Listener> {
    if (this.listeners.has(port)) throw new Error("Failed to bind the socket to port. Try another");
    this.listeners.set(port, accept);
    return { close: () => void this.listeners.delete(port) };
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
