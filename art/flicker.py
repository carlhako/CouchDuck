"""Finds places where two colours lie in the same spot. There the graphics card cannot decide which is in front, and it flickers."""
from mathutils import Vector

import palette
from kit import face_outwards

# Metres. Surfaces closer together than this can flicker, and an overlap smaller than this many square metres nobody sees.
CLOSE = 0.0015
SMALLEST = 0.000004


def find(parts):
    """One line of text for every two colours that lie on top of each other, facing the same way."""
    names = {tuple(round(each, 4) for each in palette.uv(name)): name for name in palette.COLOURS}
    faces = []
    for part in parts:
        face_outwards(part.mesh, Vector((0, 1, 0)) if part.lies else None)
        for face in part.mesh.faces:
            colour = names[tuple(round(each, 4) for each in face.loops[0][part.colour_at].uv)]
            faces.append((face.normal.copy(), face.calc_center_median(), colour, [vert.co.copy() for vert in face.verts]))

    found = {}
    for i, (normal, middle, colour, outline) in enumerate(faces):
        for other_normal, other_middle, other_colour, other_outline in faces[i + 1:]:
            if colour == other_colour or normal.dot(other_normal) < 0.9998 or abs(normal.dot(other_middle - middle)) > CLOSE:
                continue
            size, at = _overlap(normal, outline, other_outline)
            if size > SMALLEST:
                key = (tuple(sorted((colour, other_colour))), tuple(round(each, 2) for each in at))
                found[key] = max(size, found.get(key, 0))
    return [f"{a} and {b} at {at}, {size * 1e6:.0f} mm2" for ((a, b), at), size in sorted(found.items())]


def _overlap(normal, outline, other):
    """How big the shared piece of two flat shapes is, and where."""
    right = normal.orthogonal().normalized()
    up = normal.cross(right)
    flat = [[Vector((point.dot(right), point.dot(up))) for point in shape] for shape in (outline, other)]
    shape, edge = (each if _area(each) > 0 else each[::-1] for each in flat)
    for a, b in zip(edge, edge[1:] + edge[:1]):
        # Cuts off what is outside this edge.
        sides = [(b - a).cross(point - a) for point in shape]
        kept = []
        for j, point in enumerate(shape):
            before, here, there = shape[j - 1], sides[j], sides[j - 1]
            if (here >= 0) != (there >= 0):
                kept.append(before + (point - before) * (there / (there - here)))
            if here >= 0:
                kept.append(point)
        shape = kept
        if len(shape) < 3:
            return 0, None
    middle = sum(shape, Vector((0, 0))) / len(shape)
    return _area(shape), right * middle.x + up * middle.y + normal * normal.dot(outline[0])


def _area(shape):
    return sum(a.cross(b) for a, b in zip(shape, shape[1:] + shape[:1])) / 2
