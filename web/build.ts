import { cp, rm } from "node:fs/promises";
import { fileURLToPath } from "node:url";

const here = (path: string) => fileURLToPath(new URL(path, import.meta.url));

/** The commit that this is built from, with a + when something in web/ was changed since. */
function commit(): string {
  const git = (...args: string[]) => Bun.spawnSync(["git", ...args], { cwd: here("."), stderr: "ignore" }).stdout.toString().trim();
  try {
    const hash = git("rev-parse", "--short=7", "HEAD");
    return hash ? hash + (git("status", "--porcelain", "--", ".") ? "+" : "") : "unknown";
  } catch {
    return "unknown"; // no git here
  }
}

/** The whole program in one file. */
export const bundle = () =>
  Bun.build({ entrypoints: [here("./src/ui/main.ts")], target: "browser", define: { "process.env.COMMIT": JSON.stringify(commit()) } });

/** Makes dist/, a plain static site. */
export async function build(): Promise<string> {
  const out = here("./dist");
  await rm(out, { recursive: true, force: true });
  await cp(here("./public"), out, { recursive: true });
  const result = await bundle();
  if (!result.success) throw new AggregateError(result.logs, "The build failed");
  await Bun.write(`${out}/main.js`, result.outputs[0]!);
  return out;
}

if (import.meta.main) console.log(`Built ${await build()}`);
