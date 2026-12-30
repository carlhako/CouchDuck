"""What an egg loses instead of feathers: pieces of its shell, some with yolk on the inside, and the first down of whoever was in it."""
import math

from models.mallard_feathers import feather

KIND = "prop"


def build(model):
    shell(model, "Back", -0.24, "cream", "yellow", (1.0, 0.72, 1.05, 0.65, 0.95, 0.8))
    shell(model, "Belly", -0.06, "bone", "white", (0.8, 1.0, 0.6, 1.0, 0.75))
    shell(model, "Head", 0.12, "cream", "yellow", (0.7, 1.0, 0.65, 0.9, 1.0, 0.6, 0.85))
    feather(model, "Wing", 0.3, "yellow", "gold")


def shell(model, name, x, outside, inside, edge):
    """Bent like a bowl with a broken edge. `edge` is how far out each corner is."""
    part = model.part(name, at=(x, 0, 0))
    size, count = 0.075, len(edge)
    corners = [(math.cos(2 * math.pi * i / count) * size * far, math.sin(2 * math.pi * i / count) * size * far) for i, far in enumerate(edge)]
    outlines = [
        [(x + a * 0.35, -0.004, b * 0.35) for a, b in corners],
        [(x + a, 0.03, b) for a, b in corners],
        [(x + a * 0.93, 0.036, b * 0.93) for a, b in corners],
        [(x + a * 0.33, 0.006, b * 0.33) for a, b in corners],
    ]
    part.skin(outlines, [outside, outside, inside, inside])
