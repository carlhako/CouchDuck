"""A fat old oak with a wide, round crown. The simple one is for far away and stands next to it only for the picture."""
from plants import branch, lump

KIND = "scenery"

LEAVES = ("grass", "reed", "moss")
SHADE = ("reed", "leaf", "pine")


def build(model):
    tree = model.part("Tree")
    branch(tree, [(0, -0.4, 0), (0, 0.1, 0), (0.04, 0.7, 0.02), (0.02, 1.8, 0.05), (-0.08, 2.9, 0), (0, 4.2, 0)],
           [0.95, 0.68, 0.46, 0.4, 0.42, 0.2], "walnut", sides=9)
    # Roots that grip the ground.
    for x, z in ((0.95, 0.35), (-0.55, 0.85), (-0.9, -0.4), (0.3, -1.0)):
        branch(tree, [(x * 0.25, 0.55, z * 0.25), (x * 0.65, 0.16, z * 0.65), (x * 1.25, -0.12, z * 1.25)], [0.24, 0.19, 0.06], "walnut", sides=5)
    for tip, bend in (((2.3, 4.1, 0.5), (1.1, 3.0, 0.2)), ((-2.2, 4.3, 0.9), (-1.1, 3.2, 0.4)), ((0.5, 4.5, -2.0), (0.2, 3.3, -0.9)), ((0.3, 4.2, 2.2), (0.1, 3.1, 1.0))):
        branch(tree, [(0, 2.3, 0), bend, tip], [0.27, 0.2, 0.11], "walnut", sides=6)
    # A hole where something lives, on the side of the couch.
    tree.ball((0.02, 1.75, -0.33), (0.36, 0.48, 0.16), "bark", sides=9, rings=6)
    tree.ball((0.02, 1.74, -0.385), (0.23, 0.33, 0.1), "black", sides=9, rings=6)

    crown = (((0, 6.2, 0), (4.3, 3.3, 4.2)), ((2.3, 5.1, 0.6), (3.2, 2.4, 3.0)), ((-2.3, 5.3, 0.9), (3.3, 2.5, 3.1)),
             ((0.6, 5.3, -2.2), (3.3, 2.4, 2.9)), ((0.2, 5.0, 2.3), (3.2, 2.3, 2.9)), ((-1.7, 5.0, -1.5), (2.8, 2.1, 2.7)),
             ((1.9, 6.3, -1.0), (2.6, 2.0, 2.5)), ((-1.3, 6.7, 1.2), (2.7, 2.0, 2.6)), ((0.9, 7.0, 1.0), (2.5, 1.8, 2.4)),
             ((3.4, 4.6, -0.5), (1.7, 1.3, 1.7)), ((-3.5, 4.8, 0.1), (1.8, 1.3, 1.8)), ((1.7, 4.5, 2.7), (1.7, 1.2, 1.6)),
             ((-1.2, 4.6, -2.9), (1.7, 1.2, 1.6)), ((2.3, 4.7, -2.3), (1.7, 1.3, 1.6)), ((-2.0, 4.7, 2.7), (1.8, 1.3, 1.7)))
    for i, (at, size) in enumerate(crown):
        lump(tree, at, size, SHADE if i in (5, 9, 12) else LEAVES, seed=i, rough=0.17, turn=(0, i * 50, 0))

    simple = model.part("Simple", at=(9, 0, 0))
    branch(simple, [(9, -0.6, 0), (9, 4.5, 0)], [0.6, 0.35], "walnut", sides=5)
    for i, (at, size) in enumerate((((9, 6.0, 0), (5.2, 3.9, 5.0)), ((11.0, 5.1, 0.4), (3.6, 2.7, 3.6)), ((7.1, 5.3, 0.9), (3.8, 2.8, 3.6)), ((9.3, 5.1, -1.8), (3.8, 2.7, 3.4)))):
        lump(simple, at, size, LEAVES, seed=i + 20, rough=0.17, fine=2 if i == 0 else 1)
