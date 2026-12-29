"""The building blocks for sounds made from art/recordings: cutting pieces out, bending, cleaning and pressing them loud."""
import math
import struct
import wave
from pathlib import Path

from synth import RATE, add, silence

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


def bend(track, start, end):
    """Plays a sound at a speed that slides from `start` to `end`, so its pitch slides too."""
    out, at, last = [], 0.0, len(track) - 1
    while at < last:
        i = int(at)
        out.append(track[i] * (1 - at % 1) + track[i + 1] * (at % 1))
        at += start + (end - start) * at / last
    return out


def thin(track, hertz):
    """Takes away what is below that many Hz: wind, traffic, and the hum of a room."""
    keep = 1 - math.exp(-2 * math.pi * hertz / RATE)
    for _ in range(2):
        rumble, out = 0.0, []
        for value in track:
            rumble += keep * (value - rumble)
            out.append(value - rumble)
        track = out
    return level(track)


def echo(track, seconds, gain=0.3):
    """The trees across the marsh answer, a few times and duller every time. `seconds` is how long it all takes."""
    out = silence(seconds)
    add(out, track)
    answer = track
    for i, at in enumerate((0.11, 0.19, 0.31, 0.46)):
        dull, below = [], 0.0
        for value in answer:
            below += 0.22 * (value - below)
            dull.append(below)
        answer = dull
        add(out, answer, at=at, gain=gain * 0.75 ** i)
    return out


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
