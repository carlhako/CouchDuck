"""What flies around when a duck is shot in the head: its beak, an eye, lumps of meat, a bone, a wing, a foot, and the blood itself.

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

    # The wing of the mallard, a bit smaller, with a red end where it came off.
    wing = model.part("Wing", at=(0, 0, -0.45))

    def spots(*points):
        return [((x - 0.4) * 0.8, 0, z * 0.8 - 0.45) for x, z in points]

    wing.plate(spots((0.11, 0.16), (0.32, 0.17), (0.50, 0.11), (0.50, -0.02), (0.11, -0.02)), 0.035, "mallard back")
    wing.plate(spots((0.14, -0.02), (0.40, -0.02), (0.40, -0.075), (0.15, -0.075)), 0.03, "blue")
    wing.plate(spots((0.15, -0.075), (0.40, -0.075), (0.39, -0.105), (0.17, -0.105)), 0.026, "white")
    for z, reach, back in ((0.075, 0.70, 0.02), (0.02, 0.68, -0.05), (-0.035, 0.61, -0.10)):
        wing.plate(spots((0.40, z + 0.035), (0.50, z + 0.035), (reach, back + 0.012), (reach - 0.03, back - 0.02), (0.40, z - 0.035)), 0.026, "charcoal")
    wing.ball((-0.235, 0, -0.395), (0.08, 0.075, 0.13), "blood", sides=7, rings=4)

    # Webbed, with the leg straight behind it so it lies flat.
    foot = model.part("Foot", at=(0.45, 0, -0.45))
    foot.plate([(0.43, 0, -0.5), (0.47, 0, -0.5), (0.55, 0, -0.35), (0.50, 0, -0.375), (0.45, 0, -0.325), (0.40, 0, -0.375), (0.35, 0, -0.35)], 0.024, "foot")
    foot.tube((0.45, 0, -0.61), (0.45, 0, -0.49), 0.017, "foot", sides=6)
    foot.ball((0.45, 0, -0.62), (0.055, 0.055, 0.06), "blood", sides=6, rings=4)

    # Ten centimetres across, the game decides how big each one is. There are hundreds, so it is as simple as can be.
    drop = model.part("Drop", at=(0.45, 0, 0))
    drop.ball((0.45, 0, 0), (0.1, 0.1, 0.1), "blood", sides=6, rings=4)
