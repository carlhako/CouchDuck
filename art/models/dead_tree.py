"""A dead tree, bare and grey, with an old nest in it. Nobody is home, for good reason."""
import math

from plants import branch

KIND = "scenery"


def build(model):
    tree = model.part("Tree")
    branch(tree, [(0, -0.4, 0), (0, 0.1, 0), (-0.05, 0.8, 0.04), (0.12, 2.2, 0.0), (-0.05, 3.7, 0.1), (0.15, 4.9, 0.05)], [0.68, 0.46, 0.31, 0.27, 0.21, 0.16], "driftwood", sides=8)
    # Broken off at the top, with splinters.
    for x, z, high in ((0.1, 0.0, 0.5), (-0.07, 0.07, 0.32), (0.0, -0.1, 0.22)):
        tree.tube((0.15 + x * 0.7, 4.8, 0.05 + z * 0.7), (0.17 + x, 4.9 + high, 0.05 + z), 0.07, "bone", end_radius=0, sides=4)
    for x, z in ((0.85, 0.3), (-0.35, 0.85), (-0.8, -0.45), (0.35, -0.8)):
        branch(tree, [(x * 0.25, 0.45, z * 0.25), (x * 0.65, 0.12, z * 0.65), (x * 1.25, -0.12, z * 1.25)], [0.18, 0.13, 0.04], "driftwood", sides=5)
    limbs = (((0.1, 2.3, 0), (0.95, 3.0, 0.2), (1.35, 3.9, 0.25), (2.2, 4.5, 0.5)), ((0.0, 3.0, 0), (-0.85, 3.5, -0.15), (-1.7, 3.6, -0.4), (-2.3, 4.4, -0.45)),
             ((-0.02, 3.6, 0.1), (0.1, 4.2, 0.85), (-0.1, 5.0, 1.3), (0.1, 5.6, 1.9)), ((0.0, 3.9, 0.05), (0.35, 4.4, -0.7), (0.3, 5.3, -1.1), (0.7, 5.9, -1.5)))
    for limb in limbs:
        branch(tree, limb, [0.15, 0.115, 0.075, 0.015], "driftwood", sides=6)
        # Two twigs on each, one up and one down.
        (x, y, z), (tx, _, tz) = limb[2], limb[3]
        branch(tree, [(x, y, z), (x + (tz - z) * 0.6, y + 0.55, z - (tx - x) * 0.6)], [0.055, 0.01], "driftwood", sides=4)
        x, y, z = limb[1]
        branch(tree, [(x, y, z), (x - (tz - z) * 0.5, y + 0.3, z + (tx - x) * 0.5), (x - (tz - z) * 0.7, y + 0.8, z + (tx - x) * 0.9)], [0.06, 0.035, 0.01], "driftwood", sides=4)
    # The nest, where the first limb bends.
    x, y, z = 1.35, 3.98, 0.25
    for ring in range(3):
        many = 9
        for i in range(many):
            turn = 2 * math.pi * (i + ring * 0.4) / many
            far, high = 0.23 + 0.05 * ring, y - 0.02 + 0.075 * ring
            a, b = turn - 0.5, turn + 0.55
            tree.tube((x + math.cos(a) * far * 1.12, high - 0.03, z + math.sin(a) * far * 1.12), (x + math.cos(b) * far, high + 0.05, z + math.sin(b) * far), 0.03, "straw" if i % 3 else "oak", sides=4)
    tree.ball((x, y - 0.02, z), (0.5, 0.16, 0.5), "oak", sides=8, rings=4)

    simple = model.part("Simple", at=(5, 0, 0))
    branch(simple, [(5, -0.6, 0), (5.1, 2.3, 0), (5.05, 5.2, 0)], [0.45, 0.28, 0.08], "driftwood", sides=5)
    for limb in limbs:
        branch(simple, [(point[0] + 5, *point[1:]) for point in limb[::3]], [0.16, 0.03], "driftwood", sides=4)
