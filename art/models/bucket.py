"""The tough duck: a fat brown farm duck with a metal bucket over its head. It looks out through two holes, and the handle is its chin strap."""
import math

KIND = "duck"

# The middle of the bucket, and how many degrees it is tipped back.
MIDDLE, TIP = (0, 0.17, 0.40), 9
# From the dark inside, down to the rim, and up the outside to the closed end: how wide, how high above the middle, and the colour from there on.
BUCKET = (
    (0.095, -0.03, "black"), (0.138, -0.125, "steel"), (0.156, -0.128, "white"), (0.156, -0.104, "silver"), (0.138, -0.1, "silver"),
    (0.131, -0.03, "grey"), (0.128, -0.012, "silver"), (0.112, 0.112, "grey"), (0.1, 0.125, "silver"),
)
SIDES = 10


def build(model):
    body = model.part("Body")
    # A barrel with wings. From the tail to the neck.
    body.body([
        (-0.36, 0.06, 0.12, 0.08, "bark"),
        (-0.28, 0.03, 0.28, 0.23, "walnut"),
        (-0.12, -0.02, 0.42, 0.38, "walnut"),
        (0.07, -0.03, 0.44, 0.41, "oak"),
        (0.20, -0.01, 0.37, 0.36, "oak"),
        (0.30, 0.04, 0.22, 0.23, "cream"),
    ])
    # As much of the head as the bucket leaves to see.
    body.ball((0, 0.1, 0.40), (0.21, 0.17, 0.21), "walnut", sides=8, rings=5)

    around = [2 * math.pi * (i + 0.5) / SIDES for i in range(SIDES)]
    body.skin([[on_bucket(math.sin(a) * wide, up, math.cos(a) * wide) for a in around] for wide, up, _ in BUCKET], [ring[2] for ring in BUCKET])

    for side in (-1, 1):
        # Holes, badly cut, with an eye behind each. One is bigger than the other.
        big = 1.0 if side > 0 else 0.86
        body.ball(on_bucket(side * 0.054, 0.035, 0.106), (0.094 * big, 0.1 * big, 0.04), "black", sides=8, rings=3)
        body.ball(on_bucket(side * 0.054, 0.033, 0.114), (0.07 * big, 0.076 * big, 0.044), "white", sides=8, rings=3)
        body.ball(on_bucket(side * 0.047, 0.03, 0.136), (0.028, 0.034, 0.016), "black", sides=6, rings=3)
        # The handle hangs down on both sides and meets under the chin.
        path = [on_bucket(side * 0.158, -0.1, 0), (side * 0.15, 0.0, 0.41), (side * 0.085, -0.05, 0.415), (0, -0.065, 0.415)]
        for start, end in zip(path, path[1:]):
            body.tube(start, end, 0.012, "steel", sides=4)
        body.plate([(side * 0.06, -0.19, -0.08), (side * 0.11, -0.175, -0.25), (side * 0.035, -0.175, -0.25)], 0.02, "foot")

    # The beak sticks out from under the rim.
    body.plate([(-0.045, 0.055, 0.48), (0.045, 0.055, 0.48), (0.066, 0.045, 0.60), (0.045, 0.043, 0.64),
                (-0.045, 0.043, 0.64), (-0.066, 0.045, 0.60)], 0.026, "beak")
    body.plate([(-0.04, 0.03, 0.47), (0.04, 0.03, 0.47), (0.045, 0.01, 0.58), (-0.045, 0.01, 0.58)], 0.018, "orange")

    # A short, broad tail.
    body.plate([(-0.07, 0.06, -0.31), (0.07, 0.06, -0.31), (0.12, 0.085, -0.43), (0, 0.092, -0.46), (-0.12, 0.085, -0.43)], 0.024, "cream")

    # Lying flat, the game does the flapping. Short and wide: it is a wonder that it flies.
    wing = model.part("Right wing", at=(0.17, 0.08, 0.02))
    wing.plate([(0.13, 0.08, 0.17), (0.34, 0.08, 0.18), (0.47, 0.08, 0.12), (0.47, 0.08, -0.03), (0.13, 0.08, -0.03)], 0.038, "walnut")
    wing.plate([(0.15, 0.08, -0.03), (0.43, 0.08, -0.03), (0.42, 0.08, -0.12), (0.17, 0.08, -0.12)], 0.03, "cream")
    for z, reach, back in ((0.08, 0.61, 0.04), (0.02, 0.61, -0.04), (-0.045, 0.56, -0.1)):
        wing.plate([(0.40, 0.08, z + 0.037), (0.47, 0.08, z + 0.037), (reach, 0.08, back + 0.016), (reach - 0.02, 0.08, back - 0.022), (0.40, 0.08, z - 0.037)],
                   0.021, "bark")
    model.mirror(wing, "Left wing")


def on_bucket(x, up, forward):
    """A place on the bucket, measured from its middle as if it stood straight."""
    turn = math.radians(TIP)
    return (MIDDLE[0] + x, MIDDLE[1] + up * math.cos(turn) + forward * math.sin(turn), MIDDLE[2] + forward * math.cos(turn) - up * math.sin(turn))
