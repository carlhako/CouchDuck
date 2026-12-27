"""Makes every placeholder sound from maths, so they are ours to share. Run: python art/sounds.py"""
import math
import random
import struct
import wave
from pathlib import Path

RATE = 48000
OUT = Path(__file__).resolve().parent.parent / "Assets/CouchDuck/Audio"


def silence(seconds):
    return [0.0] * int(RATE * seconds)


def add(track, sound, at=0.0, gain=1.0):
    start = int(RATE * at)
    for i, value in enumerate(sound[: len(track) - start]):
        track[start + i] += value * gain


def noise(rng, seconds, fade, low=None, high=None):
    """A burst of noise that dies away. `low` keeps what is below that many Hz, `high` what is above."""
    out, below, rumble = [], 0.0, 0.0
    a = 1 - math.exp(-2 * math.pi * low / RATE) if low else 1.0
    b = 1 - math.exp(-2 * math.pi * high / RATE) if high else 0.0
    for i in range(int(RATE * seconds)):
        below += a * (rng.uniform(-1, 1) - below)
        rumble += b * (below - rumble)
        out.append((below - rumble) * math.exp(-i / RATE / fade))
    return out


def tone(seconds, fade, start, end=None, sweep=0.05):
    """A sine that dies away, sliding from `start` to `end` Hz."""
    end, out, phase = end or start, [], 0.0
    for i in range(int(RATE * seconds)):
        t = i / RATE
        phase += 2 * math.pi * (end + (start - end) * math.exp(-t / sweep)) / RATE
        out.append(math.sin(phase) * math.exp(-t / fade))
    return out


def clack(rng, pitch):
    """Two bits of metal meeting."""
    track = silence(0.09)
    add(track, noise(rng, 0.03, 0.004, high=1500), gain=0.8)
    for ratio, gain in ((1, 0.5), (1.52, 0.35), (2.37, 0.2)):
        add(track, tone(0.09, 0.014, pitch * ratio), gain=gain)
    return track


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


# Loudest point of each sound, from 0 to 1. This is where to balance them against each other.
SOUNDS = {pistol_fire: 0.9, pistol_dry: 0.35, pistol_reload: 0.5}


def save(name, track, peak):
    fade = int(RATE * 0.01)
    for i in range(fade):
        track[-1 - i] *= i / fade
    scale = 32767 * peak / max(abs(v) for v in track)
    with wave.open(str(OUT / f"{name}.wav"), "wb") as file:
        file.setnchannels(1)
        file.setsampwidth(2)
        file.setframerate(RATE)
        file.writeframes(b"".join(struct.pack("<h", int(v * scale)) for v in track))


if __name__ == "__main__":
    OUT.mkdir(parents=True, exist_ok=True)
    for make, peak in SOUNDS.items():
        # Seeded by name, so running this again gives exactly the same files.
        save(make.__name__, make(random.Random(make.__name__)), peak)
        print("made", make.__name__)
