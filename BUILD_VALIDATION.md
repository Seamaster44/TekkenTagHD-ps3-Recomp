# Windows build validation

Validation date: 2026-12-05
Game: Tekken Tag Tournament HD
Title ID: NPUB30590
Platform: Windows x64
Renderer: Vulkan

## Automated build results

- Python dependency installation: PASS
- FFmpeg download and SHA256 verification: PASS
- PPU function map: 4958 functions
- SPU function map: 802 functions
- SPU fingerprints: PASS
- Engine compilation: PASS
- ATRAC shared library compilation: PASS
- NextGen launcher compilation: PASS
- Inno Setup installer compilation: PASS
- Clean installation: PASS
- Setup configuration: PASS
- FFmpeg installation through Setup: PASS
- Play.exe launch: PASS

## Runtime validation

Both the automated engine and clean installer
passed all eight developer-reported runtime tests.

- Opening cinematic video and audio: PASS
- Main menu and music: PASS
- Character selection: PASS
- Fight graphics and audio: PASS
- Keyboard and gamepad: PASS
- Observed performance: 57-61 FPS
- Clean exit: PASS

## Validated binaries

MyGameRecomp.exe: 41861120 bytes
SHA256:
C84BAB12020C5E925F47063D0AA650ED1B92536668C4A6E952D1933E70EF31C4

atrac_decoder.dll: 122880 bytes
SHA256:
4DB4FA947AD0463378A269D7D5B91265FDB2AF8456B18C5D0523AD8B0B9212B5

V5 test installer: 11087895 bytes
SHA256:
6417EAFDBA96661B291F9683394FB08B30AD220276391F07B7917DB2D9D486F0

## Validation limitations

Tests were performed on the developer's Windows PC.
Independent clean-machine validation remains pending.
System-level SDK and compiler installation is manual.
The final directory guard has passed syntax validation.
Its full automated runtime test remains pending.
Binary redistribution license review remains pending.

## Local OPD seed generation

The supported EBOOT.elf generates 4715 OPD seeds locally.
All 4715 seeds match the previously validated reference.
The resulting 4958-function PPU map also matches exactly.
No pre-extracted PPU seed file is required in the repository.

## Final Windows Regression Test - 2026-12-05

- Source commit: 41e3ef7ad0b5aa503479730756eb8952bdc9e471
- Platform: Windows x64
- Engine size: 41861120 bytes
- Engine SHA256: 695B622827E3B4876745D670F83D67293B6B6CB3CED0C07E4C09523DC6D186F8
- Vulkan: ON
- FFmpeg: ON
- SPU: ON
- Shared ATRAC decoder: ON

### Gameplay validation

- Opening cinematic video: PASS
- Opening cinematic audio: PASS
- Main menu music: PASS
- Character selection: PASS
- Fight graphics and sound effects: PASS
- Keyboard and gamepad: PASS
- Performance: 57-61 FPS
- Clean shutdown: PASS

Result: 8/8 developer-reported gameplay checks passed.

### CI status

- Windows Debug and Release: PASS (2/2)
- Linux Vulkan GCC and Clang: PASS (2/2)
- Linux and macOS: six checks remain failing.
- Linux and macOS gameplay support is not validated.
- Windows is the primary supported target.

Independent clean-machine validation remains pending.
Compiler warnings remain unresolved.
The final engine was incrementally rebuilt.
