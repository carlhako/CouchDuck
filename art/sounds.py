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


def pistol_empty(rng):
    """Two falling notes and a dead thud: nothing left, however much you flick."""
    track = silence(0.4)
    add(track, clack(rng, 700), gain=0.7)
    add(track, tone(0.14, 0.07, 330), at=0.04, gain=0.5)
    add(track, tone(0.24, 0.1, 220), at=0.16, gain=0.6)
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


# Loudest point of each sound, from 0 to 1. This is where to balance them against each other.
SOUNDS = {
    pistol_fire: 0.9, pistol_dry: 0.35, pistol_reload: 0.5, pistol_empty: 0.45,
    mallard_quack: 0.6, duck_pop: 0.85, duck_drop: 0.75, duck_thud: 0.8,
    wave_start: 0.35, wave_pass: 0.35, wave_fail: 0.35, level_pass: 0.4,
    combo_bell: 0.3, tv_select: 0.3, tv_denied: 0.3, tv_buy: 0.45,
}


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
