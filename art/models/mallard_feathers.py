"""The feathers a mallard loses, one part for each place they come from. They only lie side by side for the picture.

Far too big, and the game makes them bigger still, or you would not see them from the couch.
"""

KIND = "prop"

# From the quill to the tip: how far along, and half as wide as it is there.
SHAPE = ((-0.15, 0.004), (-0.09, 0.005), (-0.065, 0.026), (-0.01, 0.043), (0.06, 0.041), (0.115, 0.026), (0.15, 0.004))


def build(model):
    feather(model, "Back", -0.18, "mallard back", "charcoal")
    feather(model, "Belly", -0.06, "bone", "white")
    feather(model, "Head", 0.06, "mallard green", "mallard shine")
    feather(model, "Wing", 0.18, "blue", "white")


def feather(model, name, x, colour, tip):
    part = model.part(name, at=(x, 0, 0))
    outlines = []
    for z, half in SHAPE:
        # Bent like a little boat, so it lies on its middle.
        y, thick = z * z * 1.6, 0.004
        outlines.append([(x - half, y + thick, z), (x + half, y + thick, z), (x + half, y - thick, z), (x - half, y - thick, z)])
    part.skin(outlines, ["bone", "bone", colour, colour, tip, tip, tip])
