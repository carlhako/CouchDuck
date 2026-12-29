"""The shotgun: a pump action with a walnut grip and pump, a rib along the barrel, and a strap on its left side with a shell for every spare round.

The origin is the grip, barrel along Z. It has no stock, so it never bumps into the player or the couch. The glowing front
sight, the reload light, the ammo counter and the fired shell in the opening are added by GunBuilder.cs.
"""
import math

KIND = "gun"

RAKE = 12  # how far the grip leans, in degrees
GRIP = (0, -0.02, -0.005)
BARREL = 0.064  # how high it sits
TUBE = 0.036  # and the tube with the shells below it
HALF = 0.018  # half as wide as the receiver
TOP, FLOOR, BOTTOM = 0.079, 0.052, 0.021
BACK, PORT_BACK, PORT_FRONT, FRONT = -0.05, 0.05, 0.125, 0.16
PUMP = (0, TUBE, 0.34)
SPARES = 12  # as many as you carry without upgrades, next to a full magazine
BOLT = (0.0014, 0.0655, (PORT_BACK + PORT_FRONT) / 2)


def build(model):
    frame = model.part("Frame")
    grip(frame)
    receiver(frame)
    trigger(frame)
    barrel(frame)
    sights(frame)
    strap(frame)
    # Slides back and forth under the second hand.
    pump(model.part("Pump", at=PUMP))
    # Closes the opening. It slides into the back of the receiver.
    bolt(model.part("Bolt", at=BOLT))
    # Each on its own, because the game hides the ones that are used up.
    for i in range(SPARES):
        spare_shell(model.part(f"Spare {i + 1}", at=spare_at(i)), spare_at(i))


def leaning(x, up, forward):
    """A spot on the grip, measured from its middle."""
    angle = math.radians(RAKE)
    return x, GRIP[1] + up * math.cos(angle) - forward * math.sin(angle), GRIP[2] + up * math.sin(angle) + forward * math.cos(angle)


def grip(frame):
    turn = (RAKE, 0, 0)
    frame.box(leaning(0, 0.004, 0), (0.03, 0.1, 0.043), "walnut", turn=turn, bevel=0.009)
    # Wider at the bottom, with a steel cap.
    frame.box(leaning(0, -0.034, -0.002), (0.033, 0.036, 0.048), "walnut", turn=turn, bevel=0.0085)
    frame.box(leaning(0, -0.0535, -0.002), (0.027, 0.008, 0.041), "charcoal", turn=turn, bevel=0.003)
    for side in (-1, 1):
        # Rough patches, so it does not slip.
        for i in range(4):
            frame.box(leaning(side * 0.0152, 0.022 - i * 0.0095, -0.001), (0.003, 0.0035, 0.025), "bark", turn=turn)


def receiver(frame):
    def block(low, high, back, front, colour="steel", bevel=0.004):
        frame.box((0, (low + high) / 2, (back + front) / 2), (HALF * 2, high - low, front - back), colour, bevel=bevel)

    block(BOTTOM, TOP, BACK, PORT_BACK)
    block(BOTTOM, TOP, PORT_FRONT, FRONT)
    # Between them it is open on top and on the right, where the empty shells come out.
    middle, long = (PORT_BACK + PORT_FRONT) / 2, PORT_FRONT - PORT_BACK + 0.012
    frame.box((0, (BOTTOM + FLOOR) / 2, middle), (HALF * 2 - 0.0006, FLOOR - BOTTOM - 0.0006, long), "steel")
    frame.box((-0.0153, 0.0645, middle), (0.0048, 0.0282, long), "steel")
    frame.box((0.0015, FLOOR + 0.0005, middle), (0.0286, 0.0032, long - 0.004), "black")
    # Where new shells go in, underneath.
    frame.box((0, BOTTOM, 0.122), (0.019, 0.0034, 0.05), "black")
    # Pins on the right. On the left the spare shells are in the way.
    for z in (-0.028, 0.142):
        frame.tube((0.015, 0.033, z), (0.0197, 0.033, z), 0.0036, "charcoal", sides=8)
    # Holds the ammo counter.
    frame.box((0, 0.0568, -0.049), (0.051, 0.026, 0.01), "charcoal", turn=(12, 0, 0), bevel=0.003)


def trigger(frame):
    points = [(0.09, 0.024), (0.088, -0.001), (0.078, -0.005), (0.034, -0.005), (0.02, 0.008)]
    for (z, y), (next_z, next_y) in zip(points, points[1:]):
        frame.tube((0, y, z), (0, next_y, next_z), 0.0038, "charcoal", sides=6)
    for z, y in points[1:-1]:
        frame.ball((0, y, z), (0.0076, 0.0076, 0.0076), "charcoal", sides=6, rings=4)
    frame.box((0, 0.014, 0.053), (0.007, 0.018, 0.006), "silver", turn=(10, 0, 0), bevel=0.0015)
    frame.box((0, 0.003, 0.0535), (0.007, 0.012, 0.005), "silver", turn=(-24, 0, 0), bevel=0.0015)


def barrel(frame):
    frame.tube((0, BARREL, 0.155), (0, BARREL, 0.562), 0.0113, "gun blue", sides=14)
    frame.tube((0, BARREL, 0.548), (0, BARREL, 0.57), 0.0132, "charcoal", sides=14)
    frame.tube((0, BARREL, 0.56), (0, BARREL, 0.5716), 0.0092, "black", sides=14)
    # The tube that holds the shells, with a cap in front, and a clamp around both.
    frame.tube((0, TUBE, 0.155), (0, TUBE, 0.49), 0.0105, "charcoal", sides=12)
    frame.tube((0, TUBE, 0.486), (0, TUBE, 0.506), 0.0128, "steel", sides=12)
    frame.tube((0, TUBE, 0.506), (0, TUBE, 0.513), 0.0128, "steel", end_radius=0.007, sides=12)
    frame.box((0, 0.05, 0.462), (0.029, 0.052, 0.014), "charcoal", bevel=0.006)


def sights(frame):
    # The rib along the barrel, on little feet.
    frame.box((0, 0.0785, 0.3585), (0.009, 0.0026, 0.393), "charcoal")
    for i in range(9):
        frame.box((0, 0.0762, 0.17 + i * 0.045), (0.006, 0.0036, 0.009), "charcoal")
    # The rear sight. As high as the front one, or it would not shoot where you look.
    for side in (-1, 1):
        frame.box((side * 0.0095, 0.0838, -0.03), (0.006, 0.0114, 0.008), "black")


def strap(frame):
    """Holds the spare shells. Where one is gone you see a dark, empty loop."""
    back, front = spare_at(0)[2], spare_at(SPARES - 1)[2]
    frame.box((-0.02375, 0.0555, (back + front) / 2), (0.0145, 0.012, front - back + 0.018), "charcoal", bevel=0.003)
    for i in range(SPARES):
        x, _, z = spare_at(i)
        frame.tube((x, 0.053, z), (x, 0.0632, z), 0.0045, "black", sides=6)


def spare_at(i):
    """Half sunk into the left side, so the gun still fits its holster. Number 0 is the closest to the player."""
    return -0.022, 0.052, -0.036 + i * 0.0164


def spare_shell(part, at):
    x, _, z = at
    part.tube((x, 0.029, z), (x, 0.032, z), 0.0081, "gold", sides=10)
    part.tube((x, 0.032, z), (x, 0.041, z), 0.0075, "gold", sides=10)
    part.tube((x, 0.041, z), (x, 0.073, z), 0.0074, "red", sides=10)
    part.tube((x, 0.073, z), (x, 0.0748, z), 0.0074, "red", end_radius=0.0055, sides=10)


def pump(part):
    x, y, z = PUMP
    part.box((x, y - 0.002, z), (0.041, 0.033, 0.142), "walnut", bevel=0.009)
    # Ribs to hold on to.
    for i in range(7):
        part.box((x, y - 0.002, z - 0.051 + i * 0.017), (0.0455, 0.037, 0.0095), "walnut", bevel=0.0088)
    # The bars that work the bolt. They end inside the receiver.
    for side in (-1, 1):
        part.box((side * 0.0132, y, 0.215), (0.003, 0.008, 0.13), "silver")


def bolt(part):
    x, y, z = BOLT
    part.box((x, y, z), (0.029, 0.0238, PORT_FRONT - PORT_BACK - 0.001), "silver", bevel=0.0042)
    # The hook that pulls the shell out.
    part.box((x + 0.0144, y + 0.002, z + 0.012), (0.0036, 0.005, 0.04), "grey")
