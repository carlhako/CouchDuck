"""The duck that fights back: a fat green one in a leather pilot cap and goggles, with a red scarf that blows behind it, and two rotten eggs under its belly."""

KIND = "duck"


def build(model):
    body = model.part("Body")
    # Heavier in front than a mallard, like an old plane. From the tail to the neck.
    body.body([
        (-0.36, 0.07, 0.10, 0.07, "moss"),
        (-0.28, 0.05, 0.25, 0.20, "olive"),
        (-0.12, 0.01, 0.40, 0.33, "olive"),
        (0.07, 0.0, 0.43, 0.36, "olive"),
        (0.20, 0.02, 0.35, 0.32, "moss"),
        (0.30, 0.06, 0.20, 0.21, "olive"),
    ])
    # The scarf: around the neck, and two ends in the wind.
    body.tube((0, 0.08, 0.28), (0, 0.11, 0.335), 0.118, "red", end_radius=0.105, sides=8)
    body.plate([(-0.07, 0.19, 0.28), (-0.01, 0.2, 0.28), (-0.03, 0.29, 0.08), (-0.01, 0.27, -0.12), (-0.11, 0.28, -0.12), (-0.11, 0.3, 0.08)], 0.02, "red")
    body.plate([(0.01, 0.2, 0.27), (0.07, 0.19, 0.27), (0.12, 0.25, 0.1), (0.13, 0.28, -0.03), (0.05, 0.27, -0.03), (0.04, 0.25, 0.1)], 0.02, "blood")

    # The head, all leather but for the face.
    body.ball((0, 0.165, 0.42), (0.25, 0.25, 0.26), "leather", sides=9, rings=5)
    body.ball((0, 0.145, 0.465), (0.2, 0.18, 0.2), "olive", sides=7, rings=4)
    for side in (-1, 1):
        # Flaps over the ears that stick out.
        body.plate([(side * 0.118, 0.2, 0.44), (side * 0.118, 0.2, 0.36), (side * 0.165, 0.03, 0.35), (side * 0.165, 0.03, 0.42)], 0.024, "walnut")
        # Goggles, far too big.
        body.tube((side * 0.062, 0.205, 0.5), (side * 0.074, 0.208, 0.557), 0.062, "gold", sides=7)
        body.tube((side * 0.07, 0.207, 0.548), (side * 0.0765, 0.209, 0.566), 0.047, "sky blue", sides=7)
        body.ball((side * 0.068, 0.2, 0.568), (0.036, 0.042, 0.014), "black", sides=6, rings=3)
        # The moustache of a major.
        body.tube((side * 0.02, 0.112, 0.59), (side * 0.09, 0.1, 0.575), 0.02, "bark", end_radius=0.016, sides=4)
        body.tube((side * 0.09, 0.1, 0.575), (side * 0.13, 0.135, 0.56), 0.016, "bark", end_radius=0.0, sides=4)
        # Feet that hold the eggs.
        body.tube((side * 0.09, -0.13, -0.02), (side * 0.13, -0.24, 0.0), 0.016, "foot", sides=4)
    body.plate([(-0.045, 0.13, 0.53), (0.045, 0.13, 0.53), (0.066, 0.11, 0.645), (0.045, 0.107, 0.685),
                (-0.045, 0.107, 0.685), (-0.066, 0.11, 0.645)], 0.028, "beak")

    # One egg behind the other.
    for z in (-0.13, 0.12):
        body.ball((0, -0.235, z), (0.16, 0.16, 0.21), "slime", sides=7, rings=5)
        body.tube((0, -0.235, z - 0.02), (0, -0.235, z + 0.02), 0.085, "slime dark", sides=7)

    # A tail like that of a plane: one fin up, one to each side.
    body.plate([(0, 0.08, -0.26), (0, 0.24, -0.38), (0, 0.24, -0.46), (0, 0.08, -0.42)], 0.024, "red")
    body.plate([(-0.06, 0.075, -0.31), (0.06, 0.075, -0.31), (0.17, 0.085, -0.42), (0.17, 0.085, -0.47), (-0.17, 0.085, -0.47), (-0.17, 0.085, -0.42)], 0.024, "moss")

    # Lying flat, the game does the flapping. Straight and wide, like planks, with a stripe.
    wing = model.part("Right wing", at=(0.17, 0.09, 0.04))
    wing.plate([(0.13, 0.09, 0.19), (0.44, 0.09, 0.18), (0.44, 0.09, -0.07), (0.13, 0.09, -0.09)], 0.04, "olive")
    wing.plate([(0.44, 0.09, 0.18), (0.54, 0.09, 0.175), (0.54, 0.09, -0.06), (0.44, 0.09, -0.07)], 0.04, "cream")
    wing.plate([(0.54, 0.09, 0.175), (0.74, 0.09, 0.13), (0.78, 0.09, 0.05), (0.74, 0.09, -0.04), (0.54, 0.09, -0.06)], 0.04, "moss")
    model.mirror(wing, "Left wing")
