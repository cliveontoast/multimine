import { dirname, join } from "node:path";
import { fileURLToPath } from "node:url";
import { makeServer } from "./server.ts";

/** Started by Azure, or by `bun online.ts` for a try at home. */
const folder = process.env.MULTIMINE_FOLDER ?? join(dirname(fileURLToPath(import.meta.url)), "public");
const port = Number(process.env.PORT ?? 8080);
const server = makeServer({ password: process.env.MULTIMINE_PASSWORD ?? "", folder });
server.listen(port, () => console.log(`Multimine is listening on port ${port}`));
for (const signal of ["SIGTERM", "SIGINT"] as const)
  process.on(signal, () => {
    server.close();
    process.exit(0);
  });
