import json
import sys
from pathlib import Path

if len(sys.argv) != 3:
    raise SystemExit("Usage: Fix-SPU.py input.json output.json")

removed = {
    (0x105A0, 0x105EC),
    (0x105F0, 0x1063C),
    (0x10640, 0x10680),
    (0x10680, 0x106C4),
    (0x10B90, 0x11F90),
    (0x11F90, 0x12590),
    (0x12590, 0x12710),
    (0x12710, 0x1277C),
    (0x12780, 0x12784),
    (0x127A0, 0x127A4),
    (0x128A0, 0x128DC),
    (0x12C80, 0x12CBC),
    (0x12CC0, 0x12CC4),
    (0x12DA0, 0x12DA4),
    (0x12E60, 0x12E74),
    (0x12E80, 0x12ED0),
    (0x12ED0, 0x12F28),
    (0x12F30, 0x12F88),
    (0x12F90, 0x12FD4),
    (0x12FE0, 0x13038),
    (0x13040, 0x13090),
    (0x13090, 0x130E0),
    (0x130E0, 0x13150),
    (0x13150, 0x131BC),
    (0x131C0, 0x13220),
    (0x13220, 0x13250),
    (0x13250, 0x13280),
    (0x13280, 0x13284),
    (0x13390, 0x13394),
}

source = Path(sys.argv[1])
target = Path(sys.argv[2])

data = json.loads(source.read_text(encoding="utf-8-sig"))

def key(item):
    return int(item["start"]), int(item["end"])

if len(data) != 831:
    raise SystemExit("Unexpected SPU function count")

if not removed.issubset({key(x) for x in data}):
    raise SystemExit("Unexpected SPU function layout")

fixed = [x for x in data if key(x) not in removed]

if len(fixed) != 802:
    raise SystemExit("SPU function count mismatch")

target.write_text(
    json.dumps(fixed, indent=2) + "\n",
    encoding="utf-8"
)

print("SPU input functions:", len(data))
print("SPU removed functions:", len(removed))
print("SPU output functions:", len(fixed))
print("SPU FILTER SUCCESS")
