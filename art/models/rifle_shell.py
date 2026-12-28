"""An empty brass shell from the rifle: longer than the one from the pistol, with a narrow neck. As thick, so it lies just as high on the ground."""

KIND = "prop"


def build(model):
    shell = model.part("Shell")
    shell.tube((0, 0, -0.021), (0, 0, -0.018), 0.0068, "gold", sides=10)
    shell.tube((0, 0, -0.018), (0, 0, -0.016), 0.005, "leather", sides=10)
    shell.tube((0, 0, -0.016), (0, 0, 0.009), 0.0068, "gold", end_radius=0.0062, sides=10)
    shell.tube((0, 0, 0.009), (0, 0, 0.0135), 0.0062, "gold", end_radius=0.0044, sides=10)
    shell.tube((0, 0, 0.0135), (0, 0, 0.0205), 0.0044, "gold", sides=10)
    # Nothing in it any more.
    shell.tube((0, 0, 0.018), (0, 0, 0.0222), 0.0027, "black", sides=10)
