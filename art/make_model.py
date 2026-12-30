"""Builds one model from art/models, saves it for Unity and takes a picture of it. Run it with tools/model.ps1.

A model script has a KIND, which sets how many triangles it may have, and a build(model) that adds the parts.
"""
import datetime
import importlib
import math
import sys
import zlib
from pathlib import Path
from types import SimpleNamespace

ART = Path(__file__).resolve().parent
sys.path.insert(0, str(ART))
# Keeps Blender from leaving __pycache__ folders behind.
sys.dont_write_bytecode = True

import bpy  # noqa: E402
from mathutils import Euler, Vector  # noqa: E402

import flicker  # noqa: E402
import palette  # noqa: E402
from kit import Model  # noqa: E402

MODELS = ART.parent / "Assets/CouchDuck/Models"
PICTURES = ART.parent / "tools/out"
# Triangles per model. ModelTests.cs reads this line too.
LIMITS = {"duck": 800, "swarm bird": 160, "boss": 5000, "critter": 1400, "gun": 4000, "couch": 5000, "tv": 5000, "prop": 1500, "scenery": 3000, "land": 6000, "far view": 12000}
# How each one in the picture is turned. Top row: from the front at an angle, the side, the front.
# Bottom row: from behind at an angle, above, and below, which is how you see a duck from the couch.
VIEWS = ((18, 0, -40), (0, 0, -90), (0, 0, 0), (18, 0, 140), (90, 0, 0), (-90, 0, 0))
COLUMNS = 3


def material():
    made = bpy.data.materials.new("Palette")
    made.use_nodes = True
    nodes, links = made.node_tree.nodes, made.node_tree.links
    shader = next(node for node in nodes if node.type == "BSDF_PRINCIPLED")
    shader.inputs["Roughness"].default_value = 0.9
    picture = nodes.new("ShaderNodeTexImage")
    picture.image = bpy.data.images.load(str(palette.OUT))
    picture.interpolation = "Closest"
    links.new(picture.outputs["Color"], shader.inputs["Base Color"])
    return made


def export(name):
    from io_scene_fbx import export_fbx_bin as exporter, fbx_utils
    # Always the same moment and ids, so an unchanged model gives exactly the same file. Python's own hash differs every run.
    fbx_utils.hash = lambda key: zlib.crc32(repr(key).encode())
    moment = datetime.datetime(2026, 1, 1)
    exporter.datetime = SimpleNamespace(datetime=SimpleNamespace(now=lambda: moment))
    # Only the name of the palette. Otherwise the file tells where on this computer it was made, and is different in every folder.
    exporter._gen_vid_path = lambda picture, scene: (Path(picture.filepath).name,) * 2
    file = MODELS / f"{name}.fbx"
    bpy.ops.export_scene.fbx(filepath=str(file), object_types={"MESH"}, apply_scale_options="FBX_SCALE_ALL",
                             axis_forward="-Z", axis_up="Y", bake_space_transform=True, mesh_smooth_type="FACE",
                             bake_anim=False, use_metadata=False, path_mode="STRIP")
    return file


def corners(objects):
    return [each.matrix_world @ Vector(corner) for each in objects for corner in each.bound_box]


def photograph(name, objects):
    scene = bpy.context.scene
    bpy.context.view_layer.update()
    points = corners(objects)
    middle = (Vector(map(min, zip(*points))) + Vector(map(max, zip(*points)))) / 2
    reach = max((point - middle).length for point in points)

    group = bpy.data.collections.new("Model")
    for each in objects:
        group.objects.link(each)
        scene.collection.objects.unlink(each)
    group.instance_offset = middle
    for i, view in enumerate(VIEWS):
        copy = bpy.data.objects.new(f"View {i}", None)
        copy.instance_type, copy.instance_collection = "COLLECTION", group
        copy.location = ((i % COLUMNS - 1) * reach * 2, 0, (1 - i // COLUMNS * 2) * reach)
        copy.rotation_euler = Euler([math.radians(degrees) for degrees in view])
        scene.collection.objects.link(copy)

    camera = bpy.data.objects.new("Camera", bpy.data.cameras.new("Camera"))
    camera.data.type, camera.data.ortho_scale = "ORTHO", reach * 6.1
    camera.data.clip_end = reach * 40
    camera.location, camera.rotation_euler = (0, -reach * 10, 0), (math.pi / 2, 0, 0)
    sun = bpy.data.objects.new("Sun", bpy.data.lights.new("Sun", "SUN"))
    sun.data.energy, sun.rotation_euler = 3.5, (math.radians(50), 0, math.radians(-35))
    for each in (camera, sun):
        scene.collection.objects.link(each)

    scene.camera = camera
    scene.world = scene.world or bpy.data.worlds.new("World")
    scene.world.use_nodes = True
    sky = next(node for node in scene.world.node_tree.nodes if node.type == "BACKGROUND")
    sky.inputs["Color"].default_value = (0.45, 0.55, 0.65, 1)
    sky.inputs["Strength"].default_value = 0.8
    # The default look washes colours out, and then they do not match the palette.
    scene.view_settings.view_transform = "Standard"
    scene.render.resolution_x, scene.render.resolution_y = 1350, 900
    scene.render.filepath = str(PICTURES / f"{name}.png")
    bpy.ops.render.render(write_still=True)
    return scene.render.filepath


def main(name):
    recipe = importlib.import_module(f"models.{name}")
    model = Model(name)
    recipe.build(model)
    limit = LIMITS[recipe.KIND]
    if model.triangles > limit:
        sys.exit(f"{name} has {model.triangles} triangles, a {recipe.KIND} may have {limit}")

    overlaps = flicker.find(model.parts)
    if overlaps:
        sys.exit("\n".join([f"{name} would flicker, two colours lie in the same spot:", *overlaps[:4]]))

    palette.save()
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.ops.preferences.addon_enable(module="io_scene_fbx")
    paint = material()
    objects = [part.to_object(paint) for part in model.parts]
    for each in objects:
        bpy.context.scene.collection.objects.link(each)
    export(name)
    picture = photograph(name, objects)
    print(f"MADE {name}: {model.triangles} of {limit} triangles, parts: {', '.join(part.name for part in model.parts)}")
    print(f"PICTURE {picture}")


if __name__ == "__main__":
    main(sys.argv[sys.argv.index("--") + 1])
