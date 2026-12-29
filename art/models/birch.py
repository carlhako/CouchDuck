"""A slim birch: a white trunk with black marks, and light leaves high up."""
import math

from plants import branch, lump

KIND = "scenery"

LEAVES = ("grass", "grass", "reed")
SHADE = ("grass", "reed", "leaf")
TRUNK = ((0, -0.4, 0), (0.0, 0.1, 0), (0.1, 1.5, 0.05), (0.02, 3.2, 0.12), (0.16, 5.0, 0.05), (0.1, 7.6, 0))
THICK = (0.27, 0.19, 0.145, 0.125, 0.095, 0.03)


def build(model):
    tree = model.part("Tree")
    branch(tree, TRUNK, THICK, "bone", sides=8)
    branch(tree, [(0, -0.45, 0), (0, 0.0, 0), (0.006, 0.1, 0)], [0.31, 0.235, 0.17], "charcoal", sides=8)
    # Black marks, all around and at every height.
    for i in range(17):
        high = 0.5 + i * 0.3
        turn = i * 2.4
        x, z, thick = along(high)
        out = thick * 0.93
        tree.ball((x + math.cos(turn) * out, high, z + math.sin(turn) * out), (0.06, 0.05 + 0.04 * (i % 3), 0.24 - 0.07 * (i % 2)), "charcoal",
                  turn=(0, -math.degrees(turn), 0), sides=6, rings=4)
    twigs = ((2.7, 0.5, 1.25), (3.3, 2.7, 1.35), (3.9, 4.6, 1.3), (4.6, 1.5, 1.15), (5.2, 3.6, 1.05), (5.8, 5.6, 0.85))
    for i, (high, turn, out) in enumerate(twigs):
        x, z, thick = along(high)
        way = math.cos(turn), math.sin(turn)
        tip = (x + way[0] * out, high + 0.95, z + way[1] * out)
        branch(tree, [(x, high, z), (x + way[0] * out * 0.5, high + 0.6, z + way[1] * out * 0.5), tip], [thick * 0.5, 0.04, 0.02], "bone", sides=5)
        # Two lumps on each, the outer one hangs lower.
        lump(tree, (tip[0], tip[1] + 0.1, tip[2]), (1.55, 1.15, 1.5), SHADE if i % 2 else LEAVES, seed=i, rough=0.2, turn=(0, i * 70, 0))
        lump(tree, (tip[0] + way[0] * 0.55, tip[1] - 0.4, tip[2] + way[1] * 0.55), (0.95, 0.85, 0.95), LEAVES, seed=i + 9, rough=0.2)
    for i, (at, size) in enumerate((((0.1, 6.6, 0), (1.9, 1.6, 1.8)), ((0.15, 7.6, 0.05), (1.25, 1.5, 1.2)), ((-0.35, 5.7, -0.3), (1.6, 1.3, 1.6)))):
        lump(tree, at, size, LEAVES, seed=i + 30, rough=0.2)

    simple = model.part("Simple", at=(5, 0, 0))
    branch(simple, [(5, -0.6, 0), (5.1, 3.5, 0), (5.1, 6.5, 0)], [0.2, 0.15, 0.06], "bone", sides=5)
    for i, (at, size) in enumerate((((5.1, 6.0, 0), (2.5, 2.3, 2.4)), ((5.2, 7.2, 0.1), (1.6, 1.7, 1.6)), ((6.0, 5.2, 0.3), (1.8, 1.5, 1.7)),
                                    ((4.2, 4.9, -0.2), (1.9, 1.5, 1.8)), ((5.2, 4.6, 0.8), (1.7, 1.3, 1.6)), ((5.3, 4.8, -1.0), (1.7, 1.4, 1.6)))):
        lump(simple, at, size, LEAVES, seed=i + 20, rough=0.2, fine=2 if i == 0 else 1)


def along(high):
    """Where the middle of the trunk is at this height, and how thick it is there."""
    for (a, thick), (b, thin) in zip(zip(TRUNK, THICK), zip(TRUNK[1:], THICK[1:])):
        if high <= b[1]:
            share = (high - a[1]) / (b[1] - a[1])
            return a[0] + (b[0] - a[0]) * share, a[2] + (b[2] - a[2]) * share, thick + (thin - thick) * share
    raise ValueError(f"the trunk is not {high} metres high")
