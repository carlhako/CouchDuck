"""Lily pads that float on the lake, some with a flower. The origin is the surface of the water. Every part is a group of its own."""
import math

from plants import blade

KIND = "scenery"

# Where the pads of a group lie, how big they are, and which way their notch points.
GROUPS = (
    ((0, 0, 0.24, 20), (0.46, 0.1, 0.2, 140), (0.12, 0.44, 0.21, 250), (-0.36, 0.28, 0.15, 80), (-0.34, -0.26, 0.19, 310), (0.24, -0.38, 0.14, 200)),
    ((0, 0, 0.21, 100), (-0.42, 0.08, 0.17, 10), (0.2, -0.37, 0.19, 230), (0.38, 0.12, 0.13, 330)),
)
LOW, THICK = 0.012, 0.012


def build(model):
    for i, pads in enumerate(GROUPS):
        middle = i * 1.6
        group = model.part(f"Pads {i + 1}", at=(middle, 0, 0))
        for j, (x, z, reach, notch) in enumerate(pads):
            pad(group, middle + x, z, reach, notch, "lily" if j % 3 else "reed", 11)
        x, z = pads[1][0] * 0.52, pads[2][1] * 0.45
        flower(group, middle + x, z, "pink" if i else "white")

    # Bigger and with fewer corners, for far away.
    simple = model.part("Simple", at=(3.4, 0, 0))
    for j, (x, z, reach, notch) in enumerate(((0, 0, 0.4, 0), (0.85, 0.2, 0.33, 100), (-0.7, 0.35, 0.36, 220), (0.15, -0.8, 0.3, 300))):
        pad(simple, 3.4 + x, z, reach, notch, "lily" if j % 3 else "reed", 6)


def pad(part, x, z, reach, notch, colour, points):
    """A round leaf with a slice cut out."""
    y = LOW + THICK / 2
    edge = [(x, y, z)]
    for i in range(points):
        turn = math.radians(notch + 16 + 328 * i / (points - 1))
        edge.append((x + math.cos(turn) * reach, y, z + math.sin(turn) * reach))
    part.plate(edge, THICK, colour)


def flower(part, x, z, petal):
    for ring, (many, reach, high) in enumerate(((7, 0.11, 0.055), (6, 0.07, 0.095))):
        for i in range(many):
            turn = 2 * math.pi * (i + ring * 0.5) / many
            way_x, way_z = math.cos(turn), math.sin(turn)
            blade(part, (x + way_x * 0.012, 0.005, z + way_z * 0.012), (x + way_x * reach, high, z + way_z * reach), 0.05, (petal, petal), bend=0.3)
    part.ball((x, 0.05, z), (0.045, 0.05, 0.045), "yellow", sides=6, rings=3)
