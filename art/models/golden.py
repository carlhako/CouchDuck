"""The rare one, all gold: slim as an arrow, with long tail feathers that stream behind it, a crown, and a look that says you will miss."""
import math

KIND = "duck"

# The middle of the head. The crown, the eyes and the beak are placed from here.
HEAD = (0, 0.15, 0.43)


def build(model):
    body = model.part("Body")
    # Long and slender, from the tail to the neck.
    body.body([
        (-0.33, 0.05, 0.07, 0.05, "orange"),
        (-0.24, 0.03, 0.18, 0.15, "gold"),
        (-0.08, 0.00, 0.28, 0.26, "gold"),
        (0.08, 0.00, 0.29, 0.28, "gold"),
        (0.20, 0.02, 0.23, 0.23, "yellow"),
        (0.30, 0.07, 0.14, 0.15, "yellow"),
    ])
    # A white collar, or the head and the body run into one from far away.
    body.tube((0, 0.07, 0.29), (0, 0.095, 0.335), 0.082, "white")
    body.tube((0, 0.09, 0.33), (0, 0.13, 0.41), 0.066, "gold")
    x, y, z = HEAD
    body.ball(HEAD, (0.22, 0.21, 0.24), "gold", sides=10, rings=6)
    body.plate([(-0.042, y - 0.025, z + 0.09), (0.042, y - 0.025, z + 0.09), (0.056, y - 0.04, z + 0.19), (0.036, y - 0.038, z + 0.225),
                (-0.036, y - 0.038, z + 0.225), (-0.056, y - 0.04, z + 0.19)], 0.024, "red")

    for side in (-1, 1):
        body.ball((side * 0.076, y + 0.04, z + 0.066), (0.085, 0.09, 0.08), "white", sides=8, rings=5)
        body.ball((side * 0.084, y + 0.03, z + 0.102), (0.034, 0.036, 0.026), "black", sides=6, rings=4)
        # Half closed: it is not impressed.
        body.box((side * 0.074, y + 0.073, z + 0.07), (0.084, 0.034, 0.084), "orange", turn=(10, 0, side * 16))
        body.plate([(side * 0.04, -0.12, -0.08), (side * 0.075, -0.11, -0.22), (side * 0.02, -0.11, -0.22)], 0.016, "red")

    crown(body, y + 0.085, z - 0.03)

    # Three long feathers, the middle one the longest. They are what you see first when it has passed you.
    for side, reach, up, colour in ((0, -0.70, 0.12, "yellow"), (-1, -0.61, 0.09, "gold"), (1, -0.61, 0.09, "gold")):
        body.plate([(side * 0.02 - 0.025, 0.05, -0.29), (side * 0.02 + 0.025, 0.05, -0.29), (side * 0.13 + 0.035, up * 0.7, reach * 0.72),
                    (side * 0.17 + 0.055, up, reach + 0.06), (side * 0.18, up + 0.01, reach), (side * 0.17 - 0.055, up, reach + 0.06),
                    (side * 0.13 - 0.035, up * 0.7, reach * 0.72)], 0.02, colour)

    # Lying flat, the game does the flapping. Long, narrow and swept back.
    wing = model.part("Right wing", at=(0.12, 0.08, 0.05))
    wing.plate([(0.09, 0.08, 0.16), (0.28, 0.08, 0.13), (0.48, 0.08, 0.01), (0.48, 0.08, -0.08), (0.28, 0.08, 0.02), (0.09, 0.08, 0.02)], 0.034, "gold")
    wing.plate([(0.10, 0.08, 0.02), (0.28, 0.08, 0.02), (0.48, 0.08, -0.08), (0.46, 0.08, -0.15), (0.27, 0.08, -0.07), (0.12, 0.08, -0.07)], 0.028, "white")
    wing.plate([(0.48, 0.08, 0.01), (0.60, 0.08, -0.10), (0.73, 0.08, -0.33), (0.58, 0.08, -0.22), (0.46, 0.08, -0.15), (0.48, 0.08, -0.08)], 0.026, "orange")
    model.mirror(wing, "Left wing")


def crown(body, y, z):
    """A red band with five points of gold, too small for the head."""
    body.tube((0, y, z), (0, y + 0.05, z - 0.008), 0.07, "red", end_radius=0.08, sides=8)
    for i in range(5):
        angle = 2 * math.pi * i / 5
        out, ahead = math.sin(angle), math.cos(angle)
        tip = (out * 0.088, y + 0.125, z - 0.012 + ahead * 0.088)
        body.tube((out * 0.056, y + 0.04, z - 0.008 + ahead * 0.056), tip, 0.032, "yellow", end_radius=0.0, sides=4)
