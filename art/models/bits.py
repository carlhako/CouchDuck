"""What flies around when a duck is shot in the head: its beak, an eye, lumps of meat, a bone, and the blood itself.

They only lie side by side for the picture. Everything is far too big, or you would not see it from the couch.
"""

KIND = "prop"


def build(model):
    beak = model.part("Beak", at=(-0.5, 0, 0))
    for y, thick in ((0.022, 0.03), (-0.022, 0.024)):
        # Wide open, it did not see this coming.
        rise = 0.05 * (1 if y > 0 else -1)
        beak.plate([(-0.56, y, -0.09), (-0.44, y, -0.09), (-0.415, y + rise * 0.7, 0.05), (-0.44, y + rise, 0.11),
                    (-0.56, y + rise, 0.11), (-0.585, y + rise * 0.7, 0.05)], thick, "beak")
    beak.ball((-0.5, 0, -0.1), (0.13, 0.09, 0.06), "blood", sides=7, rings=4)

    eye = model.part("Eye", at=(-0.25, 0, 0))
    eye.ball((-0.25, 0, 0), (0.15, 0.16, 0.15), "white", sides=10, rings=7)
    eye.ball((-0.25, 0.005, 0.062), (0.06, 0.075, 0.04), "black", sides=8, rings=5)
    # What it used to hang on.
    eye.tube((-0.25, 0, -0.06), (-0.255, -0.03, -0.13), 0.02, "blood", sides=6)
    eye.tube((-0.255, -0.03, -0.125), (-0.24, -0.075, -0.18), 0.016, "blood", end_radius=0.004, sides=6)

    meat = model.part("Meat")
    # A lump with more lumps, so it looks different from every side.
    meat.ball((0, 0, 0), (0.17, 0.13, 0.15), "blood", turn=(20, 30, 0), sides=7, rings=5)
    meat.ball((0.055, 0.035, 0.03), (0.1, 0.09, 0.1), "red", sides=6, rings=4)
    meat.ball((-0.05, -0.02, -0.045), (0.1, 0.08, 0.09), "blood shine", sides=6, rings=4)

    bone = model.part("Bone", at=(0.25, 0, 0))
    bone.tube((0.25, 0, -0.09), (0.25, 0, 0.09), 0.018, "bone", sides=6)
    for z in (-0.1, 0.1):
        for side in (-1, 1):
            bone.ball((0.25 + side * 0.024, 0, z), (0.055, 0.05, 0.055), "bone", sides=6, rings=4)
    bone.ball((0.25, 0, 0.01), (0.07, 0.065, 0.09), "blood", sides=7, rings=4)

    # Ten centimetres across, the game decides how big each one is. There are hundreds, so it is as simple as can be.
    drop = model.part("Drop", at=(0.45, 0, 0))
    drop.ball((0.45, 0, 0), (0.1, 0.1, 0.1), "blood", sides=6, rings=4)
