"""Every colour in the game. All models share the one small picture this makes: Models/palette.png.

A model remembers the place of its colours in the picture, not their names. So add new colours at the end, and never
move or remove one. Changing the value of a colour is fine, and repaints every model that uses it.
"""
import struct
import zlib
from pathlib import Path

OUT = Path(__file__).resolve().parent.parent / "Assets/CouchDuck/Models/palette.png"
GRID = 8  # colours per row, and rows
CELL = 4  # pixels per colour, along each side

COLOURS = {
    # Greys and whites
    "black": "1c1c20", "charcoal": "2e3036", "steel": "53575f", "grey": "85898f",
    "silver": "b4b8bc", "bone": "e4dfd0", "white": "f7f5ee", "cream": "f0dcae",
    # Woods, earth and leather
    "bark": "3d2a1e", "walnut": "6b4226", "oak": "9c6b3c", "straw": "c9a35c",
    "mud": "57472f", "clay": "8a5a3a", "leather": "a0522d", "sand": "d6c08c",
    # Plants and water
    "pine": "24452f", "reed": "5d7a34", "grass": "7fa045", "moss": "4c5c33",
    "olive": "6c7444", "lily": "4f9a55", "water": "3f6f78", "deep water": "274a56",
    # Loud ones
    "red": "d13a2c", "orange": "f08a24", "yellow": "f7c531", "pink": "ef8fa8",
    "purple": "7a4fa3", "blue": "2f6fd0", "sky blue": "7cc4ea", "teal": "1f9c93",
    # Ducks
    "mallard green": "14694a", "mallard shine": "1f8f5f", "mallard chest": "84472d", "mallard back": "8d8479",
    "mallard belly": "cfc8ba", "beak": "f2b01e", "foot": "ec7a22", "gold": "f2b632",
    # Couch
    "couch": "a8432f", "couch dark": "7c2f24", "couch light": "c85c40", "patch": "3f7f8c",
    # The rifle, and the blood on it
    "blood": "f01a1e", "blood shine": "ff8a80", "gun blue": "41464c",
    "ak wood": "a3481d", "ak grain": "7d3214", "ak grip": "5a251e",
    # The sniper rifle
    "desert": "a48d62", "desert dark": "7d6b49",
    # The land around the lake
    "meadow": "5c683d",
    # Trees
    "leaf": "47632f", "pine dark": "1a3226", "driftwood": "81776a",
    # Rotten eggs
    "slime": "b4d22e", "slime dark": "6f8f1c",
}


def uv(name):
    """Where a colour sits in the picture, from 0 to 1, counted from the bottom left."""
    if name not in COLOURS:
        raise KeyError(f"there is no colour called '{name}' in art/palette.py")
    row, column = divmod(list(COLOURS).index(name), GRID)
    return (column + 0.5) / GRID, 1 - (row + 0.5) / GRID


def save():
    if len(COLOURS) > GRID * GRID:
        raise ValueError(f"the palette is full, it holds {GRID * GRID} colours")
    cells = [bytes.fromhex(value) for value in COLOURS.values()]
    # Pink where nothing is, so a mistake stands out.
    cells += [bytes.fromhex("ff00ff")] * (GRID * GRID - len(cells))
    rows = b""
    for row in range(GRID):
        line = b"".join(colour * CELL for colour in cells[row * GRID : (row + 1) * GRID])
        rows += (b"\0" + line) * CELL

    def chunk(kind, data):
        return struct.pack(">I", len(data)) + kind + data + struct.pack(">I", zlib.crc32(kind + data))

    size = GRID * CELL
    # Not compressed, so every version of Python writes exactly the same file.
    picture = b"\x89PNG\r\n\x1a\n" + chunk(b"IHDR", struct.pack(">IIBBBBB", size, size, 8, 2, 0, 0, 0))
    picture += chunk(b"IDAT", zlib.compress(rows, 0)) + chunk(b"IEND", b"")
    if not OUT.exists() or OUT.read_bytes() != picture:
        OUT.write_bytes(picture)


if __name__ == "__main__":
    save()
    print("made", OUT.name)
