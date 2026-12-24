/**
 * What hosting and joining need from a network. A WebRTC version can be added by writing
 * these three interfaces again; nothing else has to change.
 */
export interface Handlers {
  message(message: unknown): void;
  /** The other side ended it ("closed"), or it broke. Not called after your own close(). */
  closed(how: "closed" | "broken"): void;
}

export interface Connection {
  /** Messages arrive in the order sent. */
  send(message: object): void;
  close(): void;
  /** Starts delivery. Anything that arrived earlier is delivered first. */
  start(handlers: Handlers): void;
}

export interface Listener {
  close(): void;
}

export interface Transport {
  /** Fails when the port is taken. */
  listen(port: number, accept: (connection: Connection) => void): Promise<Listener>;
  /** Fails with an Error whose message is suitable for the player. */
  connect(host: string, port: number): Promise<Connection>;
}

/** Keeps what arrives before start() is called. */
export class Inbox {
  private handlers: Handlers | null = null;
  private waiting: ((h: Handlers) => void)[] = [];
  private done = false;

  start(handlers: Handlers): void {
    this.handlers = handlers;
    for (const w of this.waiting.splice(0)) if (!this.done) w(handlers);
  }
  message(m: unknown): void {
    this.deliver((h) => h.message(m));
  }
  closed(how: "closed" | "broken"): void {
    this.deliver((h) => {
      this.done = true;
      h.closed(how);
    });
  }
  stop(): void {
    this.done = true;
  }
  private deliver(f: (h: Handlers) => void): void {
    if (this.done) return;
    if (this.handlers) f(this.handlers);
    else this.waiting.push(f);
  }
}

export const isThisComputer = (host: string) => ["localhost", "127.0.0.1"].includes(host.trim().toLowerCase());
