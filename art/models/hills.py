"""The far view: a belt of forest where the land around the lake ends, and three rows of hills behind it, all the way around.
You never get there, so it is only made to be seen from the couch. The haze that makes the far ones pale is in FarViewBuilder."""
import math

from models.lake import DEEP, MIDDLE_Z, WIDE, wave
from plants import lump, spire

KIND = "far view"

# The land of the lake ends 230 metres from the shore, about 11 metres high. The first hills begin underneath it.
# For every row: how far from the shore its foot and its top are, how high the foot and the top are, how long its waves are, and its colours.
ROWS = (
    (205, 400, 3, 36, 210, ("leaf", "moss", "pine", "meadow")),
    (430, 640, 12, 78, 330, ("pine", "leaf", "moss", "pine")),
    (680, 930, 40, 128, 470, ("pine", "pine", "leaf", "leaf")),
)
POINTS = 132
# From the foot to the top and a bit down the other side: share of the way, and share of the height.
SLOPE = ((0.0, 0.0), (0.3, 0.2), (0.62, 0.62), (0.85, 0.92), (1.0, 1.0), (1.25, 0.7))
BELT = (178, 206)


def build(model):
    hills = model.part("Hills")
    outlines, colours = [], []
    for foot, top, low, high, long, paints in ROWS:
        for along, up in SLOPE:
            outlines.append([slope(i, foot, top, low, high, long, along, up) for i in range(POINTS)])
            colours.append(paints)

    def paint(row, middle):
        # Woods and meadows in patches, always in the same places.
        paints = colours[row]
        patch = wave(middle.x + 40, middle.z, 95 + 25 * (row // len(SLOPE)))
        return paints[0] if patch > 0.35 else paints[1] if patch > -0.1 else paints[2] if patch > -0.6 else paints[3]

    hills.ground(outlines, paint, hole=True)

    trees = model.part("Trees")
    belt(trees)
    ridge(trees)


def spot(turn, out):
    """A place this many metres from the shore, which is an oval, and `turn` goes around it."""
    x, z = math.sin(turn) * WIDE, -math.cos(turn) * DEEP
    right, ahead = math.sin(turn) * DEEP, -math.cos(turn) * WIDE
    long = math.hypot(right, ahead)
    return x + right / long * out, MIDDLE_Z + z + ahead / long * out


def slope(i, foot, top, low, high, long, along, up):
    turn = 2 * math.pi * i / POINTS
    x, z = spot(turn, foot + (top - foot) * along)
    # Taken at the top, so a hill is as high all the way up its slope.
    tx, tz = spot(turn, top)
    peak = high * (1 + 0.3 * wave(tx + long, tz, long) + 0.1 * wave(tz, tx, long / 3.7))
    rough = 0.05 * high * wave(x, z + 70, long / 5) * up
    return x, low + (peak - low) * up + rough, z


def belt(part):
    """Where the land ends, two rows deep and with clearings."""
    for row, out in enumerate(BELT):
        turn, i = 0.0, 0
        while turn < 2 * math.pi:
            i += 1
            away = out + 11 * math.sin(i * 2.7 + row)
            x, z = spot(turn, away)
            size = 1 + 0.22 * math.sin(i * 4.3 + row * 2)
            turn += 8.5 * size / math.hypot(math.sin(turn) * (DEEP + out), math.cos(turn) * (WIDE + out))
            if wave(x, z + 30 * row, 120) < -0.62:
                continue
            # A bit into the ground, which has bumps here.
            y = 7 + (away - 130) * 0.04 - 2.4
            if wave(x + 60, z, 90) + 0.35 * math.sin(i * 1.9) > 0:
                spire(part, (x, y, z), 3.6 * size, 9.5 * size, "pine dark", turn=i)
                spire(part, (x, y + 4.2 * size, z), 2.7 * size, 10.5 * size, "pine", turn=i + 0.6)
            else:
                wide = 9.5 * size
                lump(part, (x, y + 5.6 * size, z), (wide, 9 * size, wide), ("reed", "leaf", "pine"), seed=i, rough=0.2, fine=1)


def ridge(part):
    """Trees along the top of the first hills, so their edge is not smooth."""
    foot, top, low, high, long, _ = ROWS[0]
    for i in range(330):
        at = i * POINTS / 330 + 0.35 * math.sin(i * 3.1)
        x, y, z = slope(at, foot, top, low, high, long, 1.0, 1.0)
        if wave(x, z, 260) < -0.25:
            continue
        size = 1 + 0.3 * math.sin(i * 5.7)
        spire(part, (x, y - 2.5, z), 4 * size, 11.5 * size, "pine" if i % 3 else "pine dark", sides=4, turn=i)
