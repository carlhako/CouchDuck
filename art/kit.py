"""The building blocks for art/models: boxes, balls, pillows, tubes, bodies, skins and plates, each in one colour of the palette, ground, and signs with a picture.

Measured like the game: metres, X to the right, Y up, Z forward. Everything is placed from the origin of the whole model,
also inside a part. Turns are in degrees around X, Y and Z.
"""
import math

import bmesh
import bpy
from mathutils import Matrix, Vector

import drawing
import palette

# Edges flatter than this are smoothed over, sharper ones stay crisp.
SMOOTH_DEGREES = 35


class Model:
    def __init__(self, name):
        self.name = name
        self.parts = []

    def part(self, name, at=(0, 0, 0)):
        """A piece that can move on its own in the game. `at` is the point it turns around."""
        part = Part(name, at)
        self.parts.append(part)
        return part

    def mirror(self, part, name):
        """The same part on the other side."""
        x, y, z = part.at
        twin = self.part(name, (-x, y, z))
        twin.mesh = part.mesh.copy()
        twin.colour_at = twin.mesh.loops.layers.uv.active
        for corner in twin.mesh.verts:
            corner.co.x = -corner.co.x
        return twin

    @property
    def triangles(self):
        return sum(len(face.verts) - 2 for part in self.parts for face in part.mesh.faces)


class Part:
    def __init__(self, name, at):
        self.name = name
        self.at = at
        self.mesh = bmesh.new()
        self.colour_at = self.mesh.loops.layers.uv.new("palette")
        self.lies = False

    def box(self, at, size, colour, turn=(0, 0, 0), bevel=0.0):
        """`bevel` rounds the edges off by that many metres."""
        if bevel:
            self._paint(self._bevelled(_place(at, turn, size), bevel), colour)
            return
        made = bmesh.ops.create_cube(self.mesh, matrix=_place(at, turn, size))
        self._paint(_faces(made["verts"]), colour)

    def _bevelled(self, place, bevel):
        """Made in a mesh of its own. A bevel throws away the old corners in another order every run, and Blender puts the next shapes
        in the gaps they leave, so their corners would be numbered differently every time."""
        box = bmesh.new()
        bmesh.ops.create_cube(box, matrix=place)
        bmesh.ops.bevel(box, geom=box.edges[:], offset=bevel, segments=1, affect="EDGES", profile=0.5)
        box.verts.index_update()
        corners = [self.mesh.verts.new(corner.co) for corner in box.verts]
        faces = [self.mesh.faces.new([corners[corner.index] for corner in face.verts]) for face in box.faces]
        box.free()
        return faces

    def ball(self, at, size, colour, turn=(0, 0, 0), sides=8, rings=5):
        """`size` is how wide it is each way, so it can be an egg."""
        made = bmesh.ops.create_uvsphere(self.mesh, u_segments=sides, v_segments=rings, radius=0.5, matrix=_place(at, turn, size))
        self._paint(_faces(made["verts"]), colour)

    def pillow(self, at, size, colour, turn=(0, 0, 0), firm=5.0, cuts=4):
        """A stuffed box. `size` is how big it is at its thickest. The firmer it is, the squarer: 2 is a ball, 10 nearly a box."""
        place, steps, corners = _place(at, turn, size), cuts + 1, {}

        def corner(spot):
            """The corner at this spot of the grid. Neighbouring faces share theirs."""
            if spot not in corners:
                point = Vector(each / steps * 2 - 1 for each in spot)
                corners[spot] = self.mesh.verts.new(place @ (point / sum(abs(each) ** firm for each in point) ** (1 / firm) / 2))
            return corners[spot]

        faces = []
        for axis in range(3):
            for end in (0, steps):
                for a in range(steps):
                    for b in range(steps):
                        spots = [[a, b], [a + 1, b], [a + 1, b + 1], [a, b + 1]]
                        faces.append(self.mesh.faces.new([corner((*spot[:axis], end, *spot[axis:])) for spot in spots]))
        self._paint(faces, colour)

    def tube(self, start, end, radius, colour, end_radius=None, sides=8):
        """A rod from one point to another. An `end_radius` of 0 makes it a cone."""
        start, end = Vector(start), Vector(end)
        way = end - start
        turn = way.to_track_quat("Z", "Y").to_matrix().to_4x4()
        made = bmesh.ops.create_cone(self.mesh, cap_ends=True, segments=sides, radius1=radius,
                                     radius2=radius if end_radius is None else end_radius,
                                     depth=way.length, matrix=Matrix.Translation((start + end) / 2) @ turn)
        self._paint(_faces(made["verts"]), colour)

    def body(self, rings, sides=8):
        """A skin around ovals, one after the other along Z. Each ring is (z, y, width, height, colour).
        The colour runs from that ring to the next, the one of the last ring closes the end."""
        loops = []
        for z, y, width, height, _ in rings:
            # Half a step round, so there is a flat side on top and below.
            angles = [2 * math.pi * (i + 0.5) / sides for i in range(sides)]
            loops.append([self.mesh.verts.new((math.cos(a) * width / 2, y + math.sin(a) * height / 2, z)) for a in angles])
        self._skin(loops, [ring[4] for ring in rings])

    def skin(self, outlines, colours, ring=False):
        """A skin from each outline to the next, for shapes the others cannot make. An outline is a list of points, and all have as many.
        `colours` has one for every outline, which runs from there to the next one. The first and the last also close the ends.
        A `ring` has no ends: the last outline goes on to the first, like a picture frame."""
        self._skin([[self.mesh.verts.new(point) for point in outline] for outline in outlines], colours, ring)

    def ground(self, outlines, colour, hole=False):
        """Land or water that you only see from above, so it has no underside. The first outline is the innermost and is filled in,
        the skin runs outwards from there. `colour(row, middle)` picks one for every face, the filled in middle is row 0.
        With a `hole` the middle stays open. Nothing else can be in the same part."""
        self.lies = True
        loops = [[self.mesh.verts.new(point) for point in outline] for outline in outlines]
        faces = [] if hole else [(0, self.mesh.faces.new(loops[0]))]
        for row, (here, there) in enumerate(zip(loops, loops[1:]), 1):
            faces += [(row, self.mesh.faces.new((here[i - 1], here[i], there[i], there[i - 1]))) for i in range(len(here))]
        for row, face in faces:
            self._paint([face], colour(row, face.calc_center_median()))

    def _skin(self, loops, colours, ring=False):
        sides = len(loops[0])
        around = [(i, (i + 1) % sides) for i in range(sides)]
        for colour, here, there in zip(colours, loops, loops[1:] + loops[:1] if ring else loops[1:]):
            self._paint([self.mesh.faces.new((here[a], here[b], there[b], there[a])) for a, b in around], colour)
        if not ring:
            self._paint([self.mesh.faces.new(loops[0][::-1])], colours[0])
            self._paint([self.mesh.faces.new(loops[-1])], colours[-1])

    def lean(self, degrees):
        """Tips over everything the part has so far, around the X of the whole model. Lets you make a thing upright and tilt it at the end."""
        bmesh.ops.rotate(self.mesh, verts=self.mesh.verts, cent=(0, 0, 0), matrix=Matrix.Rotation(math.radians(degrees), 3, "X"))

    def plate(self, outline, thickness, colour):
        """A flat shape, given by the points around its edge, for wings and tails. The points must lie in one plane."""
        points = [Vector(point) for point in outline]
        middle = sum(points, Vector()) / len(points)
        across = sum(((a - middle).cross(b - middle) for a, b in zip(points, points[1:] + points[:1])), Vector())
        half = across.normalized() * thickness / 2
        top = [self.mesh.verts.new(point + half) for point in points]
        under = [self.mesh.verts.new(point - half) for point in points]
        faces = [self.mesh.faces.new(top), self.mesh.faces.new(under[::-1])]
        for i in range(len(points)):
            j = (i + 1) % len(points)
            faces.append(self.mesh.faces.new((top[j], top[i], under[i], under[j])))
        self._paint(faces, colour)

    def sign(self, at, right, up, back, layers, stuck=False):
        """A flat plate with a picture on it, all in one surface. `at` is the middle of the picture, `right` and `up` are its directions,
        and `back` is the middle of the other side of the plate. The layers are in millimetres, see drawing.py. The first is the whole plate.
        One that is `stuck` to something needs no back, which saves a lot of triangles."""
        at, right, up = Vector(at), Vector(right).normalized() / 1000, Vector(up).normalized() / 1000
        points, triangles = drawing.cut(layers)
        front = [self.mesh.verts.new(at + right * x + up * y) for x, y in points]
        behind = [self.mesh.verts.new(corner.co + Vector(back) - at) for corner in front]
        sides = {side for _, (a, b, c) in triangles for side in ((a, b), (b, c), (c, a))}
        for colour, triangle in triangles:
            self._paint([self.mesh.faces.new([front[i] for i in triangle])], colour)
        plain = [] if stuck else [self.mesh.faces.new([behind[i] for i in reversed(triangle)]) for _, triangle in triangles]
        # A side that only one triangle has is on the edge of the plate.
        plain += [self.mesh.faces.new((front[b], front[a], behind[a], behind[b])) for a, b in sorted(sides) if (b, a) not in sides]
        bmesh.ops.delete(self.mesh, geom=[corner for corner in behind if not corner.link_faces], context="VERTS")
        self._paint(plain, layers[0][0])

    def _paint(self, faces, colour):
        spot = palette.uv(colour)
        for face in faces:
            for corner in face.loops:
                corner[self.colour_at].uv = spot

    def to_object(self, material):
        """Turns it into a Blender object, facing the way Blender likes to look at things."""
        mesh = self.mesh.copy()
        for corner in mesh.verts:
            corner.co = to_blender(corner.co - Vector(self.at))
        # Also puts right what mirroring and switching axes turned inside out.
        face_outwards(mesh, to_blender((0, 1, 0)) if self.lies else None)
        mesh = _in_order(mesh)
        for face in mesh.faces:
            face.smooth = True
        for edge in mesh.edges:
            edge.smooth = edge.calc_face_angle(math.pi) < math.radians(SMOOTH_DEGREES)
        data = bpy.data.meshes.new(self.name)
        mesh.to_mesh(data)
        mesh.free()
        data.materials.append(material)
        made = bpy.data.objects.new(self.name, data)
        made.location = to_blender(self.at)
        return made


def face_outwards(mesh, up=None):
    """Turns every shape right side out. Blender's own way makes the faces of a shape agree, but on thin shapes it can pick the inside.
    Ground has no inside. All of it faces `up`."""
    if up:
        mesh.normal_update()
        for face in mesh.faces:
            if face.normal.dot(up) < 0:
                face.normal_flip()
        return
    bmesh.ops.recalc_face_normals(mesh, faces=mesh.faces)
    seen = set()
    for first in mesh.faces:
        if first in seen:
            continue
        seen.add(first)
        shape = [first]
        # Grows while it runs, until it holds every face that hangs together with the first.
        for face in shape:
            for near in (near for edge in face.edges for near in edge.link_faces):
                if near not in seen:
                    seen.add(near)
                    shape.append(near)
        # The volume comes out negative when the faces look inwards.
        start = first.verts[0].co.copy()
        volume = 0
        for face in shape:
            a, *rest = [vert.co - start for vert in face.verts]
            volume += sum(a.dot(b.cross(c)) for b, c in zip(rest, rest[1:]))
        if volume < 0:
            for face in shape:
                face.normal_flip()


def to_blender(point):
    """Blender has Z up and looks at the front of things along Y. The game is a mirror image of that."""
    x, y, z = point
    return Vector((-x, -z, y))


def _place(at, turn, size):
    angles = [math.radians(degrees) for degrees in turn]
    # The same order as Quaternion.Euler in Unity: Z first, then X, then Y.
    turned = Matrix.Rotation(angles[1], 4, "Y") @ Matrix.Rotation(angles[0], 4, "X") @ Matrix.Rotation(angles[2], 4, "Z")
    return Matrix.Translation(at) @ turned @ Matrix.Diagonal((*size, 1))


def _faces(verts):
    # A dict and not a set, which would give another order every time.
    return list(dict.fromkeys(face for vert in verts for face in vert.link_faces))


def _in_order(mesh):
    """Blender makes balls and tubes with their faces in another order every run. Sorted, the same script gives the same file."""
    mesh.verts.index_update()
    colour_at = mesh.loops.layers.uv.active
    faces = []
    for face in mesh.faces:
        around = [vert.index for vert in face.verts]
        first = around.index(min(around))
        faces.append((around[first:] + around[:first], tuple(face.loops[0][colour_at].uv)))

    tidy = bmesh.new()
    spots = tidy.loops.layers.uv.new("palette")
    verts = [tidy.verts.new(vert.co) for vert in mesh.verts]
    for around, spot in sorted(faces):
        for corner in tidy.faces.new([verts[i] for i in around]).loops:
            corner[spots].uv = spot
    mesh.free()
    return tidy
