"""Building blocks for what grows: lumps of leaves, bent branches, the skirts of a pine, and grass. They add to a part from kit.py.

Everything is a little crooked, but always in the same way, so the same script gives the same model.
"""
import math

import bmesh
from mathutils import Vector

from kit import _faces, _place


def lump(part, at, size, colours, seed=0, rough=0.13, fine=2, turn=(0, 0, 0)):
    """A dented ball, for leaves or a rock. `colours` is one, or three: for what faces up, sideways and down.
    `fine` 1 has 20 triangles, 2 has 80."""
    made = bmesh.ops.create_icosphere(part.mesh, subdivisions=fine, radius=1)
    place = _place(at, turn, size)
    for corner in made["verts"]:
        way = corner.co.normalized()
        corner.co = place @ (way * (1 + rough * _dent(way, seed)) / 2)
    colours = (colours,) * 3 if isinstance(colours, str) else colours
    for face in _faces(made["verts"]):
        # Seen from its own middle, that is surer than the normal, which can still point inwards.
        way = face.calc_center_median() - Vector(at)
        face.normal_update()
        up = face.normal.y if face.normal.dot(way) > 0 else -face.normal.y
        part._paint([face], colours[0] if up > 0.45 else colours[1] if up > -0.35 else colours[2])


def branch(part, points, thick, colour, sides=6):
    """A bent rod through these points. `thick` is how far it reaches from the middle at each of them. 0 makes a tip."""
    points = [Vector(point) for point in points]
    ways = [(after - before).normalized() for before, after in zip(points[:1] + points[:-1], points[1:] + points[-1:])]
    across = ways[0].orthogonal().normalized()
    outlines = []
    for point, way, reach in zip(points, ways, thick):
        # Carried along from one ring to the next, so the rod is not wrung out.
        across = (across - way * across.dot(way)).normalized()
        other = way.cross(across)
        reach = max(reach, 0.004)
        turns = [2 * math.pi * i / sides for i in range(sides)]
        outlines.append([point + (across * math.cos(turn) + other * math.sin(turn)) * reach for turn in turns])
    part.skin(outlines, [colour] * len(outlines))


def skirt(part, at, low, high, reach, points, colours, seed=0):
    """One layer of a pine: a cone with a ragged edge that hangs down. `at` is the middle, `low` and `high` are heights.
    `colours` is for the top and for below."""
    x, z = at
    tips, inner = [], []
    for i in range(points * 2):
        turn = 2 * math.pi * (i + seed * 0.37) / (points * 2)
        # Every other one is a notch between two branches.
        far = reach * ((1 + 0.12 * math.sin(i * 2.3 + seed * 1.7)) if i % 2 else 0.72)
        drop = 0 if i % 2 else (high - low) * 0.16
        tips.append((x + math.cos(turn) * far, low + drop, z + math.sin(turn) * far))
        inner.append((x + math.cos(turn) * reach * 0.12, high, z + math.sin(turn) * reach * 0.12))
    core = [(x + (tx - x) * 0.25, low + (high - low) * 0.3, z + (tz - z) * 0.25) for tx, _, tz in tips]
    part.skin([core, tips, inner], [colours[1], colours[0], colours[0]])


def blade(part, foot, tip, wide, colours, bend=0.25):
    """A leaf of grass or reed from the ground to its tip: a flat spike with a ridge, 9 triangles. `colours` is for the lower half and the upper.
    `bend` is how much it bows over, 0 is straight, and then it is only 3 triangles, in the first colour."""
    foot, tip = Vector(foot), Vector(tip)
    lean = Vector((tip.x - foot.x, 0, tip.z - foot.z))
    out = lean.normalized() if lean.length > 0.001 else Vector((0, 0, 1))
    side = Vector((out.z, 0, -out.x))

    def ring(at, share):
        # The ridge is on the upper side, where it catches the light.
        return [part.mesh.verts.new(at + way * wide * share) for way in (side * 0.5, side * -0.5, out * -0.35)]

    low, end = ring(foot, 1), part.mesh.verts.new(tip)
    around = ((0, 1), (1, 2), (2, 0))
    if bend:
        high = ring(foot.lerp(tip, 0.55) + (Vector((0, 1, 0)) - out * 0.6) * (tip - foot).length * bend * 0.5, 0.8)
        part._paint([part.mesh.faces.new((low[a], low[b], high[b], high[a])) for a, b in around], colours[0])
        low = high
    part._paint([part.mesh.faces.new((low[a], low[b], end)) for a, b in around], colours[1 if bend else 0])


def tuft(part, at, blades, reach, high, wide, colours, seed=0, bend=0.25):
    """Blades that grow out of one spot and lean outwards. `reach` is how far the tips get from the middle, `high` how tall the tallest is.
    `colours` has pairs for blade(), which take turns."""
    x, y, z = at
    for i in range(blades):
        # The golden angle, so no two blades stand behind each other.
        turn, share = i * 2.4 + seed * 1.7, ((i * 0.618 + seed * 0.31) % 1)
        way_x, way_z = math.cos(turn), math.sin(turn)
        far = reach * (0.35 + 0.65 * share)
        tall = high * (1 - 0.5 * share * share) * (0.86 + 0.14 * math.sin(i * 5.1 + seed))
        # The feet go a bit into the ground, which is not flat everywhere.
        blade(part, (x + way_x * far * 0.2, y - 0.05, z + way_z * far * 0.2), (x + way_x * far, y + tall, z + way_z * far), wide * (0.8 + 0.2 * math.cos(i * 3.3)),
              colours[i % len(colours)], bend)


def spire(part, at, reach, high, colour, sides=5, turn=0.0):
    """A pine from so far away that it is only a cone, without a bottom. `at` is the middle of its foot."""
    x, y, z = at
    turns = [turn + 2 * math.pi * i / sides for i in range(sides)]
    foot, tip = [part.mesh.verts.new((x + math.cos(t) * reach, y, z + math.sin(t) * reach)) for t in turns], part.mesh.verts.new((x, y + high, z))
    part._paint([part.mesh.faces.new((foot[i - 1], foot[i], tip)) for i in range(sides)], colour)


def _dent(way, seed):
    """Something between -1 and 1 that changes smoothly over the ball."""
    a, b, c = seed * 1.31 + 0.4, seed * 2.17 + 1.9, seed * 0.73 + 3.1
    return (math.sin(way.x * 4.1 + a) * math.cos(way.y * 3.3 + b) + math.sin(way.z * 4.7 + c) * math.cos(way.x * 2.9 + a)
            + 0.6 * math.sin(way.y * 7.3 + way.z * 6.1 + b)) / 2.6
