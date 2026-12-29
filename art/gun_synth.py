"""The building blocks for art/gun_sounds.py: cutting up recordings, pressing them loud, and a little struck metal."""
import math
import struct
import wave
from pathlib import Path

from synth import RATE, add, noise, silence, tone

RECORDINGS = Path(__file__).resolve().parent / "recordings"


def level(track):
    loudest = max(abs(v) for v in track) or 1.0
    return [v / loudest for v in track]


def cut(name, start=0.0, seconds=None, speed=1.0):
    """A piece of a recording, loudest point at 1. Below 1, `speed` makes it slower, deeper and heavier."""
    with wave.open(str(RECORDINGS / f"{name}.wav"), "rb") as file:
        count = file.getnframes()
        track = [v / 32768 for v in struct.unpack(f"<{count}h", file.readframes(count))]
    begin = int(RATE * start)
    track = track[begin : begin + int(RATE * seconds)] if seconds else track[begin:]
    if speed != 1.0:
        track = [
            track[int(at)] * (1 - at % 1) + track[int(at) + 1] * (at % 1)
            for at in (i * speed for i in range(int((len(track) - 1) / speed)))
        ]
    # A cut in the middle of a sound clicks, unless both ends are smooth.
    count, rise, fall = len(track), 48, min(len(track) // 3, 960)
    return level([v * min(1, i / rise) * min(1, (count - i) / fall) for i, v in enumerate(track)])


def press(track, drive):
    """A real shot is one short spike with a quiet rest. This holds the spike down so the rest comes up, which is
    what makes it loud. A higher `drive` is a bigger wall of sound. The last third fades to nothing."""
    count, rumble, out = len(track), 0.0, []
    keep = 1 - math.exp(-2 * math.pi * 45 / RATE)
    for i, value in enumerate(level(track)):
        # Wind against the microphone. You cannot hear it, but it uses up room.
        rumble += keep * (value - rumble)
        out.append(math.tanh(drive * (value - rumble)) * min(1, 3 * (count - i) / count))
    return level(out)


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
