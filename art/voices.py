"""Makes the voice lines of Assets/CouchDuck/Content/voice.json with an AI voice.

python art/voices.py                only the lines that are new or changed since the last time
python art/voices.py --check        the same, and a model writes down what it hears in the new ones, to find words that went wrong
python art/voices.py fail_3 level   another take of these lines. The start of a name is enough
python art/voices.py --try Fenrir,Orus fail_1    how other voices say these lines, in tools/out/voices. Changes nothing in the game

How the voice was chosen, and a recipe for every kind of change: .claude/skills/add-voice/SKILL.md

It needs a key for OpenRouter in the environment variable OPENROUTER_API_KEY. Never put the key in a file in this repo.
Listen to new lines before you commit them: every take is acted a little differently."""
import array
import base64
import hashlib
import io
import json
import math
import os
import re
import sys
import time
import urllib.error
import urllib.request
import wave
from concurrent.futures import ThreadPoolExecutor

from synth import OUT

API = "https://openrouter.ai/api/v1"
MODEL = "google/gemini-3.8-flash-tts"
LISTENER = "google/gemini-3.8-flash"
VOICE = "Alnilam"
STYLE = ("A gruff, cocky action hero from a 90s shooter. Deep, gravelly voice, full of swagger. "
         "An original character, not an imitation of any real actor. ")
RATE = 24000
# How loud a line is while he speaks. The guns are about as loud, so you hear him in between.
LOUDNESS = 0.17
# More at once and OpenRouter wants more credit on the key than all of it costs.
AT_ONCE = 3

LINES = OUT.parent / "Content/voice.json"
# What every sound was made from, so that only changed lines are made again.
REPO = LINES.parent.parent.parent.parent
MADE = REPO / "art/voices_made.json"


def read_lines():
    """Every line with the mood it is spoken in: its own, or that of its moment."""
    for moment in json.loads(LINES.read_text(encoding="utf-8"))["moments"]:
        for line in moment["lines"]:
            yield line["id"], line["text"], STYLE + line.get("mood", moment["mood"])


def recipe(text, style):
    return hashlib.sha1("|".join((MODEL, VOICE, style, text)).encode()).hexdigest()[:12]


def call(path, body):
    request = urllib.request.Request(API + path, json.dumps(body).encode(), {
        "Authorization": "Bearer " + os.environ["OPENROUTER_API_KEY"].strip(), "Content-Type": "application/json"})
    for wait in (2, 6, None):
        try:
            with urllib.request.urlopen(request, timeout=60) as answer:
                return answer.read()
        except urllib.error.HTTPError as error:
            # Too busy is worth another try, and so is credit that is only set aside for the other lines. A wrong key or no credit is not.
            why = error.read()[:200]
            if wait is None or (error.code not in (408, 429, 500, 502, 503, 504) and b"in-flight" not in why):
                raise RuntimeError(f"{error.code} {why}") from error
        except OSError:
            if wait is None:
                raise
        time.sleep(wait)


def speak(text, style, voice=VOICE):
    sound = call("/audio/speech", {"model": MODEL, "voice": voice, "input": text, "instructions": style, "response_format": "wav"})
    at = sound.find(b"data")
    if sound[:4] != b"RIFF" or at < 0:
        raise RuntimeError("did not get a sound back")
    raw = sound[at + 8:]
    return [v / 32768 for v in array.array("h", raw[:len(raw) // 2 * 2])]


def finish(track):
    """Cuts off the silence and makes every line equally loud. What sticks out is pressed down softly, so it never crackles."""
    step = RATE // 100
    levels = [math.sqrt(sum(v * v for v in track[i:i + step]) / step) for i in range(0, len(track) - step, step)]
    spoken = [i for i, level in enumerate(levels) if level > 0.1 * max(levels)]
    track = track[max(0, spoken[0] - 3) * step:(spoken[-1] + 12) * step]
    loud = [levels[i] for i in spoken]
    gain = LOUDNESS / math.sqrt(sum(v * v for v in loud) / len(loud))
    track = [press(v * gain) for v in track]
    for i in range(step):
        track[i] *= i / step
        track[-1 - i] *= i / step
    return track


def press(v):
    """Leaves everything below 0.6 alone and bends the rest, so that it never gets to 0.95."""
    size = abs(v)
    return v if size <= 0.6 else math.copysign(0.6 + 0.35 * math.tanh((size - 0.6) / 0.35), v)


def to_wav(track):
    file = io.BytesIO()
    with wave.open(file, "wb") as out:
        out.setnchannels(1)
        out.setsampwidth(2)
        out.setframerate(RATE)
        out.writeframes(array.array("h", [int(v * 32767) for v in track]).tobytes())
    return file.getvalue()


def words(text):
    return re.sub(r"[^a-z0-9 ]", "", text.lower().replace("-", " ")).split()


def hear(sound):
    answer = call("/chat/completions", {"model": LISTENER, "max_tokens": 2000, "messages": [{"role": "user", "content": [
        {"type": "text", "text": "Write down exactly the words spoken, uncensored. Only the words, numbers as words."},
        {"type": "input_audio", "input_audio": {"data": base64.b64encode(sound).decode(), "format": "wav"}}]}]})
    return (json.loads(answer)["choices"][0]["message"]["content"] or "").strip()


def main(wanted, check):
    made = json.loads(MADE.read_text()) if MADE.exists() else {}
    lines = list(read_lines())
    todo = [(name, text, style) for name, text, style in lines
            if (any(name.startswith(w) for w in wanted) if wanted
                else made.get(name) != recipe(text, style) or not (OUT / f"voice_{name}.wav").exists())]

    def make(line):
        name, text, style = line
        try:
            track = finish(speak(text, style))
            sound = to_wav(track)
            heard = hear(sound) if check else text
        except Exception as error:
            return name, None, f"FAILED {name}: {error}"
        (OUT / f"voice_{name}.wav").write_bytes(sound)
        odd = "" if words(heard) == words(text) else f"   HEARD: {heard}"
        return name, recipe(text, style), f"{name} {len(track) / RATE:.1f} s{odd}"

    with ThreadPoolExecutor(AT_ONCE) as pool:
        for name, done, report in pool.map(make, todo):
            print(report, flush=True)
            if done:
                made[name] = done

    # A line that is gone from the json takes its sound along.
    known = {name for name, _, _ in lines}
    for name in [n for n in made if n not in known]:
        del made[name]
        for path in (OUT / f"voice_{name}.wav", OUT / f"voice_{name}.wav.meta"):
            path.unlink(missing_ok=True)
        print("removed", name)
    MADE.write_text(json.dumps(dict(sorted(made.items())), indent=1) + "\n", newline="\n")
    print(f"{len(todo)} made, {len(lines)} lines in all")


def try_out(voices, wanted):
    folder = REPO / "tools/out/voices"
    folder.mkdir(parents=True, exist_ok=True)
    for voice in voices:
        for name, text, style in read_lines():
            if name in wanted:
                (folder / f"{voice}-{name}.wav").write_bytes(to_wav(finish(speak(text, style, voice))))
                print(folder / f"{voice}-{name}.wav")


if __name__ == "__main__":
    if sys.argv[1:2] == ["--try"]:
        if len(sys.argv) < 4:
            sys.exit("Say which voices and which lines: --try Fenrir,Orus fail_1")
        try_out(sys.argv[2].split(","), sys.argv[3:])
    else:
        main([a for a in sys.argv[1:] if not a.startswith("--")], "--check" in sys.argv)
