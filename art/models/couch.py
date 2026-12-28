"""The couch: red, comfy, and in the marsh for far too long. A patch, some tape, and bricks where a foot used to be.

The seat, the back and the tops of the armrests are where the player's real couch has them, so do not move those.
The stands and holsters are where the slots in CouchBuilder.cs are. SceneTests checks that they still match.
"""
import math

KIND = "couch"

SEAT_TOP = 0.45
ARM_X = 0.362  # the middle of an armrest
ARM_TOP = 0.6
ROLL = 0.07  # radius of the round tops
BACK, FRONT = -0.5, 0.5

# Where the grip of a waiting gun is, and how far its barrel points down.
STAND_Z, STAND_TOP = 0.19, 0.73
HOLSTER_X, HOLSTER_Y, HOLSTERS_Z = 0.459, 0.62, (-0.01, 0.23, 0.47)
HOLSTER_PITCH = 65


def build(model):
    couch = model.part("Couch")
    frame(couch)
    cushions(couch)
    for side in (-1, 1):
        armrest(couch, side)
        gun_stand(couch, side)
        for z in HOLSTERS_Z:
            holster(couch, side, z)
    feet(couch)
    wear_and_tear(couch)


def frame(couch):
    # A little inside the armrests and the back. Two surfaces in the same place flicker.
    couch.box((0, 0.195, 0.015), (0.82, 0.23, 0.92), "couch dark", bevel=0.02)
    couch.box((0, 0.5, -0.435), (0.84, 0.84, 0.13), "couch", bevel=0.02)
    couch.tube((-0.41, 1 - ROLL, BACK + ROLL), (0.41, 1 - ROLL, BACK + ROLL), ROLL, "couch", sides=12)
    for side in (-1, 1):
        couch.tube((side * 0.41, 1 - ROLL, BACK + ROLL), (side * 0.418, 1 - ROLL, BACK + ROLL), 0.055, "couch dark", sides=12)


def cushions(couch):
    couch.pillow((0, SEAT_TOP - 0.08, 0.1), (0.6, 0.16, 0.81), "couch light", firm=6, cuts=5)
    couch.pillow((0, 0.68, -0.375), (0.6, 0.47, 0.15), "couch light", firm=5, cuts=5)
    for x, y in ((-0.14, 0.76), (0.14, 0.76), (-0.14, 0.61), (0.14, 0.61)):
        couch.ball((x, y, -0.301), (0.034, 0.034, 0.014), "couch dark", sides=8, rings=4)


def armrest(couch, side):
    x = side * ARM_X
    couch.box((x, 0.31, 0.045), (0.12, 0.46, 0.89), "couch", bevel=0.015)
    couch.tube((x, ARM_TOP - ROLL, -0.4), (x, ARM_TOP - ROLL, FRONT), ROLL, "couch", sides=12)
    couch.tube((x, ARM_TOP - ROLL, FRONT), (x, ARM_TOP - ROLL, FRONT + 0.007), 0.056, "couch dark", sides=12)
    couch.ball((x, ARM_TOP - ROLL, FRONT + 0.008), (0.03, 0.03, 0.016), "gold", sides=8, rings=4)
    # Carries the holsters, the front one hangs past the end of the armrest.
    couch.box((side * 0.418, 0.553, 0.32), (0.026, 0.07, 0.66), "walnut", bevel=0.005)


def gun_stand(couch, side):
    x = side * ARM_X
    couch.box((x, ARM_TOP + 0.002, STAND_Z), (0.085, 0.02, 0.125), "walnut", bevel=0.005)
    couch.box((x, 0.655, STAND_Z), (0.046, 0.11, 0.06), "oak", bevel=0.006)
    couch.box((x, STAND_TOP - 0.013, STAND_Z), (0.06, 0.026, 0.08), "olive", bevel=0.006)


def holster(couch, side, z):
    """A canvas loop around the barrel, open at both ends, that leaves the grip free."""
    pitch = math.radians(HOLSTER_PITCH)

    def piece(at, size, colour):
        x, up, along = at
        turned = (side * (HOLSTER_X + x), HOLSTER_Y + up * math.cos(pitch) - along * math.sin(pitch),
                  z + up * math.sin(pitch) + along * math.cos(pitch))
        couch.box(turned, size, colour, turn=(HOLSTER_PITCH, 0, 0))

    wide, high, long, thick = 0.058, 0.086, 0.12, 0.005
    middle = 0.058
    for way in (-1, 1):
        piece((way * (wide - thick) / 2, middle, 0.1), (thick, high, long), "olive")
        piece((0, middle + way * (high - thick) / 2, 0.1), (wide - 2 * thick, thick, long), "olive")
    # A dark strap with a buckle on the outside.
    piece((wide / 2, middle, 0.075), (0.005, high + 0.006, 0.022), "bark")
    piece((wide / 2 + 0.003, middle, 0.075), (0.005, 0.026, 0.03), "gold")


def feet(couch):
    for x, z in ((0.35, 0.41), (0.35, -0.41), (-0.35, -0.41)):
        couch.tube((x, 0, z), (x, 0.09, z), 0.024, "walnut", end_radius=0.036, sides=8)
    couch.box((-0.345, 0.022, 0.41), (0.13, 0.044, 0.085), "clay", turn=(0, 9, 0), bevel=0.004)
    couch.box((-0.35, 0.066, 0.41), (0.13, 0.044, 0.085), "leather", turn=(0, -7, 0), bevel=0.004)


def wear_and_tear(couch):
    # A patch on the seat, sewn on by someone in a hurry.
    middle, size, turn = (0.13, SEAT_TOP - 0.003, 0.27), 0.13, 14
    couch.box(middle, (size, 0.012, size), "patch", turn=(0, turn, 0))
    angle = math.radians(turn)
    for i in range(4):
        along = (i - 1.5) * size / 4
        for x, z, spin in ((along, size / 2, 0), (along, -size / 2, 0), (size / 2, along, 90), (-size / 2, along, 90)):
            at = (middle[0] + x * math.cos(angle) + z * math.sin(angle), middle[1] + 0.005,
                  middle[2] - x * math.sin(angle) + z * math.cos(angle))
            couch.box(at, (0.007, 0.007, 0.026), "cream", turn=(0, turn + spin, 0))

    # Tape around the left armrest.
    couch.tube((-ARM_X, ARM_TOP - ROLL, 0.385), (-ARM_X, ARM_TOP - ROLL, 0.44), ROLL + 0.002, "silver", sides=12)

    # The stuffing comes out of the front of the seat.
    couch.ball((-0.168, 0.374, 0.49), (0.16, 0.06, 0.04), "bark", sides=8, rings=5)
    for x, y, z, wide in ((-0.17, 0.385, 0.5, 0.06), (-0.135, 0.375, 0.503, 0.05), (-0.2, 0.374, 0.498, 0.045), (-0.16, 0.362, 0.505, 0.045)):
        couch.ball((x, y, z), (wide, wide * 0.8, wide * 0.8), "bone", sides=7, rings=5)

    # A feather between the seat and the armrest. Nobody knows whose.
    couch.plate([(0.28, 0.43, 0.02), (0.262, 0.49, 0.0), (0.244, 0.55, 0.0), (0.232, 0.59, 0.03), (0.244, 0.55, 0.045), (0.262, 0.49, 0.045)],
                0.005, "white")
    couch.tube((0.285, 0.41, 0.024), (0.24, 0.562, 0.024), 0.0045, "straw", sides=5)

    # How high the water came, and what grew there since.
    couch.box((0, 0.105, 0.03), (0.848, 0.04, 0.928), "mud", bevel=0.01)
    for x, y, z, wide in ((0.37, 0.1, 0.48, 0.11), (0.29, 0.095, 0.49, 0.08), (-0.38, 0.11, -0.47, 0.13),
                          (-0.27, 0.1, -0.49, 0.09), (-0.05, 0.095, 0.49, 0.07)):
        couch.ball((x, y, z), (wide, 0.06, 0.05), "moss", sides=7, rings=5)
