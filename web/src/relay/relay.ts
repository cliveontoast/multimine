import { randomUUID } from "node:crypto";
import { NEW_GAME, type GameInfo, type OpenGame } from "../program/transport.ts";
import type { Down, Line, Up } from "./frames.ts";

/** An open stream to one browser. */
export interface Sink {
  lines(lines: Line[]): void;
  /** `gone` when the browser must start again. */
  end(gone: boolean): void;
}

interface Client {
  id: string;
  /** Not yet known to have arrived. */
  waiting: Line[];
  size: number;
  lastLine: number;
  lastBatch: number;
  sink: Sink | null;
  seen: number;
  links: Map<string, Client>;
}

export const LIMITS = { clients: 60, ports: 4, links: 64, waitingLines: 5000, waitingBytes: 2_000_000 };

/** Who is hosting, who is connected to whom, and what is on its way. Knows nothing of HTTP. */
export class Relay {
  private clients = new Map<string, Client>();
  private ports = new Map<number, Client>();
  private described = new Map<number, GameInfo>();

  /** `grace`: how long a browser may be out of touch, in milliseconds. */
  constructor(private grace = 45_000, private now: () => number = Date.now) {}

  get count(): number {
    return this.clients.size;
  }

  games(): OpenGame[] {
    this.sweep();
    return [...this.ports.keys()].sort((a, b) => a - b).map((port) => ({ port, ...(this.described.get(port) ?? NEW_GAME) }));
  }

  /** Null when the server is full. */
  hello(): string | null {
    this.sweep();
    if (this.clients.size >= LIMITS.clients) return null;
    const id = randomUUID();
    this.clients.set(id, { id, waiting: [], size: 0, lastLine: 0, lastBatch: 0, sink: null, seen: this.now(), links: new Map() });
    return id;
  }

  /** Sends what is waiting after line `got`, then everything new, until detached. */
  attach(id: string, got: number, sink: Sink): boolean {
    const c = this.clients.get(id);
    if (!c) return false;
    c.sink?.end(false);
    c.sink = sink;
    c.seen = this.now();
    this.arrived(c, got);
    if (c.waiting.length) sink.lines(c.waiting);
    return true;
  }
  detach(id: string, sink: Sink): void {
    const c = this.clients.get(id);
    if (c?.sink !== sink) return;
    c.sink = null;
    c.seen = this.now();
  }

  /** Batches count up from 1. One that is sent again after a lost answer is not done twice. */
  batch(id: string, number: number, got: number, frames: unknown[]): "ok" | "unknown" | "bad" {
    const c = this.clients.get(id);
    if (!c) return "unknown";
    c.seen = this.now();
    this.arrived(c, got);
    if (number <= c.lastBatch) return "ok";
    if (number !== c.lastBatch + 1) return "bad";
    c.lastBatch = number;
    for (const f of frames) {
      if (!this.clients.has(id)) return "unknown";
      if (!isUp(f)) return "bad";
      this.handle(c, f);
    }
    return "ok";
  }

  leave(id: string, how: "closed" | "broken" = "closed"): void {
    const c = this.clients.get(id);
    if (!c) return;
    this.clients.delete(id);
    for (const [port, host] of this.ports) if (host === c) this.free(port);
    for (const link of [...c.links.keys()]) this.unlink(c, link, how);
    c.sink?.end(true);
  }

  /** Drops browsers that have been out of touch too long. */
  sweep(): void {
    for (const c of [...this.clients.values()]) if (!c.sink && this.now() - c.seen > this.grace) this.leave(c.id, "broken");
  }

  private handle(c: Client, f: Up): void {
    switch (f.k) {
      case "listen": {
        const mine = [...this.ports.values()].filter((h) => h === c).length;
        const ok = !this.ports.has(f.port) && mine < LIMITS.ports;
        if (ok) this.ports.set(f.port, c);
        return this.tell(c, { k: "listening", port: f.port, ok });
      }
      case "unlisten":
        if (this.ports.get(f.port) === c) this.free(f.port);
        return;
      case "describe": {
        const { name, players, limit, playing } = f;
        if (this.ports.get(f.port) === c) this.described.set(f.port, { name, players, limit, playing });
        return;
      }
      case "connect": {
        const host = this.ports.get(f.port);
        const full = !host || host === c || host.links.size >= LIMITS.links || c.links.size >= LIMITS.links;
        if (full || c.links.has(f.id) || host.links.has(f.id)) return this.tell(c, { k: "refused", id: f.id });
        c.links.set(f.id, host);
        host.links.set(f.id, c);
        this.tell(host, { k: "open", port: f.port, id: f.id });
        return this.tell(c, { k: "connected", id: f.id });
      }
      case "data": {
        const other = c.links.get(f.id);
        if (other) this.tell(other, { k: "data", id: f.id, m: f.m });
        return;
      }
      case "bye":
        return this.unlink(c, f.id, "closed");
    }
  }

  private free(port: number): void {
    this.ports.delete(port);
    this.described.delete(port);
  }

  private unlink(c: Client, link: string, how: "closed" | "broken"): void {
    const other = c.links.get(link);
    if (!other) return;
    c.links.delete(link);
    other.links.delete(link);
    this.tell(other, { k: "gone", id: link, how });
  }

  private tell(c: Client, f: Down): void {
    if (!this.clients.has(c.id)) return;
    const line = { s: ++c.lastLine, f };
    c.waiting.push(line);
    c.size += JSON.stringify(f).length;
    if (c.waiting.length > LIMITS.waitingLines || c.size > LIMITS.waitingBytes) return this.leave(c.id, "broken");
    c.sink?.lines([line]);
  }
  private arrived(c: Client, got: number): void {
    const n = c.waiting.findIndex((l) => l.s > got);
    for (const l of c.waiting.splice(0, n < 0 ? c.waiting.length : n)) c.size -= JSON.stringify(l.f).length;
  }
}

const count = (n: unknown) => Number.isInteger(n) && (n as number) >= 0 && (n as number) < 1000;

function isUp(f: any): f is Up {
  const port = Number.isInteger(f?.port) && f.port > 0 && f.port < 65536;
  const id = typeof f?.id === "string" && /^[\w-]{1,40}$/.test(f.id);
  switch (f?.k) {
    case "listen":
    case "unlisten":
      return port;
    case "describe":
      return port && typeof f.name === "string" && f.name.length <= 31 && count(f.players) && count(f.limit) && typeof f.playing === "boolean";
    case "connect":
      return port && id;
    case "data":
      return id && typeof f.m === "object" && f.m !== null;
    case "bye":
      return id;
    default:
      return false;
  }
}
