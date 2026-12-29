"""The small, fast duck: hardly any neck, a crest blown flat by the wind, narrow wings swept back like a jet, and a worried look."""

KIND = "duck"


def build(model):
    body = model.part("Body")
    # Short and round, a flying plum. From the tail to the neck.
    body.body([
        (-0.27, 0.05, 0.07, 0.05, "charcoal"),
        (-0.21, 0.03, 0.20, 0.17, "silver"),
        (-0.10, 0.00, 0.31, 0.29, "silver"),
        (0.05, 0.00, 0.32, 0.31, "cream"),
        (0.15, 0.03, 0.25, 0.25, "cream"),
        (0.22, 0.07, 0.17, 0.18, "clay"),
    ])
    body.ball((0, 0.13, 0.29), (0.22, 0.21, 0.23), "clay", sides=10, rings=6)
    # The green band runs from the eyes to the back of the head, and on into the crest.
    for side in (-1, 1):
        body.ball((side * 0.072, 0.155, 0.255), (0.09, 0.09, 0.17), "teal", sides=8, rings=5)
    for x, y, back, up in ((0, 0.205, 0.05, 0.25), (-0.035, 0.19, 0.08, 0.215), (0.035, 0.19, 0.08, 0.215)):
        body.tube((x, y, 0.24), (x * 1.9, up, back), 0.034, "teal", end_radius=0.0, sides=5)
    # A small beak, open: it is out of breath.
    body.plate([(-0.035, 0.115, 0.37), (0.035, 0.115, 0.37), (0.045, 0.11, 0.44), (0.028, 0.11, 0.47),
                (-0.028, 0.11, 0.47), (-0.045, 0.11, 0.44)], 0.02, "charcoal")
    body.plate([(-0.03, 0.085, 0.36), (0.03, 0.085, 0.36), (0.032, 0.06, 0.435), (-0.032, 0.06, 0.435)], 0.016, "orange")

    for side in (-1, 1):
        body.ball((side * 0.07, 0.185, 0.35), (0.085, 0.10, 0.08), "white", sides=8, rings=5)
        body.ball((side * 0.076, 0.183, 0.386), (0.028, 0.034, 0.024), "black", sides=6, rings=4)
        body.plate([(side * 0.04, -0.125, -0.07), (side * 0.075, -0.115, -0.19), (side * 0.02, -0.115, -0.19)], 0.016, "foot")

    # A short pointed tail with the yellow patches a teal has beside it.
    body.plate([(-0.035, 0.05, -0.24), (0.035, 0.05, -0.24), (0.045, 0.065, -0.32), (0, 0.07, -0.38), (-0.045, 0.065, -0.32)], 0.02, "charcoal")
    for side in (-1, 1):
        body.ball((side * 0.07, 0.035, -0.19), (0.07, 0.09, 0.12), "yellow", sides=6, rings=4)

    # Lying flat, the game does the flapping. Narrow and swept back, so it is an arrow from below.
    wing = model.part("Right wing", at=(0.12, 0.07, 0.03))
    wing.plate([(0.09, 0.07, 0.12), (0.25, 0.07, 0.10), (0.42, 0.07, 0.00), (0.42, 0.07, -0.08), (0.25, 0.07, -0.02), (0.09, 0.07, -0.01)], 0.032, "silver")
    wing.plate([(0.11, 0.07, -0.01), (0.25, 0.07, -0.02), (0.42, 0.07, -0.08), (0.42, 0.07, -0.145), (0.25, 0.07, -0.09), (0.12, 0.07, -0.08)], 0.028, "teal")
    wing.plate([(0.42, 0.07, 0.00), (0.52, 0.07, -0.09), (0.60, 0.07, -0.25), (0.50, 0.07, -0.185), (0.42, 0.07, -0.145)], 0.024, "charcoal")
    model.mirror(wing, "Left wing")
