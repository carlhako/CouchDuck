"""The lake and the land around it: the bank under the couch, a beach that runs into the water, and low hills as far as you can see.

The couch and the TV stand on flat ground at height 0. The game asks this land how high it is, so whatever falls lands on what you see.
The water lies at WATER, Lake.cs has the same number and LakeTests checks it.
"""
import math

KIND = "land"

WATER = -0.3
# The lake is an oval. The couch is at its near end, which is the long side.
MIDDLE_Z, WIDE, DEEP = 50.0, 76.0, 45.2
# How far apart the points of the shoreline are: close together where you sit, far apart across the lake.
NEAR, GROW, FAR = 0.7, 0.13, 13.0

# From the water's edge outwards, in metres, and how high the land is there. Flat from the top of the beach to behind the couch.
BED = ((-9.0, -1.9), (-4.5, -1.25), (-2.2, -0.8), (-1.0, -0.52), (-0.3, -0.37))
SHORE = ((0.0, WATER), (0.3, -0.22), (0.85, -0.09), (1.5, 0.0), (2.7, 0.0), (5.0, 0.0), (8.5, 0.0))
HILLS = ((14.0, 0.25), (24.0, 0.7), (42.0, 1.5), (75.0, 3.5), (130.0, 7.0), (230.0, 11.0))
FLAT_AROUND_COUCH = 7.5


def build(model):
    shore = shoreline()
    deepest = [inwards(point, 0.55, -2.6) for point in shore]
    outlines = [deepest] + [row(shore, out, high) for out, high in BED + SHORE + HILLS]
    model.part("Land").ground(outlines, paint)

    # It ends under the beach. Its edge must never show, also not when the waves pull back.
    sheet = [[(x, WATER, z) for x, _, z in outline] for outline in
             ([inwards(point, 0.4, 0) for point in shore], [inwards(point, 0.75, 0) for point in shore],
              *(row(shore, out, 0, False) for out in (-6.0, -2.5, -1.0, 0.0, 0.8)))]
    model.part("Water").ground(sheet, lambda *_: "water")


def shoreline():
    """Points at the water's edge, all the way around, and which way is out: that of the plain oval, or the land would fold up behind the bays."""
    def at(angle):
        # Small bays, but not in front of the couch: there the oval is smooth.
        calm = min(1, abs(angle) / 0.5) ** 2
        bay = 1 + calm * (0.035 * math.sin(3 * angle + 0.7) + 0.022 * math.sin(7 * angle + 2) + 0.012 * math.sin(13 * angle))
        x = math.sin(angle) * WIDE * bay
        # Close by it only wriggles a little.
        wriggle = (1 - calm) * (0.2 * math.sin(x * 1.1 + 0.6) + 0.12 * math.sin(x * 2.7))
        return x, MIDDLE_Z - math.cos(angle) * DEEP * bay + wriggle

    points, angle = [], -math.pi
    while angle < math.pi - 0.05:
        x, z = at(angle)
        along = math.cos(angle) * WIDE, math.sin(angle) * DEEP
        long = math.hypot(*along)
        points.append((x, z, along[1] / long, -along[0] / long))
        step = min(FAR, max(NEAR, NEAR + GROW * (math.hypot(x, z) - 6)))
        angle += step / long
    return points


def row(shore, out, high, bumpy=True):
    """The shoreline, moved outwards. Further from the couch the land gets bumpy."""
    outline = []
    for x, z, right, ahead in shore:
        x, z = x + right * out, z + ahead * out
        bump = 0
        if bumpy and out > 1:
            rough = max(0, min(1, (math.hypot(x, z) - FLAT_AROUND_COUCH) / 25))
            # Long waves with short ones on top, the further away the bigger.
            bump = rough * (min(out / 25, 1) * (0.35 * wave(x, z, 9) + 0.2) + min(out / 80, 1) * 1.6 * wave(z, x, 38))
        outline.append((x, high + bump, z))
    return outline


def wave(x, z, long):
    """Something between -1 and 1 that goes up and down over about `long` metres, and is not the same anywhere."""
    x, z = x / long * 2 * math.pi, z / long * 2 * math.pi
    return (math.sin(x + 1.7 * math.sin(z * 0.61)) + math.sin(z * 0.83 + 1.3 * math.sin(x * 0.47 + 1))) / 2


def inwards(point, share, high):
    x, z = point[:2]
    return x * share, high, MIDDLE_Z + (z - MIDDLE_Z) * share


def paint(row_number, middle):
    if row_number <= len(BED) - 2:
        return "deep water"
    if row_number <= len(BED) + 2:
        return "mud"
    if row_number == len(BED) + 3:
        return "desert dark"
    # Patches, always in the same places.
    patch = wave(middle.x, middle.z, 13 + 0.1 * abs(middle.x))
    return "moss" if patch > 0.3 else "meadow" if patch > -0.45 else "olive"
