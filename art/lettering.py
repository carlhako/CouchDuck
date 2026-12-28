"""Words written in dripping blood, for Part.sign in kit.py. The letters are drawn here, so there is no font to credit.

Letters are drawn on a grid where a capital is 100 high and stands on 0. Every letter is a list of brush strokes, and a stroke is a line of
(x, y, width). DRIPS says where blood runs down from a letter, and how far.
"""
import math

from drawing import melt, oval


def bow(x, y, width, height, start, end, thick, thin=None, steps=8):
    """A bent stroke: a piece of an oval, from one angle to another. Thins out towards `thin`."""
    thin = thick if thin is None else thin
    spots = []
    for i in range(steps + 1):
        angle = math.radians(start + (end - start) * i / steps)
        spots.append((x + math.cos(angle) * width / 2, y + math.sin(angle) * height / 2, thick + (thin - thick) * i / steps))
    return spots


# How much room each one takes, and its strokes.
LETTERS = {
    " ": (34, []),
    "D": (75, [[(14, 103, 23), (13, 50, 20), (15, -3, 22)], [(3, 92, 15), (24, 92, 19), *bow(24, 50, 78, 82, 80, -80, 21, steps=8), (24, 8, 18), (5, 7, 13)]]),
    "F": (64, [[(14, 102, 22), (13, 50, 20), (15, -4, 17)], [(3, 92, 17), (34, 91, 19), (61, 97, 13)], [(12, 52, 18), (34, 52, 17), (50, 56, 11)]]),
    "u": (69, [[(12, 73, 21), (12, 30, 19), *bow(31, 28, 38, 42, 195, 330, 19, 16, steps=5)], [(52, 74, 20), (51, 30, 19), (54, -3, 16)]]),
    "c": (61, [bow(35, 35, 46, 56, 40, 318, 19, 15, steps=9)]),
    "k": (66, [[(14, 103, 22), (13, 50, 20), (14, -3, 19)], [(57, 74, 14), (36, 50, 18), (14, 33, 15)], [(24, 42, 16), (40, 22, 19), (60, -3, 17)]]),
    "e": (65, [bow(34, 35, 46, 56, -4, 312, 17, 15, steps=10), [(12, 35, 13), (34, 34, 13), (62, 35, 15)]]),
    "r": (52, [[(13, 73, 21), (13, 35, 19), (14, -3, 18)], [(12, 46, 14), (24, 60, 17), (38, 64, 18), (50, 61, 15)]]),
    "4": (72, [[(45, 103, 18), (28, 70, 16), (10, 38, 15)], [(4, 36, 14), (34, 36, 17), (68, 39, 13)], [(47, 101, 19), (47, 50, 18), (48, -3, 19)]]),
    "7": (64, [[(5, 91, 15), (34, 91, 18), (58, 95, 16)], [(55, 97, 16), (36, 50, 18), (25, -3, 20)]]),
}
# Where it drips: x, y and how far down below that. A letter that comes back drips a bit differently every time.
DRIPS = {
    "D": [(15, 2, 34), (30, 6, 14), (45, 10, 24)], "F": [(15, 2, 30), (49, 91, 17), (33, 48, 16)], "u": [(30, 9, 32), (54, 2, 17)], "c": [(34, 8, 27)],
    "k": [(14, 2, 21), (58, 2, 31)], "e": [(36, 8, 30)], "r": [(14, 2, 33), (41, 60, 18)], "4": [(48, 2, 32), (13, 34, 24), (28, 32, 12)],
    "7": [(25, 2, 36), (12, 88, 26), (24, 88, 12)],
}
VARY = (1.3, 0.9, 1.45, 0.8, 1.15)


def write(text, high, wide, ink, shine, paper, weight=1.0, fine=0.25):
    """The layers of a line of blood, with its middle on 0 and standing on 0. `high` is how high a capital is, `wide` stretches the letters
    without making the strokes fatter, `weight` does that. `paper` is the colour you see through the holes in them. Details smaller than `fine` are left out."""
    scale = high / 100
    room = [LETTERS[letter][0] * wide for letter in text]
    left = -sum(room) / 2
    shapes, glints = [], []
    for i, letter in enumerate(text):
        def put(points):
            return [((left + x) * scale, y * scale) for x, y in points]

        for stroke in LETTERS[letter][1]:
            stretched = [(x * wide, y, width * weight) for x, y, width in stroke]
            shapes.append(put(brush(stretched)))
        for j, (x, y, far) in enumerate(DRIPS.get(letter, [])):
            far *= VARY[(i + j) % len(VARY)]
            fat = 5.4 + far * 0.04
            shapes.append(put(drip(x * wide, y, far, fat)))
            glints.append((shine, put(oval(x * wide - fat * 0.3, y - far + fat * 0.4, fat * 0.6, fat, 4))))
        left += room[i]
    solid, holes = melt(shapes, fine)
    return [(ink, shape) for shape in solid] + [(paper, hole) for hole in holes] + glints


def brush(stroke):
    """The outline of a stroke: down one side and back up the other."""
    one, other = [], []
    for i, (x, y, width) in enumerate(stroke):
        (ax, ay, _), (bx, by, _) = stroke[max(i - 1, 0)], stroke[min(i + 1, len(stroke) - 1)]
        long = math.dist((ax, ay), (bx, by))
        along = ((bx - ax) / long, (by - ay) / long)
        one.append((x - along[1] * width / 2, y + along[0] * width / 2))
        other.append((x + along[1] * width / 2, y - along[0] * width / 2))

    def tip(here, before):
        """Sticks out a little past the end, so it looks wet and not cut off."""
        (x, y, width), (bx, by, _) = here, before
        long = math.dist((x, y), (bx, by))
        return x + (x - bx) / long * width * 0.28, y + (y - by) / long * width * 0.28

    return one + [tip(stroke[-1], stroke[-2])] + other[::-1] + [tip(stroke[0], stroke[1])]


def drip(x, y, far, fat):
    """Runs down from (x, y): wide where it leaves the letter, thin on the way, with a fat drop at the end."""
    thin = fat * 0.55
    side = [(fat * 1.45, y + 3), (thin * 1.25, y - far * 0.3), (thin, y - far + fat * 1.5)]
    drop = [(x + math.cos(a) * fat, y - far + math.sin(a) * fat) for a in (math.radians(20 - 220 * i / 6) for i in range(7))]
    return [(x + out, up) for out, up in side] + drop + [(x - out, up) for out, up in reversed(side)]
