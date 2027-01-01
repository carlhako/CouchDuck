"""The duck that steals your guns: thin and grey with a striped jersey, a black mask whose ribbons blow behind it, a flat cap, and far too long legs with open claws."""

KIND = "duck"


def build(model):
    body = model.part("Body")
    # Long and thin, like a weasel. Every ring of the jersey is one stripe.
    body.body([
        (-0.38, 0.06, 0.08, 0.06, "charcoal"),
        (-0.30, 0.04, 0.19, 0.16, "steel"),
        (-0.20, 0.01, 0.28, 0.25, "white"),
        (-0.11, 0.0, 0.31, 0.28, "black"),
        (-0.02, -0.01, 0.32, 0.29, "white"),
        (0.07, -0.01, 0.31, 0.28, "black"),
        (0.16, 0.01, 0.28, 0.26, "white"),
        (0.25, 0.05, 0.19, 0.2, "black"),
        (0.31, 0.08, 0.13, 0.14, "steel"),
    ])
    body.tube((0, 0.085, 0.31), (0, 0.13, 0.41), 0.064, "grey")

    # The head, with a mask around it and eyes that look to the side.
    body.ball((0, 0.165, 0.43), (0.22, 0.22, 0.24), "grey", sides=9, rings=5)
    body.tube((0, 0.172, 0.43), (0, 0.222, 0.43), 0.121, "black", sides=9)
    for side in (-1, 1):
        body.ball((side * 0.062, 0.2, 0.532), (0.085, 0.07, 0.05), "white", sides=7, rings=4)
        body.ball((side * 0.062 + 0.018, 0.2, 0.556), (0.032, 0.04, 0.02), "black", sides=6, rings=3)
    body.plate([(-0.042, 0.135, 0.52), (0.042, 0.135, 0.52), (0.055, 0.12, 0.63), (0.036, 0.117, 0.67),
                (-0.036, 0.117, 0.67), (-0.055, 0.12, 0.63)], 0.024, "beak")
    # The flat cap, pulled down in front.
    body.ball((0, 0.268, 0.415), (0.27, 0.09, 0.28), "walnut", sides=9, rings=4)
    body.plate([(-0.1, 0.262, 0.52), (0.1, 0.262, 0.52), (0.075, 0.246, 0.605), (-0.075, 0.246, 0.605)], 0.02, "bark")
    # The ends of the mask, in the wind. Long, so you know it from behind too.
    body.plate([(0.01, 0.2, 0.32), (0.06, 0.2, 0.32), (0.11, 0.27, 0.13), (0.1, 0.25, -0.06), (0.03, 0.26, -0.04), (0.05, 0.28, 0.13)], 0.018, "black")
    body.plate([(-0.06, 0.21, 0.32), (-0.01, 0.21, 0.32), (-0.04, 0.29, 0.15), (-0.05, 0.31, 0.02), (-0.12, 0.315, 0.03), (-0.1, 0.29, 0.15)], 0.018, "charcoal")

    # Legs that hang down, with claws that close around a gun 27 centimetres under its middle.
    for side in (-1, 1):
        body.tube((side * 0.07, -0.1, -0.04), (side * 0.1, -0.18, 0.0), 0.024, "foot", sides=5)
        body.tube((side * 0.1, -0.18, 0.0), (side * 0.1, -0.24, -0.01), 0.02, "foot", sides=5)
        for z in (-0.07, 0.06):
            body.tube((side * 0.1, -0.235, -0.01), (side * 0.1, -0.26, z), 0.016, "foot", sides=4)
            body.tube((side * 0.1, -0.26, z), (side * 0.1, -0.305, z * 0.75), 0.016, "foot", end_radius=0.0, sides=4)

    # A short tail, split like that of a swallow.
    for side in (-1, 1):
        body.plate([(0, 0.07, -0.32), (side * 0.06, 0.07, -0.32), (side * 0.15, 0.085, -0.5), (side * 0.1, 0.08, -0.49)], 0.022, "charcoal")

    # Lying flat, the game does the flapping. Narrow and pointed, swept back.
    wing = model.part("Right wing", at=(0.13, 0.08, 0.05))
    wing.plate([(0.1, 0.08, 0.16), (0.36, 0.08, 0.17), (0.36, 0.08, 0.0), (0.1, 0.08, -0.06)], 0.035, "steel")
    wing.plate([(0.36, 0.08, 0.17), (0.54, 0.08, 0.08), (0.5, 0.08, -0.05), (0.36, 0.08, 0.0)], 0.035, "grey")
    wing.plate([(0.54, 0.08, 0.08), (0.78, 0.08, -0.16), (0.5, 0.08, -0.05)], 0.03, "black")
    model.mirror(wing, "Left wing")
