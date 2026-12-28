"""The rifle: an AK-47 with its stock folded away underneath, and its name on both sides in dripping blood.

The origin is the grip, barrel along Z. The stock stays folded, so it never bumps into the player or the couch. The glowing
front sight, the reload light and the ammo counter are added by GunBuilder.cs.
"""
import math

from drawing import oval
from lettering import write

KIND = "gun"

RAKE = 12  # how far the grip leans, in degrees
GRIP = (0, -0.02, -0.005)
BARREL = 0.058  # how high it sits
GAS = 0.08  # and the tube above it
HALF = 0.018  # half as wide as the receiver
BOLT = (0.022, 0.083, 0.165)
NAME = "DF47"
# Next to the letters, in millimetres from the middle: x, y, width, height.
SPLASHES = ((-94, 12, 7, 6), (-101, 3, 3.5, 4), (-91, -3, 3, 3), (-105, 17, 3, 2.5), (88, 19, 4, 3.5), (95, 9, 7, 6.5), (104, 14, 3, 3), (91, -4, 3.5, 4), (107, 1, 2.5, 3))


def build(model):
    frame = model.part("Frame")
    grip(frame)
    receiver(frame)
    trigger(frame)
    magazine(frame)
    wood(frame)
    barrel(frame)
    sights(frame)
    stock(frame)
    for side in (-1, 1):
        name(frame, side)
    # Rattles back and forth with every shot.
    bolt(model.part("Bolt", at=BOLT))


def leaning(x, up, forward):
    """A spot on the grip, measured from its middle."""
    angle = math.radians(RAKE)
    return x, GRIP[1] + up * math.cos(angle) - forward * math.sin(angle), GRIP[2] + up * math.sin(angle) + forward * math.cos(angle)


def grip(frame):
    turn = (RAKE, 0, 0)
    frame.box(leaning(0, 0.004, 0), (0.029, 0.096, 0.042), "ak grip", turn=turn, bevel=0.009)
    # Wider at the bottom, so it does not slip out of your hand.
    frame.box(leaning(0, -0.036, -0.002), (0.031, 0.04, 0.046), "ak grip", turn=turn, bevel=0.0085)


def receiver(frame):
    frame.box((0, 0.053, 0.085), (0.027, 0.055, 0.243), "charcoal")
    # The cover on top, rounded off at the back.
    frame.box((0, 0.079, 0.075), (0.031, 0.022, 0.216), "gun blue", bevel=0.005)
    # What the bolt slides in.
    frame.box((0.0155, BOLT[1], 0.145), (0.005, 0.0032, 0.07), "black")
    # Holds the ammo counter.
    frame.box((0, 0.0568, -0.049), (0.051, 0.026, 0.01), "charcoal", turn=(12, 0, 0), bevel=0.003)
    frame.box((0, 0.056, -0.04), (0.03, 0.02, 0.012), "charcoal")


def trigger(frame):
    points = [(0.086, 0.026), (0.086, -0.003), (0.03, -0.003), (0.022, 0.01)]
    for (z, y), (next_z, next_y) in zip(points, points[1:]):
        frame.tube((0, y, z), (0, next_y, next_z), 0.0034, "charcoal", sides=6)
    for z, y in points[1:-1]:
        frame.ball((0, y, z), (0.0068, 0.0068, 0.0068), "charcoal", sides=6, rings=4)
    frame.box((0, 0.015, 0.05), (0.007, 0.018, 0.006), "grey", turn=(10, 0, 0), bevel=0.0015)
    frame.box((0, 0.004, 0.0505), (0.007, 0.012, 0.005), "grey", turn=(-24, 0, 0), bevel=0.0015)
    # Lets go of the magazine.
    frame.box((0, 0.01, 0.0945), (0.012, 0.032, 0.007), "gun blue", turn=(-8, 0, 0), bevel=0.002)


def magazine(frame):
    """The big banana, which is how you know it from the other guns."""
    y, z = 0.03, 0.132
    for i, lean in enumerate((6, 17, 28, 38, 46)):
        angle, long = math.radians(lean), 0.029
        down, on = math.cos(angle) * long, math.sin(angle) * long
        spot, turn = (0, y - down / 2, z + on / 2), (-lean, 0, 0)
        frame.box(spot, (0.022, long + 0.009, 0.056), "gun blue", turn=turn, bevel=0.003)
        for forward in (-0.012, 0.004):
            # Ribs pressed into the metal, on both sides at once.
            frame.box((0, spot[1] + forward * math.sin(angle), spot[2] + forward * math.cos(angle)), (0.0235, long + 0.002, 0.006), "gun blue", turn=turn)
        y, z = y - down, z + on
    frame.box((0, y - 0.002, z + 0.002), (0.029, 0.007, 0.062), "charcoal", turn=(-46, 0, 0), bevel=0.002)


def wood(frame):
    frame.box((0, 0.0505, 0.277), (0.042, 0.033, 0.134), "ak wood", bevel=0.007)
    # A swelling at the back, where the hand rests.
    frame.box((0, 0.046, 0.246), (0.045, 0.026, 0.056), "ak wood", bevel=0.007)
    frame.box((0, 0.0825, 0.2905), (0.034, 0.023, 0.105), "ak wood", bevel=0.008)
    # The grain, and a metal band at each end.
    for side in (-1, 1):
        for y, z, long in ((0.056, 0.315, 0.04), (0.049, 0.305, 0.055), (0.083, 0.294, 0.06)):
            frame.box((side * (0.0212 if y < 0.07 else 0.0172), y, z), (0.0035, 0.0028, long), "ak grain", turn=(side * 2, 0, 0))
    frame.box((0, 0.0665, 0.349), (0.04, 0.056, 0.012), "charcoal", bevel=0.004)


def barrel(frame):
    frame.tube((0, BARREL, 0.34), (0, BARREL, 0.53), 0.0075, "gun blue", sides=10)
    frame.tube((0, BARREL, 0.522), (0, BARREL, 0.539), 0.0105, "charcoal", sides=10)
    frame.tube((0, BARREL, 0.53), (0, BARREL, 0.5407), 0.0065, "black", sides=10)
    # The gas tube, which bends down into the barrel.
    frame.tube((0, GAS, 0.35), (0, GAS, 0.42), 0.0088, "gun blue", sides=10)
    frame.tube((0, GAS, 0.386), (0, GAS, 0.424), 0.0108, "charcoal", sides=10)
    frame.plate([(0, 0.0905, 0.42), (0, 0.0905, 0.438), (0, 0.066, 0.456), (0, 0.047, 0.456), (0, 0.047, 0.432), (0, 0.07, 0.42)], 0.021, "charcoal")
    # The cleaning rod.
    frame.tube((0, 0.044, 0.35), (0, 0.044, 0.5), 0.0025, "gun blue", sides=6)


def sights(frame):
    # The rear one, on its block. As high as the front one, or it would not shoot where you look.
    frame.box((0, 0.083, 0.211), (0.031, 0.028, 0.052), "charcoal", bevel=0.004)
    frame.box((0, 0.0975, 0.2), (0.027, 0.005, 0.044), "gun blue", turn=(3, 0, 0))
    for side in (-1, 1):
        frame.box((side * 0.0085, 0.103, 0.183), (0.0055, 0.012, 0.006), "black")
    # The front one: a tall foot, and two ears that keep the glowing post safe.
    frame.plate([(0, 0.046, 0.5), (0, 0.046, 0.526), (0, 0.092, 0.5265), (0, 0.092, 0.511)], 0.018, "charcoal")
    for side in (-1, 1):
        frame.box((side * 0.0085, 0.097, 0.519), (0.003, 0.021, 0.014), "charcoal", bevel=0.001)


def stock(frame):
    """Folded forward: a bar along each side, and the shoulder rest under the wood."""
    x, y = 0.0215, 0.0315
    for side in (-1, 1):
        frame.tube((side * x, y, -0.018), (side * x, y, 0.222), 0.0038, "gun blue", sides=8)
        for z in (-0.018, 0.222):
            frame.tube((side * 0.016, y, z), (side * 0.027, y, z), 0.0085, "charcoal", sides=10)
        frame.tube((side * 0.02, y, 0.222), (side * 0.017, 0.021, 0.238), 0.0038, "gun blue", sides=6)
    for z, high, lean in ((0.205, 0.0185, -10), (0.243, 0.0215, 0), (0.281, 0.0185, 10)):
        frame.box((0, high, z), (0.038, 0.006, 0.043), "charcoal", turn=(lean, 0, 0), bevel=0.002)


def name(frame, side):
    """Painted right on the side of the receiver, so that whole side is one picture. The blood runs down behind the folded stock.
    Both sides read from left to right, so on the left it starts at the front."""
    high, low, back, front = 0.081, 0.025, -0.037, 0.207
    middle = (side * HALF, (high + low) / 2, (back + front) / 2)
    x, y = (front - back) * 500, (high - low) * 500
    steel = [(-x + 3, -y), (x - 3, -y), (x, -y + 3), (x, y), (-x, y), (-x, -y + 3)]
    stands = -5.5
    layers = [(colour, [(a, b + stands) for a, b in outline])
              for colour, outline in write(NAME, 28, 1.95, "blood", "blood shine", "charcoal", weight=1.4)]
    # It was a messy job.
    layers += [("blood", oval(*spot, 8)) for spot in SPLASHES]
    frame.sign(middle, (0, 0, side), (0, 1, 0), (side * 0.013, *middle[1:]), [("charcoal", steel), *layers], stuck=True)


def bolt(part):
    x, y, z = BOLT
    part.box((x - 0.001, y, z), (0.026, 0.0068, 0.009), "silver", bevel=0.0015)
    part.box((x + 0.013, y, z), (0.007, 0.0105, 0.013), "silver", bevel=0.002)
