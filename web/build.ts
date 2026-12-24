import { cp, rm } from "node:fs/promises";
import { fileURLToPath } from "node:url";

const here = (path: string) => fileURLToPath(new URL(path, import.meta.url));

/** Makes dist/, a plain static site. */
export async function build(): Promise<string> {
  const out = here("./dist");
  await rm(out, { recursive: true, force: true });
  await cp(here("./public"), out, { recursive: true });
  const result = await Bun.build({ entrypoints: [here("./src/ui/main.ts")], outdir: out, target: "browser" });
  if (!result.success) throw new AggregateError(result.logs, "The build failed");
  return out;
}

if (import.meta.main) console.log(`Built ${await build()}`);
