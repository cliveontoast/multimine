export interface Clock {
  /** Milliseconds, as a 32 bit unsigned number like the Windows tick count. */
  ticks(): number;
  /** Runs once after `ms`. Returns a function that cancels it. */
  after(ms: number, run: () => void): () => void;
}

export const realClock: Clock = {
  ticks: () => Date.now() >>> 0,
  after(ms, run) {
    const id = setTimeout(run, ms);
    return () => clearTimeout(id);
  },
};
