"""The fire that comes out of the guns, one part for each, named after the gun. White hot at the barrel, orange at the tips.

They only lie side by side for the picture. In the game each one starts at the end of its barrel, and is on for a moment only.
You see them from behind and a bit from above, so the flames there are short or missing: they would hide the duck you shoot at.
"""
import math

from mathutils import Vector

KIND = "prop"

# How far along a flame a colour starts, and how wide the flame is there.
RINGS = ((0, 0.45, "white"), (0.26, 1, "yellow"), (0.6, 0.72, "orange"), (1, 0.03, "orange"))


def build(model):
    pistol = Flash(model, "pistol", -0.45)
    pistol.core(0.034)
    pistol.flame(0, 0, 0.13, 0.036)
    for i, around in enumerate((35, 80, 130, 180, 230, 280, 325)):
        pistol.flame(around, 62, (0.062, 0.088)[i % 2], 0.03)

    # Four jets in a cross, like the real one. It fires so fast that the way over the sights has to stay clear.
    rifle = Flash(model, "rifle", -0.2)
    rifle.core(0.03)
    rifle.flame(0, 0, 0.19, 0.034)
    for around in (55, 125, 235, 305):
        rifle.flame(around, 58, 0.105, 0.028)
    rifle.flame(180, 50, 0.06, 0.024)

    # A whole ball of fire.
    shotgun = Flash(model, "shotgun", 0.12)
    shotgun.core(0.06)
    shotgun.flame(0, 0, 0.3, 0.085)
    for i, around in enumerate((28, 64, 100, 140, 180, 220, 260, 296, 332)):
        shotgun.flame(around, 56, (0.135, 0.2)[i % 2], 0.06)
    for around in (45, 135, 225, 315):
        shotgun.flame(around, 24, 0.23, 0.05)

    # The brake throws most of it out to both sides, and a bit back.
    sniper = Flash(model, "sniper", 0.55)
    sniper.core(0.04)
    sniper.flame(0, 0, 0.26, 0.055)
    for around, away, long in ((90, 98, 0.24), (68, 80, 0.15), (112, 80, 0.17), (90, 52, 0.15)):
        for side in (around, 360 - around):
            sniper.flame(side, away, long, 0.048, back=0.03)


class Flash:
    def __init__(self, model, gun, x):
        self.middle = Vector((x, 0, 0))
        self.part = model.part(gun, at=(x, 0, 0))

    def core(self, size):
        self.part.ball(self.middle, (size, size, size * 1.3), "white", sides=8, rings=6)

    def flame(self, around, away, length, width, back=0.0):
        """`around` is the direction seen from behind the gun, clockwise from the top. `away` is how far it leans away from straight ahead.
        `back` starts it that far behind the end of the barrel."""
        around, away = math.radians(around), math.radians(away)
        way = Vector((math.sin(around) * math.sin(away), math.cos(around) * math.sin(away), math.cos(away)))
        right = way.orthogonal().normalized()
        up = way.cross(right)
        start = self.middle - Vector((0, 0, back))
        outlines = []
        for share, wide, _ in RINGS:
            turns = [2 * math.pi * i / 4 for i in range(4)]
            outlines.append([start + way * (length * share) + (right * math.cos(a) + up * math.sin(a)) * (width * wide / 2) for a in turns])
        self.part.skin(outlines, [colour for _, _, colour in RINGS])
