import sys
import re
from pathlib import Path

if len(sys.argv) != 2:
    raise SystemExit("Usage: Apply-GameFixes.py RECOMP_DIR")

root = Path(sys.argv[1])

def read(path):
    return path.read_bytes().decode("utf-8", errors="surrogateescape")

def write(path, text):
    path.write_bytes(text.encode("utf-8", errors="surrogateescape"))

# AIO completion ordering fix.
old = "ctx->lr = 0x00162114; func_0024A238(ctx); DRAIN_TRAMPOLINE(ctx);"
new = "vm_write32(ctx->gpr[31] + 0x24, 2); " + old
late = "vm_write32(ctx->gpr[31] + 0x24, ctx->gpr[30]);"

matches = []

for path in sorted(root.glob("ppu_recomp_*.cpp")):
    text = read(path)
    if old in text:
        matches.append((path, text))

if len(matches) != 1:
    raise SystemExit("Unexpected AIO patch location")

path, text = matches[0]

if new not in text:
    if text.count(old) != 1:
        raise SystemExit("Ambiguous AIO call")

    pos = text.index(old)
    end = text.index("goto loc_00161E98;", pos)
    block = text[pos:end]

    if block.count(late) != 1:
        raise SystemExit("Unexpected AIO instruction layout")

    block = block.replace(old, new, 1)
    block = block.replace(late, "", 1)

    text = text[:pos] + block + text[end:]
    write(path, text)

print("AIO FIX OK")

# Missing HLE function registrations.
entries = {
    "cellRescSetWaitFlip": "0D3C22CE",
    "cellSailFutureReset": "0C4CB439",
    "cellSailFutureGet": "3A2D806C",
    "cellSailFutureSet": "A37FED15",
    "cellSailFutureInitialize": "4CC54F8E",
    "cellSailGraphicsAdapterGetFrame": "0247C69E",
    "cellSailPlayerFinalize": "18B4629D",
    "cellSailGraphicsAdapterFinalize": "76488BB1",
    "cellSailGraphicsAdapterGetFormat": "FFD58AA4",
    "cellSailGraphicsAdapterUpdateAvSync": "44A20E79",
    "cellSailGraphicsAdapterPtsToTimePosition": "1872331B",
}

path = root / "ppu_hle_nids.cpp"
text = read(path)

decl_anchor = "void cellRescSetDsts(void);"
reg_anchor = 'ps3_hle_register(0x10DB5B1Au, "cellRescSetDsts", (void*)cellRescSetDsts);'

if text.count(decl_anchor) != 1:
    raise SystemExit("HLE declaration anchor missing")

if text.count(reg_anchor) != 1:
    raise SystemExit("HLE registration anchor missing")

for name, nid in entries.items():
    declaration = f"void {name}(void);"
    registration = f'ps3_hle_register(0x{nid}u, "{name}", (void*){name});'

    existing = re.findall(
        r'ps3_hle_register\(\s*(0x[0-9a-fA-F]+)[uU]?\s*,\s*"'
        + re.escape(name) + r'"',
        text
    )

    if existing and (
        len(existing) != 1 or int(existing[0], 16) != int(nid, 16)
    ):
        raise SystemExit(f"Conflicting HLE registration: {name}")

    if declaration not in text:
        text = text.replace(
            decl_anchor,
            decl_anchor + "\n    " + declaration,
            1
        )

    if not existing:
        text = text.replace(
            reg_anchor,
            reg_anchor + "\n    " + registration,
            1
        )

    print("HLE OK:", name)

write(path, text)

print("GAME FIXES SUCCESS")
