"""The third boss: Mother Goose, six metres of granny. A bonnet, tiny glasses, a shawl, a basket full of eggs, and a beak with teeth in it.

The game turns her head to you and opens her beak. The numbers of the head and the basket are also in GooseBuilder.cs, move them together.
"""
import math

KIND = "boss"

# From the tail to the breast: along, how high its middle is, wide, high, colour. The shawl begins in the middle of her back.
HULL = ((-2.75, 0.55, 0.45, 0.3, "bone"), (-2.2, 0.3, 1.35, 1.1, "white"), (-1.3, 0.05, 2.4, 2.2, "white"), (-0.2, -0.02, 2.75, 2.65, "bone"),
        (-0.05, -0.02, 2.82, 2.72, "purple"), (0.6, 0.02, 2.72, 2.66, "purple"), (1.35, 0.1, 2.2, 2.2, "purple"), (1.95, 0.22, 1.45, 1.5, "purple"), (2.3, 0.3, 0.7, 0.75, "purple"))
HEAD = (0, 2.45, 2.85)
# Where the lower half of the beak hangs on the head.
JAW = (0, 2.2, 3.3)


def build(model):
    body = model.part("Body")
    body.body(HULL, sides=16)
    # White dots on the shawl, and its fringe.
    for side in (-1, 1):
        for z, degrees in ((0.3, 8), (0.3, 58), (0.95, -20), (0.95, 32), (1.5, 5), (1.55, 60)):
            body.tube(on_hull(side, z, degrees, -0.1), on_hull(side, z, degrees, 0.035), 0.15, "white", sides=6)
    for i in range(18):
        turn = 2 * math.pi * (i + 0.5) / 18
        x, y = math.cos(turn), math.sin(turn)
        body.tube((x * 1.37, -0.02 + y * 1.32, -0.06), (x * 1.4, -0.02 + y * 1.35, -0.42), 0.075, "straw", end_radius=0.03, sides=4)
    for x, y, z in ((-0.42, 0.62, -3.05), (0, 0.7, -3.15), (0.42, 0.62, -3.05)):
        body.plate([(x * 0.4 - 0.2, 0.52, -2.3), (x * 0.4 + 0.2, 0.52, -2.3), (x + 0.2, y, z + 0.2), (x, y + 0.02, z), (x - 0.2, y, z + 0.2)], 0.1, "white")

    neck(model.part("Neck"))
    head(model.part("Head", at=HEAD))
    jaw = model.part("Lower beak", at=JAW)
    x, y, z = JAW
    jaw.pillow((0, y - 0.13, z + 0.42), (0.62, 0.2, 1.1), "orange", firm=3, cuts=2)
    jaw.pillow((0, y - 0.03, z + 0.45), (0.36, 0.09, 0.85), "pink", firm=3, cuts=1)
    teeth(jaw, y - 0.07, z, 1, 0.24)
    bruises(model.part("Bruises", at=HEAD))
    basket(model.part("Basket"))

    # Lying flat, the game does the flapping.
    wing = model.part("Right wing", at=(1.2, 0.55, 0.3))
    wing.plate([(1.1, 0.55, 1.15), (2.2, 0.55, 1.3), (3.0, 0.55, 0.95), (3.0, 0.55, -0.35), (1.1, 0.55, -0.75)], 0.22, "white")
    wing.plate([(1.3, 0.58, -0.6), (2.9, 0.58, -0.3), (2.8, 0.58, -0.85), (1.45, 0.58, -1.15)], 0.13, "bone")
    for z, reach, back in ((0.75, 4.3, 0.45), (0.38, 4.35, -0.1), (0.0, 4.1, -0.6), (-0.3, 3.6, -1.0)):
        wing.plate([(2.7, 0.55, z + 0.25), (3.1, 0.55, z + 0.25), (reach, 0.55, back + 0.14), (reach - 0.14, 0.55, back - 0.16), (2.7, 0.55, z - 0.25)], 0.12, "grey")
    model.mirror(wing, "Left wing")


def neck(part):
    part.tube((0, 0.35, 1.5), (0, 1.25, 2.3), 0.72, "white", end_radius=0.5, sides=14)
    part.tube((0, 1.15, 2.22), (0, 2.1, 2.72), 0.5, "white", end_radius=0.43, sides=14)
    part.ball((0, 1.2, 2.27), (1.02, 0.95, 1.02), "white", sides=10, rings=6)
    # The knot of the shawl, with her best brooch.
    part.ball((0, 0.62, 2.35), (0.62, 0.42, 0.4), "purple", sides=10, rings=6)
    for side in (-1, 1):
        part.plate([(side * 0.1, 0.55, 2.42), (side * 0.62, 0.12, 2.38), (side * 0.3, -0.12, 2.4)], 0.1, "purple")
    part.ball((0, 0.64, 2.56), (0.3, 0.3, 0.14), "gold", sides=10, rings=5)
    part.ball((0, 0.64, 2.63), (0.17, 0.17, 0.1), "teal", sides=8, rings=4)


def head(part):
    x, y, z = HEAD
    part.ball(HEAD, (1.42, 1.4, 1.5), "white", sides=14, rings=8)
    # The upper half of the beak, with the knob of a goose on top.
    part.pillow((0, y - 0.1, z + 0.98), (0.72, 0.3, 1.25), "orange", turn=(5, 0, 0), firm=3, cuts=3)
    part.ball((0, y + 0.13, z + 0.66), (0.46, 0.42, 0.46), "orange", sides=8, rings=5)
    teeth(part, y - 0.25, JAW[2], -1, 0.27)
    # Her throat. The game puts the glow in front of it.
    part.ball((0, y - 0.24, z + 0.45), (0.56, 0.4, 0.5), "blood", sides=8, rings=5)
    for side in (-1, 1):
        part.ball((side * 0.4, y + 0.24, z + 0.47), (0.44, 0.5, 0.36), "white", sides=8, rings=5)
        part.ball((side * 0.41, y + 0.2, z + 0.63), (0.15, 0.19, 0.1), "black", sides=8, rings=5)
        glasses(part, side, (side * 0.43, y + 0.17, z + 0.74))
        # Somebody shot her children.
        part.box((side * 0.4, y + 0.52, z + 0.68), (0.52, 0.12, 0.16), "grey", turn=(0, side * 12, side * 24), bevel=0.03)
        # The ribbon that holds the bonnet.
        part.tube((side * 0.72, y - 0.1, z - 0.02), (side * 0.18, y - 0.74, z + 0.12), 0.07, "red", sides=5)
        part.pillow((side * 0.26, y - 0.8, z + 0.26), (0.46, 0.32, 0.16), "red", turn=(0, 0, side * 24), firm=3, cuts=1)
    part.ball((0, y - 0.79, z + 0.3), (0.18, 0.18, 0.18), "red", sides=8, rings=5)

    # The bonnet: a bag at the back, a brim that stands up around her face, and a frill on it.
    part.ball((0, y + 0.12, z - 0.24), (1.72, 1.7, 1.5), "sky blue", sides=14, rings=8)
    rim(part, y, z, ((0.0, 0.8), (0.26, 0.98), (0.2, 1.03), (-0.08, 0.86)), "blue")
    sides = 22
    for i in range(sides):
        turn = math.pi * (-0.16 + 1.32 * i / (sides - 1))
        part.ball((math.cos(turn) * 1.03, y + 0.1 + math.sin(turn) * 1.03, z + 0.25), (0.27, 0.27, 0.18), "white", sides=5, rings=3)
    # Grey curls that peep out.
    for spot in (-0.3, -0.1, 0.1, 0.3):
        part.ball((spot, y + 0.72 - abs(spot) * 0.25, z + 0.4), (0.24, 0.22, 0.24), "silver", sides=6, rings=4)


def rim(part, y, z, places, colour):
    """An open ring around the face, from ear to ear over the top. Each place is how far forward and how far out."""
    count = 16
    outlines = []
    for i in range(count):
        turn = math.pi * (-0.18 + 1.36 * i / (count - 1))
        outlines.append([(math.cos(turn) * out, y + 0.1 + math.sin(turn) * out, z + forward) for forward, out in places])
    part.skin(outlines, [colour] * count)


def glasses(part, side, at):
    x, y, z = at
    count, inner, outer = 10, 0.19, 0.245
    rings = []
    for along, radius in ((0.03, outer), (-0.03, outer), (-0.03, inner), (0.03, inner)):
        rings.append([(x + math.cos(2 * math.pi * i / count) * radius, y + math.sin(2 * math.pi * i / count) * radius, z + along) for i in range(count)])
    part.skin(rings, ["gold"] * 4, ring=True)
    part.tube((x - side * 0.23, y + 0.03, z), (0, y + 0.09, z + 0.05), 0.03, "gold", sides=5)
    part.tube((x + side * 0.23, y + 0.03, z), (side * 0.72, y + 0.08, z - 0.6), 0.025, "gold", sides=5)


def teeth(part, y, z, up, out):
    """A goose really has them."""
    for side in (-1, 1):
        for i in range(4):
            part.tube((side * (out - 0.012 * i), y, z + 0.12 + 0.17 * i), (side * (out - 0.012 * i), y + up * 0.13, z + 0.13 + 0.17 * i), 0.05, "bone", end_radius=0.0, sides=4)


def bruises(part):
    """Only there once she has been beaten: a black eye, a bump on the bonnet, and crosses of sticking plaster."""
    x, y, z = HEAD
    part.ball((0.42, y + 0.22, z + 0.42), (0.68, 0.72, 0.36), "purple", sides=10, rings=6)
    part.ball((-0.35, y + 0.98, z - 0.15), (0.5, 0.5, 0.5), "pink", sides=8, rings=5)
    for side, high, back, lean in ((-1, 0.1, -0.45, 40), (1, 0.35, -0.5, -35), (-1, 0.62, 0.02, 10)):
        for turn, out in ((lean, 0.0), (lean + 85, 0.03)):
            reach = math.sqrt(max(0.0, 0.86 ** 2 - (high - 0.12) ** 2)) + 0.03 + out
            part.box((side * reach, y + high, z + back), (0.07, 0.6, 0.19), "bone", turn=(turn, 0, side * (high - 0.12) * 50))


def basket(part):
    """Held in her feet. The eggs come out of here."""
    for side in (-1, 1):
        part.tube((side * 0.55, -1.1, -0.1), (side * 0.62, -1.75, 0.1), 0.11, "foot", sides=7)
        part.plate([(side * 0.62, -1.78, -0.1), (side * 0.9, -1.8, 0.42), (side * 0.62, -1.82, 0.52), (side * 0.36, -1.8, 0.42)], 0.1, "foot")
    around = [(math.cos(2 * math.pi * i / 14), math.sin(2 * math.pi * i / 14)) for i in range(14)]
    rows = ((-2.75, 0.62, "oak"), (-2.55, 0.78, "straw"), (-2.35, 0.88, "oak"), (-2.15, 0.96, "straw"), (-1.98, 1.0, "oak"), (-1.98, 0.88, "walnut"), (-2.12, 0.84, "walnut"))
    part.skin([[(x * out, y, 0.15 + z * out * 1.2) for x, z in around] for y, out, _ in rows], [colour for _, _, colour in rows])
    arc = [(math.cos(math.pi * i / 8) * 0.94, -1.98 + math.sin(math.pi * i / 8) * 0.62) for i in range(9)]
    for (x0, y0), (x1, y1) in zip(arc, arc[1:]):
        part.tube((x0, y0, 0.15), (x1, y1, 0.15), 0.07, "oak", sides=6)
    for x, y, z, lean in ((-0.4, -1.92, 0.55, 14), (0.38, -1.9, 0.6, -18), (0.0, -1.86, 0.1, 6), (-0.42, -1.92, -0.35, -20), (0.42, -1.94, -0.3, 16)):
        part.ball((x, y, z), (0.5, 0.62, 0.5), "cream", turn=(lean, 0, lean), sides=8, rings=5)


def on_hull(side, z, degrees, out):
    """A place on her skin, `degrees` above the side, and `out` metres off it."""
    here = next(i for i in range(len(HULL) - 1) if z <= HULL[i + 1][0])
    (z0, y0, w0, h0, _), (z1, y1, w1, h1, _) = HULL[here], HULL[here + 1]
    share, turn = (z - z0) / (z1 - z0), math.radians(degrees)
    middle, wide, high = y0 + (y1 - y0) * share, w0 + (w1 - w0) * share, h0 + (h1 - h0) * share
    return (side * math.cos(turn) * (wide / 2 + out), middle + math.sin(turn) * (high / 2 + out), z)
