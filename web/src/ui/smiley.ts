/** The smiley's states (spec-screens section 5). */
export type Smiley = "smile" | "smilePressed" | "scared" | "scaredPressed" | "scaredAway" | "scaredChord" | "shades";

export type SmileyEvent =
  | { kind: "leftDown"; inside: boolean }
  | { kind: "leftUp"; middleHeld: boolean }
  | { kind: "chordDown" }
  | { kind: "chordUp"; leftHeld: boolean; rightHeld: boolean }
  | { kind: "move"; inside: boolean; leftHeld: boolean };

export function nextSmiley(now: Smiley, e: SmileyEvent): Smiley {
  switch (now) {
    case "smile":
      if (e.kind === "leftDown") return e.inside ? "smilePressed" : "scared";
      if (e.kind === "move" && e.inside && e.leftHeld) return "smilePressed";
      if (e.kind === "chordDown") return "scared";
      return now;
    case "smilePressed":
      if (e.kind === "leftUp" || (e.kind === "move" && !e.inside)) return "smile";
      return now;
    case "scared":
      if (e.kind === "leftUp" || e.kind === "chordUp") return "smile";
      if (e.kind === "leftDown" && e.inside) return "scaredPressed";
      if (e.kind === "chordDown") return "scaredChord";
      return now;
    case "scaredPressed":
      if (e.kind === "leftUp") return "smile";
      if (e.kind === "chordUp") return "scared";
      if (e.kind === "move" && !e.inside) return "scaredAway";
      return now;
    case "scaredAway":
      if (e.kind === "move" && e.inside) return "scaredPressed";
      if (e.kind === "chordUp") return "scared";
      if (e.kind === "leftUp") return e.middleHeld ? "scared" : "smile";
      return now;
    case "scaredChord":
      if (e.kind !== "chordUp") return now;
      if (!e.leftHeld) return "smile";
      return e.rightHeld ? now : "scared";
    case "shades":
      return now;
  }
}
