"""Makes every placeholder sound from maths, so they are ours to share. Run: python art/sounds.py"""
import math
import random

from synth import OUT, RATE, add, clack, noise, save, silence, tone, tune, voice


def pistol_fire(rng):
    track = silence(0.5)
    add(track, noise(rng, 0.02, 0.003), gain=1.2)
    add(track, noise(rng, 0.25, 0.035, low=3500), gain=2.2)
    add(track, tone(0.3, 0.07, 190, 55), gain=1.3)
    add(track, noise(rng, 0.5, 0.11, low=900), gain=0.9)
    return [math.tanh(1.6 * v) for v in track]


def pistol_dry(rng):
    track = silence(0.12)
    add(track, clack(rng, 2600))
    return track


def pistol_reload(rng):
    track = silence(0.32)
    add(track, clack(rng, 1100), gain=0.8)
    add(track, noise(rng, 0.09, 0.05, low=5000, high=1800), at=0.03, gain=0.25)
    add(track, clack(rng, 1500), at=0.13, gain=1.2)
    add(track, tone(0.1, 0.03, 220, 120), at=0.13, gain=0.4)
    return track


def pistol_empty(rng):
    """Two falling notes and a dead thud: nothing left, however much you flick."""
    track = silence(0.4)
    add(track, clack(rng, 700), gain=0.7)
    add(track, tone(0.14, 0.07, 330), at=0.04, gain=0.5)
    add(track, tone(0.24, 0.1, 220), at=0.16, gain=0.6)
    return track


def shotgun_fire(rng):
    """The pistol's big brother: more boom, and it rolls away over the marsh."""
    track = silence(1.1)
    add(track, noise(rng, 0.03, 0.005), gain=1.2)
    add(track, noise(rng, 0.4, 0.06, low=2400), gain=2.6)
    add(track, tone(0.5, 0.13, 130, 36), gain=1.9)
    add(track, noise(rng, 1.1, 0.26, low=600), gain=1.5)
    return track


def shotgun_dry(rng):
    track = silence(0.14)
    add(track, clack(rng, 1700))
    return track


def shotgun_reload(rng):
    """Shells going in, one after the other."""
    track = silence(0.5)
    for i in range(3):
        add(track, clack(rng, 800 + 60 * i), at=0.11 * i, gain=0.8)
        add(track, tone(0.08, 0.025, 260, 150), at=0.11 * i, gain=0.5)
    return track


def shotgun_empty(rng):
    track = silence(0.45)
    add(track, clack(rng, 480), gain=0.8)
    add(track, tone(0.14, 0.07, 247), at=0.04, gain=0.5)
    add(track, tone(0.28, 0.11, 165), at=0.17, gain=0.6)
    return track


def shotgun_pump_back(rng):
    track = silence(0.16)
    add(track, noise(rng, 0.08, 0.05, low=3500, high=900), gain=0.5)
    add(track, clack(rng, 760), at=0.05)
    add(track, tone(0.08, 0.025, 190, 110), at=0.05, gain=0.5)
    return track


def shotgun_pump_forward(rng):
    track = silence(0.18)
    add(track, noise(rng, 0.05, 0.03, low=3500, high=900), gain=0.4)
    add(track, clack(rng, 1050), at=0.03, gain=1.2)
    add(track, tone(0.1, 0.03, 240, 130), at=0.03, gain=0.6)
    return track


def rifle_fire(rng):
    """A dry crack that is over quickly, because the next one is a tenth of a second away."""
    track = silence(0.32)
    add(track, noise(rng, 0.015, 0.002), gain=1.4)
    add(track, noise(rng, 0.14, 0.022, low=4500), gain=2.0)
    add(track, tone(0.16, 0.04, 230, 80, 0.02), gain=1.3)
    add(track, noise(rng, 0.32, 0.07, low=1100), gain=0.8)
    return [math.tanh(1.5 * v) for v in track]


def rifle_dry(rng):
    track = silence(0.12)
    add(track, clack(rng, 2100))
    return track


def rifle_reload(rng):
    """Magazine out, magazine in, bolt."""
    track = silence(0.5)
    add(track, clack(rng, 900), gain=0.7)
    add(track, clack(rng, 620), at=0.15)
    add(track, tone(0.09, 0.03, 200, 110), at=0.15, gain=0.6)
    add(track, noise(rng, 0.07, 0.04, low=5000, high=1500), at=0.28, gain=0.3)
    add(track, clack(rng, 1500), at=0.35, gain=1.1)
    return track


def rifle_empty(rng):
    track = silence(0.42)
    add(track, clack(rng, 580), gain=0.8)
    add(track, tone(0.14, 0.07, 294), at=0.04, gain=0.5)
    add(track, tone(0.26, 0.1, 196), at=0.16, gain=0.6)
    return track


def sniper_fire(rng):
    """One hard crack, then a long echo that comes back from the far side of the marsh."""
    track = silence(1.6)
    add(track, noise(rng, 0.02, 0.003), gain=1.8)
    add(track, noise(rng, 0.2, 0.03, low=5500), gain=2.4)
    add(track, tone(0.45, 0.1, 160, 40), gain=1.7)
    add(track, noise(rng, 0.9, 0.2, low=800), gain=1.2)
    for at, gain in ((0.28, 0.35), (0.52, 0.22), (0.8, 0.12)):
        add(track, noise(rng, 0.7, 0.16, low=1300, high=200), at=at, gain=gain)
    return [math.tanh(1.4 * v) for v in track]


def sniper_dry(rng):
    track = silence(0.14)
    add(track, clack(rng, 2350))
    return track


def sniper_reload(rng):
    """Magazine in, then the bolt: back, forward, locked."""
    track = silence(0.62)
    add(track, clack(rng, 560))
    add(track, tone(0.1, 0.03, 190, 100), gain=0.6)
    add(track, noise(rng, 0.09, 0.05, low=4500, high=1300), at=0.17, gain=0.35)
    add(track, clack(rng, 1250), at=0.24, gain=0.8)
    add(track, noise(rng, 0.09, 0.05, low=4500, high=1300), at=0.34, gain=0.35)
    add(track, clack(rng, 1000), at=0.42, gain=1.1)
    add(track, tone(0.09, 0.03, 260, 140), at=0.42, gain=0.5)
    return track


def sniper_empty(rng):
    track = silence(0.46)
    add(track, clack(rng, 520), gain=0.8)
    add(track, tone(0.14, 0.07, 262), at=0.04, gain=0.5)
    add(track, tone(0.28, 0.11, 175), at=0.17, gain=0.6)
    return track


def mallard_quack(rng):
    return voice(rng, 0.2, lambda t: 265 - 75 * t)


def duck_pop(rng):
    track = silence(0.6)
    add(track, tone(0.12, 0.03, 620, 140, 0.02), gain=0.9)
    add(track, noise(rng, 0.45, 0.09, low=2600, high=300), gain=0.9)
    squawk = voice(rng, 0.24, lambda t: 300 + 260 * math.sin(math.pi * min(1, t * 1.6)), 0.4)
    add(track, squawk, at=0.03, gain=0.8 / max(map(abs, squawk)))
    return track


def duck_drop(rng):
    """A dull smack and a startled quack that slides down as the duck does."""
    track = silence(0.6)
    add(track, tone(0.1, 0.025, 420, 110, 0.02), gain=0.9)
    add(track, noise(rng, 0.06, 0.015, low=3000, high=300), gain=0.9)
    squawk = voice(rng, 0.5, lambda t: 470 - 270 * t + 12 * math.sin(40 * t), 0.3)
    add(track, squawk, at=0.04, gain=0.8 / max(map(abs, squawk)))
    return track


def duck_thud(rng):
    """Something soft and heavy meets wet ground."""
    track = silence(0.4)
    add(track, tone(0.3, 0.06, 170, 60, 0.03), gain=1.2)
    add(track, noise(rng, 0.2, 0.04, low=700), gain=1.6)
    add(track, noise(rng, 0.3, 0.07, low=3500, high=900), at=0.02, gain=0.3)
    return track


def duck_splat(rng):
    """A ripe melon that meets a wall: a wet smack, a squelch, and bits that come down after it."""
    track = silence(0.95)
    add(track, tone(0.2, 0.05, 210, 55, 0.03), gain=1.3)
    add(track, noise(rng, 0.12, 0.02, low=4200, high=350), gain=1.3)
    # The squelch gurgles, because its loudness wobbles.
    squelch = noise(rng, 0.45, 0.13, low=1300, high=220)
    add(track, [v * (0.55 + 0.45 * math.sin(2 * math.pi * (34 - 30 * i / len(squelch)) * i / RATE)) for i, v in enumerate(squelch)], at=0.03, gain=2.6)
    # Drops: short notes that bend upwards sound wet.
    for _ in range(8):
        hertz = rng.uniform(320, 760)
        add(track, tone(0.07, 0.016, hertz, hertz * 2.1, 0.03), at=rng.uniform(0.16, 0.8), gain=rng.uniform(0.15, 0.4))
    return [math.tanh(1.3 * v) for v in track]


def special_bounce(rng):
    """The whine of a bullet that glances off something."""
    track = silence(0.55)
    add(track, clack(rng, 2900), gain=0.8)
    add(track, tone(0.55, 0.13, 3100, 1300, 0.22), at=0.01, gain=0.6)
    add(track, tone(0.4, 0.09, 4350, 1900, 0.2), at=0.01, gain=0.25)
    return track


def special_blast(rng):
    track = silence(1.2)
    add(track, noise(rng, 0.05, 0.01), gain=0.8)
    add(track, tone(0.7, 0.16, 95, 30, 0.08), gain=2.2)
    add(track, noise(rng, 1.2, 0.24, low=750), gain=2.4)
    add(track, noise(rng, 0.5, 0.1, low=3000, high=500), at=0.03, gain=0.7)
    return [math.tanh(1.3 * v) for v in track]


def special_fire(rng):
    """A whoosh that swells and crackles."""
    track = silence(0.75)
    whoosh = noise(rng, 0.75, 0.28, low=1100, high=180)
    add(track, [v * min(1, i / 7000) for i, v in enumerate(whoosh)], gain=2.0)
    for _ in range(9):
        add(track, noise(rng, 0.012, 0.002, high=1800), at=rng.uniform(0.08, 0.6), gain=rng.uniform(0.3, 0.8))
    return track


def special_freeze(rng):
    """Small high bells going up, over the creak of ice."""
    track = silence(1.0)
    add(track, noise(rng, 0.3, 0.05, low=6000, high=2200), gain=0.7)
    for i, hertz in enumerate((1760, 2217, 2637, 3520, 4435)):
        add(track, tone(0.6, 0.13, hertz), at=0.05 * i, gain=0.4 - 0.04 * i)
    return track


def combo_bell(rng):
    """Rung by a combo. The game plays it higher with every step."""
    track = silence(0.5)
    for ratio, gain, fade in ((1, 0.6, 0.12), (2.76, 0.25, 0.06), (5.4, 0.12, 0.03)):
        add(track, tone(0.5, fade, 880 * ratio), gain=gain)
    return track


def wave_start(rng):
    return tune([(294, 0.13), (294, 0.13), (440, 0.4)])


def wave_pass(rng):
    return tune([(392, 0.12), (494, 0.12), (587, 0.12), (784, 0.45)])


def level_pass(rng):
    return tune([(392, 0.12), (494, 0.12), (587, 0.12), (784, 0.24), (587, 0.12), (784, 0.24), (988, 0.8)])


def wave_fail(rng):
    return tune([(311, 0.22), (277, 0.22), (233, 0.55)])


def tv_select(rng):
    return tune([(523, 0.05), (784, 0.09)])


def tv_denied(rng):
    return tune([(139, 0.11), (131, 0.2)])


def tv_buy(rng):
    """An old cash register."""
    track = silence(0.8)
    add(track, clack(rng, 700))
    add(track, clack(rng, 900), at=0.07)
    for ratio, gain in ((1, 0.5), (1.5, 0.35), (2.76, 0.2)):
        add(track, tone(0.65, 0.18, 1568 * ratio), at=0.14, gain=gain)
    return track


def tv_unlock(rng):
    """After the cash register: you finished a gun."""
    track = silence(1.7)
    add(track, tune([(392, 0.1), (523, 0.1), (659, 0.1), (784, 0.2), (659, 0.1), (1047, 0.6)]), at=0.45)
    return track


# Loudest point of each sound, from 0 to 1. This is where to balance them against each other.
SOUNDS = {
    pistol_fire: 0.9, pistol_dry: 0.35, pistol_reload: 0.5, pistol_empty: 0.45,
    shotgun_fire: 1.0, shotgun_dry: 0.4, shotgun_reload: 0.5, shotgun_empty: 0.5,
    shotgun_pump_back: 0.55, shotgun_pump_forward: 0.65,
    rifle_fire: 0.75, rifle_dry: 0.35, rifle_reload: 0.5, rifle_empty: 0.45,
    sniper_fire: 1.0, sniper_dry: 0.4, sniper_reload: 0.5, sniper_empty: 0.5,
    mallard_quack: 0.6, duck_pop: 0.85, duck_drop: 0.75, duck_thud: 0.8, duck_splat: 0.95,
    wave_start: 0.35, wave_pass: 0.35, wave_fail: 0.35, level_pass: 0.4,
    combo_bell: 0.3, tv_select: 0.3, tv_denied: 0.3, tv_buy: 0.45, tv_unlock: 0.4,
    special_bounce: 0.55, special_blast: 0.95, special_fire: 0.7, special_freeze: 0.5,
}


if __name__ == "__main__":
    OUT.mkdir(parents=True, exist_ok=True)
    for make, peak in SOUNDS.items():
        # Seeded by name, so running this again gives exactly the same files.
        save(make.__name__, make(random.Random(make.__name__)), peak)
        print("made", make.__name__)
