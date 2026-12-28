"""The first gun you own: chunky, well used, with a crossed out duck on the grip and a count of the lucky shots scratched in the side.

The origin is the grip, barrel along Z. The glowing front sight and the ammo counter are added by GunBuilder.cs, on the slide.
"""
import math

from drawing import bar, oval

KIND = "gun"

RAKE = 12  # how far the grip leans, in degrees
GRIP = (0, -0.02, -0.005)
SLIDE = (0, 0.069, 0.05)
SLIDE_WIDE, SLIDE_HIGH = 0.034, 0.033
BACK, PORT_BACK, PORT_FRONT, FRONT = -0.045, 0.043, 0.082, 0.145
COUNTER = (0, 0.069, -0.047)  # the middle of its screen


def build(model):
    frame = model.part("Frame")
    grip(frame)
    receiver(frame)
    trigger(frame)
    barrel(frame)
    # Jumps back with every shot, and stays back when the magazine is empty.
    slide(model.part("Slide", at=SLIDE))


def leaning(middle, up, forward, degrees):
    """A spot on something that leans, measured from its middle."""
    angle = math.radians(degrees)
    x, y, z = middle
    return x, y + up * math.cos(angle) - forward * math.sin(angle), z + up * math.sin(angle) + forward * math.cos(angle)


def grip(frame):
    def on_grip(x, up, forward):
        return leaning((x, *GRIP[1:]), up, forward, RAKE)

    frame.box(on_grip(0, 0.005, 0), (0.027, 0.104, 0.046), "charcoal", turn=(RAKE, 0, 0), bevel=0.006)
    # The bottom of the magazine.
    frame.box(on_grip(0, -0.05, 0.002), (0.03, 0.01, 0.052), "steel", turn=(RAKE, 0, 0), bevel=0.003)
    for i in range(4):
        frame.box(on_grip(0, 0.018 - i * 0.017, 0.0225), (0.018, 0.009, 0.006), "black", turn=(RAKE, 0, 0), bevel=0.002)
    for side in (-1, 1):
        frame.box(on_grip(side * 0.0135, 0, -0.001), (0.007, 0.082, 0.036), "walnut", turn=(RAKE, 0, 0), bevel=0.0025)
        for up in (-0.034, 0.034):
            frame.ball(on_grip(side * 0.017, up, -0.001), (0.003, 0.006, 0.006), "gold", sides=6, rings=4)
        badge(frame, side, on_grip)


def badge(frame, side, on_grip):
    """A warning sign for ducks: one in a red circle, crossed out. This gun is not for making friends."""
    def spot(out, up, forward):
        return on_grip(side * out, up, forward - 0.001)

    # The neck, beak and tail lie half in the plate, so nothing comes near the cross.
    face, sunk = 0.0187, 0.0174
    frame.tube(spot(0.014, 0, 0), spot(face, 0, 0), 0.0165, "cream", sides=32)

    # It swims the way the barrel points. The beak ends just before the cross, or you cannot tell what it is.
    frame.ball(spot(face, -0.004, -0.002), (0.002, 0.0095, 0.021), "black", turn=(RAKE, 0, 0), sides=12, rings=8)
    frame.tube(spot(sunk, -0.003, 0.003), spot(sunk, 0.008, 0.001), 0.0023, "black", sides=8)
    frame.ball(spot(face, 0.009, 0.001), (0.0022, 0.0085, 0.0085), "black", sides=10, rings=8)
    frame.tube(spot(sunk + 0.0006, 0.009, 0.004), spot(sunk + 0.0006, 0.0092, 0.0087), 0.0017, "orange", end_radius=0.0009, sides=6)
    frame.tube(spot(sunk, -0.003, -0.008), spot(face, 0.0045, -0.0132), 0.0028, "black", end_radius=0, sides=6)

    # The circle and the cross are one piece, and stand out above the duck.
    forward, up = leaning((0, 0, 0), 0, 1, RAKE), leaning((0, 0, 0), 1, 0, RAKE)
    frame.sign(spot(face + 0.0022, 0, 0), forward, up, spot(0.0162, 0, 0), [
        ("red", oval(0, 0, 37, 37, 32)),
        (None, oval(0, 0, 31, 31, 32)),
        *(("red", bar(34, 2.3, degrees)) for degrees in (-45, 45)),
    ])

def receiver(frame):
    frame.box((0, 0.043, 0.048), (0.029, 0.023, 0.168), "charcoal", bevel=0.004)
    # Keeps the slide off your thumb.
    frame.box((0, 0.038, -0.037), (0.022, 0.012, 0.026), "charcoal", turn=(-14, 0, 0), bevel=0.004)
    for z in (0.098, 0.109, 0.12):
        frame.box((0, 0.0315, z), (0.02, 0.004, 0.006), "black")
    for side in (-1, 1):
        frame.box((side * 0.0145, 0.046, 0.022), (0.005, 0.006, 0.03), "steel", bevel=0.0015)
        frame.tube((side * 0.013, 0.042, 0.066), (side * 0.0164, 0.042, 0.066), 0.0035, "steel", sides=8)


def trigger(frame):
    points = [(0.081, 0.036), (0.078, 0.013), (0.066, 0.005), (0.018, 0.005), (0.008, 0.012)]
    for (z, y), (next_z, next_y) in zip(points, points[1:]):
        frame.tube((0, y, z), (0, next_y, next_z), 0.0042, "charcoal", sides=6)
    for z, y in points[1:-1]:
        frame.ball((0, y, z), (0.0084, 0.0084, 0.0084), "charcoal", sides=6, rings=4)
    frame.box((0, 0.028, 0.044), (0.007, 0.014, 0.006), "gold", turn=(14, 0, 0), bevel=0.0015)
    frame.box((0, 0.0175, 0.0445), (0.007, 0.013, 0.005), "gold", turn=(-20, 0, 0), bevel=0.0015)


def barrel(frame):
    frame.tube((0, 0.069, 0.04), (0, 0.069, 0.149), 0.0095, "silver", sides=12)
    frame.tube((0, 0.069, 0.14), (0, 0.069, 0.1507), 0.006, "black", sides=12)
    # The block you see through the opening in the slide.
    frame.box((0, 0.071, 0.0625), (0.027, 0.024, 0.036), "silver", bevel=0.002)


def slide(top):
    _, middle, _ = SLIDE

    def block(back, front, colour="steel"):
        top.box((0, middle, (back + front) / 2), (SLIDE_WIDE, SLIDE_HIGH, front - back), colour, bevel=0.005)

    block(BACK, PORT_BACK)
    block(PORT_FRONT, FRONT)
    # Between them it is open on top and on the right, where the empty shells come out.
    long = PORT_FRONT - PORT_BACK + 0.012
    centre = (PORT_BACK + PORT_FRONT) / 2
    top.box((-0.0152, middle - 0.001, centre), (0.0034, 0.028, long), "steel")
    top.box((0, middle - 0.0125, centre), (0.0332, 0.007, long), "steel")

    for side in (-1, 1):
        for i in range(6):
            top.box((side * 0.0174, middle - 0.001, -0.029 + i * 0.0085), (0.003, 0.021, 0.0038), "black", turn=(14, 0, 0))
        # The rear sight. As high as the front one, or it would not shoot where you look.
        top.box((side * 0.009, 0.0895, -0.035), (0.006, 0.011, 0.007), "black")
        # Five more ducks that never saw it coming.
        for i in range(4):
            top.box((side * 0.0178, middle, 0.103 + i * 0.006), (0.0022, 0.014, 0.0018), "cream")
        top.box((side * 0.0179, middle, 0.112), (0.0022, 0.0018, 0.029), "cream", turn=(-22, 0, 0))

    # Holds the ammo counter, which leans back as far as the grip.
    top.box(leaning(COUNTER, 0, 0.004, 12), (0.051, 0.026, 0.01), "charcoal", turn=(12, 0, 0), bevel=0.003)
