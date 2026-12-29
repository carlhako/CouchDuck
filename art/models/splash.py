"""The drops that fly up when a duck falls in the lake. Ten centimetres long, the game decides how big each one is."""

KIND = "prop"


def build(model):
    # There can be hundreds, so they are as simple as can be.
    for x, name, colour in ((-0.15, "Drop", "white"), (0.15, "Blue drop", "sky blue")):
        drop = model.part(name, at=(x, 0, 0))
        drop.ball((x, 0, 0), (0.07, 0.07, 0.1), colour, sides=6, rings=4)
