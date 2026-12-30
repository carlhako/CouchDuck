"""The feathers a leader of The Flock loses, one part for each place they come from. The shape is the one of the mallard."""
from models.mallard_feathers import feather

KIND = "prop"


def build(model):
    feather(model, "Back", -0.18, "red", "gold")
    feather(model, "Belly", -0.06, "white", "bone")
    feather(model, "Head", 0.06, "blue", "sky blue")
    feather(model, "Wing", 0.18, "white", "red")
