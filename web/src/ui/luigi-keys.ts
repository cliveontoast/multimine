/** l, u, i, g, i. Other keys don't spoil it, and i works again after the first time. */
export class LuigiKeys {
  private reached = 0;

  /** True when the box should open. */
  press(key: string): boolean {
    switch (key.toLowerCase()) {
      case "l":
        this.reached = 1;
        return false;
      case "u":
        if (this.reached === 1) this.reached = 2;
        return false;
      case "i":
        if (this.reached === 2) this.reached = 3;
        return this.reached === 4;
      case "g":
        if (this.reached === 3) this.reached = 4;
        return false;
      default:
        return false;
    }
  }
}
