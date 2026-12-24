/** Fingers: tap to click, slide to move the view, two fingers to zoom and move. */
export interface Place {
  x: number;
  y: number;
  /** Screen position = place + desk position x scale. */
  scale: number;
}
export interface Box {
  left: number;
  top: number;
  width: number;
  height: number;
}

export const ZOOM = { least: 0.4, most: 5 };
/** A finger is never quite still. */
const SLIP = 10;

const clamp = (v: number, low: number, high: number) => Math.min(high, Math.max(low, v));

/** Keeps the desk point under `from` under `to`, while the scale changes. */
export function zoomed(p: Place, from: { x: number; y: number }, to: { x: number; y: number }, scale: number): Place {
  scale = clamp(scale, ZOOM.least, ZOOM.most);
  return { x: to.x - ((from.x - p.x) / p.scale) * scale, y: to.y - ((from.y - p.y) / p.scale) * scale, scale };
}

/** Shows all of `box` when it can be shown at a size that fingers can use. */
export function fitted(box: Box, screen: Box, least = 1.25, most = 2.5): Place {
  const scale = clamp(Math.min(screen.width / box.width, screen.height / box.height), least, most);
  const room = screen.width - box.width * scale;
  return { x: screen.left + Math.max(0, room / 2) - box.left * scale, y: screen.top - box.top * scale, scale };
}

/** Some of the windows always stay on the screen, so nobody gets lost. */
export function kept(p: Place, content: Box, screen: Box, margin = 60): Place {
  const x = clamp(p.x, screen.left + margin - (content.left + content.width) * p.scale, screen.left + screen.width - margin - content.left * p.scale);
  const y = clamp(p.y, screen.top + margin - (content.top + content.height) * p.scale, screen.top + screen.height - margin - content.top * p.scale);
  return { x, y, scale: p.scale };
}

export interface Fingers {
  /** The first finger came down. */
  down(x: number, y: number): void;
  /** It turned into a slide or a zoom, so it is no click. */
  cancel(): void;
  tap(x: number, y: number): void;
  view(place: Place): void;
}

export class Gestures {
  private fingers = new Map<number, { x: number; y: number }>();
  private start: { x: number; y: number } | null = null;

  constructor(private place: () => Place, private out: Fingers) {}

  down(id: number, x: number, y: number): void {
    this.fingers.set(id, { x, y });
    if (this.fingers.size === 1) {
      this.start = { x, y };
      this.out.down(x, y);
    } else this.noTap();
  }

  move(id: number, x: number, y: number): void {
    const finger = this.fingers.get(id);
    if (!finger) return;
    if (this.start) {
      if (Math.hypot(x - this.start.x, y - this.start.y) < SLIP) return;
      this.noTap();
    }
    const before = this.middle();
    this.fingers.set(id, { x, y });
    const after = this.middle();
    const place = this.place();
    this.out.view(zoomed(place, before, after, place.scale * (before.spread ? after.spread / before.spread : 1)));
  }

  up(id: number): void {
    if (!this.fingers.delete(id)) return;
    const { start } = this;
    this.start = null;
    if (start) this.out.tap(start.x, start.y);
  }
  /** The browser took the finger away. */
  lost(id: number): void {
    if (this.fingers.delete(id)) this.noTap();
  }

  private noTap(): void {
    if (!this.start) return;
    this.start = null;
    this.out.cancel();
  }
  /** Between the first two fingers, and how far apart they are. */
  private middle(): { x: number; y: number; spread: number } {
    const [a, b] = [...this.fingers.values()];
    if (!b) return { x: a!.x, y: a!.y, spread: 0 };
    return { x: (a!.x + b.x) / 2, y: (a!.y + b.y) / 2, spread: Math.hypot(a!.x - b.x, a!.y - b.y) };
  }
}
