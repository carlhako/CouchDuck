"""What the bomber drops: an egg that went off months ago, with the tail of a bomb tied to it. Greener than the eggs of Mother Goose, and nobody lives in it.
The game puts a light around it."""
import math

KIND = "duck"


def build(model):
    body = model.part("Body")
    # The blunt end goes first.
    body.body([
        (-0.28, 0.0, 0.09, 0.09, "slime"),
        (-0.24, 0.0, 0.2, 0.2, "slime"),
        (-0.12, 0.0, 0.34, 0.34, "slime"),
        (0.02, 0.0, 0.43, 0.43, "slime"),
        (0.14, 0.0, 0.42, 0.42, "slime"),
        (0.24, 0.0, 0.31, 0.31, "slime"),
        (0.3, 0.0, 0.12, 0.12, "slime"),
    ], sides=10)
    # Mould, all around.
    for i, (z, far, size) in enumerate(((-0.1, 0.175, 0.1), (0.05, 0.212, 0.13), (0.16, 0.2, 0.1), (0.0, 0.208, 0.08), (0.11, 0.212, 0.11), (-0.06, 0.19, 0.08), (0.2, 0.175, 0.08))):
        turn = math.radians(51.4 * i * 2)
        body.ball((math.cos(turn) * far, math.sin(turn) * far, z), (size, size, size), "slime dark" if i % 2 else "moss", sides=6, rings=4)
    # A rope around the thin end, and the tail of a bomb.
    body.tube((0, 0, -0.235), (0, 0, -0.2), 0.142, "straw", sides=10)
    body.tube((0, 0, -0.36), (0, 0, -0.22), 0.045, "steel", sides=6)
    for side in (-1, 1):
        body.plate([(0, side * 0.03, -0.24), (0, side * 0.19, -0.33), (0, side * 0.19, -0.41), (0, side * 0.03, -0.38)], 0.018, "red")

    # Two of the fins are its wings. They flap, and it does not help.
    wing = model.part("Right wing", at=(0.04, 0.0, -0.31))
    wing.plate([(0.03, 0, -0.24), (0.19, 0, -0.33), (0.19, 0, -0.41), (0.03, 0, -0.38)], 0.018, "red")
    model.mirror(wing, "Left wing")
