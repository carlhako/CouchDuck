"""The feathers a thief loses, one part for each place they come from. The shape is the one of the mallard."""
from models.mallard_feathers import feather

KIND = "prop"


def build(model):
    feather(model, "Back", -0.18, "black", "white")
    feather(model, "Belly", -0.06, "white", "black")
    feather(model, "Head", 0.06, "grey", "steel")
    feather(model, "Wing", 0.18, "steel", "charcoal")
