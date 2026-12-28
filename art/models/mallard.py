"""The everyday duck: green head, white collar, brown chest, and eyes far too big for it."""

KIND = "duck"


def build(model):
    body = model.part("Body")
    # From the tail to the neck. The collar and the head are separate, so the head can be bigger than the neck.
    body.body([
        (-0.34, 0.05, 0.10, 0.06, "charcoal"),
        (-0.27, 0.03, 0.23, 0.18, "mallard belly"),
        (-0.12, -0.01, 0.35, 0.31, "mallard back"),
        (0.06, -0.02, 0.37, 0.34, "mallard back"),
        (0.17, -0.01, 0.33, 0.31, "mallard chest"),
        (0.28, 0.05, 0.18, 0.19, "mallard chest"),
        (0.33, 0.08, 0.13, 0.14, "mallard chest"),
    ])
    body.tube((0, 0.075, 0.315), (0, 0.095, 0.355), 0.082, "white")
    body.tube((0, 0.09, 0.35), (0, 0.13, 0.42), 0.068, "mallard green")

    body.ball((0, 0.16, 0.44), (0.23, 0.22, 0.25), "mallard green", sides=10, rings=6)
    # Flat and wide, turned up a little at the end.
    body.plate([(-0.045, 0.135, 0.52), (0.045, 0.135, 0.52), (0.062, 0.12, 0.62), (0.045, 0.118, 0.655),
                (-0.045, 0.118, 0.655), (-0.062, 0.12, 0.62)], 0.022, "beak")
    body.box((0, 0.148, 0.54), (0.06, 0.03, 0.07), "beak", turn=(14, 0, 0), bevel=0.008)

    for side in (-1, 1):
        body.ball((side * 0.082, 0.205, 0.505), (0.085, 0.095, 0.085), "white", sides=8, rings=5)
        body.ball((side * 0.098, 0.208, 0.541), (0.034, 0.042, 0.03), "black", sides=6, rings=4)
        # Feet tucked in under the tail.
        body.plate([(side * 0.05, -0.15, -0.08), (side * 0.09, -0.135, -0.24), (side * 0.03, -0.135, -0.24)], 0.018, "foot")

    # White tail feathers, and the black curl every drake has.
    body.plate([(-0.05, 0.05, -0.30), (0.05, 0.05, -0.30), (0.10, 0.075, -0.45), (0, 0.082, -0.49), (-0.10, 0.075, -0.45)], 0.022, "white")
    body.tube((0, 0.075, -0.32), (0, 0.14, -0.37), 0.022, "black", end_radius=0.016, sides=5)
    body.tube((0, 0.135, -0.37), (0, 0.15, -0.32), 0.016, "black", end_radius=0.0, sides=5)

    # Lying flat, the game does the flapping.
    wing = model.part("Right wing", at=(0.14, 0.08, 0.03))
    wing.plate([(0.11, 0.08, 0.16), (0.32, 0.08, 0.17), (0.50, 0.08, 0.11), (0.50, 0.08, -0.02), (0.11, 0.08, -0.02)], 0.035, "mallard back")
    wing.plate([(0.14, 0.08, -0.02), (0.40, 0.08, -0.02), (0.40, 0.08, -0.075), (0.15, 0.08, -0.075)], 0.03, "blue")
    wing.plate([(0.15, 0.08, -0.075), (0.40, 0.08, -0.075), (0.39, 0.08, -0.105), (0.17, 0.08, -0.105)], 0.026, "white")
    # Three finger feathers at the tip.
    for z, reach, back in ((0.075, 0.70, 0.02), (0.02, 0.68, -0.05), (-0.035, 0.61, -0.10)):
        wing.plate([(0.40, 0.08, z + 0.035), (0.50, 0.08, z + 0.035), (reach, 0.08, back + 0.012), (reach - 0.03, 0.08, back - 0.02), (0.40, 0.08, z - 0.035)],
                   0.026, "charcoal")
    model.mirror(wing, "Left wing")
