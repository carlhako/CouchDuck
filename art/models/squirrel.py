"""A red squirrel: most of it is tail. It stands on the ground at height 0.

About three times as big as a real one, or you would lose it in the grass. The game turns the legs around the hip and the shoulder.
"""
import math

KIND = "critter"


def build(model):
    body = model.part("Body")
    body.body([
        (-0.24, 0.17, 0.10, 0.10, "leather"),
        (-0.18, 0.18, 0.21, 0.21, "leather"),
        (-0.06, 0.19, 0.24, 0.23, "leather"),
        (0.08, 0.21, 0.19, 0.20, "leather"),
        (0.17, 0.25, 0.12, 0.13, "leather"),
    ])
    body.ball((0, 0.125, 0.0), (0.16, 0.10, 0.30), "cream", sides=8, rings=5)

    # A big S: up from the hips, leaning over the back, and curled away at the top.
    curve = ((0.17, -0.20, 0.05), (0.19, -0.31, 0.085), (0.28, -0.40, 0.12), (0.41, -0.41, 0.145), (0.54, -0.37, 0.15),
             (0.66, -0.37, 0.135), (0.74, -0.44, 0.10), (0.75, -0.53, 0.06), (0.71, -0.58, 0.02))
    outlines = []
    for i, (y, z, thick) in enumerate(curve):
        before, after = curve[max(0, i - 1)], curve[min(len(curve) - 1, i + 1)]
        up, ahead = after[0] - before[0], after[1] - before[1]
        long = math.hypot(up, ahead)
        # Round, square to the way the tail goes here.
        outlines.append([(math.cos(turn) * thick * 0.85, y - math.sin(turn) * thick * ahead / long, z + math.sin(turn) * thick * up / long)
                         for turn in (2 * math.pi * (side + 0.5) / 10 for side in range(10))])
    body.skin(outlines, ["leather"] * 5 + ["clay"] + ["cream"] * 3)

    body.ball((0, 0.33, 0.20), (0.20, 0.19, 0.22), "leather", sides=10, rings=6)
    body.ball((0, 0.30, 0.295), (0.10, 0.08, 0.10), "cream", sides=7, rings=5)
    body.ball((0, 0.322, 0.342), (0.034, 0.028, 0.028), "black", sides=6, rings=4)
    body.box((0, 0.258, 0.322), (0.03, 0.04, 0.012), "white")
    for side in (-1, 1):
        body.ball((side * 0.074, 0.362, 0.262), (0.065, 0.082, 0.072), "white", sides=8, rings=5)
        body.ball((side * 0.087, 0.364, 0.291), (0.032, 0.044, 0.03), "black", sides=6, rings=4)
        # Pointed ears with a tuft of hair on them.
        body.tube((side * 0.065, 0.40, 0.17), (side * 0.085, 0.50, 0.15), 0.036, "leather", end_radius=0.014, sides=6)
        body.tube((side * 0.084, 0.495, 0.151), (side * 0.10, 0.575, 0.125), 0.017, "walnut", end_radius=0.0, sides=5)

    front = model.part("Front legs", at=(0, 0.19, 0.10))
    back = model.part("Back legs", at=(0, 0.16, -0.12))
    for side in (-1, 1):
        front.tube((side * 0.06, 0.20, 0.10), (side * 0.06, 0.035, 0.12), 0.032, "leather", end_radius=0.024, sides=6)
        front.ball((side * 0.06, 0.025, 0.14), (0.055, 0.05, 0.09), "walnut", sides=6, rings=4)
        back.ball((side * 0.10, 0.13, -0.11), (0.10, 0.19, 0.19), "leather", sides=8, rings=5)
        back.ball((side * 0.10, 0.025, -0.05), (0.065, 0.05, 0.20), "walnut", sides=7, rings=4)
