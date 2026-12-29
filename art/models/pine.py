"""A tall, dark pine of ragged skirts, one above the other."""
from plants import branch, skirt

KIND = "scenery"


def build(model):
    tree = model.part("Tree")
    branch(tree, [(0, -0.4, 0), (0, 0.1, 0), (0, 0.8, 0), (0.05, 5, 0), (0.05, 9.3, 0)], [0.5, 0.36, 0.26, 0.15, 0.03], "bark", sides=8)
    # Dead twigs under the lowest skirt.
    for i, (x, z) in enumerate(((0.9, 0.2), (-0.6, 0.6), (-0.2, -0.9))):
        branch(tree, [(0, 1.1 + i * 0.12, 0), (x, 1.0 + i * 0.12, z)], [0.05, 0.015], "bark", sides=4)
    layers = 9
    for i in range(layers):
        share = i / (layers - 1)
        low = 1.25 + 7.2 * share ** 0.95
        reach = 2.35 * (1 - share) ** 0.85 + 0.42
        # Not quite in the middle, or it looks like a toy.
        at = 0.05 + 0.09 * (i % 3 - 1), 0.08 * ((i + 1) % 3 - 1)
        skirt(tree, at, low, low + 1.75 - 0.45 * share, reach, 11 - i // 2, ("leaf" if i % 2 else "pine", "pine dark"), seed=i)

    simple = model.part("Simple", at=(6, 0, 0))
    branch(simple, [(6, -0.6, 0), (6, 3, 0)], [0.32, 0.22], "bark", sides=5)
    for i in range(4):
        low = 1.25 + 1.95 * i
        skirt(simple, (6, 0), low, low + 2.7, 2.5 - 0.56 * i, 6, ("leaf" if i % 2 else "pine", "pine dark"), seed=i)
