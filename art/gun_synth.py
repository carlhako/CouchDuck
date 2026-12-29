"""The building blocks only art/gun_sounds.py needs: a boom, and a little struck metal."""
from recorded import level
from synth import RATE, add, noise, silence, tone


def boom(seconds, fade, start, end, sweep=0.03):
    return level(tone(seconds, fade, start, end, sweep))


def strike(rng, pitch, ring=0.012, weight=0.5):
    """Metal hitting metal: a tick, a handful of notes that do not fit together, and a small second bounce.
    `ring` is how long it sings in seconds, `weight` how much of a dull thud is under it."""
    hit = silence(0.05 + ring * 6)
    add(hit, level(noise(rng, 0.012, 0.0018, high=1800)), gain=0.7)
    for ratio, gain in ((1, 0.5), (1.47, 0.45), (2.09, 0.4), (2.76, 0.3), (3.9, 0.22), (5.3, 0.12)):
        hertz = pitch * ratio * rng.uniform(0.96, 1.04)
        if hertz < RATE * 0.4:
            add(hit, tone(len(hit) / RATE, ring / ratio ** 0.5, hertz), gain=gain * rng.uniform(0.7, 1))
    add(hit, boom(0.05, 0.012, 260, 130, 0.01), gain=weight)
    track = silence(len(hit) / RATE + 0.015)
    add(track, hit)
    add(track, hit, at=rng.uniform(0.007, 0.012), gain=0.3)
    return level(track)


def two_notes(rng, high, low, pitch):
    """A dead thud and two falling notes: nothing left, however much you flick."""
    track = silence(0.46)
    add(track, strike(rng, pitch, 0.008, 0.9), gain=0.8)
    for hertz, at, fade in ((high, 0.05, 0.06), (low, 0.17, 0.09)):
        for harmonic, gain in ((1, 0.5), (2, 0.16), (3, 0.09)):
            note = tone(0.46 - at, fade / harmonic ** 0.5, hertz * harmonic)
            add(track, [v * min(1, i / 150) for i, v in enumerate(note)], at=at, gain=gain)
    return track
