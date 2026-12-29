"""Every sound the guns make, from real recordings in art/recordings. art/sounds.py saves them.
A shot is a take from close by for the punch, and one from further away for the echo off the trees."""
from gun_synth import boom, two_notes
from recorded import cut, press
from synth import add, silence


def shot(name, seconds, far, drive, thump=0.0):
    """`far` is how much echo, `drive` how thick, `thump` how much extra bass, which microphones never catch."""
    track = silence(seconds)
    add(track, cut(f"{name}_near"))
    add(track, cut(f"{name}_far"), gain=far)
    if thump:
        add(track, boom(0.8, 0.09, 130, 46, 0.04), at=0.01, gain=thump)
    return press(track, drive)


def click(speed):
    """The trigger falls on nothing. One small click, deeper for a bigger gun."""
    track = silence(0.14)
    add(track, cut("reload_pistol", 0.675, 0.08, speed))
    return track


def pistol_fire(rng):
    return shot("pistol", 1.2, far=0.45, drive=8, thump=0.15)


def pistol_dry(rng):
    return click(1.15)


def pistol_reload(rng):
    """Magazine in, top forward."""
    track = silence(0.5)
    add(track, cut("reload_pistol", 0.07, 0.24), gain=0.7)
    add(track, cut("reload_pistol", 1.255, 0.3), at=0.2)
    return track


def pistol_empty(rng):
    return two_notes(rng, 330, 220, 700)


def shotgun_fire(rng):
    """The pistol's big brother: a boom you feel, and it rolls away over the marsh."""
    return shot("shotgun", 2.3, far=0.8, drive=7, thump=0.5)


def shotgun_dry(rng):
    return click(0.75)


def shotgun_reload(rng):
    """Shells pushed into the tube, one after the other."""
    track = silence(0.55)
    for i in range(3):
        add(track, cut("reload_pistol", 0.165, 0.12, 0.78 + 0.05 * i), at=0.15 * i, gain=0.85 + 0.07 * i)
    return track


def shotgun_empty(rng):
    return two_notes(rng, 247, 165, 480)


def shotgun_pump_back(rng):
    return cut("pump", 0.045, 0.155)


def shotgun_pump_forward(rng):
    return cut("pump", 0.205, 0.24)


def rifle_fire(rng):
    """Over quickly, because the next one is a tenth of a second away."""
    return shot("rifle", 0.6, far=0.2, drive=6)


def rifle_dry(rng):
    return click(1.0)


def rifle_reload(rng):
    """Magazine out, magazine in, bolt."""
    track = silence(0.68)
    add(track, cut("reload_rifle", 0.2, 0.2), gain=0.6)
    add(track, cut("reload_rifle", 1.03, 0.16), at=0.2, gain=0.9)
    add(track, cut("reload_rifle", 1.195, 0.3), at=0.37)
    return track


def rifle_empty(rng):
    return two_notes(rng, 294, 196, 580)


def sniper_fire(rng):
    """One hard crack, then a long echo that comes back from the far side of the marsh."""
    return shot("sniper", 2.8, far=0.6, drive=6, thump=0.35)


def sniper_dry(rng):
    return click(0.88)


def sniper_reload(rng):
    """Magazine in, then the bolt: back and forward."""
    track = silence(0.78)
    add(track, cut("reload_rifle", 1.03, 0.16, 0.75), gain=0.8)
    add(track, cut("pump", 0.045, 0.15, 0.85), at=0.23, gain=0.8)
    add(track, cut("pump", 0.205, 0.24, 0.85), at=0.44)
    return track


def sniper_empty(rng):
    return two_notes(rng, 262, 175, 520)


# Loudest point of each sound, from 0 to 1.
GUN_SOUNDS = {
    pistol_fire: 0.85, pistol_dry: 0.35, pistol_reload: 0.3, pistol_empty: 0.45,
    shotgun_fire: 1.0, shotgun_dry: 0.4, shotgun_reload: 0.55, shotgun_empty: 0.5,
    shotgun_pump_back: 0.4, shotgun_pump_forward: 0.45,
    rifle_fire: 0.7, rifle_dry: 0.35, rifle_reload: 0.42, rifle_empty: 0.45,
    sniper_fire: 1.0, sniper_dry: 0.4, sniper_reload: 0.3, sniper_empty: 0.5,
}
