"""What is left of old trees: a fallen trunk with mushrooms on it, a stump, and driftwood for the beach. Every part is one of its own."""
from plants import branch, lump

KIND = "scenery"


def build(model):
    log = model.part("Log", at=(0, 0, 0))
    branch(log, [(-1.25, 0.17, 0.05), (-0.5, 0.2, 0), (0.5, 0.19, 0.03), (1.2, 0.15, -0.04)], [0.25, 0.23, 0.215, 0.19], "bark", sides=9)
    # The sawn ends, a bit further out than the bark.
    log.tube((-1.2, 0.17, 0.047), (-1.262, 0.17, 0.052), 0.19, "straw", sides=9)
    log.tube((1.15, 0.153, -0.035), (1.212, 0.149, -0.041), 0.145, "straw", sides=9)
    branch(log, [(0.35, 0.3, 0.02), (0.5, 0.52, 0.12), (0.72, 0.66, 0.16)], [0.075, 0.05, 0.03], "bark", sides=6)
    for x, size in ((-0.75, 0.75), (-0.2, 0.5)):
        lump(log, (x, 0.36, -0.03), (size, 0.17, 0.33), ("moss", "moss", "moss"), seed=int(size * 20), rough=0.2, fine=1)
    for x, z, size in ((-0.95, -0.17, 1), (-0.84, -0.2, 0.7), (0.05, -0.19, 0.85), (0.14, -0.16, 0.6)):
        log.tube((x, 0.24, z), (x, 0.29 + 0.07 * size, z - 0.05), 0.014 * size, "bone", sides=5)
        log.tube((x, 0.28 + 0.07 * size, z - 0.05), (x, 0.28 + 0.13 * size, z - 0.055), 0.055 * size, "orange", end_radius=0.012, sides=7)

    stump = model.part("Stump", at=(2.4, 0, 0))
    branch(stump, [(2.4, -0.15, 0), (2.4, 0.06, 0), (2.41, 0.24, 0.01), (2.42, 0.44, 0.01)], [0.46, 0.34, 0.26, 0.25], "bark", sides=9)
    stump.tube((2.42, 0.4, 0.01), (2.42, 0.452, 0.01), 0.215, "straw", sides=9)
    stump.tube((2.42, 0.44, 0.01), (2.42, 0.458, 0.01), 0.11, "oak", sides=9)
    for x, z in ((0.3, 0.16), (-0.28, 0.2), (-0.1, -0.34)):
        branch(stump, [(2.4 + x * 0.6, 0.14, z * 0.6), (2.4 + x * 1.3, 0.03, z * 1.3), (2.4 + x * 2, -0.08, z * 2)], [0.1, 0.07, 0.02], "bark", sides=5)

    drift = model.part("Driftwood", at=(4.4, 0, 0))
    branch(drift, [(3.6, 0.03, 0), (4.1, 0.1, 0.09), (4.7, 0.09, 0.0), (5.25, 0.2, 0.1)], [0.05, 0.085, 0.075, 0.015], "driftwood", sides=6)
    branch(drift, [(4.55, 0.1, 0.02), (4.85, 0.24, -0.2), (4.95, 0.42, -0.27)], [0.05, 0.034, 0.008], "driftwood", sides=5)
    branch(drift, [(4.0, 0.08, 0.07), (3.86, 0.2, 0.3)], [0.045, 0.01], "driftwood", sides=5)
