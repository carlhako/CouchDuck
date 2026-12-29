"""An empty brass shell from the sniper rifle: the biggest one of all, with a narrow neck."""

KIND = "prop"


def build(model):
    shell = model.part("Shell")
    shell.tube((0, 0, -0.036), (0, 0, -0.032), 0.0105, "gold", sides=14)
    shell.tube((0, 0, -0.032), (0, 0, -0.029), 0.008, "leather", sides=14)
    shell.tube((0, 0, -0.029), (0, 0, 0.014), 0.0105, "gold", end_radius=0.0096, sides=14)
    shell.tube((0, 0, 0.014), (0, 0, 0.022), 0.0096, "gold", end_radius=0.0066, sides=14)
    shell.tube((0, 0, 0.022), (0, 0, 0.036), 0.0066, "gold", sides=14)
    # The cap the firing pin hit, and nothing in it any more.
    shell.tube((0, 0, -0.0377), (0, 0, -0.03), 0.0032, "leather", sides=8)
    shell.tube((0, 0, 0.03), (0, 0, 0.0377), 0.0046, "black", sides=14)
