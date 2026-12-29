"""An empty red shell from the shotgun. Also lies in the opening of the gun after a shot, until the pump throws it out."""

KIND = "prop"


def build(model):
    shell = model.part("Shell")
    # The brass end, with a rim and the dent of the firing pin.
    shell.tube((0, 0, -0.031), (0, 0, -0.0285), 0.0112, "gold", sides=14)
    shell.tube((0, 0, -0.0285), (0, 0, -0.015), 0.0101, "gold", sides=14)
    shell.tube((0, 0, -0.0326), (0, 0, -0.024), 0.003, "leather", sides=8)
    # The red plastic. It has been fired, so the front is open and black inside.
    shell.tube((0, 0, -0.015), (0, 0, 0.027), 0.0099, "red", sides=14)
    shell.tube((0, 0, 0.027), (0, 0, 0.031), 0.0099, "red", end_radius=0.0106, sides=14)
    shell.tube((0, 0, 0.02), (0, 0, 0.0326), 0.0083, "black", sides=14)
