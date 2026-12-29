"""The TV: a wooden one from long ago that somebody left in the marsh. It has been shot at a lot, because that is how you press its buttons.

It faces Z here, and TvBuilder.cs turns it towards the player. The origin is the middle of the glass, and the floor is FLOOR below that.
The glass and the red light are added by TvBuilder.cs, which also has the tilt. SceneTests checks that they still match.
"""
import math

from drawing import bar, melt, oval, rounded

KIND = "tv"

TILT = 14
FLOOR = -0.6
LEFT, RIGHT = 0.72, -0.9  # as seen from the couch
TOP, BOTTOM = 0.45, -0.49
FACE = -0.02  # the wood around the screen
CORNER = 0.05
PANEL_X = -0.787  # the middle of the strip with the dials
LIGHT = (PANEL_X, 0.035)

# On a grid where a letter is 60 wide and 100 high. Every letter is a list of lines.
ROUND = [(15, 0), (45, 0), (60, 15), (60, 85), (45, 100), (15, 100), (0, 85), (0, 15), (15, 0)]
LETTERS = {
    "A": [[(0, 0), (0, 70), (30, 100), (60, 70), (60, 0)], [(0, 38), (60, 38)]],
    "C": [[(60, 80), (60, 85), (45, 100), (15, 100), (0, 85), (0, 15), (15, 0), (45, 0), (60, 15), (60, 20)]],
    "K": [[(0, 0), (0, 100)], [(60, 100), (4, 46)], [(22, 62), (60, 0)]],
    "M": [[(0, 0), (0, 100), (30, 50), (60, 100), (60, 0)]],
    "N": [[(0, 0), (0, 100), (60, 0), (60, 100)]],
    "O": [ROUND],
    "Q": [ROUND, [(34, 32), (64, -6)]],
    "R": [[(0, 0), (0, 100), (45, 100), (60, 85), (60, 61), (45, 46), (0, 46)], [(30, 46), (60, 0)]],
    "T": [[(0, 100), (60, 100)], [(30, 100), (30, 0)]],
    "U": [[(0, 100), (0, 15), (15, 0), (45, 0), (60, 15), (60, 100)]],
}


def build(model):
    tv = model.part("TV")
    case(tv)
    screen_frame(tv)
    controls(tv)
    badge(tv)
    antenna(tv)
    tape(tv)
    for x, y, turn in ((0.689, 0.13, 0), (0.43, -0.455, 40), (-0.47, -0.452, 75)):
        bullet_hole(tv, (x, y, FACE), turn, "straw")
    bullet_hole(tv, (PANEL_X - 0.055, 0.045, FACE + 0.01), 20, "silver")
    stand(tv)
    # The crates sank into the marsh at the back, and the TV went along.
    tv.lean(-TILT)
    marsh(tv)


def case(tv):
    def around(inset, z):
        middle = ((LEFT + RIGHT) / 2, (TOP + BOTTOM) / 2)
        return [(x, y, z) for x, y in rounded(*middle, LEFT - RIGHT - inset * 2, TOP - BOTTOM - inset * 2, max(CORNER - inset, 0.03))]

    tv.skin([around(0.012, FACE), around(0.012, -0.002), around(0.004, 0), around(0, -0.006), around(0, -0.035), around(0, -0.3),
             around(0.03, -0.302), around(0.17, -0.47), around(0.24, -0.53)],
            ["walnut", "oak", "oak", "oak", "walnut", "walnut", "charcoal", "charcoal", "charcoal"])
    # The boards the top is made of.
    for z in (-0.1, -0.17, -0.24):
        tv.box((-0.09, TOP, z), (1.5, 0.005, 0.004), "bark")


def screen_frame(tv):
    """Lies a little over the edge of the glass, which makes its corners look round."""
    def around(width, height, radius, z):
        return [(x, y, z) for x, y in rounded(0, 0, width, height, radius, steps=6)]

    tv.skin([around(1.335, 0.855, 0.075, FACE - 0.005), around(1.329, 0.849, 0.074, 0.028), around(1.313, 0.833, 0.07, 0.034),
             around(1.297, 0.817, 0.066, 0.03), around(1.262, 0.782, 0.06, 0.002)], ["charcoal", "steel", "steel", "black", "black"], ring=True)


def controls(tv):
    tv.box((PANEL_X, 0.0, FACE), (0.186, 0.84, 0.01), "silver", bevel=0.003)
    tv.box((PANEL_X, 0.0, FACE), (0.174, 0.828, 0.02), "charcoal", bevel=0.003)
    front = FACE + 0.01
    for y, degrees in ((0.315, 35), (0.15, -70)):
        dial(tv, y, front, degrees)
    tv.tube((*LIGHT, front - 0.002), (*LIGHT, front + 0.008), 0.018, "silver", end_radius=0.015, sides=12)

    # The speaker: slats with the dark behind them. One came loose.
    middle, wide, high = -0.205, 0.146, 0.36

    def around(width, height, z):
        return [(x, y, z) for x, y in rounded(PANEL_X, middle, width, height, 0.014, steps=2)]

    tv.skin([around(wide, high, front - 0.002), around(wide - 0.004, high - 0.004, front + 0.012), around(wide - 0.018, high - 0.018, front + 0.012),
             around(wide - 0.018, high - 0.018, front - 0.002)], ["cream"] * 4, ring=True)
    tv.box((PANEL_X, middle, front - 0.002), (wide - 0.01, high - 0.01, 0.008), "black")
    for i in range(9):
        loose = i == 6
        tv.box((PANEL_X, middle + 0.144 - i * 0.036 - loose * 0.004, front + 0.006 + loose * 0.004), (wide - 0.014, 0.018, 0.008), "cream",
               turn=(0, 0, 9 * loose))


def dial(tv, y, front, degrees):
    tv.tube((PANEL_X, y, front - 0.002), (PANEL_X, y, front + 0.016), 0.056, "silver", end_radius=0.05, sides=24)
    tv.tube((PANEL_X, y, front + 0.01), (PANEL_X, y, front + 0.036), 0.043, "black", end_radius=0.037, sides=20)
    # The grip across it, with a line on the end that points at the channel.
    tv.box((PANEL_X, y, front + 0.04), (0.018, 0.072, 0.02), "steel", turn=(0, 0, degrees), bevel=0.004)
    angle = math.radians(degrees)
    tv.box((PANEL_X - math.sin(angle) * 0.022, y + math.cos(angle) * 0.022, front + 0.05), (0.005, 0.024, 0.004), "orange", turn=(0, 0, degrees))
    for i in range(8):
        around = math.radians(i * 45)
        tv.box((PANEL_X + math.cos(around) * 0.067, y + math.sin(around) * 0.067, front), (0.012, 0.004, 0.004), "bone", turn=(0, 0, i * 45))


def write(text, high, thick, ink, paper):
    """The layers of a word with its middle on 0, in millimetres."""
    scale, step, layers = high / 100, 60 + thick + 22, []
    for i, letter in enumerate(text):
        left = (i - (len(text) - 1) / 2) * step - 30
        strokes = []
        for line in LETTERS[letter]:
            for (ax, ay), (bx, by) in zip(line, line[1:]):
                spin = math.degrees(math.atan2(by - ay, bx - ax))
                middle = (left + (ax + bx) / 2, (ay + by) / 2 - 50)
                length = math.dist((ax, ay), (bx, by)) + thick * 0.4
                strokes.append([((middle[0] + x) * scale, (middle[1] + y) * scale) for x, y in bar(length, thick, spin)])
        solid, holes = melt(strokes, 0.1)
        layers += [(ink, shape) for shape in solid] + [(paper, hole) for hole in holes]
    return layers


def badge(tv):
    y = -0.4535
    tv.sign((0, y, FACE + 0.007), (-1, 0, 0), (0, 1, 0), (0, y, FACE - 0.001),
            [("silver", rounded(0, 0, 330, 40, 8)), *write("QUACKTRON", 24, 20, "black", "silver")], stuck=True)
    for side in (-1, 1):
        tv.ball((side * 0.153, y, FACE + 0.007), (0.009, 0.009, 0.005), "gold", sides=8, rings=4)


def antenna(tv):
    """Wide and low, or it would hide ducks."""
    x, z = -0.05, -0.16
    tv.ball((x, TOP, z), (0.15, 0.07, 0.1), "black", sides=14, rings=8)
    ends = []
    for side, bend, tip in ((1, (0.3, 0.075), (0.56, 0.085)), (-1, (0.24, 0.1), (0.55, 0.07))):
        points = [(x + side * out, TOP + up, z) for out, up in ((0.02, 0.025), bend, tip)]
        tv.tube(points[0], points[1], 0.0065, "silver", sides=6)
        tv.tube(points[1], points[2], 0.0045, "silver", sides=6)
        tv.ball(points[1], (0.016, 0.016, 0.016), "steel", sides=6, rings=4)
        ends.append(points[2])
    tv.ball(ends[1], (0.016, 0.016, 0.016), "steel", sides=6, rings=4)
    # Tinfoil on the other one, for a better picture.
    ax, ay, az = ends[0]
    for dx, dy, dz, wide, colour in ((0, 0, 0, 0.055, "silver"), (0.014, 0.006, 0.01, 0.036, "white"), (-0.016, -0.008, 0.008, 0.036, "grey"),
                                     (-0.006, 0.014, 0.004, 0.034, "silver")):
        tv.ball((ax + dx, ay + dy, az + dz), (wide, wide * 0.85, wide), colour, turn=(dx * 2000, 30, 20), sides=5, rings=4)


def tape(tv):
    """Holds the corner together, on the outside and a little way over the front."""
    middle = (LEFT - CORNER, TOP - CORNER)

    def path(out):
        radius = CORNER + out
        bend = [(middle[0] + math.cos(a) * radius, middle[1] + math.sin(a) * radius) for a in (math.radians(90 - 90 * i / 5) for i in range(6))]
        return [(middle[0] - 0.1, bend[0][1]), *bend, (bend[-1][0], middle[1] - 0.06)]

    shape = [(0.003, -0.08), (0.003, 0.004), (-0.024, 0.004), (-0.024, 0.0012), (-0.002, 0.0012), (-0.002, -0.08)]
    rows = [[(*spot, z) for spot in path(out)] for out, z in shape]
    tv.skin([list(outline) for outline in zip(*rows)], ["silver"] * 8)


def bullet_hole(tv, at, turn, splinters):
    x, y, z = at
    spikes = []
    for i in range(14):
        angle, far = math.radians(turn + i * 360 / 14), (8, 17, 8.5, 13)[i % 4] if i % 2 else 9.5
        spikes.append((math.cos(angle) * far, math.sin(angle) * far))
    tv.sign((x, y, z + 0.002), (-1, 0, 0), (0, 1, 0), (x, y, z - 0.001), [(splinters, spikes), ("black", oval(0, 0, 13, 13, 10))], stuck=True)


def stand(tv):
    tv.box((-0.09, BOTTOM - 0.0105, -0.12), (1.78, 0.023, 0.4), "oak", turn=(0, 0.8, 0), bevel=0.004)
    for x in (0.7, -0.88):
        tv.ball((x, BOTTOM + 0.001, 0.055), (0.014, 0.005, 0.014), "steel", sides=6, rings=4)
    crate(tv, 0.34, 3, duck_sign())
    crate(tv, -0.52, -4, write("AMMO", 62, 17, "cream", "moss"))


def crate(tv, x, degrees, picture):
    angle, top, deep = math.radians(degrees), BOTTOM - 0.024, 0.36
    middle = -0.12

    def spot(across, y, forward):
        return x + across * math.cos(angle) + forward * math.sin(angle), y, middle - across * math.sin(angle) + forward * math.cos(angle)

    turn = (0, degrees, 0)
    tv.box(spot(0, top - 0.1, 0), (0.6, 0.18, deep - 0.012), "bark", turn=turn)
    # The front is one wide board, for the picture. The next one is mostly in the ground.
    for y, high in ((top - 0.056, 0.108), (top - 0.156, 0.084)):
        tv.box(spot(0, y, 0), (0.61, high, deep), "moss", turn=turn, bevel=0.003)
    for side in (-1, 1):
        tv.box(spot(side * 0.278, top - 0.1, deep / 2 + 0.002), (0.05, 0.188, 0.016), "olive", turn=turn)
        for y in (top - 0.03, top - 0.085):
            tv.tube(spot(side * 0.278, y, deep / 2), spot(side * 0.278, y, deep / 2 + 0.013), 0.007, "steel", sides=6)
    right = (-math.cos(angle), 0, math.sin(angle))
    tv.sign(spot(0, top - 0.056, deep / 2 + 0.0025), right, (0, 1, 0), spot(0, top - 0.056, deep / 2 - 0.001), picture, stuck=True)


def duck_sign():
    """The same sign as on the pistol."""
    return [
        ("red", oval(0, 0, 100, 100, 32)), ("cream", oval(0, 0, 82, 82, 32)),
        ("black", oval(-3, -11, 54, 25, 20)), ("black", [(-34, 5), (-16, -4), (-24, -16)]), ("black", [(4, -8), (18, -8), (17, 14), (7, 14)]),
        ("black", oval(12, 14, 22, 22, 16)), ("orange", [(21, 18), (35, 13), (21, 9)]), ("cream", oval(14, 17, 4, 4, 8)),
        ("red", bar(90, 7, -45)),
    ]


def marsh(tv):
    """Drawn upright on the floor, after the rest was tilted."""
    for x, z, wide in ((0.6, 0.02, 0.34), (0.05, -0.02, 0.4), (-0.24, 0.0, 0.3), (-0.8, 0.0, 0.36)):
        tv.ball((x, FLOOR, z), (wide, 0.05, 0.16), "mud", sides=9, rings=5)
    for x, y, z, wide in ((0.74, -0.47, 0.0, 0.1), (0.64, -0.482, 0.02, 0.07), (-0.92, -0.47, -0.02, 0.1), (-0.33, -0.482, 0.03, 0.08),
                          (0.69, FLOOR + 0.02, 0.08, 0.12), (-0.86, FLOOR + 0.02, 0.07, 0.13)):
        tv.ball((x, y, z), (wide, 0.045, 0.06), "moss", sides=7, rings=5)
    # Reeds that lean on the side of the case.
    for foot, tip, head in (((0.93, 0.06), (0.738, 0.2, -0.1), True), ((0.99, -0.02), (0.742, 0.03, -0.09), True), ((0.87, 0.1), (0.735, -0.12, -0.05), False)):
        start = (foot[0], FLOOR, foot[1])
        tv.tube(start, tip, 0.007, "reed", end_radius=0.004, sides=6)
        if head:
            low, high = ([a + (b - a) * part for a, b in zip(start, tip)] for part in (0.78, 0.95))
            tv.tube(low, high, 0.017, "bark", end_radius=0.015, sides=8)
    for x, z, out, up in ((0.9, 0.09, 0.12, 0.42), (0.96, 0.04, 0.16, 0.5), (0.86, 0.05, -0.05, 0.3), (-0.95, 0.03, -0.1, 0.3), (-0.98, 0.0, -0.04, 0.38)):
        tv.plate([(x - 0.011, FLOOR, z), (x + 0.011, FLOOR, z), (x + out * 0.4 + 0.009, FLOOR + up * 0.6, z), (x + out, FLOOR + up, z),
                  (x + out * 0.4 - 0.009, FLOOR + up * 0.6, z)], 0.003, "grass")
