"""One of the hundreds that make up The Flock: small, dark and simple, because you see all of them at once. Two yellow eyes and a flat beak are all the face it needs."""

KIND = "swarm bird"


def build(model):
    body = model.part("Body")
    body.body([
        (-0.26, 0.04, 0.12, 0.03, "charcoal"),
        (-0.13, 0.01, 0.17, 0.15, "charcoal"),
        (0.05, 0.00, 0.22, 0.21, "purple"),
        (0.17, 0.04, 0.13, 0.14, "charcoal"),
    ], sides=6)
    body.ball((0, 0.10, 0.22), (0.17, 0.16, 0.18), "charcoal", sides=6, rings=4)
    body.box((0, 0.075, 0.34), (0.10, 0.025, 0.14), "orange", turn=(8, 0, 0))
    for side in (-1, 1):
        body.ball((side * 0.062, 0.13, 0.265), (0.06, 0.07, 0.06), "yellow", sides=4, rings=3)

    # Wide for such a small bird, or the shape in the sky is full of holes.
    wing = model.part("Right wing", at=(0.08, 0.05, 0.03))
    wing.plate([(0.05, 0.05, 0.13), (0.27, 0.05, 0.11), (0.46, 0.05, -0.08), (0.24, 0.05, -0.07), (0.05, 0.05, -0.09)], 0.022, "charcoal")
    model.mirror(wing, "Left wing")
