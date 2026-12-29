"""The sniper rifle: long and desert coloured, with a fat scope, a huge muzzle brake, and a row of painted mallards on its left side.

The origin is the grip, barrel along Z. It has no stock, so it never bumps into the player or the couch. The glass of the scope
with its crosshair is added by ScopeBuilder.cs, the reload light and the ammo counter by GunBuilder.cs.
"""
import math

from drawing import bar, oval

KIND = "gun"

RAKE = 12  # how far the grip leans, in degrees
GRIP = (0, -0.02, -0.005)
BARREL = 0.056  # how high it sits
HALF = 0.02  # half as wide as the receiver
TOP, FLOOR, BOTTOM = 0.08, 0.052, 0.024
BACK, PORT_BACK, PORT_FRONT, FRONT = -0.05, 0.055, 0.135, 0.2
BOLT = (0.0016, 0.066, (PORT_BACK + PORT_FRONT) / 2)
HANDLE_Z = 0.07
SCOPE = 0.12  # how high its middle is
# A mallard in flight, in millimetres. It flies to the left, which is where the barrel points.
DUCK = [
    ("beak", [(-15, 6), (-22, 3.8), (-22, 1.6), (-15, 1.6)]),
    ("bone", [(-11, 5.5), (-6, 5.5), (-2, 6), (6, 17.5), (12, 18), (8.5, 6), (13, 4), (20, 7), (18, 0), (8, -5), (-2, -6), (-8, -2.5), (-12, 0.5)]),
    ("mallard green", oval(-13, 4.4, 9.5, 8.6, 10)),
]


def build(model):
    frame = model.part("Frame")
    grip(frame)
    receiver(frame)
    trigger(frame)
    magazine(frame)
    front(frame)
    barrel(frame)
    bipod(frame)
    rail(frame)
    scope(frame)
    score(frame)
    # Slams back with every shot and opens the side of the receiver.
    bolt(model.part("Bolt", at=BOLT))


def leaning(x, up, forward):
    """A spot on the grip, measured from its middle."""
    angle = math.radians(RAKE)
    return x, GRIP[1] + up * math.cos(angle) - forward * math.sin(angle), GRIP[2] + up * math.sin(angle) + forward * math.cos(angle)


def grip(frame):
    turn = (RAKE, 0, 0)
    frame.box(leaning(0, 0.004, 0), (0.03, 0.1, 0.043), "charcoal", turn=turn, bevel=0.009)
    # Wider at the bottom, so it does not slip out of your hand.
    frame.box(leaning(0, -0.038, -0.002), (0.033, 0.036, 0.048), "charcoal", turn=turn, bevel=0.0085)
    # Bumps for the fingers.
    for i in range(3):
        frame.box(leaning(0, 0.018 - i * 0.019, 0.02), (0.024, 0.011, 0.009), "charcoal", turn=turn, bevel=0.0035)


def receiver(frame):
    def block(back, end):
        frame.box((0, (BOTTOM + TOP) / 2, (back + end) / 2), (HALF * 2, TOP - BOTTOM, end - back), "desert", bevel=0.004)

    block(BACK, PORT_BACK)
    block(PORT_FRONT, FRONT)
    # Between them it is open on top and on the right, where the empty shells come out. The rail bridges the gap.
    middle, long = (PORT_BACK + PORT_FRONT) / 2, PORT_FRONT - PORT_BACK + 0.012
    frame.box((0, (BOTTOM + FLOOR) / 2, middle), (HALF * 2 - 0.0006, FLOOR - BOTTOM - 0.0006, long), "desert")
    frame.box((-0.0173, 0.0655, middle), (0.0048, 0.0282, long), "desert")
    frame.box((0.0015, FLOOR + 0.0005, middle), (0.0326, 0.0032, long - 0.004), "black")
    # The slot the handle of the bolt slides in.
    frame.box((HALF - 0.002, BOLT[1], 0.0205), (0.0072, 0.0105, 0.065), "black")
    # The lower half, with the trigger and the magazine in it.
    frame.box((0, 0.0215, 0.07), (0.036, 0.017, 0.205), "desert dark", bevel=0.003)
    for z in (-0.034, 0.165, 0.184):
        frame.tube((0.015, 0.034, z), (0.0222, 0.034, z), 0.0036, "charcoal", sides=8)
    # Holds the ammo counter.
    frame.box((0, 0.0508, -0.049), (0.051, 0.026, 0.01), "charcoal", turn=(12, 0, 0), bevel=0.003)


def trigger(frame):
    points = [(0.092, 0.016), (0.09, -0.004), (0.08, -0.008), (0.034, -0.008), (0.02, 0.005)]
    for (z, y), (next_z, next_y) in zip(points, points[1:]):
        frame.tube((0, y, z), (0, next_y, next_z), 0.0038, "charcoal", sides=6)
    for z, y in points[1:-1]:
        frame.ball((0, y, z), (0.0076, 0.0076, 0.0076), "charcoal", sides=6, rings=4)
    frame.box((0, 0.01, 0.053), (0.007, 0.018, 0.006), "silver", turn=(10, 0, 0), bevel=0.0015)
    frame.box((0, -0.001, 0.0535), (0.007, 0.012, 0.005), "silver", turn=(-24, 0, 0), bevel=0.0015)


def magazine(frame):
    """A big square box, because the bullets are huge."""
    frame.box((0, -0.008, 0.136), (0.025, 0.066, 0.066), "charcoal", bevel=0.003)
    for z in (0.12, 0.136, 0.152):
        frame.box((0, -0.01, z), (0.0285, 0.046, 0.006), "charcoal", bevel=0.001)
    frame.box((0, -0.042, 0.137), (0.03, 0.007, 0.073), "steel", bevel=0.002)


def front(frame):
    """Where the second hand goes. The holes let the barrel cool down."""
    frame.box((0, 0.0475, 0.297), (0.046, 0.045, 0.202), "desert", bevel=0.009)
    for i in range(5):
        frame.box((0, 0.053, 0.227 + i * 0.035), (0.0496, 0.011, 0.022), "black", bevel=0.003)
    frame.box((0, 0.0475, 0.4), (0.041, 0.04, 0.012), "charcoal", bevel=0.008)


def barrel(frame):
    frame.tube((0, BARREL, 0.395), (0, BARREL, 0.425), 0.0155, "charcoal", sides=14)
    frame.tube((0, BARREL, 0.425), (0, BARREL, 0.6), 0.0125, "gun blue", end_radius=0.01, sides=14)
    # The brake: two pairs of wings that throw the smoke backwards.
    frame.box((0, BARREL, 0.627), (0.027, 0.026, 0.065), "charcoal", bevel=0.004)
    for side in (-1, 1):
        for z in (0.602, 0.633):
            frame.plate([(side * 0.01, BARREL, z), (side * 0.01, BARREL, z + 0.024), (side * 0.033, BARREL, z + 0.01), (side * 0.033, BARREL, z - 0.009)],
                        0.023, "charcoal")
    frame.tube((0, BARREL, 0.64), (0, BARREL, 0.6612), 0.0078, "black", sides=12)


def bipod(frame):
    """Two legs, folded forward under the barrel."""
    frame.box((0, 0.027, 0.405), (0.034, 0.016, 0.026), "charcoal", bevel=0.003)
    for side in (-1, 1):
        frame.tube((side * 0.013, 0.025, 0.405), (side * 0.0165, 0.029, 0.5), 0.0058, "steel", sides=8)
        frame.tube((side * 0.0165, 0.029, 0.5), (side * 0.019, 0.0318, 0.565), 0.0038, "silver", sides=8)
        frame.ball((side * 0.0193, 0.032, 0.57), (0.014, 0.014, 0.018), "black", sides=8, rings=5)


def rail(frame):
    # Starts in front of the thick end of the scope, which hangs lower.
    frame.box((0, 0.0825, 0.0945), (0.013, 0.008, 0.205), "charcoal")
    for i in range(13):
        frame.box((0, 0.0875, 0.0005 + i * 0.0154), (0.019, 0.005, 0.0085), "charcoal")


def scope(frame):
    """The back is hollow, and the glass that ScopeBuilder adds lies in there. The front is hollow too, with blue glass."""
    shape = [
        (-0.068, 0.0322, "black"), (-0.0745, 0.0328, "charcoal"), (-0.0745, 0.0365, "charcoal"), (-0.052, 0.0365, "charcoal"),
        (-0.052, 0.0342, "gun blue"), (-0.036, 0.0342, "charcoal"), (-0.036, 0.0365, "charcoal"), (-0.026, 0.0365, "charcoal"),
        (0.004, 0.019, "charcoal"), (0.108, 0.019, "charcoal"), (0.138, 0.03, "charcoal"), (0.186, 0.03, "charcoal"),
        (0.186, 0.0325, "charcoal"), (0.204, 0.0325, "charcoal"), (0.204, 0.028, "black"), (0.195, 0.027, "sky blue"),
    ]
    frame.body([(z, SCOPE, radius * 2, radius * 2, colour) for z, radius, colour in shape], sides=20)
    # The rings that hold it, each over a tooth of the rail.
    for z in (0.0159, 0.0929):
        frame.tube((0, SCOPE, z - 0.008), (0, SCOPE, z + 0.008), 0.0222, "steel", sides=16)
        frame.box((0, 0.0955, z), (0.0235, 0.018, 0.0205), "steel", bevel=0.002)
    # The knobs, on top and on the right.
    for way in ((0, 1), (1, 0)):
        def spot(out):
            return way[0] * out, SCOPE + way[1] * out, 0.06
        frame.tube(spot(0.015), spot(0.026), 0.0105, "charcoal", sides=12)
        frame.tube(spot(0.026), spot(0.036), 0.0125, "steel", sides=12)


def score(frame):
    """Five ducks painted on the left. Four are crossed out, the last one is next."""
    high, low, back, end = 0.075, 0.029, -0.044, 0.194
    x, y = (end - back) * 500, (high - low) * 500
    layers = [("desert", [(-x, -y), (x, -y), (x, y), (-x, y)])]
    for i in range(5):
        across, up = (i - 2) * 46 + 1, -4 if i % 2 else -7
        crossed = [("blood", bar(44, 3.4, -38))] if i < 4 else []
        layers += [(colour, [(across + a, up + b) for a, b in shape]) for colour, shape in DUCK + crossed]
    middle = (-HALF - 0.0018, (high + low) / 2, (back + end) / 2)
    frame.sign(middle, (0, 0, -1), (0, 1, 0), (-0.017, *middle[1:]), layers, stuck=True)


def bolt(part):
    x, y, z = BOLT
    part.box((x, y, z), (0.0325, 0.0235, PORT_FRONT - PORT_BACK - 0.001), "silver", bevel=0.0042)
    # The hook that pulls the shell out.
    part.box((x + 0.0162, y + 0.002, z + 0.016), (0.0036, 0.005, 0.044), "grey")
    # The handle.
    part.tube((x + 0.01, y, HANDLE_Z), (0.042, y - 0.004, HANDLE_Z), 0.0043, "steel", sides=8)
    part.ball((0.045, y - 0.0045, HANDLE_Z), (0.017, 0.017, 0.017), "charcoal", sides=10, rings=6)
