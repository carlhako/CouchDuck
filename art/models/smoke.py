"""A single puff of smoke. Shaders/Smoke.shader makes its edges soft, so it needs enough sides to look round, and its colour does not matter."""

KIND = "prop"


def build(model):
    # Ten centimetres across, the game decides how big each one is.
    puff = model.part("Puff")
    puff.ball((0, 0, 0), (0.1, 0.1, 0.1), "white", sides=12, rings=8)
