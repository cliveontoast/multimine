"""Plays recorded games through multimine_rules.py and compares the results.

Usage: python check_vectors.py [file.jsonl ...]     (default: both files in ../test-vectors)
"""
import json
import os
import sys
from collections import deque

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from multimine_rules import Client, Game, Server, Settings


def picture(game):
    spots = [(x, y) for y in range(game.height) for x in range(game.width)]
    return "".join(game.cells[p].state for p in spots), [game.cells[p].owner for p in spots]


def check_board(v):
    g = Game(1)
    ok = g.new_board(v["width"], v["height"], v["mines"], v["seed"], 0)
    if ok != v["boardOk"]:
        return ["boardOk"]
    if not ok:
        return []
    rows = ["".join("*" if g.cells[x, y].mine else str(g.cells[x, y].number) for x in range(g.width))
            for y in range(g.height)]
    return [k for k, got in (("rows", rows), ("checksum", g.checksum())) if got != v[k]]


def check(v):
    """Returns a list of differences for one recorded game or board."""
    if "events" not in v and "id" not in v:
        return check_board(v)
    limit, count = v["playerLimit"], v["players"]
    settings = Settings(v["flagPoints"], v["minePenalty"], v["wrongFlagPenalty"], v["endPenalty"], float(v["multiplier"]))
    sent, waiting, inbox = [], deque(), {n: deque() for n in range(1, count + 1)}

    def broadcast(m):
        sent.append(m)
        for n in server.connected:
            inbox[n].append(m)

    server = Server(limit, settings, broadcast)
    server.connected = set(inbox)
    clients = {n: Client(limit, n, lambda who, a, p: waiting.append((who, a, p))) for n in inbox}
    games = [server, *clients.values()]
    for g in games:
        g.total.update({n: 100 + n for n in range(limit + 1)})    # shows which totals a new game clears
    made = [g.new_board(v["width"], v["height"], v["mines"], v["seed"], v["mode"]) for g in games]
    if made != [v["boardOk"]] * len(games):
        return ["boardOk"]
    if not v["boardOk"]:
        return []
    board = "".join("*" if server.cells[x, y].mine else str(server.cells[x, y].number)
                    for y in range(v["height"]) for x in range(v["width"]))
    bad = [k for k, got in (("board", board), ("checksum", server.checksum())) if got != v[k]]
    for g in games:
        g.over = False
    for e in v["events"]:
        if e[0] == "mouse":
            clients[e[1]].mouse((e[3], e[4]), e[2], e[5])
        elif e[0] == "server":
            who, action, p = waiting.popleft()
            server.click(who, action, p)
        elif e[0] == "client":
            clients[e[1]].receive(inbox[e[1]].popleft())
        elif e[0] == "leave":
            waiting = deque(w for w in waiting if w[0] != e[1])
            server.connected.discard(e[1])
            server.player_left(e[1])
            for n in server.connected:
                inbox[n].append(["left", e[1]])
    if sent != v["sent"]:
        bad.append("sent")

    def compare(name, g, want):
        cells, owners = picture(g)
        got = {"over": g.over, "cells": cells, "owners": owners, "totals": [g.total[n] for n in range(limit + 1)]}
        if "flagCounter" in want:
            got["flagCounter"] = g.flag_counter
        bad.extend(f"{name} {k}" for k in want if got[k] != want[k])

    compare("server", server, v["server"])
    for n, want in enumerate(v["clients"], 1):
        if want:
            compare(f"client {n}", clients[n], want)
    return bad


def main():
    here = os.path.dirname(os.path.abspath(__file__))
    files = sys.argv[1:] or [os.path.join(here, "..", "test-vectors", f) for f in ("games.jsonl", "boards.jsonl")]
    total = wrong = 0
    for name in files:
        with open(name, encoding="utf8") as f:
            for number, line in enumerate(f, 1):
                v = json.loads(line)
                total += 1
                try:
                    bad = check(v)
                except (IndexError, KeyError) as e:
                    bad = [f"stopped: {e!r}"]
                if bad:
                    wrong += 1
                    if wrong <= 10:
                        print(f"game {v.get('id', number)}: different {', '.join(bad)}")
    print(f"{total} checks, {wrong} different")
    return 1 if wrong or not total else 0


if __name__ == "__main__":
    sys.exit(main())
