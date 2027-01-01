"""Makes every sound in the game. Run: python art/sounds.py, or add the start of a name to make only those: python art/sounds.py blimp
The guns are in gun_sounds.py. Nearly everything starts from a real recording in art/recordings."""
import math
import random
import sys

from gun_sounds import GUN_SOUNDS
from recorded import bend, cut, echo, press, thin
from synth import OUT, RATE, add, noise, save, silence, tone


def quack(name, speed=1.0):
    """A real mallard, without the pond around it. A higher `speed` sounds like a smaller duck."""
    return thin(cut(name, speed=speed), 260)


def mallard_quack_1(rng):
    return quack("quack_1")


def mallard_quack_2(rng):
    return quack("quack_2")


def mallard_quack_3(rng):
    return quack("quack_3")


def mallard_quack_4(rng):
    return quack("quack_4")


def teal_quack_1(rng):
    return quack("quack_1", 1.55)


def teal_quack_2(rng):
    return quack("quack_2", 1.6)


def teal_quack_3(rng):
    return quack("quack_3", 1.5)


def teal_quack_4(rng):
    """In too much of a hurry for one quack at a time."""
    track = silence(0.5)
    add(track, quack("quack_4", 1.6))
    add(track, quack("quack_2", 1.7), at=0.16, gain=0.85)
    return track


def in_bucket(track):
    """The same quack with a bucket over it. The metal throws it back a few hundred times a second, which makes it hollow."""
    out, lengths = list(track) + silence(0.12), (113, 151)
    for i in range(len(out)):
        out[i] += sum(0.36 * out[i - length] for length in lengths if i >= length)
    return thin(out, 200)


def bucket_quack_1(rng):
    return in_bucket(quack("quack_1", 0.86))


def bucket_quack_2(rng):
    return in_bucket(quack("quack_2", 0.82))


def bucket_quack_3(rng):
    return in_bucket(quack("quack_3", 0.88))


def bucket_quack_4(rng):
    return in_bucket(quack("quack_4", 0.84))


def duck_clang(rng):
    """A bullet on a bucket: a hard knock, and a thin metal wall that rings after it, out of tune."""
    track = silence(0.9)
    add(track, cut("pump", 0.045, 0.06, 1.3), gain=0.6)
    add(track, noise(rng, 0.05, 0.008, high=2500), gain=0.5)
    # A bucket is not a bell: its notes do not fit together, and the high ones die first.
    for hertz, fade, gain in ((415, 0.16, 0.7), (668, 0.2, 0.8), (1105, 0.17, 0.9), (1130, 0.15, 0.6), (1790, 0.11, 0.6), (2620, 0.08, 0.45), (3870, 0.05, 0.3)):
        add(track, tone(0.85, fade, hertz * 1.015, hertz, 0.02), gain=gain * 0.4)
    add(track, thin(cut("counter_bell", 0.0, 0.5, 0.62), 600), gain=0.2)
    return press(track, 1.8)


def helium(name, speed, rub):
    """A duck full of gas: its quack is squeezed out higher and higher, and the rubber squeaks along at `rub` Hz."""
    voice = thin(bend(cut(name), speed, speed * 1.3), 500)
    track = list(voice) + silence(0.1)
    # Rubber sticks and slips, so it squeaks in little jerks.
    squeak = tone(0.16, 0.07, rub, rub * 1.5, 0.08)
    add(track, [v * (0.6 + 0.4 * math.sin(2 * math.pi * 70 * i / RATE)) for i, v in enumerate(squeak)], at=0.7 * len(voice) / RATE, gain=0.3)
    return track


def balloon_quack_1(rng):
    return helium("quack_1", 1.9, 1150)


def balloon_quack_2(rng):
    return helium("quack_2", 2.05, 1300)


def balloon_quack_3(rng):
    return helium("quack_3", 1.85, 1050)


def balloon_quack_4(rng):
    return helium("quack_4", 2.0, 1400)


def duck_bang(rng):
    """A balloon the size of a duck: a crack that hurts, a thump behind it, and rubber that flaps away."""
    track = silence(1.5)
    add(track, noise(rng, 0.06, 0.009, high=1200), gain=1.0)
    add(track, tone(0.4, 0.08, 210, 45, 0.04), gain=0.9)
    add(track, cut("blast_near", speed=0.8), gain=0.9)
    add(track, cut("shotgun_far", speed=0.8), at=0.01, gain=0.9)
    add(track, cut("blast_far", 0.05, 1.3, 1.1), at=0.04, gain=0.6)
    # What is left of the neck of the balloon blows a raspberry.
    flap = bend(thin(cut("bike_horn", 0.01, 0.4), 500), 2.6, 1.1)
    add(track, [v * (1 if math.sin(2 * math.pi * 34 * i / RATE) > -0.2 else 0.15) for i, v in enumerate(flap)], at=0.12, gain=0.3)
    return press(track, 7)


def golden(name, speed, notes):
    """A quack that is far too pleased with itself, with little bells behind it, so you hear that this one is different."""
    voice = quack(name, speed)
    track = list(voice) + silence(0.9)
    for i, semitones in enumerate(notes):
        add(track, thin(cut("counter_bell", 0.0, 0.6, 1.5 * 2 ** (semitones / 12)), 1200), at=0.05 + 0.075 * i, gain=0.4)
    return track


def golden_quack_1(rng):
    return golden("quack_1", 1.2, (0, 4, 7, 12))


def golden_quack_2(rng):
    return golden("quack_2", 1.25, (12, 7, 4, 7))


def golden_quack_3(rng):
    return golden("quack_3", 1.15, (4, 7, 12, 16))


def golden_quack_4(rng):
    return golden("quack_4", 1.2, (7, 12, 7, 12))


def bonus_hit(rng):
    """You got the rare one: a bell, and a purse full of coins that falls open."""
    track = silence(1.7)
    for i, semitones in enumerate((0, 4, 7, 12)):
        add(track, thin(cut("typewriter_bell", 0.0, 0.9, 2 ** (semitones / 12)), 500), at=0.07 * i, gain=0.5)
    add(track, thin(cut("coins", 0.02, 0.9), 500), at=0.25, gain=0.7)
    add(track, thin(cut("coins", 0.02, 0.8, 1.25), 700), at=0.6, gain=0.5)
    return echo(track, 1.7, 0.2)


def airship(name, speed, horn):
    """A duck of nine metres. The quack is so slow that it groans, and the horn of the ship blows along with it."""
    voice = thin(cut(name, speed=speed), 70)
    track = list(voice) + silence(0.5)
    add(track, bend(cut("bike_horn", 0.01, 0.42), horn, horn * 0.86), at=0.04, gain=0.55)
    add(track, tone(len(voice) / RATE, 0.5, 74, 58, 0.3), gain=0.45)
    return echo(press(track, 2), len(track) / RATE + 0.9, 0.25)


def crowd(rng, name, count, seconds, speed, gain=0.5):
    """Lots of small ducks at once. No two of them quack at the same speed."""
    track = silence(seconds + 0.6)
    for i in range(count):
        voice = quack(rng.choice(("quack_1", "quack_2", "quack_3", "quack_4", name)), speed * rng.uniform(0.85, 1.25))
        add(track, voice, at=rng.uniform(0, seconds), gain=gain * rng.uniform(0.3, 1))
    return track


def flock_quack_1(rng):
    return crowd(rng, "quack_1", 14, 0.7, 1.45)


def flock_quack_2(rng):
    return crowd(rng, "quack_2", 16, 0.8, 1.55)


def flock_quack_3(rng):
    return crowd(rng, "quack_3", 12, 0.6, 1.4)


def flock_quack_4(rng):
    return crowd(rng, "quack_startled", 15, 0.8, 1.5)


def flock_wings(rng):
    """Six hundred wings. It goes on and on: every beat fits a whole number of times, and the noise fades over from its end into its start."""
    seconds, over = 3.0, int(RATE * 0.4)
    count = int(RATE * seconds)
    air = noise(rng, seconds + 0.4, 1e6, low=1500, high=250)
    for i in range(over):
        air[i] = air[i] * math.sqrt(i / over) + air[count + i] * math.sqrt(1 - i / over)
    # Groups of them that beat at nearly the same speed.
    beats = [(rng.randint(20, 34), rng.uniform(0, 2 * math.pi)) for _ in range(9)]
    return [air[i] * (0.35 + sum(max(0.0, math.sin(2 * math.pi * times * i / count + start)) ** 2 for times, start in beats) / 5) for i in range(count)]


def flock_form(rng):
    """They pull together: a rush of wings that swells up and stops at once."""
    track = silence(1.5)
    air = noise(rng, 1.2, 1e6, low=2600, high=400)
    size = len(air)
    add(track, [v * (i / size) ** 2 * (0.6 + 0.4 * math.sin(2 * math.pi * (9 + 14 * i / size) * i / RATE)) * min(1, (size - i) / 1500) for i, v in enumerate(air)], gain=2.2)
    add(track, bend(cut("whoosh", speed=0.8), 0.8, 1.3), at=0.55, gain=0.7)
    add(track, tone(0.35, 0.12, 95, 60, 0.05), at=1.15, gain=0.5)
    return track


def flock_break(rng):
    """The leader is gone and everybody screams: a big gust, and a hundred startled quacks that spread out."""
    track = silence(2.6)
    add(track, cut("whoosh", speed=0.62), gain=0.9)
    gust = noise(rng, 1.8, 0.5, low=3000, high=300)
    add(track, [v * min(1, i / 1200) for i, v in enumerate(gust)], gain=1.5)
    for i in range(46):
        name = rng.choice(("quack_startled", "quack_1", "quack_3", "quack_startled"))
        add(track, quack(name, rng.uniform(1.4, 2.2)), at=0.03 + 1.7 * rng.random() ** 1.7, gain=0.5 * rng.uniform(0.4, 1))
    return press(track, 1.8)


def flock_hit(rng):
    """A shot into the crowd: a wet smack, and a row of small ones after it as they bump into each other."""
    track = silence(0.75)
    add(track, cut("splat_wet", 0.1, 0.3, 1.2), gain=0.8)
    for i in range(6):
        add(track, cut("body_fall", 0.16, 0.12, rng.uniform(1.5, 2.1)), at=0.03 + 0.055 * i + rng.uniform(0, 0.02), gain=0.7 * 0.85 ** i)
        add(track, quack("quack_startled", rng.uniform(1.8, 2.3)), at=0.05 + 0.06 * i, gain=0.18)
    return press(track, 1.8)


def flock_beaten(rng):
    """No shape left to make. They all fly home, and the quacks get fewer and higher."""
    track = silence(4.0)
    gust = noise(rng, 3.6, 1.1, low=2400, high=300)
    add(track, [v * min(1, i / 6000) for i, v in enumerate(gust)], gain=1.2)
    for i in range(38):
        when = 3.0 * rng.random() ** 1.4
        add(track, quack(rng.choice(("quack_laugh", "quack_1", "quack_startled")), rng.uniform(1.5, 1.8) + 0.25 * when)[: RATE // 2], at=when, gain=0.5 * (1 - when / 3.6))
    return track


def order(name, speed):
    """A quack that is used to being obeyed, and a blow on the horn of the band."""
    voice = quack(name, speed)
    track = list(voice) + silence(0.35)
    add(track, bend(thin(cut("bugle_d5", 0.0, 0.28), 300), 1.5, 1.52), at=0.06, gain=0.45)
    return track


def leader_quack_1(rng):
    return order("quack_1", 0.95)


def leader_quack_2(rng):
    return order("quack_2", 0.98)


def leader_quack_3(rng):
    return order("quack_3", 0.92)


def leader_quack_4(rng):
    return order("quack_startled", 1.0)


def blimp_quack_1(rng):
    return airship("quack_1", 0.4, 0.42)


def blimp_quack_2(rng):
    return airship("quack_2", 0.36, 0.38)


def blimp_quack_3(rng):
    return airship("quack_3", 0.42, 0.45)


def blimp_quack_4(rng):
    return airship("quack_startled", 0.44, 0.4)


def blimp_drone(rng):
    """An old engine that turns a wooden propeller. It goes on and on: everything in it fits a whole number of times."""
    seconds, count = 2.0, int(RATE * 2.0)
    air = noise(rng, seconds, 1e6, low=900, high=120)
    track = []
    for i in range(count):
        t = i / RATE
        # Three blades that chop the air, and an engine that is not quite in step with them.
        chop = 0.5 - 0.5 * math.cos(2 * math.pi * 13 * t)
        engine = sum(math.sin(2 * math.pi * 52 * step * t) / step for step in (1, 2, 3, 5))
        track.append(engine * (0.45 + 0.55 * chop) + 1.6 * air[i] * chop ** 3)
    # Only the noise does not fit, but it starts and ends in between two blades, where it is silent.
    return track


def blimp_boing(rng):
    """A bullet that bounces off a very big rubber duck."""
    track = silence(0.75)
    add(track, tone(0.08, 0.02, 420, 120, 0.02), gain=0.7)
    phase = 0.0
    for i in range(int(RATE * 0.7)):
        t = i / RATE
        # The skin swings back and forth, slower and slower.
        phase += 2 * math.pi * (155 + 95 * math.sin(2 * math.pi * (17 - 9 * t) * t) * math.exp(-t / 0.3) + 60 * t) / RATE
        track[i] += (math.sin(phase) + 0.4 * math.sin(2 * phase)) * math.exp(-t / 0.17) * min(1, i / 100)
    return track


def blimp_hiss(rng):
    """A hit on the target: the bullet goes in with a pop, and air comes out with a squeal."""
    track = silence(0.9)
    add(track, noise(rng, 0.05, 0.01, high=900), gain=1.0)
    add(track, tone(0.15, 0.04, 240, 70, 0.03), gain=0.9)
    air = noise(rng, 0.85, 0.26, low=7000, high=2200)
    add(track, [v * min(1, i / 500) for i, v in enumerate(air)], at=0.03, gain=1.0)
    squeal = bend(thin(cut("bike_horn", 0.01, 0.4), 700), 3.4, 2.2)
    add(track, [v * (1 - i / len(squeal)) for i, v in enumerate(squeal)], at=0.05, gain=0.25)
    return press(track, 1.6)


def blimp_flee(rng):
    """A balloon that somebody let go of, the size of a bus. It blows a raspberry all the way to the horizon."""
    seconds, phase, track = 2.8, 0.0, []
    air = noise(rng, seconds, 1.6, low=3500, high=500)
    for i in range(int(RATE * seconds)):
        t = i / RATE
        # The lips of the balloon flap, slower as it runs empty, with a wobble in it.
        phase += (64 - 13 * t + 16 * math.sin(2 * math.pi * 2.3 * t) + 7 * math.sin(2 * math.pi * 7.1 * t)) / RATE
        flap = max(0.0, 1 - 3.2 * (phase % 1))
        track.append((flap * 2 - 0.6 + air[i] * (0.4 + flap)) * min(1, i / 900) * (1 - t / seconds) ** 0.7)
    return press(thin(track, 60), 1.8)


def blimp_crash(rng):
    """It meets the lake: a blow you feel, a wall of water that goes up, and comes down again for a long time."""
    track = silence(3.4)
    add(track, tone(0.9, 0.2, 80, 30, 0.08), gain=1.0)
    add(track, cut("blast_far", 0.05, 2.0, 0.7), gain=0.6)
    add(track, cut("body_fall", 0.16, 0.34, 0.5), gain=0.8)
    add(track, cut("splat_wet", 0.1, 0.6, 0.45), at=0.03, gain=0.6)
    for at, fade, low, gain in ((0.02, 0.35, 4200, 1.0), (0.7, 0.55, 3000, 0.6)):
        hiss = noise(rng, 2.6, fade, low=low, high=350)
        add(track, [v * min(1, i / 3000) for i, v in enumerate(hiss)], at=at, gain=gain)
    for i in range(26):
        start = rng.uniform(140, 520)
        add(track, tone(0.16, 0.04, start, start * rng.uniform(1.3, 1.9), 0.05), at=0.5 + 0.09 * i + rng.uniform(0, 0.06), gain=0.3 * 0.93 ** i)
    return press(track, 2.2)


def granny(name, speed, creak):
    """A goose of six metres, and not a young one: a low honk that breaks in the middle, and shakes."""
    voice = thin(cut(name, speed=speed), 90)
    track = list(voice) + silence(0.4)
    add(track, bend(thin(cut("bike_horn", 0.01, 0.4), 150), creak, creak * 1.35), at=0.05, gain=0.5)
    shaky = [v * (0.75 + 0.25 * math.sin(2 * math.pi * 11 * i / RATE)) for i, v in enumerate(track)]
    return echo(press(shaky, 1.8), len(track) / RATE + 0.7, 0.22)


def goose_quack_1(rng):
    return granny("quack_1", 0.56, 0.55)


def goose_quack_2(rng):
    return granny("quack_2", 0.5, 0.5)


def goose_quack_3(rng):
    return granny("quack_3", 0.58, 0.6)


def goose_quack_4(rng):
    return granny("quack_startled", 0.62, 0.52)


def goose_breath(rng):
    """She breathes in, and goes on breathing in. This is the warning, so it climbs all the way and then stops."""
    seconds = 1.2
    air = noise(rng, seconds, 1e6, low=2600, high=350)
    size = len(air)
    # Old lungs rattle a bit.
    track = [v * (i / size) ** 1.3 * (0.8 + 0.2 * math.sin(2 * math.pi * 23 * i / RATE)) * min(1, (size - i) / 900) * 2.4 for i, v in enumerate(air)]
    phase = 0.0
    for i in range(size):
        phase += (170 + 420 * (i / size) ** 1.6) / RATE
        track[i] += 0.4 * math.sin(2 * math.pi * phase) * (i / size) ** 2 * min(1, (size - i) / 900)
    return track


def goose_honk(rng):
    """The honk. Two horns and a duck that nearly agree about the note, held for as long as her beak is open."""
    seconds = 2.4
    track, count = silence(seconds + 0.1), int(RATE * seconds)
    phases = [0.0] * 4
    for i in range(count):
        t = i / RATE
        # Up into the note, a wobble while it lasts, and down again when the air runs out.
        note = 196 * (0.82 + 0.18 * min(1, t / 0.09)) * (1 + 0.018 * math.sin(2 * math.pi * 6.2 * t)) * (1 - 0.16 * max(0.0, (t - 1.9) / 0.5))
        value = 0.0
        for k, (step, gain) in enumerate(((1, 0.55), (1.012, 0.55), (1.5, 0.35), (2.02, 0.25))):
            phases[k] += note * step / RATE
            # A reed: open for a moment, shut for the rest.
            value += gain * (math.tanh(5 * math.sin(2 * math.pi * phases[k]) - 2.2) + 0.6)
        track[i] += value * min(1, t / 0.03) * min(1, (seconds - t) / 0.12) * (0.8 + 0.2 * math.sin(2 * math.pi * 27 * t))
    track = thin(track, 120)
    # The start of it is a real one.
    add(track, thin(cut("quack_startled", 0.02, 0.4, 0.55), 100), gain=0.9)
    add(track, bend(thin(cut("bike_horn", 0.01, 0.42), 150), 0.62, 0.5), at=0.02, gain=0.7)
    return echo(press(track, 1.6), seconds + 0.9, 0.3)


def goose_pomf(rng):
    """A bullet that ends up in a pillow."""
    track = silence(0.35)
    add(track, tone(0.2, 0.045, 170, 70, 0.03), gain=0.9)
    puff = noise(rng, 0.3, 0.06, low=1100, high=120)
    add(track, [v * min(1, i / 250) for i, v in enumerate(puff)], gain=2.0)
    return track


def goose_ouch(rng):
    """Right in the open beak: a wet smack, and the honk turns into a squawk."""
    track = silence(0.8)
    add(track, cut("splat_wet", 0.1, 0.3, 0.9), gain=0.8)
    add(track, tone(0.15, 0.04, 220, 60, 0.03), gain=0.9)
    add(track, bend(thin(cut("quack_startled", 0.02, 0.42), 200), 0.75, 1.15), at=0.02, gain=0.9)
    return press(track, 2)


def goose_flee(rng):
    """She has never been treated like this. It goes on until she is over the hills."""
    track = silence(3.0)
    for i, (at, speed) in enumerate(((0.0, 0.8), (0.4, 0.72), (0.75, 0.86), (1.2, 0.7), (1.55, 0.8), (2.0, 0.66), (2.35, 0.74))):
        add(track, bend(thin(cut(("quack_startled", "quack_1", "quack_4")[i % 3], 0.0, 0.42), 150), speed, speed * 0.8), at=at, gain=1 - 0.1 * i)
    gust = noise(rng, 2.6, 0.9, low=1600, high=150)
    add(track, [v * min(1, i / 2500) * (0.5 + 0.5 * max(0, math.sin(2 * math.pi * 4.5 * i / RATE))) for i, v in enumerate(gust)], gain=1.6)
    return press(track, 1.7)


def goose_strike(rng):
    """Lightning right in front of you: a crack like a whip, a blow, and then something sizzles in the pan."""
    track = silence(4.5)
    for i in range(7):
        add(track, noise(rng, 0.09, 0.012, high=1500), at=0.018 * i + rng.uniform(0, 0.012), gain=1.0 - 0.1 * i)
    add(track, tone(1.0, 0.22, 95, 30, 0.08), at=0.06, gain=1.0)
    add(track, cut("blast_near", speed=0.6), at=0.05, gain=0.9)
    add(track, cut("shotgun_far", speed=0.5), at=0.06, gain=0.8)
    for at, gain in ((0.1, 1.0), (0.8, 0.7), (1.6, 0.45)):
        roll = noise(rng, 2.6, 0.7, low=150, high=28)
        add(track, [v * min(1, j / 3000) for j, v in enumerate(roll)], at=at, gain=gain * 6)
    add(track, thin(cut("petrol", 0.3, 1.9, 1.2), 1500), at=0.9, gain=0.35)
    return press(track, 2.5)


def in_egg(name, speed):
    """Somebody who is not born yet, and has a lot to say about it."""
    voice = thin(cut(name, speed=speed), 700)
    out, length = list(voice) + silence(0.08), 61
    for i in range(length, len(out)):
        out[i] += 0.5 * out[i - length]
    return out


def egg_quack_1(rng):
    return in_egg("quack_1", 2.3)


def egg_quack_2(rng):
    return in_egg("quack_2", 2.5)


def egg_quack_3(rng):
    return in_egg("quack_3", 2.2)


def egg_quack_4(rng):
    track = silence(0.4)
    add(track, in_egg("quack_4", 2.4))
    add(track, in_egg("quack_1", 2.6), at=0.12, gain=0.9)
    return track


def egg_hatch(rng):
    """The shell gives way: a few cracks, faster and faster, and three small voices at once."""
    track = silence(0.9)
    for i, at in enumerate((0.0, 0.09, 0.15, 0.19, 0.22)):
        add(track, noise(rng, 0.03, 0.005, high=1800), at=at, gain=0.6 + 0.1 * i)
        add(track, thin(cut("ice", 0.1 + 0.12 * i, 0.09, 1.5), 700), at=at, gain=0.6)
    for at, speed in ((0.24, 1.9), (0.31, 2.2), (0.37, 2.0)):
        add(track, quack("quack_startled", speed)[: int(RATE * 0.3)], at=at, gain=0.6)
    return track


def egg_bang(rng):
    """An egg that was in the microwave for too long."""
    track = silence(1.3)
    add(track, noise(rng, 0.05, 0.008, high=1500), gain=0.9)
    add(track, tone(0.4, 0.08, 230, 48, 0.04), gain=0.9)
    add(track, cut("blast_near", speed=0.85), gain=0.8)
    add(track, cut("blast_far", 0.05, 1.1, 1.2), at=0.04, gain=0.5)
    add(track, cut("splat_long", 0.05, 0.9, 1.1), at=0.03, gain=0.9)
    return press(track, 5)


def on_the_radio(name, speed):
    """A pilot who reports to nobody: all the low notes are gone, the rest is far too loud, and the button clicks before and after."""
    voice = press(thin(cut(name, speed=speed), 750), 3)
    track = silence(len(voice) / RATE + 0.16)
    add(track, cut("light_switch", 0.0, 0.05, 1.6), gain=0.4)
    add(track, voice, at=0.05, gain=0.9)
    add(track, cut("light_switch", 0.0, 0.05, 1.3), at=len(voice) / RATE + 0.07, gain=0.5)
    return track


def bomber_quack_1(rng):
    return on_the_radio("quack_1", 0.8)


def bomber_quack_2(rng):
    return on_the_radio("quack_2", 0.76)


def bomber_quack_3(rng):
    return on_the_radio("quack_3", 0.82)


def bomber_quack_4(rng):
    """He finds this funny."""
    return on_the_radio("quack_laugh", 0.9)


def falling(high, low):
    """The whistle of a bomb in an old cartoon: it slides down, and trembles more the lower it gets."""
    track, phase, seconds = silence(1.5), 0.0, 1.5
    for i in range(len(track)):
        t = i / RATE
        hertz = high + (low - high) * (t / seconds) ** 1.3
        phase += 2 * math.pi * hertz * (1 + 0.012 * t * math.sin(2 * math.pi * 7 * t)) / RATE
        # Comes in quickly and is gone at the end.
        loud = min(1, t / 0.04) * min(1, (seconds - t) / 0.25)
        track[i] = (math.sin(phase) + 0.25 * math.sin(2 * phase)) * loud * 0.7
    add(track, thin(cut("whoosh", speed=0.7), 900), gain=0.15)
    return track


def rotten_quack_1(rng):
    return falling(2100, 760)


def rotten_quack_2(rng):
    return falling(2250, 800)


def rotten_quack_3(rng):
    return falling(1980, 700)


def rotten_quack_4(rng):
    return falling(2160, 840)


def gun_splat(rng):
    """A rotten egg meets a gun: a knock on metal, and then far more slime than fits in an egg."""
    track = silence(1.1)
    add(track, tone(0.2, 0.05, 210, 60, 0.03), gain=0.9)
    add(track, cut("reload_rifle", 0.05, 0.08, 0.8), gain=0.35)
    add(track, cut("splat_heavy", 0.0, 0.7), gain=0.9)
    add(track, cut("splat_wet", 0.1, 0.6, 0.85), at=0.06, gain=0.8)
    return press(track, 3)


def gun_stuck(rng):
    """The trigger of a gun that is full of egg."""
    track = silence(0.3)
    add(track, cut("mud", 0.1, 0.2, 1.5), gain=0.8)
    add(track, cut("light_switch", 0.0, 0.08, 0.7), at=0.01, gain=0.5)
    return track


def gun_clean(rng):
    """The egg lets go: a swish, a slap on the ground, and the gun is as good as new."""
    track = silence(0.9)
    add(track, cut("whoosh", 0.0, 0.3, 1.3), gain=0.5)
    add(track, cut("splat_wet", 0.1, 0.35, 1.2), at=0.1, gain=0.8)
    add(track, thin(cut("counter_bell", 0.0, 0.5, 1.5), 900), at=0.24, gain=0.35)
    return track


def sneaky(name, speed):
    """Through clenched teeth: a quack that is trying to be quiet, and then a second one that does not."""
    voice = thin(cut(name, speed=speed), 520)
    track = silence(len(voice) / RATE + 0.2)
    add(track, voice, gain=0.45)
    add(track, press(voice, 2), at=0.17, gain=0.85)
    return track


def thief_quack_1(rng):
    return sneaky("quack_1", 1.22)


def thief_quack_2(rng):
    return sneaky("quack_2", 1.27)


def thief_quack_3(rng):
    return sneaky("quack_3", 1.2)


def thief_quack_4(rng):
    """It knows what it is going to do."""
    return thin(cut("quack_laugh", speed=1.25), 420)


def gun_stolen(rng):
    """Claws on metal, a yank out of the slot, and a laugh."""
    track = silence(1.7)
    add(track, cut("reload_rifle", 0.05, 0.14, 1.25), gain=0.8)
    add(track, cut("pump", 0.045, 0.1, 1.5), at=0.1, gain=0.6)
    add(track, cut("whoosh", 0.0, 0.4, 1.1), at=0.16, gain=0.6)
    add(track, press(thin(cut("quack_laugh", speed=1.25), 420), 2), at=0.3, gain=0.85)
    return track


def gun_back(rng):
    """Home again: a swish, a solid clunk in the slot, and a small bell, like for a gun that is clean again."""
    track = silence(1.0)
    add(track, cut("whoosh", 0.0, 0.3, 1.2), gain=0.5)
    add(track, tone(0.15, 0.04, 190, 70, 0.03), at=0.2, gain=0.8)
    add(track, cut("reload_rifle", 0.05, 0.12, 0.9), at=0.2, gain=0.8)
    add(track, thin(cut("counter_bell", 0.0, 0.5, 1.5), 900), at=0.32, gain=0.35)
    return track


def duck_pop(rng):
    """Bursts: a thump, feathers and wet bits, and half a quack that never gets finished."""
    track = silence(0.8)
    add(track, tone(0.2, 0.045, 260, 60, 0.03), gain=1.0)
    add(track, cut("splat_heavy", 0.13, 0.6), gain=0.8)
    add(track, thin(cut("quack_startled", 0.02, 0.2, 1.35), 300), at=0.02, gain=0.9)
    return press(track, 1.5)


def duck_drop(rng):
    """The bullet smacks into feathers, and a startled quack slides down as the duck does."""
    track = silence(0.95)
    add(track, tone(0.12, 0.03, 300, 80, 0.02), gain=0.9)
    add(track, cut("body_fall", 0.16, 0.12, 1.5), gain=0.7)
    add(track, bend(thin(cut("quack_startled", 0.44, 0.42), 260), 1.3, 0.72), at=0.05, gain=0.8)
    return track


def duck_thud(rng):
    """Something soft and heavy meets wet ground."""
    track = silence(0.55)
    add(track, tone(0.3, 0.06, 150, 52, 0.03), gain=0.7)
    add(track, cut("body_fall", 0.16, 0.34, 1.15), gain=0.9)
    add(track, cut("mud", 0.13, 0.3), at=0.015, gain=0.4)
    return press(track, 2)


def duck_splash(rng):
    """A duck falls in the lake: a slap, water thrown up and coming down again, and bubbles after it."""
    track = silence(1.3)
    add(track, tone(0.3, 0.07, 170, 60, 0.03), gain=0.7)
    add(track, cut("body_fall", 0.16, 0.2, 1.3), gain=0.5)
    add(track, cut("splat_wet", 0.1, 0.5, 0.8), gain=0.5)
    # Water thrown up hisses, first loud and bright, then once more, softer, when it comes down.
    for at, fade, low, gain in ((0.01, 0.13, 5200, 0.9), (0.3, 0.17, 3600, 0.35)):
        hiss = noise(rng, 0.8, fade, low=low, high=700)
        add(track, [v * min(1, i / 700) for i, v in enumerate(hiss)], at=at, gain=gain)
    # A bubble is a short note that slides up.
    for i in range(11):
        start = rng.uniform(320, 900)
        add(track, tone(0.09, 0.022, start, start * rng.uniform(1.3, 1.9), 0.03), at=0.18 + 0.075 * i + rng.uniform(0, 0.05), gain=0.3 * 0.86 ** i)
    return press(track, 1.6)


def duck_splat(rng):
    """A ripe melon that meets a wall: a wet smack, a squelch, and bits that come down after it."""
    track = silence(1.35)
    add(track, tone(0.25, 0.055, 190, 50, 0.03), gain=1.0)
    add(track, cut("splat_long", 0.05, 1.25), gain=0.9)
    add(track, cut("splat_wet", 0.1, 0.6), at=0.04, gain=0.8)
    return press(track, 3)


def critter_hit(rng):
    """Somebody steps on a dog toy, and there was money in it."""
    track = silence(0.9)
    add(track, tone(0.12, 0.03, 300, 80, 0.02), gain=0.8)
    add(track, cut("splat_heavy", 0.13, 0.3, 1.3), gain=0.6)
    add(track, bend(thin(cut("bike_horn", 0.01, 0.4), 500), 2.9, 2.1), at=0.02, gain=0.7)
    add(track, thin(cut("coins", 0.02, 0.6, 1.15), 700), at=0.2, gain=0.55)
    return press(track, 1.5)


def special_bounce(rng):
    """The bullet glances off, and whines away into the distance."""
    track = silence(0.8)
    add(track, cut("pump", 0.045, 0.06, 1.6), gain=0.7)
    # A struck bell that slows down is what a spinning bullet sounds like.
    whine = bend(thin(cut("counter_bell", 0.02, 1.4), 700), 3.4, 1.3)
    count = len(whine)
    spin = [0.65 + 0.35 * math.sin(2 * math.pi * (38 - 14 * i / count) * i / RATE) for i in range(count)]
    add(track, [v * spin[i] * min(1, i / 900) * (1 - i / count) for i, v in enumerate(whine)], at=0.01, gain=1.1)
    add(track, tone(0.6, 0.14, 3100, 1250, 0.24), at=0.01, gain=0.25)
    return track


def special_blast(rng):
    """You feel it first, then it rolls away over the water."""
    track = silence(2.3)
    add(track, tone(0.9, 0.18, 90, 32, 0.08), gain=0.9)
    add(track, cut("blast_near", speed=0.6), gain=1.0)
    add(track, cut("shotgun_far", speed=0.55), at=0.01, gain=0.9)
    add(track, cut("blast_far", 0.05, 2.0, 0.9), at=0.05, gain=0.8)
    return press(track, 7)


def special_fire(rng):
    """Petrol that catches, and the crackle after it."""
    track = silence(1.7)
    add(track, cut("petrol", 0.0, 1.7), gain=1.0)
    add(track, cut("whoosh", speed=0.7), gain=0.35)
    return press(track, 3)


def special_freeze(rng):
    """Cold air, ice that grows over everything with a creak, and small bells on top."""
    track = silence(1.3)
    add(track, noise(rng, 0.5, 0.12, high=3500), gain=0.4)
    add(track, thin(cut("ice", 0.1, 0.9), 400), at=0.03, gain=0.8)
    add(track, thin(cut("ice_block", 0.2, 0.7, 1.2), 400), at=0.12, gain=0.5)
    for i, speed in enumerate((2, 2.5, 3, 4)):
        add(track, cut("counter_bell", 0.03, 1.2, speed), at=0.09 * i, gain=0.3)
    return press(track, 2)


def combo_bell(rng):
    """The bell on a hotel desk. The game plays it higher with every step of a combo."""
    return thin(cut("counter_bell", 0.0, 0.9), 500)


def brass(track, name, at, seconds, speed=1.0, gain=1.0, start=0.02):
    """One note, with the last fifth of it let go softly."""
    note = cut(name, start, seconds * speed, speed)
    add(track, [v * min(1, 5 * (1 - i / len(note))) for i, v in enumerate(note)], at=at, gain=gain)


def wave_start(rng):
    """A hunting horn over the marsh: here they come."""
    track = silence(1.0)
    brass(track, "horn", 0.0, 0.15, 0.96)
    brass(track, "horn", 0.17, 0.15, 0.96)
    brass(track, "horn", 0.34, 0.6, 1.44)
    return echo(track, 1.6)


# The bugle plays the notes of one chord. These are B flat, D and F, from its longest note and two others.
def fanfare(track, at, final):
    """Three quick notes up and a last one that rings."""
    brass(track, "bugle_long", at, 0.12, 0.75)
    brass(track, "bugle_long", at + 0.12, 0.12, 1.0)
    brass(track, "bugle_d5", at + 0.24, 0.12, 1.0)
    for speed, gain in final:
        brass(track, "bugle_long", at + 0.37, 0.72 / speed, speed, gain)


def wave_pass(rng):
    track = silence(1.0)
    fanfare(track, 0.0, ((1.5, 1.0),))
    return echo(track, 1.5)


def level_pass(rng):
    """The same fanfare, but it goes on, and all the bugles join in for the end."""
    track = silence(2.0)
    fanfare(track, 0.0, ())
    brass(track, "bugle_f5", 0.37, 0.24, start=0.025)
    brass(track, "bugle_d5", 0.62, 0.12)
    brass(track, "bugle_f5", 0.75, 0.24, start=0.025)
    for speed, gain in ((0.75, 0.35), (1.0, 0.4), (1.25, 0.4), (1.5, 0.6), (2.0, 0.25)):
        brass(track, "bugle_long", 1.0, 0.72 / speed, speed, gain)
    return echo(track, 2.6, 0.4)


def wave_fail(rng):
    """The horn runs out of breath, and the ducks have something to say about it."""
    track = silence(2.9)
    brass(track, "horn", 0.0, 0.24, 1.0)
    brass(track, "horn", 0.26, 0.24, 0.89)
    add(track, bend(cut("horn", 0.02, 0.45), 0.78, 0.55), at=0.52)
    add(track, quack("quack_laugh", 1.08), at=1.0, gain=0.8)
    return echo(track, 3.2, 0.2)


def tv_select(rng):
    """The knob of an old TV."""
    return press(cut("light_switch", 0.052, 0.12), 3)


def tv_denied(rng):
    """Honk: no."""
    return cut("bike_horn", 0.01, 0.42, 0.85)


def tv_buy(rng):
    """An old cash register: keys, bell, drawer, change."""
    track = silence(1.3)
    add(track, cut("light_switch", 0.045, 0.1, 0.8), gain=0.7)
    add(track, cut("light_switch", 0.045, 0.1, 0.65), at=0.08, gain=0.8)
    add(track, thin(cut("typewriter_bell", 0.0, 1.0), 500), at=0.15, gain=0.7)
    add(track, cut("counter_bell", 0.0, 1.0, 1.5), at=0.15, gain=0.5)
    add(track, thin(cut("coins", 0.02, 0.8), 500), at=0.3, gain=0.5)
    return track


def tv_unlock(rng):
    """After the cash register: you finished a gun."""
    track = silence(1.6)
    fanfare(track, 0.55, ((1.0, 0.45), (1.25, 0.45), (1.5, 0.7)))
    return echo(track, 2.1)


def rain(rng):
    """Rain on water and grass, all around. It goes on and on: the end runs over into the start."""
    seconds, over = 6.0, 1.0
    track = noise(rng, seconds + over, 1e6, low=6500, high=900)
    # Single drops close by.
    for _ in range(420):
        start = rng.uniform(1500, 4200)
        add(track, tone(0.03, 0.006, start, start * 1.25, 0.01), at=rng.uniform(0, seconds + over - 0.05), gain=rng.uniform(0.05, 0.3))
    count, fade = int(RATE * seconds), int(RATE * over)
    for i in range(fade):
        share = i / fade
        # Of two different noises the squares add up, not the loudness.
        track[i] = track[i] * math.sqrt(share) + track[count + i] * math.sqrt(1 - share)
    return track[:count]


def thunder(rng):
    """Far away: a crack that has lost its edge, and a rumble that rolls along the hills."""
    track = silence(6.0)
    add(track, cut("blast_far", speed=0.45), gain=0.5)
    for i, (at, gain) in enumerate(((0.0, 1.0), (0.45, 0.8), (1.1, 0.9), (1.9, 0.6), (2.8, 0.4))):
        roll = noise(rng, 3.0, 0.75, low=130 - 12 * i, high=28)
        add(track, [v * min(1, j / 5000) for j, v in enumerate(roll)], at=at, gain=gain * 9)
    return press(track, 1.8)


# Loudest point of each sound, from 0 to 1. This is where to balance them against each other.
SOUNDS = {
    **GUN_SOUNDS,
    mallard_quack_1: 0.5, mallard_quack_2: 0.5, mallard_quack_3: 0.5, mallard_quack_4: 0.5,
    teal_quack_1: 0.45, teal_quack_2: 0.45, teal_quack_3: 0.45, teal_quack_4: 0.45,
    bucket_quack_1: 0.5, bucket_quack_2: 0.5, bucket_quack_3: 0.5, bucket_quack_4: 0.5,
    balloon_quack_1: 0.42, balloon_quack_2: 0.42, balloon_quack_3: 0.42, balloon_quack_4: 0.42,
    golden_quack_1: 0.55, golden_quack_2: 0.55, golden_quack_3: 0.55, golden_quack_4: 0.55,
    blimp_quack_1: 0.58, blimp_quack_2: 0.58, blimp_quack_3: 0.58, blimp_quack_4: 0.58,
    blimp_drone: 0.35, blimp_boing: 0.5, blimp_hiss: 0.6, blimp_flee: 0.6, blimp_crash: 0.8,
    flock_quack_1: 0.5, flock_quack_2: 0.5, flock_quack_3: 0.5, flock_quack_4: 0.5,
    flock_wings: 0.4, flock_form: 0.55, flock_break: 0.7, flock_hit: 0.6, flock_beaten: 0.6,
    leader_quack_1: 0.58, leader_quack_2: 0.58, leader_quack_3: 0.58, leader_quack_4: 0.58,
    goose_quack_1: 0.5, goose_quack_2: 0.5, goose_quack_3: 0.5, goose_quack_4: 0.5,
    goose_breath: 0.6, goose_honk: 0.7, goose_pomf: 0.5, goose_ouch: 0.65, goose_flee: 0.62, goose_strike: 0.8,
    egg_quack_1: 0.42, egg_quack_2: 0.42, egg_quack_3: 0.42, egg_quack_4: 0.42, egg_hatch: 0.55, egg_bang: 0.62,
    bomber_quack_1: 0.52, bomber_quack_2: 0.52, bomber_quack_3: 0.52, bomber_quack_4: 0.52,
    rotten_quack_1: 0.4, rotten_quack_2: 0.4, rotten_quack_3: 0.4, rotten_quack_4: 0.4,
    gun_splat: 0.68, gun_stuck: 0.5, gun_clean: 0.55,
    thief_quack_1: 0.5, thief_quack_2: 0.5, thief_quack_3: 0.5, thief_quack_4: 0.5, gun_stolen: 0.62, gun_back: 0.58,
    duck_clang: 0.6, duck_bang: 0.65, bonus_hit: 0.55,
    duck_pop: 0.55, duck_drop: 0.6, duck_thud: 0.65, duck_splash: 0.6, duck_splat: 0.68,
    critter_hit: 0.6,
    wave_start: 0.55, wave_pass: 0.4, wave_fail: 0.55, level_pass: 0.5,
    combo_bell: 0.6, tv_select: 0.7, tv_denied: 0.28, tv_buy: 0.7, tv_unlock: 0.5,
    special_bounce: 0.7, special_blast: 0.65, special_fire: 0.8, special_freeze: 0.75,
    rain: 0.5, thunder: 0.8,
}

# These go on and on.
LOOPS = {rain, blimp_drone, flock_wings}


if __name__ == "__main__":
    OUT.mkdir(parents=True, exist_ok=True)
    # Without names, all of them.
    for make, peak in SOUNDS.items():
        if sys.argv[1:] and not make.__name__.startswith(tuple(sys.argv[1:])):
            continue
        # Seeded by name, so running this again gives exactly the same files.
        save(make.__name__, make(random.Random(make.__name__)), peak, make in LOOPS)
        print("made", make.__name__)
