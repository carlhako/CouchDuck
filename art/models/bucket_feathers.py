"""The feathers a bucket duck loses, one part for each place they come from. The shape is the one of the mallard."""
from models.mallard_feathers import feather

KIND = "prop"


def build(model):
    feather(model, "Back", -0.18, "walnut", "bark")
    feather(model, "Belly", -0.06, "cream", "white")
    feather(model, "Head", 0.06, "oak", "walnut")
    feather(model, "Wing", 0.18, "walnut", "cream")
