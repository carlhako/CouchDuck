"""The feathers Mother Goose loses, some of them out of her shawl."""
from models.mallard_feathers import feather

KIND = "prop"


def build(model):
    feather(model, "Back", -0.18, "bone", "white")
    feather(model, "Belly", -0.06, "white", "white")
    feather(model, "Head", 0.06, "purple", "straw")
    feather(model, "Wing", 0.18, "grey", "bone")
