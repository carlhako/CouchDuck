"""Every sound the guns make, layer by layer. art/sounds.py saves them, with the loudness from the list at the end.
The clacks inside a shot follow the moving parts you see: SlideMotion.cs has the times."""
from gun_synth import blast, boom, burst, echo, rolling, scrape, squash, strike, two_notes
from synth import add, silence


def pistol_fire(rng):
    """A snappy bang, with the top slamming back and forward inside it."""
    shot = silence(0.3)
    add(shot, blast(0.0009), gain=1.0)
    add(shot, burst(rng, 0.03, 0.005, high=2500), gain=0.55)
    add(shot, burst(rng, 0.2, 0.034, low=4800, high=450), gain=1.4)
    add(shot, burst(rng, 0.3, 0.06, low=1000), gain=1.0)
    add(shot, boom(0.28, 0.06, 210, 75), gain=1.0)
    shot = squash(shot, 4.5, 0.05)
    track = silence(0.85)
    add(track, shot)
    add(track, strike(rng, 1500, 0.01), at=0.03, gain=0.16)
    add(track, strike(rng, 1900, 0.012), at=0.14, gain=0.13)
    add(track, rolling(rng, 0.85, 0.15, 2600, 350), at=0.01, gain=0.2)
    add(track, echo(shot, 900), at=0.19, gain=0.06)
    return track


def pistol_dry(rng):
    track = silence(0.12)
    add(track, strike(rng, 2500, 0.01, 0.15))
    return track


def pistol_reload(rng):
    """Magazine in, top forward."""
    track = silence(0.36)
    add(track, scrape(rng, 0.06, 3500, 900), gain=0.25)
    add(track, strike(rng, 900, 0.008, 0.9), at=0.05, gain=0.8)
    add(track, scrape(rng, 0.05), at=0.14, gain=0.25)
    add(track, strike(rng, 1650, 0.014, 0.6), at=0.18)
    return track


def pistol_empty(rng):
    return two_notes(rng, 330, 220, 700)


def shotgun_fire(rng):
    """The pistol's big brother: a boom you feel, and it rolls away over the marsh."""
    shot = silence(0.6)
    add(shot, blast(0.0024), gain=1.0)
    add(shot, burst(rng, 0.04, 0.008, high=1800), gain=0.45)
    add(shot, burst(rng, 0.3, 0.05, low=3200, high=250), gain=1.4)
    add(shot, burst(rng, 0.6, 0.11, low=600), gain=0.9)
    add(shot, boom(0.5, 0.11, 150, 48, 0.05), gain=1.1)
    shot = squash(shot, 3.0, 0.08)
    track = silence(1.7)
    add(track, shot)
    add(track, rolling(rng, 1.7, 0.34, 1700, 220), at=0.015, gain=0.34)
    add(track, echo(shot, 600), at=0.27, gain=0.12)
    add(track, echo(shot, 380), at=0.51, gain=0.07)
    return track


def shotgun_dry(rng):
    track = silence(0.14)
    add(track, strike(rng, 1650, 0.011, 0.3))
    return track


def shotgun_reload(rng):
    """Shells pushed into the tube, one after the other. Each slides in and snaps behind a spring."""
    track = silence(0.52)
    for i in range(3):
        at = 0.145 * i
        add(track, scrape(rng, 0.055, 2600, 500), at=at, gain=0.35)
        add(track, strike(rng, 620 + 50 * i, 0.006, 1.0), at=at + 0.045, gain=0.85)
        add(track, strike(rng, 2100, 0.005, 0.1), at=at + 0.065, gain=0.3)
    return track


def shotgun_empty(rng):
    return two_notes(rng, 247, 165, 480)


def shotgun_pump_back(rng):
    """The "shick" of the famous two."""
    track = silence(0.2)
    add(track, strike(rng, 1300, 0.006, 0.2), gain=0.3)
    add(track, scrape(rng, 0.075, 4200, 800), at=0.005, gain=0.6)
    add(track, strike(rng, 720, 0.013, 0.9), at=0.06)
    return track


def shotgun_pump_forward(rng):
    """And the "shuck": shorter, higher and harder, because it locks."""
    track = silence(0.22)
    add(track, scrape(rng, 0.055, 4800, 1000), gain=0.5)
    add(track, strike(rng, 980, 0.016, 1.0), at=0.04)
    add(track, strike(rng, 1900, 0.01, 0.2), at=0.062, gain=0.45)
    return track


def rifle_fire(rng):
    """A dry crack that is over quickly, because the next one is a tenth of a second away."""
    shot = silence(0.16)
    add(shot, blast(0.0006), gain=1.0)
    add(shot, burst(rng, 0.02, 0.0035, high=3000), gain=0.7)
    add(shot, burst(rng, 0.14, 0.024, low=5800, high=600), gain=1.5)
    add(shot, burst(rng, 0.16, 0.036, low=1200), gain=0.9)
    add(shot, boom(0.15, 0.036, 240, 95, 0.02), gain=0.9)
    shot = squash(shot, 4.0, 0.035)
    track = silence(0.5)
    add(track, shot)
    add(track, strike(rng, 1750, 0.007, 0.3), at=0.02, gain=0.14)
    add(track, strike(rng, 1350, 0.008, 0.4), at=0.08, gain=0.12)
    add(track, rolling(rng, 0.5, 0.09, 3000, 450), at=0.008, gain=0.15)
    return track


def rifle_dry(rng):
    track = silence(0.12)
    add(track, strike(rng, 2050, 0.01, 0.2))
    return track


def rifle_reload(rng):
    """Magazine out, magazine in, bolt back and forward."""
    track = silence(0.56)
    add(track, strike(rng, 1150, 0.006, 0.3), gain=0.45)
    add(track, scrape(rng, 0.07, 3000, 700), at=0.08, gain=0.25)
    add(track, strike(rng, 640, 0.009, 1.0), at=0.15, gain=0.9)
    add(track, scrape(rng, 0.06), at=0.27, gain=0.3)
    add(track, strike(rng, 1250, 0.01, 0.4), at=0.31, gain=0.6)
    add(track, strike(rng, 1500, 0.014, 0.7), at=0.4)
    return track


def rifle_empty(rng):
    return two_notes(rng, 294, 196, 580)


def sniper_fire(rng):
    """One hard crack, then a long echo that comes back from the far side of the marsh."""
    shot = silence(0.55)
    add(shot, blast(0.0013), gain=1.0)
    add(shot, burst(rng, 0.04, 0.006, high=2800), gain=0.8)
    add(shot, burst(rng, 0.25, 0.04, low=5500, high=450), gain=1.6)
    add(shot, burst(rng, 0.55, 0.09, low=700), gain=0.8)
    add(shot, boom(0.45, 0.09, 190, 52, 0.04), gain=1.0)
    shot = squash(shot, 3.2, 0.07)
    track = silence(2.4)
    add(track, shot)
    add(track, strike(rng, 1150, 0.014, 0.6), at=0.032, gain=0.1)
    add(track, strike(rng, 1400, 0.014, 0.6), at=0.15, gain=0.1)
    add(track, rolling(rng, 2.4, 0.42, 2600, 260), at=0.015, gain=0.3)
    for at, bright, gain in ((0.31, 1500, 0.2), (0.58, 1000, 0.13), (0.93, 650, 0.08)):
        add(track, echo(shot, bright), at=at, gain=gain)
    return track


def sniper_dry(rng):
    track = silence(0.14)
    add(track, strike(rng, 2250, 0.009, 0.25))
    return track


def sniper_reload(rng):
    """Magazine in, then the bolt: back, forward, locked."""
    track = silence(0.68)
    add(track, strike(rng, 540, 0.01, 1.0), gain=0.9)
    add(track, scrape(rng, 0.1, 4200, 1000), at=0.16, gain=0.35)
    add(track, strike(rng, 1150, 0.018, 0.5), at=0.24, gain=0.75)
    add(track, scrape(rng, 0.1, 4800, 1200), at=0.33, gain=0.35)
    add(track, strike(rng, 900, 0.018, 0.9), at=0.42)
    add(track, strike(rng, 1700, 0.012, 0.3), at=0.49, gain=0.5)
    return track


def sniper_empty(rng):
    return two_notes(rng, 262, 175, 520)


# Loudest point of each sound, from 0 to 1.
GUN_SOUNDS = {
    pistol_fire: 0.9, pistol_dry: 0.35, pistol_reload: 0.5, pistol_empty: 0.45,
    shotgun_fire: 1.0, shotgun_dry: 0.4, shotgun_reload: 0.5, shotgun_empty: 0.5,
    shotgun_pump_back: 0.55, shotgun_pump_forward: 0.65,
    rifle_fire: 0.75, rifle_dry: 0.35, rifle_reload: 0.5, rifle_empty: 0.45,
    sniper_fire: 1.0, sniper_dry: 0.4, sniper_reload: 0.5, sniper_empty: 0.5,
}
