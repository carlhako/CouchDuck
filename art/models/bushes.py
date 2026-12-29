"""Bushes: a round one, a wide one with berries, and a simple one for far away. Every part is a plant of its own."""
import math

from plants import branch, lump

KIND = "scenery"

LEAVES = ("reed", "leaf", "pine")


def build(model):
    # Lumps of leaves: x, height of the middle, z, size.
    round_one = ((0, 0.52, 0, 1.0), (0.42, 0.36, 0.16, 0.68), (-0.4, 0.38, 0.2, 0.72), (0.05, 0.34, -0.42, 0.7), (-0.1, 0.3, 0.45, 0.6))
    wide_one = ((0, 0.4, 0, 0.8), (0.55, 0.34, 0.1, 0.72), (-0.55, 0.32, -0.05, 0.7), (0.95, 0.22, 0.05, 0.5), (-0.25, 0.28, 0.42, 0.55), (0.3, 0.27, -0.4, 0.56))
    for i, lumps in enumerate((round_one, wide_one)):
        middle = i * 2.4
        bush = model.part(f"Bush {i + 1}", at=(middle, 0, 0))
        for j, (x, y, z, size) in enumerate(lumps):
            lump(bush, (middle + x, y, z), (size, size * 0.86, size), LEAVES, seed=i * 7 + j, rough=0.2)
        # Twigs that stick out, so it is not just a pile of balls.
        for j in range(5):
            turn = j * 2.4 + i
            x, z = math.cos(turn), math.sin(turn)
            branch(bush, [(middle + x * 0.2, 0.4, z * 0.2), (middle + x * 0.62, 0.72 + 0.05 * (j % 3), z * 0.5)], [0.014, 0.004], "bark", sides=3)
    berries(model.parts[-1], wide_one[:3], 2.4)

    simple = model.part("Simple", at=(5, 0, 0))
    for j, (x, y, z, size) in enumerate(((0, 0.48, 0, 1.15), (0.6, 0.32, 0.15, 0.85), (-0.5, 0.34, -0.1, 0.9))):
        lump(simple, (5 + x, y, z), (size, size * 0.86, size), LEAVES, seed=j + 20, rough=0.2, fine=1)


def berries(part, lumps, middle):
    for j, (x, y, z, size) in enumerate(lumps):
        for i in range(7):
            turn, up = i * 2.4 + j, 0.05 + 0.13 * i
            flat = math.sqrt(1 - up * up) * size * 0.47
            part.ball((middle + x + math.cos(turn) * flat, y + up * size * 0.42, z + math.sin(turn) * flat), (0.055, 0.055, 0.055), "red", sides=5, rings=3)
