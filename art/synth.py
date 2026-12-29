"""The building blocks for art/sounds.py: noise, tones, putting them together, and saving them."""
import math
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


def save(name, track, peak, loops=False):
    """The end fades out, or it clicks. Not for a sound that `loops`, there you would hear the gap."""
    fade = 0 if loops else int(RATE * 0.01)
    for i in range(fade):
        track[-1 - i] *= i / fade
    scale = 32767 * peak / max(abs(v) for v in track)
    with wave.open(str(OUT / f"{name}.wav"), "wb") as file:
        file.setnchannels(1)
        file.setsampwidth(2)
        file.setframerate(RATE)
        file.writeframes(b"".join(struct.pack("<h", int(v * scale)) for v in track))
