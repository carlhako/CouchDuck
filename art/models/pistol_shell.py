"""An empty brass shell from the pistol. Thrown out of the side with every shot, a bit bigger than a real one so you can see it fly."""

KIND = "prop"


def build(model):
    shell = model.part("Shell")
    shell.tube((0, 0, -0.012), (0, 0, -0.009), 0.0068, "gold", sides=10)
    shell.tube((0, 0, -0.009), (0, 0, -0.007), 0.005, "leather", sides=10)
    shell.tube((0, 0, -0.007), (0, 0, 0.0105), 0.0066, "gold", sides=10)
    # Nothing in it any more.
    shell.tube((0, 0, 0.008), (0, 0, 0.0122), 0.005, "black", sides=10)
