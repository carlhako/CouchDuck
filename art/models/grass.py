"""Grass: tufts for close by, short ones for around the couch, simple ones for further away, and a few flowers. Every part is a plant of its own."""
from plants import blade, tuft

KIND = "scenery"

GREENS = (("moss", "grass"), ("reed", "grass"), ("moss", "reed"), ("meadow", "grass"), ("reed", "olive"))


def build(model):
    # Next to each other in the picture. In the game each one starts at its own foot.
    for i, (blades, reach, high) in enumerate(((13, 0.24, 0.36), (11, 0.2, 0.44), (15, 0.27, 0.29))):
        tuft(model.part(f"Tuft {i + 1}", at=(i * 0.7, 0, 0)), (i * 0.7, 0, 0), blades, reach, high, 0.034, GREENS, seed=i)
    for i, (blades, reach, high) in enumerate(((9, 0.15, 0.13), (8, 0.13, 0.17))):
        tuft(model.part(f"Short {i + 1}", at=(i * 0.7, 0, 0.7)), (i * 0.7, 0, 0.7), blades, reach, high, 0.024, GREENS, seed=i + 3)
    # Wide blades, thin ones would flicker that far away.
    for i in range(2):
        tuft(model.part(f"Simple {i + 1}", at=(i * 1.1, 0, 1.6)), (i * 1.1, 0, 1.6), 8, 0.42, 0.42, 0.12, (("reed",), ("meadow",), ("grass",)), seed=i + 5, bend=0)

    for i, (petal, heart) in enumerate((("white", "yellow"), ("yellow", "orange"), ("purple", "yellow"))):
        x, z = 1.5 + i * 0.5, 0.7
        flower = model.part(f"Flower {i + 1}", at=(x, 0, z))
        tuft(flower, (x, 0, z), 5, 0.13, 0.14, 0.03, GREENS, seed=i + 8)
        for j, (dx, dz, high) in enumerate(((0.02, 0.05, 0.31), (-0.09, -0.03, 0.24), (0.1, -0.06, 0.2))):
            bloom(flower, (x + dx, high, z + dz), (x + dx * 0.4, -0.03, z + dz * 0.4), petal, heart)


def bloom(part, at, foot, petal, heart):
    x, y, z = at
    part.tube(foot, at, 0.005, "reed", sides=3)
    part.tube((x, y - 0.012, z), (x, y + 0.006, z), 0.012, petal, end_radius=0.038, sides=6)
    part.tube((x, y + 0.004, z), (x, y + 0.02, z), 0.016, heart, end_radius=0.008, sides=5)
