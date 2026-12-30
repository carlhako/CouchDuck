"""An egg from the basket of Mother Goose. Whoever is in there could not wait: the feet are out already, and two eyes look through a hole.
The game puts a light around it."""
import math

KIND = "duck"


def build(model):
    body = model.part("Body")
    # Lies on its side, the blunt end first.
    body.body([
        (-0.40, 0.0, 0.10, 0.10, "cream"),
        (-0.35, 0.0, 0.26, 0.26, "cream"),
        (-0.22, 0.0, 0.44, 0.44, "bone"),
        (-0.04, 0.0, 0.57, 0.57, "cream"),
        (0.14, 0.0, 0.58, 0.58, "cream"),
        (0.28, 0.0, 0.46, 0.46, "bone"),
        (0.37, 0.0, 0.26, 0.26, "cream"),
        (0.40, 0.0, 0.10, 0.10, "cream"),
    ], sides=10)
    for side in (-1, 1):
        # A hole with a dark inside and a cracked edge, and an eye in it.
        middle = (side * 0.125, 0.075, 0.335)
        body.ball(middle, (0.17, 0.17, 0.11), "bark", sides=7, rings=4)
        body.ball((side * 0.13, 0.08, 0.366), (0.125, 0.13, 0.09), "white", sides=7, rings=4)
        body.ball((side * 0.128, 0.078, 0.408), (0.05, 0.06, 0.03), "black", sides=6, rings=4)
        # Speckles.
        for x, y, z in ((0.262, 0.1, 0.05), (0.2, 0.18, -0.12), (0.255, -0.09, 0.12), (0.19, -0.13, -0.18)):
            body.ball((side * x, y, z), (0.07, 0.07, 0.07), "clay", sides=5, rings=3)
        # The feet run, but there is nothing to run on.
        body.tube((side * 0.1, -0.22, -0.02), (side * 0.11, -0.36, -0.05), 0.02, "foot", sides=5)
        body.plate([(side * 0.11, -0.36, -0.08), (side * 0.17, -0.37, 0.07), (side * 0.11, -0.37, 0.09), (side * 0.05, -0.37, 0.07)], 0.02, "foot")
    body.tube((0, 0.02, 0.38), (0, 0.0, 0.5), 0.05, "beak", end_radius=0.012, sides=6)
    # A crack that runs all the way over the top.
    for i in range(7):
        a, b = (0.05 + 0.05 * (-1) ** i, 0.12 + 0.02 * i), (0.05 + 0.05 * (-1) ** (i + 1), 0.12 + 0.02 * (i + 1))
        turn_a, turn_b = math.radians(40 + 100 * i / 7), math.radians(40 + 100 * (i + 1) / 7)
        body.tube((math.cos(turn_a) * 0.288, math.sin(turn_a) * 0.288, a[0]), (math.cos(turn_b) * 0.288, math.sin(turn_b) * 0.288, b[0]), 0.012, "bark", sides=4)

    # Lying flat, the game does the flapping. Far too small to fly with.
    wing = model.part("Right wing", at=(0.26, 0.05, 0.0))
    wing.plate([(0.24, 0.05, 0.10), (0.42, 0.05, 0.12), (0.56, 0.05, 0.05), (0.60, 0.05, -0.05), (0.46, 0.05, -0.09), (0.24, 0.05, -0.08)], 0.035, "yellow")
    model.mirror(wing, "Left wing")
