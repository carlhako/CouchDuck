"""The pieces the specials throw around: flames, sparks, a star for a bang, ice and snow, scraps of a balloon, and the block of ice around a frozen duck.

They only lie side by side for the picture. Each is a metre long or wide, the game decides how big it gets.
Only the ice block has its real size: it fits the mallard, with the wings sticking out, and the game stretches it for other ducks.
"""
import math
import random

from mathutils import Vector

KIND = "prop"

# How high up the flame a colour starts, and how wide the flame is there.
FLAME = ((-0.35, 0.12, "yellow"), (-0.2, 0.42, "yellow"), (0.02, 0.46, "orange"), (0.3, 0.24, "red"), (0.65, 0.02, "red"))


def build(model):
    flame = model.part("Flame", at=(-2.4, 0, 0))
    outlines = []
    for i, (y, wide, _) in enumerate(FLAME):
        # A bit twisted, and the tip leans over.
        turns = [2 * math.pi * side / 5 + i * 0.25 for side in range(5)]
        outlines.append([(-2.4 + max(y, 0) * 0.2 + math.cos(a) * wide / 2, y, math.sin(a) * wide / 2) for a in turns])
    flame.skin(outlines, [colour for _, _, colour in FLAME])

    # Flies along Z, hot end first.
    spark = model.part("Spark", at=(-1.6, 0, 0))
    spark.tube((-1.6, 0, 0.35), (-1.6, 0, 0.5), 0.05, "white", end_radius=0, sides=4)
    spark.tube((-1.6, 0, 0.35), (-1.6, 0, 0), 0.05, "yellow", end_radius=0.032, sides=4)
    spark.tube((-1.6, 0, 0), (-1.6, 0, -0.5), 0.032, "orange", end_radius=0, sides=4)

    star = model.part("Star", at=(-0.6, 0, 0))
    middle = Vector((-0.6, 0, 0))
    star.ball(middle, (0.38, 0.38, 0.38), "white", sides=8, rings=6)
    for x in (-1, 0, 1):
        for y in (-1, 0, 1):
            for z in (-1, 0, 1):
                axes = abs(x) + abs(y) + abs(z)
                if axes not in (1, 3):
                    continue
                way = Vector((x, y, z)).normalized()
                reach = 0.5 if axes == 1 else 0.44
                star.tube(middle + way * 0.14, middle + way * reach * 0.68, 0.1, "yellow", end_radius=0.05, sides=4)
                star.tube(middle + way * reach * 0.68, middle + way * reach, 0.05, "orange", end_radius=0, sides=4)

    # A crystal with two pointed ends, one longer than the other.
    shard = model.part("Shard", at=(0.4, 0, 0))
    shard.tube((0.4, 0.1, 0), (0.4, 0.5, 0), 0.17, "white", end_radius=0, sides=5)
    shard.tube((0.4, 0.1, 0), (0.4, -0.2, 0), 0.17, "sky blue", end_radius=0.13, sides=5)
    shard.tube((0.4, -0.2, 0), (0.4, -0.5, 0), 0.13, "white", end_radius=0, sides=5)

    flake = model.part("Flake", at=(1.3, 0, 0))
    for i in range(6):
        way = Vector((math.cos(math.radians(60 * i)), math.sin(math.radians(60 * i)), 0))
        tip = Vector((1.3, 0, 0)) + way * 0.5
        flake.tube((1.3, 0, 0), tip, 0.055, "white", end_radius=0.035, sides=4)
        for turn in (-50, 50):
            side = Vector((math.cos(math.radians(60 * i + turn)), math.sin(math.radians(60 * i + turn)), 0))
            start = Vector((1.3, 0, 0)) + way * 0.28
            flake.tube(start, start + side * 0.18, 0.035, "white", end_radius=0.02, sides=4)

    ice(model.part("Ice block", at=(2.4, 0, 0)))

    # Torn rubber, still round from the balloon it was.
    scrap = model.part("Scrap", at=(3.6, 0, 0))
    torn = ((-0.5, -0.06, 0.05), (-0.22, -0.3, 0.16), (0.02, -0.2, 0.36), (0.26, -0.27, 0.13), (0.5, 0.02, 0.1))
    rows = [[(3.6 + x, 0.2 - 0.9 * (x * x + z * z), z) for x in (left, right)] for z, left, right in torn]
    scrap.skin([[a, b, (b[0], b[1] - 0.03, b[2]), (a[0], a[1] - 0.03, a[2])] for a, b in rows], ["red", "blood", "red", "blood", "red"])


def ice(part):
    # Always the same crooked block.
    crooked = random.Random(4)
    outlines = []
    for z, wide, high in ((-0.52, 0.2, 0.16), (-0.4, 0.44, 0.4), (-0.08, 0.6, 0.56), (0.28, 0.54, 0.54), (0.58, 0.46, 0.46), (0.76, 0.16, 0.18)):
        turns = [2 * math.pi * (side + crooked.uniform(-0.2, 0.2)) / 6 for side in range(6)]
        rough = [crooked.uniform(0.92, 1.12) for _ in turns]
        middle = 0.03 + (0.09 if z > 0.2 else 0)
        outlines.append([(2.4 + math.cos(a) * wide / 2 * r, middle + math.sin(a) * high / 2 * r, z + crooked.uniform(-0.03, 0.03))
                         for a, r in zip(turns, rough)])
    part.skin(outlines, ["sky blue"] * len(outlines))
    for x, z, long in ((-0.12, -0.3, 0.2), (0.08, -0.12, 0.3), (-0.09, 0.08, 0.24), (0.1, 0.3, 0.17), (-0.03, 0.5, 0.22)):
        part.tube((2.4 + x, -0.13, z), (2.4 + x, -0.13 - long, z), 0.05, "sky blue", end_radius=0, sides=5)
