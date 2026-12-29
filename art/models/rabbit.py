"""A little brown rabbit: ears too long, eyes too big, and two teeth it is proud of. It stands on the ground at height 0.

About twice as big as a real one, or you would lose it in the grass. The game turns the legs around the hip and the shoulder.
"""

KIND = "critter"


def build(model):
    body = model.part("Body")
    # From the bottom to the neck, highest at the back.
    body.body([
        (-0.30, 0.22, 0.12, 0.12, "oak"),
        (-0.24, 0.23, 0.26, 0.27, "oak"),
        (-0.10, 0.25, 0.32, 0.32, "oak"),
        (0.05, 0.25, 0.27, 0.27, "oak"),
        (0.16, 0.28, 0.20, 0.22, "oak"),
        (0.22, 0.32, 0.13, 0.15, "oak"),
    ])
    body.ball((0, 0.155, -0.02), (0.22, 0.13, 0.36), "cream", sides=8, rings=5)
    body.ball((0, 0.27, -0.33), (0.14, 0.14, 0.13), "white", sides=8, rings=5)

    body.ball((0, 0.42, 0.24), (0.25, 0.23, 0.27), "oak", sides=10, rings=6)
    for side in (-1, 1):
        # Fat cheeks, with the teeth in between.
        body.ball((side * 0.045, 0.375, 0.345), (0.10, 0.085, 0.09), "cream", sides=7, rings=5)
        body.box((side * 0.0135, 0.328, 0.372), (0.024, 0.055, 0.014), "white")
        body.ball((side * 0.092, 0.455, 0.315), (0.075, 0.095, 0.085), "white", sides=8, rings=5)
        body.ball((side * 0.106, 0.457, 0.349), (0.036, 0.05, 0.034), "black", sides=6, rings=4)
        # The ears stand up and lean back, one is bent at the tip.
        x = side * 0.06
        tip = (side * 0.12, 0.84, 0.10) if side < 0 else (side * 0.10, 0.76, 0.12)
        body.plate([(x - 0.03, 0.50, 0.20), (x + 0.03, 0.50, 0.20), (tip[0] + 0.045, 0.68, 0.148), (tip[0] + 0.012, tip[1], tip[2] + 0.003),
                    (tip[0] - 0.012, tip[1], tip[2] + 0.003), (tip[0] - 0.045, 0.68, 0.148)], 0.03, "oak")
        body.plate([(x - 0.014, 0.53, 0.212), (x + 0.014, 0.53, 0.212), (tip[0] + 0.022, 0.68, 0.168), (tip[0], tip[1] - 0.05, tip[2] + 0.04),
                    (tip[0] - 0.022, 0.68, 0.168)], 0.012, "pink")
    body.ball((0, 0.415, 0.388), (0.05, 0.036, 0.035), "pink", sides=6, rings=4)
    body.tube((0.10, 0.76, 0.12), (0.17, 0.70, 0.17), 0.03, "oak", end_radius=0.012, sides=6)

    front = model.part("Front legs", at=(0, 0.22, 0.13))
    back = model.part("Back legs", at=(0, 0.20, -0.16))
    for side in (-1, 1):
        front.tube((side * 0.07, 0.23, 0.13), (side * 0.07, 0.04, 0.15), 0.04, "oak", end_radius=0.03, sides=6)
        front.ball((side * 0.07, 0.03, 0.17), (0.07, 0.06, 0.11), "cream", sides=6, rings=4)
        back.ball((side * 0.13, 0.17, -0.15), (0.13, 0.25, 0.25), "oak", sides=8, rings=5)
        back.ball((side * 0.13, 0.03, -0.08), (0.085, 0.06, 0.27), "cream", sides=7, rings=4)
