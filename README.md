# CouchDuck

You are on a comfy couch in the middle of a marsh. The sky fills with ridiculous ducks.

A seated PC VR duck shooter. Early development: test version 0.10.0 is out, with all 15 levels and a nightmare version of each.

**[Download it for Windows](https://github.com/carlhako/CouchDuck/releases/latest)**, unzip it and follow `READ ME FIRST.txt`. On a Quest: start Quest Link, open the view of your PC screen in the headset, and run `CouchDuck.exe`. After that the game is in the menu of Quest Link.

- **Plan:** [docs/ROADMAP.md](docs/ROADMAP.md)
- **Game design:** [docs/DESIGN.md](docs/DESIGN.md)
- **How the code is laid out:** [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md)

## Building from source
1. Install [Git LFS](https://git-lfs.com) before cloning.
2. Open the folder with Unity 6000.7.1f1.

The models are in the repo. To change one, install [Blender](https://www.blender.org) 5.3 and run `tools/model.ps1`.

Needs Windows and an OpenXR headset. Tested on Quest 3 over Link.

## Making a copy for someone without Unity
With the project open in Unity, run `tools/release.ps1`. It puts a zip with the game and its [instructions](docs/BETA.txt) in `Builds/`.

## Playing it
Start Quest Link, then double-click `play.cmd`. It opens Unity if needed and starts the game in the headset.

To start it from the headset instead, without Unity:
1. With the project open in Unity, run `tools/headset.ps1`. Run it again whenever you want the newest version.
2. Only the first time: start Quest Link, then open `Builds/Headset/CouchDuck.exe` on the PC. Link should then list CouchDuck in its menu.

## Licence
Code is [MIT](LICENSE). Asset sources are listed in [CREDITS.md](CREDITS.md).
