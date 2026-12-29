"""The building blocks for art/gun_sounds.py: blasts, struck metal, sliding parts and the open air around a shot.
Every block peaks at 1, so the gains in gun_sounds.py say how loud a layer really is."""
import math

from synth import RATE, add, noise, silence, tone


def level(track):
    loudest = max(abs(v) for v in track) or 1.0
    return [v / loudest for v in track]


def squash(track, drive, dulls):
    """Pushes a shot against the ceiling. It gets thicker and louder, and small speakers can play its bass.
    Its hiss is gone after about `dulls` seconds, before the low part, and it fades to nothing at the end."""
    count, below, out = len(track), 0.0, []
    for i, value in enumerate(level(track)):
        cutoff = 1200 + 15000 * math.exp(-i / RATE / dulls)
        below += (1 - math.exp(-2 * math.pi * cutoff / RATE)) * (math.tanh(drive * value) - below)
        out.append(below * min(1, 2 * (count - i) / count))
    return level(out)


def blast(seconds):
    """The pressure wave out of the barrel: a wall, then a dip. Longer is a bigger barrel."""
    return [(1 - t) * math.exp(-t) for t in (i / RATE / seconds for i in range(int(RATE * seconds * 6)))]


def burst(rng, seconds, fade, low=None, high=None):
    return level(noise(rng, seconds, fade, low, high))


def boom(seconds, fade, start, end, sweep=0.03):
    return level(tone(seconds, fade, start, end, sweep))


def strike(rng, pitch, ring=0.012, weight=0.5):
    """Metal hitting metal: a tick, a handful of notes that do not fit together, and a small second bounce.
    `ring` is how long it sings in seconds, `weight` how much of a dull thud is under it."""
    hit = silence(0.05 + ring * 6)
    add(hit, burst(rng, 0.012, 0.0018, high=1800), gain=0.7)
    for ratio, gain in ((1, 0.5), (1.47, 0.45), (2.09, 0.4), (2.76, 0.3), (3.9, 0.22), (5.3, 0.12)):
        hertz = pitch * ratio * rng.uniform(0.96, 1.04)
        if hertz < RATE * 0.4:
            add(hit, tone(len(hit) / RATE, ring / ratio ** 0.5, hertz), gain=gain * rng.uniform(0.7, 1))
    add(hit, boom(0.05, 0.012, 260, 130, 0.01), gain=weight)
    track = silence(len(hit) / RATE + 0.015)
    add(track, hit)
    add(track, hit, at=rng.uniform(0.007, 0.012), gain=0.3)
    return level(track)


def scrape(rng, seconds, low=5000, high=1200):
    """Two parts sliding along each other. It is rough, not a smooth hiss, and swells in the middle."""
    grit, out = 0.0, []
    for i, value in enumerate(noise(rng, seconds, 10, low, high)):
        if i % 90 == 0:
            grit = rng.uniform(0.25, 1)
        out.append(value * grit * math.sin(math.pi * i / RATE / seconds))
    return level(out)


def rolling(rng, seconds, fade, bright, dark):
    """The shot rolling away over the marsh: it swells, gets duller as it goes, and is never quite even."""
    first, second, wobble, aim, out = 0.0, 0.0, 1.0, 1.0, []
    for i in range(int(RATE * seconds)):
        t = i / RATE
        cutoff = dark + (bright - dark) * math.exp(-t / fade)
        a = 1 - math.exp(-2 * math.pi * cutoff / RATE)
        first += a * (rng.uniform(-1, 1) - first)
        second += a * (first - second)
        if i % 1900 == 0:
            aim = rng.uniform(0.55, 1.25)
        wobble += 0.0008 * (aim - wobble)
        # Dull noise is quieter, which would make the sound die twice as fast as `fade` says.
        out.append(second / math.sqrt(a) * wobble * min(1, t / 0.012) * math.exp(-t / fade))
    return level(out)


def echo(track, bright):
    """The same sound coming back from far away, with only the dull part left."""
    a, first, second, out = 1 - math.exp(-2 * math.pi * bright / RATE), 0.0, 0.0, []
    for i, value in enumerate(track):
        first += a * (value - first)
        second += a * (first - second)
        # Trees and hills are not one flat wall, so it comes back soft. A hard start sounds like a second shot.
        out.append(second * min(1, i / RATE / 0.05))
    return level(out)


def two_notes(rng, high, low, pitch):
    """A dead thud and two falling notes: nothing left, however much you flick."""
    track = silence(0.46)
    add(track, strike(rng, pitch, 0.008, 0.9), gain=0.8)
    for hertz, at, fade in ((high, 0.05, 0.06), (low, 0.17, 0.09)):
        for harmonic, gain in ((1, 0.5), (2, 0.16), (3, 0.09)):
            note = tone(0.46 - at, fade / harmonic ** 0.5, hertz * harmonic)
            add(track, [v * min(1, i / 150) for i, v in enumerate(note)], at=at, gain=gain)
    return track
