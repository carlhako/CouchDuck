---
name: add-voice
description: Add, reword or remake what the hero of CouchDuck says, change how he acts it or when he says it, or give him another voice. Use for any work on voice.json, art/voices.py or the voice_*.wav files.
---

# Add or change a voice line

Every line is text in `Assets/CouchDuck/Content/voice.json`. `art/voices.py` turns it into `Assets/CouchDuck/Audio/voice_<id>.wav` with an AI voice. Never edit the sounds by hand.

## How the voice was made
- **Model:** `google/gemini-3.8-flash-tts` through OpenRouter, `POST /api/v1/audio/speech`. The text goes in `input`, the acting in `instructions`.
- **Voice:** Alnilam. The owner picked it on 2027-01-01 out of Algenib, Fenrir, Orus, Alnilam, Charon and Gacrux.
- **Acting:** `STYLE` in `art/voices.py` (who he is, the same for every line) plus `mood` in `voice.json` (how this moment is played).
- **Afterwards** the script cuts off the silence and makes all lines equally loud (`LOUDNESS`), so they need no volume of their own.
- **Why Gemini:** it swears without trouble, and Google claims no ownership of the audio, so it may be in this public repo. ElevenLabs does not allow passing its audio on under looser terms,
  Inworld tells developers to avoid mature content, and Fish Audio bans obscene content. Read the terms again before using another maker.

## The key
The script reads the OpenRouter key from the environment variable `OPENROUTER_API_KEY`. Never print it, never put it in a file: this repo is public. The owner saved it as a Windows user variable.
A program that was already running does not see it yet. In PowerShell, load it for one command:
`$env:OPENROUTER_API_KEY = [Environment]::GetEnvironmentVariable('OPENROUTER_API_KEY','User')`
The key has a credit limit of $2. A line costs about a fifth of a cent with the check, all 202 together about 40 cents. Is the variable empty or the credit used up? Ask the owner, who makes keys on openrouter.ai.

## Steps
1. **Write** the line in `voice.json`, under the moment it belongs to, with an `id` nobody has yet. What the other numbers of a moment mean is in `Core/Voice/VoiceDef.cs`.
   - Most lines have a swear word, the owner wants that. Crude is fine, nothing sexual, no slurs, no real people.
   - No catchphrases from other games or films. "Damn, I'm good" was one. Does the owner ask for one anyway? Turn it into our own: other words, and about ducks.
   - During a wave keep it short, at most about 6 words or 2 seconds. Longer ones belong between waves, in the lobby and around bosses.
2. **Make it:** `python art/voices.py --check`. It only makes what is new or changed: another text, `mood`, `STYLE` or `VOICE`. A line you took out of the json loses its sound.
   `--check` lets a second model write down what it hears. `HEARD:` behind a line means it was something else.
   - "motherducker" comes back as the real word, and "flock" too. That is the joke, leave it.
   - Anything else: take it again with `python art/voices.py --check <id>`. Still wrong? Use other words. A single short word at the start often goes wrong ("Ten!", "Leak", "Beak"): put another word in front ("That's ten!"), and "beaky" was heard as a slur.
3. **Put it in the game:** `tools/rebuild.ps1`, then `tools/check.ps1`. Forget the rebuild and a test says so.
4. **Listen:** Claude cannot hear. Send the owner the new files, or say which lines to listen for in the headset. Every take is acted a little differently, so a line the owner likes must not be made again.
5. Commit `voice.json`, the sounds with their `.meta` and `art/voices_made.json` together. Update the number of lines in `docs/DESIGN.md` and `CLAUDE.md`. Run `tools/headset.ps1`.

## Other changes
| What | Where |
|---|---|
| How often, how soon, how important | `chance`, `wait`, `rest` and `rank` in `voice.json`. Needs no new sounds and no rebuild |
| Acted differently | `mood` of the moment, or of one line. All lines it is for are made again |
| A new boss | `boss_up`, `boss_back`, `boss_flees`, `boss_beaten` and `boss_lost` with the duck in `about`. A test checks it |
| A new gun | `bought` and `taken` (a hand takes it, after another kind) with the weapon in `about`. A test checks it |
| A new kind of moment | A name in `MomentDef.All`, a line in `Core/Voice/Announcer.cs`, and what `about` may be in `VoiceRules`. Add a test to `VoiceTests` |
| Louder or softer | `LOUDNESS` in `art/voices.py`, but that makes nothing again by itself: name the lines, or all sounds cost a new take. Cheaper: the volume of the speaker `hero` in `SceneBuilder` |
| Another voice | Try it first: `python art/voices.py --try Fenrir,Orus fail_1 level_1` puts samples in `tools/out/voices/` and leaves the game alone. The names are under `supported_voices` of the model on `https://openrouter.ai/api/v1/models?output_modalities=all`. Let the owner pick, change `VOICE`, and every line is made again |

What he said in a game is in its log: search `Player.log` for `CouchDuck: voice`.
