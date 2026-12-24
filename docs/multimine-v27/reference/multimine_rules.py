"""Multimine v27 rules, written from ../spec-rules.md. Section numbers refer to it."""

CLOSED, PRESSED, FLAGGED, OPEN = "cpfo"
DEATHMATCH, TOURNAMENT, THREE_BV = range(3)
MOVE, LEFT_DOWN, LEFT_UP, CHORD_DOWN, CHORD_UP, RIGHT_DOWN, RIGHT_UP = range(7)
LEFT, MIDDLE = 1, 2


class Random:                                                     # section 3
    def __init__(self, seed):
        self.r = seed & 0xFFFFFFFF

    def next(self):
        self.r = (self.r * 214013 + 2531011) & 0xFFFFFFFF
        return (self.r >> 16) & 0x7FFF


class Cell:                                                       # section 2
    def __init__(self):
        self.mine, self.number, self.state = False, 0, CLOSED
        self.before, self.owner, self.payable = CLOSED, 0, True


class Sheet:
    def __init__(self, clicker=0):
        self.clicker, self.clicker_points = clicker, 0
        self.flagger, self.flagger_points = 0, 0


class Settings:
    def __init__(self, flag=0, mine=20, wrong_flag=30, end=40, multiplier=1.0):
        self.flag, self.mine, self.wrong_flag, self.end = flag, mine, wrong_flag, end
        self.multiplier, self.area = multiplier, int(multiplier)


class Game:
    """The part shared by the server and the clients."""

    def __init__(self, player_limit, me=0, settings=None):
        self.limit, self.me = player_limit, me
        self.settings = settings or Settings()
        self.total = {n: 0 for n in range(-1, player_limit + 1)}
        self.over, self.last = True, None
        self.width = self.height = 0

    # ---- section 4
    def new_board(self, width, height, mines, seed, mode):
        if width < 1 or height < 1:
            return False
        self.width, self.height, self.mode = width, height, mode
        self.cells = {(x, y): Cell() for x in range(-1, width + 1) for y in range(-1, height + 1)}
        for (x, y), c in self.cells.items():
            if not self.on_board((x, y)):
                c.state = OPEN
        rnd = Random(seed)

        def pick():
            x = rnd.next() % width
            return x, rnd.next() % height

        p = pick()
        for _ in range(mines):
            tries = 0
            while self.cells[p].mine:
                tries += 1
                p = pick()
                if tries > 10:
                    return False
            self.cells[p].mine = True
            for i in (-1, 0, 1):
                for j in (-1, 0, 1):
                    self.cells[p[0] + i, p[1] + j].number += 1
            p = pick()
        for n in range(self.limit):                               # BUG-2: not the last one
            self.total[n] = 0
        return True

    def checksum(self):
        return sum(x * y for (x, y), c in self.cells.items() if c.mine)

    def on_board(self, p):
        return 0 <= p[0] < self.width and 0 <= p[1] < self.height

    def around(self, p):
        for x in range(max(0, p[0] - 1), min(self.width - 1, p[0] + 1) + 1):
            for y in range(max(0, p[1] - 1), min(self.height - 1, p[1] + 1) + 1):
                yield x, y

    # ---- section 5
    def press(self, p):
        c = self.cells[p]
        if c.state == CLOSED:
            c.before, c.state = CLOSED, PRESSED

    def unpress(self, p):
        c = self.cells[p]
        if c.state == PRESSED:
            c.state, c.before = CLOSED, PRESSED

    def flag(self, p, who):
        c = self.cells[p]
        if c.state == CLOSED and who == self.me:
            return "nothing changed"
        if c.state == CLOSED or (c.state == FLAGGED and c.owner == 0 and who != 0):
            c.before, c.state, c.owner = c.state, FLAGGED, who
            return "placed"
        if c.state == FLAGGED and c.owner in (who, self.me):
            c.before, c.state, c.owner = FLAGGED, CLOSED, 0
            return "removed"
        return None

    def open(self, p, who, spreading, sheet):
        c = self.cells[p]
        if c.state == OPEN:
            return False
        if c.state == FLAGGED:
            if spreading or who == c.owner or who == self.me or (who == 0 and c.owner == self.me):
                return False
        c.before, c.state = c.state, OPEN
        sheet.flagger, c.owner = c.owner, who
        return True

    # ---- section 6
    def reveal(self, p, who, spreading, direct, sheet):
        done = self.open(p, who, spreading, sheet)
        if done and self.cells[p].number == 0:
            self.open_around(p, who, sheet)
        if done:
            self.score_open(p, spreading, direct, sheet)
        return done

    def open_around(self, p, who, sheet):
        # A list instead of recursion, so that a huge empty board can't overflow the stack (BUG-27).
        frames = [(p, self.around(p), True, None)]                # cell, cells left, direct, how to score the cell
        while frames:
            cell, left, direct, own = frames[-1]
            q = next(left, None)
            if q is None:
                frames.pop()
                if own is not None:
                    self.score_open(cell, True, own, sheet)
            elif self.open(q, who, True, sheet):
                if self.cells[q].number == 0:
                    frames.append((q, self.around(q), False, direct))
                else:
                    self.score_open(q, True, direct, sheet)

    def act(self, who, p, action, buttons, sheet):
        result = None
        c = self.cells[p]
        if action == LEFT_DOWN:
            self.press(p)
        elif action == LEFT_UP:
            if self.reveal(p, who, False, False, sheet):
                result = "opened"
        elif action == CHORD_DOWN:
            for q in self.around(p):
                self.press(q)
        elif action == CHORD_UP:
            near = [self.cells[q] for q in self.around(p)]
            marked = sum(d.state == FLAGGED or (d.state == OPEN and d.mine) for d in near)
            if c.state == OPEN and not c.mine and marked == c.number:
                self.open_around(p, who, sheet)
                result = "chorded"
            else:
                for q in self.around(p):
                    self.unpress(q)
        elif action == RIGHT_DOWN:
            done = self.flag(p, who)
            if done:
                if done != "nothing changed":
                    self.score_flag(done == "placed", sheet)
                result = "flagged"
        elif p != self.last:
            if buttons & LEFT:
                if self.last:
                    self.unpress(self.last)
                self.press(p)
            if buttons & MIDDLE:
                if self.last:
                    for q in self.around(self.last):
                        self.unpress(q)
                for q in self.around(p):
                    self.press(q)
        self.last = p
        return result

    # ---- section 7
    def score_open(self, p, spreading, direct, sheet):
        c, s, dm = self.cells[p], self.settings, self.mode == DEATHMATCH
        if c.before == FLAGGED and not c.mine:
            sheet.flagger_points -= 30 if dm else s.wrong_flag
        if c.mine:
            sheet.clicker_points -= 20 if dm else s.mine
            return
        if spreading and not direct:
            return
        if dm:
            sheet.clicker_points += c.number
        elif self.mode == TOURNAMENT:
            sheet.clicker_points = int(sheet.clicker_points + c.number * s.multiplier)
        else:
            payable = c.payable
            if payable:
                sheet.clicker_points += s.area
            if payable or spreading:
                for q in self.around(p):
                    if self.cells[q].number == 0 and self.cells[q].payable:
                        self.use_up(q)

    def use_up(self, p):
        self.cells[p].payable = False
        waiting = [p]
        while waiting:
            for q in self.around(waiting.pop()):
                if self.cells[q].number == 0 and self.cells[q].payable:
                    waiting.append(q)
                self.cells[q].payable = False

    def score_flag(self, placed, sheet):
        n = 5 if self.mode == DEATHMATCH else self.settings.flag
        sheet.clicker_points += n if placed else -n

    def player_left(self, n):
        if not self.over:
            for c in self.cells.values():
                if c.owner == n:
                    c.owner = -1


class Server(Game):                                               # section 8
    def __init__(self, player_limit, settings, send):
        super().__init__(player_limit, 0, settings)
        self.send, self.connected = send, set()

    def click(self, who, action, p):
        if self.over or not self.on_board(p):
            return
        sheet = Sheet(who)
        result = self.act(who, p, action, 0, sheet)
        self.total[sheet.clicker] += sheet.clicker_points
        self.total[sheet.flagger] += sheet.flagger_points
        a, b = self.total[sheet.clicker], self.total[sheet.flagger]
        flagger = 0 if sheet.flagger == -1 else sheet.flagger
        if result:
            self.send(["click", action, *p, who, a, flagger, b])
        if not any(c.state == CLOSED and not c.mine for c in self.cells.values()):
            self.over = True
            self.send(["end"])
            cost = 40 if self.mode == DEATHMATCH else self.settings.end
            for n in sorted(self.connected):
                wrong = sum(c.state == FLAGGED and not c.mine and c.owner == n for c in self.cells.values())
                self.total[n] -= cost * wrong
                self.send(["score", n, self.total[n]])


class Client(Game):                                               # section 9
    def __init__(self, player_limit, me, send):
        super().__init__(player_limit, me)
        self.send, self.flag_counter = send, 0

    def mouse(self, p, action, buttons):
        if self.over or not self.on_board(p):
            if action == MOVE and self.last:
                if buttons & LEFT:
                    self.unpress(self.last)
                if buttons & MIDDLE:
                    for q in self.around(self.last):
                        self.unpress(q)
                self.last = None
            return
        result = self.act(0, p, action, buttons, Sheet())
        if result and self.me:
            self.send(self.me, action, p)
        if result == "flagged":
            self.flag_counter += 1 if self.cells[p].state == FLAGGED else -1

    def set_total(self, n, value):
        self.total[0 if n == self.me else n] = value

    def receive(self, m):
        if m[0] == "click":
            _, action, x, y, clicker, a, flagger, b = m
            if not self.over and self.on_board((x, y)):
                self.act(clicker, (x, y), action, 0, Sheet())
            self.set_total(clicker, a)
            if flagger:
                self.set_total(flagger, b)
        elif m[0] == "score":
            self.set_total(m[1], m[2])
        elif m[0] == "end":
            self.over = True
        elif m[0] == "left":
            self.player_left(m[1])
