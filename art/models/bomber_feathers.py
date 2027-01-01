"""The feathers a bomber loses, one part for each place they come from. The shape is the one of the mallard."""
from models.mallard_feathers import feather

KIND = "prop"


def build(model):
    feather(model, "Back", -0.18, "olive", "moss")
    feather(model, "Belly", -0.06, "moss", "olive")
    feather(model, "Head", 0.06, "leather", "walnut")
    feather(model, "Wing", 0.18, "cream", "olive")
