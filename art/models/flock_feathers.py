"""The feathers a bird of The Flock loses, one part for each place they come from. The shape is the one of the mallard."""
from models.mallard_feathers import feather

KIND = "prop"


def build(model):
    feather(model, "Back", -0.18, "charcoal", "black")
    feather(model, "Belly", -0.06, "purple", "charcoal")
    feather(model, "Head", 0.06, "charcoal", "steel")
    feather(model, "Wing", 0.18, "black", "purple")
