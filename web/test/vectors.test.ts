import { describe, expect, test } from "bun:test";
import { Board, type Cell } from "../src/rules/board.ts";
import { ClientGame } from "../src/rules/client-game.ts";
import { Action, GameCopy, emptySheet } from "../src/rules/copy.ts";
import { ServerGame, type ServerNews } from "../src/rules/server-game.ts";

const read = async (name: string) =>
  (await Bun.file(new URL(`./vectors/${name}`, import.meta.url)).text())
    .trim()
    .split("\n")
    .map((line) => JSON.parse(line));

const boards = await read("boards.jsonl");
const games = await read("games.jsonl");

const picture = (board: Board) => board.cells.map((c) => (c.mine ? "*" : String(c.number))).join("");
const letters = (cells: Cell[]) => cells.map((c) => c.state[0]).join("");

test("the whole recording is here", () => {
  expect(boards.length).toBe(34);
  expect(games.length).toBe(70);
});

describe("recorded boards", () => {
  boards.forEach((b, i) =>
    test(`board ${i}: ${b.width}x${b.height}/${b.mines} seed ${b.seed}`, () => {
      const board = Board.make(b.width, b.height, b.mines, b.seed);
      expect(board !== null).toBe(b.boardOk);
      if (!board) return;
      expect(board.checksum).toBe(b.checksum);
      expect(picture(board)).toBe(b.rows.join(""));
    }),
  );
});

type Mail = ServerNews | { kind: "left"; player: number };

function replay(g: any) {
  const scores = {
    flagPoints: g.flagPoints,
    minePenalty: g.minePenalty,
    wrongFlagPenalty: g.wrongFlagPenalty,
    endPenalty: g.endPenalty,
    multiplier: parseFloat(g.multiplier),
  };
  const server = new ServerGame(g.playerLimit);
  server.totals.forEach((_, n) => (server.totals[n] = 100 + n));
  const boardOk = server.prepare(g.width, g.height, g.mines, g.seed, g.mode, scores);
  server.begin();
  const players: number[] = [];
  const clients = new Map<number, ClientGame>();
  const mail = new Map<number, Mail[]>();
  for (let n = 1; n <= g.players; n++) {
    const start = Board.make(1, 1, 0, 0)!;
    const client = new ClientGame(start, 0, n, g.playerLimit);
    client.totals = client.totals.map((_, i) => 100 + i);
    client.newGame(Board.make(g.width, g.height, g.mines, g.seed)!, g.mode);
    client.over = false;
    players.push(n);
    clients.set(n, client);
    mail.set(n, []);
  }
  const waiting: { who: number; action: number; x: number; y: number }[] = [];
  const sent: any[] = [];
  const post = (m: Mail) => mail.forEach((box) => box.push(m));

  for (const e of g.events) {
    if (e[0] === "mouse") {
      const [, who, action, x, y, buttons] = e;
      if (clients.get(who)!.localClick(x, y, action, buttons)) waiting.push({ who, action, x, y });
    } else if (e[0] === "server") {
      const click = waiting.shift();
      if (!click) throw new Error("no click waiting for the server");
      for (const news of server.click(click.who, click.action, click.x, click.y, [...clients.keys()])) {
        post(news);
        if (news.kind === "click") {
          const s = news.sheet;
          sent.push(["click", news.action, news.x, news.y, s.clicker, s.clickerPoints, s.flagger, s.flaggerPoints]);
        } else if (news.kind === "end") sent.push(["end"]);
        else sent.push(["score", news.player, news.total]);
      }
    } else if (e[0] === "client") {
      const client = clients.get(e[1])!;
      const m = mail.get(e[1])!.shift();
      if (!m) throw new Error("no message waiting for the client");
      if (m.kind === "click") client.remoteClick(m.action, m.x, m.y, m.sheet);
      else if (m.kind === "end") client.over = true;
      else if (m.kind === "score") client.setTotal(m.player, m.total);
      else client.playerLeft(m.player);
    } else if (e[0] === "leave") {
      const n = e[1];
      clients.delete(n);
      mail.delete(n);
      for (let i = waiting.length - 1; i >= 0; i--) if (waiting[i]!.who === n) waiting.splice(i, 1);
      server.playerLeft(n);
      post({ kind: "left", player: n });
    } else throw new Error(`unknown event ${e[0]}`);
  }

  const copy = server.copy!;
  return {
    boardOk,
    checksum: copy.board.checksum,
    board: picture(copy.board),
    sent,
    server: {
      over: copy.over,
      totals: server.totals,
      cells: letters(copy.board.cells),
      owners: copy.board.cells.map((c) => c.owner),
    },
    clients: Array.from({ length: g.players }, (_, i) => {
      const c = clients.get(i + 1);
      if (!c) return null;
      return {
        over: c.over,
        totals: c.totals,
        flagCounter: c.flagCounter,
        cells: letters(c.board.cells),
        owners: c.board.cells.map((d) => d.owner),
      };
    }),
  };
}

describe("recorded games", () => {
  for (const g of games)
    test(`game ${g.id}: mode ${g.mode}, ${g.players} players`, () => {
      const { boardOk, checksum, board, sent, server, clients } = g;
      expect(replay(g)).toEqual({ boardOk, checksum, board, sent, server, clients });
    });
});

describe("huge empty boards (BUG-27)", () => {
  for (const mode of [0, 2])
    test(`one click opens all of 999x999 without running out of stack, mode ${mode}`, () => {
      const board = Board.make(999, 999, 0, 1)!;
      const copy = new GameCopy(board, mode, 0);
      expect(copy.act(1, board.at(0, 0)!, Action.Open, 0, emptySheet(1))).toBe("opened");
      expect(board.cells.every((c) => c.state === "open")).toBe(true);
    }, 30_000);
});
