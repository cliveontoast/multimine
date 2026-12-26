import { cp, mkdir, rm, writeFile } from "node:fs/promises";
import { fileURLToPath } from "node:url";
import { build } from "./build.ts";

const here = (path: string) => fileURLToPath(new URL(path, import.meta.url));

/** Makes dist-online/: the page and the go-between server, for Node.js, with nothing to install. */
export async function buildOnline(): Promise<string> {
  const out = here("./dist-online");
  const page = await build();
  await rm(out, { recursive: true, force: true });
  await mkdir(out);
  await cp(page, `${out}/public`, { recursive: true });
  const result = await Bun.build({ entrypoints: [here("./src/relay/main.ts")], outdir: out, naming: "server.mjs", target: "node" });
  if (!result.success) throw new AggregateError(result.logs, "The build failed");
  const manifest = { name: "multimine-online", private: true, type: "module", scripts: { start: "node server.mjs" }, engines: { node: ">=20" } };
  await writeFile(`${out}/package.json`, JSON.stringify(manifest, null, 2));
  // Cloud Shell needs Unix line endings.
  for (const script of ["setup-azure.sh", "remove-azure.sh"]) {
    await writeFile(`${out}/${script}`, (await Bun.file(here(`./${script}`)).text()).replaceAll("\r\n", "\n"));
  }
  return out;
}

if (import.meta.main) console.log(`Built ${await buildOnline()}`);
