import sys
import json
import struct
import hashlib
from pathlib import Path

root = Path(__file__).resolve().parents[2]
sys.path.insert(0, str(root / "tools"))

from elf_parser import ELFFile, PT_LOAD

source = Path(sys.argv[1])
output = Path(sys.argv[2])

config = json.loads(
    Path(__file__).with_name("title.json").read_text()
)

digest = hashlib.sha256(source.read_bytes()).hexdigest()

if digest.upper() != config["elf_sha256"].upper():
    raise SystemExit("Unsupported EBOOT.elf SHA256")

elf = ELFFile(str(source))
elf.load()

ranges = [
    (p.p_vaddr, p.p_vaddr + p.p_filesz)
    for p in elf.program_headers
    if p.p_type == PT_LOAD and (p.p_flags & 1)
]

seeds = set()

for i, p in enumerate(elf.program_headers):
    if p.p_type != PT_LOAD or p.p_flags & 1:
        continue

    data = elf.get_segment_data(i)

    for off in range(0, len(data)-7, 4):
        code, toc = struct.unpack_from(">II", data, off)

        if toc != 0x00328398 or code % 4:
            continue

        if any(lo <= code < hi for lo, hi in ranges):
            seeds.add(code)

if len(seeds) != 4715:
    raise SystemExit(f"Unexpected OPD seed count: {len(seeds)}")

output.parent.mkdir(parents=True, exist_ok=True)

output.write_text(
    json.dumps(
        [{"start": f"0x{x:08X}"} for x in sorted(seeds)],
        indent=2
    ),
    encoding="utf-8"
)

print(f"LOCAL OPD GENERATION SUCCESS: {len(seeds)}")
