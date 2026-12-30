"""The feathers an airship loses. Nobody knows why a rubber duck has any. The shape is the one of the mallard."""
from models.mallard_feathers import feather

KIND = "prop"


def build(model):
    feather(model, "Back", -0.18, "yellow", "gold")
    feather(model, "Belly", -0.06, "yellow", "white")
    feather(model, "Head", 0.06, "gold", "orange")
    feather(model, "Wing", 0.18, "orange", "red")
