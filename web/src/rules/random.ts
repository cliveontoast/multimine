/** Microsoft's old rand() (spec-rules section 3). */
export class Random {
  private r: number;
  constructor(seed: number) {
    this.r = seed >>> 0;
  }
  next(): number {
    this.r = (Math.imul(this.r, 214013) + 2531011) >>> 0;
    return (this.r >>> 16) & 0x7fff;
  }
}
