"""One that leads The Flock, dressed as the head of a marching band: a tall blue hat with a plume, a red coat with gold buttons, and its nose in the air.
The game puts a light around it."""

KIND = "duck"

# The middle of the head. The hat, the eyes and the beak are placed from here.
HEAD = (0, 0.18, 0.40)


def build(model):
    body = model.part("Body")
    # The coat runs from the tail to the collar.
    body.body([
        (-0.32, 0.06, 0.10, 0.06, "white"),
        (-0.25, 0.03, 0.22, 0.18, "white"),
        (-0.13, 0.00, 0.33, 0.31, "red"),
        (0.05, -0.01, 0.35, 0.34, "red"),
        (0.19, 0.02, 0.27, 0.27, "red"),
        (0.28, 0.07, 0.17, 0.17, "gold"),
        (0.32, 0.09, 0.15, 0.15, "gold"),
    ])
    body.tube((0, 0.09, 0.31), (0, 0.15, 0.38), 0.066, "white")
    x, y, z = HEAD
    body.ball(HEAD, (0.23, 0.22, 0.24), "white", sides=10, rings=6)
    # Wide open, it shouts orders.
    body.plate([(-0.045, y - 0.02, z + 0.09), (0.045, y - 0.02, z + 0.09), (0.06, y + 0.005, z + 0.19), (0.04, y + 0.012, z + 0.22),
                (-0.04, y + 0.012, z + 0.22), (-0.06, y + 0.005, z + 0.19)], 0.02, "beak")
    body.plate([(-0.038, y - 0.055, z + 0.085), (0.038, y - 0.055, z + 0.085), (0.044, y - 0.10, z + 0.165), (-0.044, y - 0.10, z + 0.165)], 0.018, "orange")

    for side in (-1, 1):
        body.ball((side * 0.08, y + 0.035, z + 0.066), (0.085, 0.09, 0.08), "white", sides=8, rings=5)
        body.ball((side * 0.092, y + 0.036, z + 0.10), (0.036, 0.04, 0.028), "black", sides=6, rings=4)
        body.plate([(side * 0.05, -0.15, -0.08), (side * 0.09, -0.135, -0.23), (side * 0.03, -0.135, -0.23)], 0.018, "foot")
        # Gold cords across the chest.
        body.tube((side * 0.05, 0.135, 0.17), (side * 0.135, 0.02, 0.17), 0.014, "gold", sides=4)

    # The hat leans back a bit. It is what you know it by from far away.
    body.tube((0, y + 0.075, z - 0.02), (0, y + 0.19, z - 0.052), 0.085, "blue", end_radius=0.10, sides=10)
    body.tube((0, y + 0.07, z - 0.018), (0, y + 0.105, z - 0.027), 0.094, "gold", sides=10)
    body.tube((0, y + 0.182, z - 0.05), (0, y + 0.205, z - 0.056), 0.108, "gold", sides=10)
    body.tube((0, y + 0.20, z - 0.055), (0, y + 0.255, z - 0.10), 0.02, "white", end_radius=0.045, sides=6)

    body.plate([(-0.05, 0.06, -0.29), (0.05, 0.06, -0.29), (0.09, 0.085, -0.43), (0, 0.09, -0.47), (-0.09, 0.085, -0.43)], 0.022, "white")

    # Lying flat, the game does the flapping.
    wing = model.part("Right wing", at=(0.14, 0.09, 0.03))
    wing.plate([(0.11, 0.09, 0.15), (0.30, 0.09, 0.16), (0.30, 0.09, -0.08), (0.11, 0.09, -0.07)], 0.036, "red")
    wing.plate([(0.30, 0.09, 0.16), (0.35, 0.09, 0.15), (0.35, 0.09, -0.08), (0.30, 0.09, -0.08)], 0.044, "gold")
    wing.plate([(0.35, 0.09, 0.14), (0.52, 0.09, 0.09), (0.68, 0.09, -0.04), (0.60, 0.09, -0.08), (0.35, 0.09, -0.09)], 0.03, "white")
    model.mirror(wing, "Left wing")
