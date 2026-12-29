"""Rocks, with moss on top. Every part is one of its own, and stands a bit in the ground."""
from plants import lump

KIND = "scenery"


def build(model):
    lump(model.part("Rock 1", at=(0, 0, 0)), (0, 0.16, 0), (0.95, 0.62, 0.72), ("grey", "grey", "steel"), seed=3, rough=0.3)

    two = model.part("Rock 2", at=(1.5, 0, 0))
    lump(two, (1.5, 0.24, 0), (0.75, 0.85, 0.66), ("moss", "grey", "steel"), seed=8, rough=0.28)
    lump(two, (1.98, 0.08, 0.2), (0.46, 0.34, 0.4), ("grey", "driftwood", "steel"), seed=5, rough=0.3)

    three = model.part("Rock 3", at=(3.2, 0, 0))
    for j, (x, z, size) in enumerate(((0, 0, 0.34), (0.3, 0.12, 0.24), (-0.12, 0.29, 0.2), (0.2, -0.24, 0.17))):
        lump(three, (3.2 + x, size * 0.2, z), (size * 1.2, size * 0.8, size), ("silver" if j % 2 else "grey", "grey", "steel"), seed=j + 11, rough=0.28)

    lump(model.part("Simple", at=(4.7, 0, 0)), (4.7, 0.2, 0), (1.1, 0.8, 0.9), ("grey", "grey", "steel"), seed=14, rough=0.3, fine=1)
