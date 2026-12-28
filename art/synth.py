"""The building blocks for art/sounds.py: noise, tones, clacks, quacks and horns, and saving them."""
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


def clack(rng, pitch):
    """Two bits of metal meeting."""
    track = silence(0.09)
    add(track, noise(rng, 0.03, 0.004, high=1500), gain=0.8)
    for ratio, gain in ((1, 0.5), (1.52, 0.35), (2.37, 0.2)):
        add(track, tone(0.09, 0.014, pitch * ratio), gain=gain)
    return track


def voice(rng, seconds, pitch_at, rasp=0.25):
    """A buzzing throat pushed through a beak-shaped mouth. `pitch_at` gives the pitch at 0 to 1 of the way."""
    count, phase, buzz = int(RATE * seconds), 0.0, []
    for i in range(count):
        phase = (phase + pitch_at(i / count) / RATE) % 1
        buzz.append((1 if phase < 0.22 else -0.28) + rng.uniform(-rasp, rasp))
    out = [0.0] * count
    for hertz, width, gain in ((950, 260, 1.0), (1650, 320, 0.8), (2700, 500, 0.35)):
        r = math.exp(-math.pi * width / RATE)
        a, b, y1, y2 = 2 * r * math.cos(2 * math.pi * hertz / RATE), -r * r, 0.0, 0.0
        for i, x in enumerate(buzz):
            y = (1 - r) * x + a * y1 + b * y2
            y1, y2 = y, y1
            out[i] += y * gain
    return [v * min(1, i / 400) * min(1, (count - i) / (count * 0.45)) for i, v in enumerate(out)]


def horn(seconds, hertz):
    """A soft toy trumpet."""
    count = int(RATE * seconds)
    return [
        sum(math.sin(2 * math.pi * hertz * n * i / RATE) / n ** 1.4 for n in range(1, 6))
        * min(1, i / 600) * min(1, (count - i) / 2400)
        for i in range(count)
    ]


def tune(notes):
    track, at = silence(sum(length for _, length in notes)), 0.0
    for hertz, length in notes:
        add(track, horn(length, hertz), at=at)
        at += length
    return track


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
