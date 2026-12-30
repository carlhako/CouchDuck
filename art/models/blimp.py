"""The first boss: an airship in the shape of a rubber duck, nine metres long. Somebody painted targets on it, and the captain never noticed.

The numbers of the targets are also in DuckBuilder.cs. Move them together, SceneTests checks it.
"""
import math

KIND = "boss"

# From the tail to the breast: along, how high its middle is, wide, high.
HULL = ((-4.35, 0.55, 0.5, 0.4), (-3.7, 0.35, 1.9, 1.7), (-2.6, 0.08, 3.4, 3.2), (-1.2, 0.0, 4.1, 4.05), (0.4, 0.0, 4.2, 4.2),
        (2.0, 0.0, 3.95, 3.95), (3.2, 0.02, 3.0, 3.0), (4.0, 0.05, 1.8, 1.8), (4.38, 0.06, 0.6, 0.6))
HULL_COLOURS = ("orange", "yellow", "yellow", "gold", "yellow", "gold", "yellow", "yellow", "yellow")
# Along the hull, and how far below the side. That is where you look at it from the couch.
TARGETS, TARGET_DEGREES, TARGET_RADIUS = (-1.9, 0.1, 2.1), -20, 0.6
HEAD = (0, 2.35, 2.75)


def build(model):
    body = model.part("Body")
    body.body([(z, y, wide, high, colour) for (z, y, wide, high), colour in zip(HULL, HULL_COLOURS)], sides=16)

    targets = model.part("Targets")
    for side in (-1, 1):
        for z in TARGETS:
            for radius, out, colour in ((TARGET_RADIUS, 0.09, "red"), (0.42, 0.12, "white"), (0.25, 0.15, "red"), (0.09, 0.18, "white")):
                targets.tube(on_hull(side, z, TARGET_DEGREES, out - 0.17), on_hull(side, z, TARGET_DEGREES, out), radius, colour, sides=14)

    head(model.part("Head"))
    rigging(model.part("Rigging"))

    propeller = model.part("Propeller", at=(0, 0.6, -4.75))
    propeller.tube((0, 0.6, -4.62), (0, 0.6, -4.95), 0.16, "silver", end_radius=0.05, sides=8)
    for blade in range(3):
        turn = 2 * math.pi * blade / 3

        def spot(out, along, back):
            return (out * math.cos(turn) - along * math.sin(turn), 0.6 + out * math.sin(turn) + along * math.cos(turn), -4.75 + back)
        propeller.plate([spot(0.08, -0.07, 0), spot(0.6, -0.17, 0), spot(1.15, -0.13, 0), spot(1.2, 0.05, 0), spot(0.6, 0.12, 0), spot(0.08, 0.07, 0)], 0.05, "oak")

    plasters(model.part("Plasters"))

    # Lying flat, the game does the flapping. They do nothing at all for an airship this size.
    wing = model.part("Right wing", at=(1.6, 1.25, 0.2))
    wing.plate([(1.45, 1.25, 1.0), (2.5, 1.25, 1.1), (3.1, 1.25, 0.7), (3.1, 1.25, -0.2), (1.45, 1.25, -0.6)], 0.2, "gold")
    for z, reach, back in ((0.5, 3.95, 0.35), (0.1, 3.9, -0.15), (-0.3, 3.4, -0.6)):
        wing.plate([(2.6, 1.25, z + 0.24), (3.1, 1.25, z + 0.24), (reach, 1.25, back + 0.12), (reach - 0.12, 1.25, back - 0.14), (2.6, 1.25, z - 0.24)], 0.14, "orange")
    model.mirror(wing, "Left wing")


def head(part):
    x, y, z = HEAD
    part.tube((0, 1.2, 2.3), (0, 2.0, 2.65), 1.15, "yellow", end_radius=0.95, sides=14)
    part.ball(HEAD, (2.6, 2.45, 2.6), "yellow", sides=16, rings=10)
    # A beak that could swallow a cow.
    part.pillow((0, y - 0.22, z + 1.62), (1.5, 0.3, 1.35), "orange", turn=(-6, 0, 0), firm=3, cuts=3)
    part.pillow((0, y - 0.5, z + 1.42), (1.2, 0.24, 0.95), "foot", turn=(8, 0, 0), firm=3, cuts=3)
    for side in (-1, 1):
        part.ball((side * 0.55, y + 0.3, z + 1.0), (0.72, 0.85, 0.55), "white", sides=12, rings=7)
        part.ball((side * 0.5, y + 0.26, z + 1.25), (0.26, 0.34, 0.18), "black", sides=8, rings=5)
        # In a very bad mood.
        part.box((side * 0.58, y + 0.68, z + 1.17), (0.85, 0.15, 0.2), "bark", turn=(0, side * 14, side * 20), bevel=0.04)
    # The cap of a captain, a bit too small.
    part.tube((0, y + 0.98, z + 0.05), (0, y + 1.3, z), 0.8, "gun blue", end_radius=0.84, sides=14)
    part.tube((0, y + 1.28, z), (0, y + 1.56, z - 0.08), 1.12, "white", end_radius=0.98, sides=14)
    part.plate([(-0.7, y + 1.03, z + 0.62), (0.7, y + 1.03, z + 0.62), (0.5, y + 0.93, z + 1.22), (0, y + 0.91, z + 1.36), (-0.5, y + 0.93, z + 1.22)], 0.07, "black")
    part.ball((0, y + 1.2, z + 0.84), (0.34, 0.3, 0.12), "gold", sides=8, rings=4)


def rigging(part):
    # The gondola, with the crew behind the windows and an open hatch in the floor.
    part.box((0, -2.62, 0.1), (1.15, 0.85, 2.9), "walnut", bevel=0.14)
    part.box((0, -2.16, 0.1), (1.3, 0.12, 3.1), "oak", bevel=0.04)
    part.box((0, -3.06, -0.2), (0.75, 0.06, 1.1), "black")
    part.box((0, -3.18, -0.82), (0.7, 0.06, 0.55), "oak", turn=(-55, 0, 0))
    for side in (-1, 1):
        for i, z in enumerate((-0.85, 0.1, 1.05)):
            part.box((side * 0.57, -2.55, z), (0.06, 0.48, 0.66), "cream")
            part.box((side * 0.59, -2.55, z), (0.06, 0.36, 0.54), "deep water")
            # Somebody looks out, and has seen you.
            part.ball((side * 0.62, -2.6, z), (0.14, 0.3, 0.32), ("mallard green", "walnut", "teal")[i], sides=8, rings=5)
            part.ball((side * 0.68, -2.54, z + 0.07), (0.05, 0.1, 0.1), "white", sides=6, rings=4)
            part.tube((side * 0.66, -2.63, z + 0.08), (side * 0.86, -2.65, z + 0.12), 0.05, "beak", end_radius=0.02, sides=5)
        for z in (-1.1, 1.3):
            part.tube((side * 0.55, -2.2, z), (side * 1.0, -1.65, z), 0.04, "steel", sides=5)
        # Fins, and the feet of a rubber duck that were left on.
        part.plate([(side * 0.5, 0.55, -2.9), (side * 1.9, 0.6, -3.7), (side * 1.9, 0.62, -4.4), (side * 0.3, 0.6, -4.15)], 0.12, "red")
        part.plate([(side * 0.75, -2.0, 0.1), (side * 1.5, -2.35, 1.0), (side * 1.05, -2.42, 1.3), (side * 0.6, -2.3, 1.05)], 0.12, "foot")
    part.plate([(0, 1.4, -2.9), (0, 2.5, -3.9), (0, 2.45, -4.6), (0, 0.8, -4.2)], 0.12, "red")
    # What holds the propeller.
    part.tube((0, 0.55, -4.2), (0, 0.6, -4.64), 0.2, "steel", end_radius=0.13, sides=8)


def plasters(part):
    """Only there once it has been beaten: crosses of sticking plaster, and a bandage around its head."""
    for side in (-1, 1):
        for z, degrees in ((-0.95, 14), (1.15, -46), (2.75, 8), (-2.6, -42)):
            for lean in (-40, 45):
                strip(part, side, z, degrees, lean, 0.11 if lean < 0 else 0.15)
    x, y, z = HEAD
    sides = 16
    rings = []
    for up, wide in ((0.5, 1.2), (0.52, 1.29), (0.84, 1.13), (0.82, 1.02)):
        rings.append([(math.cos(2 * math.pi * i / sides) * wide, y + up + 0.1 * math.cos(2 * math.pi * i / sides), z + math.sin(2 * math.pi * i / sides) * wide) for i in range(sides)])
    part.skin(rings, ["bone"] * 4, ring=True)


def strip(part, side, z, degrees, lean, out):
    turn, lean = math.radians(degrees), math.radians(lean)
    x, y, _ = on_hull(side, z, degrees, out)
    # Flat on the hull: one way goes along it, the other around it.
    around = (-side * math.sin(turn), math.cos(turn))

    def corner(a, b):
        along, up = a * math.cos(lean) - b * math.sin(lean), a * math.sin(lean) + b * math.cos(lean)
        return (x + around[0] * up, y + around[1] * up, z + along)
    part.plate([corner(-0.5, -0.15), corner(0.5, -0.15), corner(0.5, 0.15), corner(-0.5, 0.15)], 0.05, "bone")
    part.plate([corner(-0.14, -0.13), corner(0.14, -0.13), corner(0.14, 0.13), corner(-0.14, 0.13)], 0.08, "pink")


def on_hull(side, z, degrees, out):
    """A place on the skin of the hull, `degrees` above the side, and `out` metres off it."""
    here = next(i for i in range(len(HULL) - 1) if z <= HULL[i + 1][0])
    (z0, y0, w0, h0), (z1, y1, w1, h1) = HULL[here], HULL[here + 1]
    share, turn = (z - z0) / (z1 - z0), math.radians(degrees)
    middle, wide, high = y0 + (y1 - y0) * share, w0 + (w1 - w0) * share, h0 + (h1 - h0) * share
    return (side * math.cos(turn) * (wide / 2 + out), middle + math.sin(turn) * (high / 2 + out), z)
