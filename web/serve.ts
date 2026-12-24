import { join, normalize } from "node:path";
import { build } from "./build.ts";

/** Builds the page and serves it to this computer only. */
const folder = await build();
const server = Bun.serve({
  hostname: "127.0.0.1",
  port: Number(process.env.PORT ?? 8027),
  async fetch(request) {
    const path = normalize(decodeURIComponent(new URL(request.url).pathname));
    const file = Bun.file(join(folder, path === "/" || path === "\\" ? "index.html" : path));
    return (await file.exists()) ? new Response(file) : new Response("Not found", { status: 404 });
  },
});
console.log(`Multimine is at ${server.url}`);
