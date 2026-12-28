"""Flat pictures for Part.sign in kit.py. Shapes lie on top of each other like paper, but only what you can see is kept,
so all colours end up in one flat surface and nothing can flicker."""
import math

from mathutils import Vector
from mathutils.geometry import delaunay_2d_cdt


def oval(x, y, width, height, steps=24):
    angles = [2 * math.pi * i / steps for i in range(steps)]
    return [(x + math.cos(angle) * width / 2, y + math.sin(angle) * height / 2) for angle in angles]


def bar(length, width, degrees):
    """A straight bar through the middle of the picture."""
    angle = math.radians(degrees)
    along, across = Vector((math.cos(angle), math.sin(angle))) * length / 2, Vector((-math.sin(angle), math.cos(angle))) * width / 2
    return [tuple(point) for point in (along + across, across - along, -along - across, along - across)]


def cut(layers):
    """Cuts a picture into triangles. Each layer is (colour, points around the edge), and the later ones cover the earlier ones.
    The colour None cuts a hole.
    Gives the points, and (colour, three point numbers) for every triangle."""
    points, outlines = [], []
    for _, outline in layers:
        outlines.append(list(range(len(points), len(points) + len(outline))))
        # Blender only fills outlines that go round anticlockwise.
        clockwise = sum(a * d - b * c for (a, b), (c, d) in zip(outline, outline[1:] + outline[:1])) < 0
        points += [Vector(point) for point in (outline[::-1] if clockwise else outline)]
    corners, _, triangles, _, _, covering = delaunay_2d_cdt(points, [], outlines, 1, 1e-4)
    seen = [(layers[max(under)][0], triangle) for triangle, under in zip(triangles, covering) if under]
    return corners, [(colour, triangle) for colour, triangle in seen if colour]
