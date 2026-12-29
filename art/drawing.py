"""Flat pictures for Part.sign in kit.py. Shapes lie on top of each other like paper, but only what you can see is kept,
so all colours end up in one flat surface and nothing can flicker."""
import math

from mathutils import Vector
from mathutils.geometry import delaunay_2d_cdt


def oval(x, y, width, height, steps=24):
    angles = [2 * math.pi * i / steps for i in range(steps)]
    return [(x + math.cos(angle) * width / 2, y + math.sin(angle) * height / 2) for angle in angles]


def rounded(x, y, width, height, radius, steps=4):
    """A rectangle with round corners."""
    points = []
    for corner, (right, up) in enumerate(((1, 1), (-1, 1), (-1, -1), (1, -1))):
        for i in range(steps + 1):
            angle = math.radians(90 * (corner + i / steps))
            points.append((x + right * (width / 2 - radius) + math.cos(angle) * radius, y + up * (height / 2 - radius) + math.sin(angle) * radius))
    return points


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


def melt(shapes, fine):
    """Melts shapes that overlap into one, which takes far fewer triangles. Leaves out points that change the edge by less than `fine`.
    Gives the outlines, and then the outlines of the holes in them."""
    points, triangles = cut([("any", shape) for shape in shapes])
    sides = {side for _, (a, b, c) in triangles for side in ((a, b), (b, c), (c, a))}
    ahead = {}
    for a, b in sorted(side for side in sides if side[::-1] not in sides):
        ahead.setdefault(a, []).append(b)
    solid, holes = [], []
    while ahead:
        start = here = min(ahead)
        loop = []
        while not loop or here != start:
            loop.append(here)
            there = ahead[here].pop()
            if not ahead[here]:
                del ahead[here]
            here = there
        # The shape is always on the left, so its holes go round clockwise.
        edge = [points[i] for i in loop]
        area = sum(a.cross(b) for a, b in zip(edge, edge[1:] + edge[:1]))
        far = max(range(len(edge)), key=lambda i: (edge[i] - edge[0]).length)
        smooth = _straighten(edge[: far + 1], fine)[:-1] + _straighten(edge[far:] + edge[:1], fine)[:-1]
        if len(smooth) > 2:
            (solid if area > 0 else holes).append([tuple(point) for point in smooth])
    return solid, holes


def _straighten(line, fine):
    """Keeps only the points a line cannot do without."""
    first, last = line[0], line[-1]
    way = last - first

    def off(point):
        return abs(way.normalized().cross(point - first)) if way.length else (point - first).length

    worst = max(range(1, len(line) - 1), key=lambda i: off(line[i]), default=None)
    if worst is None or off(line[worst]) < fine:
        return [first, last]
    return _straighten(line[: worst + 1], fine)[:-1] + _straighten(line[worst:], fine)
