"""Reeds with cattails, for the edge of the water, and simple ones for across the lake. Every part is a plant of its own."""
import math

from plants import blade, tuft

KIND = "scenery"

GREENS = (("moss", "reed"), ("reed", "grass"), ("moss", "olive"), ("reed", "straw"))


def build(model):
    for i, (leaves, stems, high) in enumerate(((13, 5, 1.75), (10, 3, 1.45))):
        x = i * 1.6
        clump = model.part(f"Reeds {i + 1}", at=(x, 0, 0))
        tuft(clump, (x, 0, 0), leaves, 0.42, high * 0.86, 0.045, GREENS, seed=i, bend=0.16)
        for j in range(stems):
            turn, far = j * 2.4 + i, 0.07 + 0.05 * j
            foot = (x + math.cos(turn) * far, -0.05, math.sin(turn) * far)
            cattail(clump, foot, (x + math.cos(turn) * far * 2.1, high * (1 - 0.09 * j), math.sin(turn) * far * 2.1), 0.024)

    simple = model.part("Simple", at=(3.4, 0, 0))
    tuft(simple, (3.4, 0, 0), 9, 0.7, 1.5, 0.15, (("reed",), ("moss",), ("olive",)), seed=4, bend=0)
    for x, z, high in ((0.12, 0.1, 1.6), (-0.2, 0.05, 1.4), (0.05, -0.25, 1.5)):
        blade(simple, (3.4 + x * 0.5, 0, z * 0.5), (3.4 + x, high, z), 0.05, ("reed", "reed"), bend=0)
        simple.tube((3.4 + x * 0.9, high * 0.78, z * 0.9), (3.4 + x, high, z), 0.05, "walnut", sides=4)


def cattail(part, foot, tip, thick):
    """A stem with the brown sausage near its end."""
    def at(share):
        return tuple(a + (b - a) * share for a, b in zip(foot, tip))
    part.tube(foot, at(0.82), 0.009, "reed", sides=3)
    part.tube(at(0.79), at(0.94), thick, "walnut", sides=6)
    part.tube(at(0.935), tip, 0.007, "straw", end_radius=0.002, sides=3)
