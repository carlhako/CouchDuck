"""The duck that explodes: it swallowed a balloon. A big, shiny red ball with a knot for a tail, wings far too small for it, and a scared little head on top."""

KIND = "duck"


def build(model):
    body = model.part("Body")
    body.ball((0, -0.01, 0), (0.72, 0.72, 0.74), "red", sides=12, rings=8)
    # Where the light falls on the rubber.
    body.ball((0.15, 0.215, 0.13), (0.17, 0.15, 0.19), "pink", sides=7, rings=4)

    # The knot, the lip behind it, and a bit of string that somebody let go of.
    body.tube((0, 0.0, -0.34), (0, 0.01, -0.42), 0.075, "blood", end_radius=0.03, sides=7)
    body.tube((0, 0.01, -0.41), (0, 0.02, -0.5), 0.028, "blood", end_radius=0.08, sides=7)
    string = [(0, 0.0, -0.42), (0.03, -0.13, -0.45), (-0.01, -0.28, -0.47)]
    for start, end in zip(string, string[1:]):
        body.tube(start, end, 0.011, "white", sides=4)

    # A ruff of feathers where the duck ends and the balloon begins.
    body.tube((0, 0.15, 0.24), (0, 0.26, 0.31), 0.135, "cream", end_radius=0.075, sides=9)
    body.ball((0, 0.315, 0.335), (0.215, 0.2, 0.22), "yellow", sides=9, rings=5)
    # Holding its breath.
    for side in (-1, 1):
        body.ball((side * 0.085, 0.28, 0.40), (0.1, 0.09, 0.1), "orange", sides=6, rings=4)
        body.ball((side * 0.066, 0.365, 0.41), (0.1, 0.12, 0.09), "white", sides=8, rings=4)
        body.ball((side * 0.058, 0.368, 0.452), (0.028, 0.034, 0.02), "black", sides=6, rings=3)
        # Feet that no longer reach anything.
        body.plate([(side * 0.12, -0.32, 0.08), (side * 0.2, -0.345, 0.24), (side * 0.12, -0.35, 0.26), (side * 0.06, -0.345, 0.22)], 0.02, "foot")
    body.plate([(-0.045, 0.3, 0.43), (0.045, 0.3, 0.43), (0.06, 0.29, 0.53), (0.035, 0.288, 0.565),
                (-0.035, 0.288, 0.565), (-0.06, 0.29, 0.53)], 0.026, "beak")

    # Lying flat, the game does the flapping. Tiny, so it is a wonder that it flies.
    wing = model.part("Right wing", at=(0.33, 0.08, 0.02))
    wing.plate([(0.3, 0.08, 0.1), (0.44, 0.08, 0.12), (0.52, 0.08, 0.08), (0.52, 0.08, -0.03), (0.3, 0.08, -0.06)], 0.034, "yellow")
    for z, reach, back in ((0.055, 0.64, 0.04), (0.005, 0.63, -0.04), (-0.045, 0.56, -0.1)):
        wing.plate([(0.45, 0.08, z + 0.03), (0.52, 0.08, z + 0.03), (reach, 0.08, back + 0.014), (reach - 0.02, 0.08, back - 0.02), (0.45, 0.08, z - 0.03)],
                   0.022, "orange")
    model.mirror(wing, "Left wing")
