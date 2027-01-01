"""What a rotten egg loses instead of feathers: pieces of its green shell, and lumps of what was in it."""
from models.egg_feathers import shell

KIND = "prop"


def build(model):
    shell(model, "Back", -0.24, "slime", "bone", (1.0, 0.72, 1.05, 0.65, 0.95, 0.8))
    shell(model, "Belly", -0.06, "slime dark", "bone", (0.8, 1.0, 0.6, 1.0, 0.75))
    shell(model, "Head", 0.12, "slime", "yellow", (0.7, 1.0, 0.65, 0.9, 1.0, 0.6, 0.85))
    shell(model, "Wing", 0.3, "moss", "slime", (0.9, 0.7, 1.0, 0.8, 0.65))
