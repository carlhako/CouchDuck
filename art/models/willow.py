"""A weeping willow, the tree that belongs at a lake. Its twigs hang down nearly to the ground."""
import math

from plants import branch, lump

KIND = "scenery"

LEAVES = ("grass", "reed", "olive")


def build(model):
    tree = model.part("Tree")
    # It leans, as if it wants a drink.
    branch(tree, [(0, -0.4, 0), (0, 0.1, 0), (0.12, 0.9, 0.1), (0.35, 2.0, 0.25), (0.4, 3.2, 0.3), (0.3, 4.6, 0.2)], [0.8, 0.55, 0.4, 0.36, 0.3, 0.12], "bark", sides=9)
    for x, z in ((0.8, -0.3), (-0.4, 0.8), (-0.8, -0.35)):
        branch(tree, [(x * 0.3, 0.4, z * 0.3), (x * 0.7, 0.1, z * 0.7), (x * 1.3, -0.12, z * 1.3)], [0.2, 0.15, 0.05], "bark", sides=5)
    for turn in (0.3, 1.6, 2.8, 4.1, 5.2):
        x, z = math.cos(turn), math.sin(turn)
        branch(tree, [(0.36, 2.3, 0.26), (0.4 + x * 0.9, 3.7, 0.3 + z * 0.9), (0.4 + x * 2.0, 4.7, 0.3 + z * 2.0)], [0.2, 0.15, 0.07], "bark", sides=5)

    for i, (at, size) in enumerate((((0.3, 5.5, 0.2), (3.9, 2.2, 3.8)), ((1.9, 4.9, 0.9), (2.5, 1.7, 2.4)), ((-1.4, 5.0, 0.9), (2.6, 1.7, 2.5)),
                                    ((-0.7, 4.9, -1.5), (2.6, 1.7, 2.4)), ((1.5, 5.0, -1.2), (2.4, 1.6, 2.4)), ((0.5, 4.8, 2.1), (2.4, 1.5, 2.2)))):
        lump(tree, at, size, LEAVES, seed=i, rough=0.16)
    # Two rings of hanging twigs, the outer one the longest.
    for ring, (many, out, top) in enumerate(((48, 2.75, 4.75), (28, 1.9, 4.5))):
        for i in range(many):
            turn = 2 * math.pi * (i + 0.3 * math.sin(i * 5.1)) / many + ring
            out_here = out * (1 + 0.1 * math.sin(i * 3.7))
            end = 0.75 + 0.75 * (1 + math.sin(i * 2.3 + ring)) + 0.5 * ring
            x, z = math.cos(turn), math.sin(turn)
            strand(tree, (0.3, 0.2), x, z, out_here, top, end, ("reed", "grass", "olive")[(i + ring) % 3])

    simple = model.part("Simple", at=(8, 0, 0))
    branch(simple, [(8, -0.6, 0), (8.3, 4.5, 0.2)], [0.5, 0.3], "bark", sides=5)
    lump(simple, (8.3, 5.1, 0.2), (5.6, 2.9, 5.5), LEAVES, seed=20, rough=0.14)
    for i in range(9):
        turn = 2 * math.pi * i / 9
        strand(simple, (8.3, 0.2), math.cos(turn), math.sin(turn), 2.25, 4.9, 1.2 + 0.7 * (i % 3), ("reed", "grass", "olive")[i % 3], wide=0.75, sides=4)


def strand(part, middle, x, z, out, top, end, colour, wide=0.17, sides=3):
    """A bunch of twigs: over the edge of the crown, then straight down to a point."""
    def spot(far, high):
        return middle[0] + x * far, high, middle[1] + z * far

    long = top - end
    branch(part, [spot(out * 0.8, top + 0.25), spot(out * 1.08, top - long * 0.2), spot(out * 1.13, top - long * 0.65), spot(out * 1.1, end)],
           [wide * 0.4, wide, wide * 0.75, 0], colour, sides=sides)
