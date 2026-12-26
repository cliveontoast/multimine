import { expect, test } from "bun:test";
import { BroadcastTransport } from "../src/program/broadcast-transport.ts";
import { realClock } from "../src/program/clock.ts";
import { makeHost, makePlayer } from "./helpers.ts";

const until = async (what: () => boolean) => {
  for (let i = 0; i < 200 && !what(); i++) await Bun.sleep(5);
  expect(what()).toBe(true);
};

test("tabs find each other, play and part over BroadcastChannel", async () => {
  const transport = () => new BroadcastTransport("test", { listen: 50, connect: 200 });
  const { host } = makeHost(transport(), realClock);
  expect(await host.start()).toBe(true);
  const second = makeHost(transport(), realClock);
  second.host.name = "Second";
  expect(await second.host.start()).toBe(true); // on the next port
  const games = [
    { port: 14988, name: "A nameless server", players: 0, limit: 4, playing: false },
    { port: 14989, name: "Second", players: 0, limit: 4, playing: false },
  ];
  expect(await transport().games()).toEqual(games);
  second.host.stop();
  expect(await transport().games()).toEqual(games.slice(0, 1));

  const a = makePlayer(transport(), realClock, "Ann");
  const b = makePlayer(transport(), realClock, "Bob");
  await a.player.join("localhost:14988", false);
  await until(() => a.player.joined);
  await b.player.join("localhost");
  await until(() => b.player.joined && a.player.others.size === 1);
  host.pressStart();
  await until(() => a.log.includes("getReady") && b.log.includes("getReady"));
  expect(a.player.game.width).toBe(9);
  b.player.chat("hi");
  await until(() => a.player.history.endsWith("Bob: hi"));
  b.player.leave();
  await until(() => a.player.others.size === 0);
  host.stop();
  await until(() => !a.player.joined);

  const c = makePlayer(transport(), realClock, "Cat");
  expect(await c.player.join("localhost")).toBe(false);
  expect(c.log.at(-1)).toBe("Network Error|Socket Error: Could not connect to server");
});
