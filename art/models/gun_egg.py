"""A rotten egg that landed on a gun: slime over the top of the barrel that runs down both sides, a yolk, and pieces of shell.
The origin is on top of the barrel, which runs along Z. The drop is what flies off when you shake it."""

KIND = "prop"


def build(model):
    egg = model.part("Egg")
    egg.ball((0, 0.0, 0), (0.085, 0.05, 0.15), "slime", sides=10, rings=6)
    egg.ball((0.008, 0.012, 0.05), (0.06, 0.035, 0.09), "slime", sides=8, rings=5)
    egg.ball((-0.006, 0.012, -0.055), (0.065, 0.034, 0.08), "slime", sides=8, rings=5)
    # It runs down, further in some places than in others.
    for side, z, low, wide in ((1, 0.045, -0.045, 0.014), (1, 0.005, -0.028, 0.018), (1, -0.045, -0.062, 0.013),
                               (-1, 0.035, -0.06, 0.015), (-1, -0.02, -0.035, 0.018), (-1, -0.06, -0.026, 0.013)):
        egg.tube((side * 0.026, 0.005, z), (side * 0.032, low, z), wide, "slime", end_radius=wide * 0.7, sides=6)
        egg.ball((side * 0.032, low, z), (wide * 2.1, wide * 2.8, wide * 2.1), "slime", sides=6, rings=4)
    egg.ball((0.006, 0.024, 0.012), (0.05, 0.032, 0.05), "orange", sides=9, rings=5)
    for x, y, z, turn in ((0.02, 0.028, -0.045, (20, 30, 15)), (-0.024, 0.024, 0.05, (-15, 10, 30)), (-0.022, 0.026, -0.02, (10, 70, 35))):
        egg.box((x, y, z), (0.03, 0.005, 0.024), "slime dark", turn=turn, bevel=0.002)

    drop = model.part("Drop", at=(0.2, 0, 0))
    drop.ball((0.2, 0, 0), (0.07, 0.07, 0.1), "slime", sides=6, rings=4)
