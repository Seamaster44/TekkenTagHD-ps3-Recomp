# TekkenTagHD-ps3-Recomp

Native Windows PC recompilation of Tekken Tag Tournament HD (PS3).

Based on PS3Recomp by sp00nznet.

## Current version
v0.1.0-alpha

## Features
- Native Windows x64 execution
- PPU and SPU recompilation
- Vulkan rendering
- Working character selection
- Playable battles
- Music and sound
- Keyboard controls
- Windows EXE launcher

## Keyboard
- Arrow keys: Movement
- G: Left punch
- J: Right punch
- T: Left kick
- U: Right kick
- 3: Start
- 1: Select

## Known issues
- Variable arena performance
- Opening movie disabled
- Experimental RESC and AIO fixes
- Further compatibility testing required

## Game files
Original legally obtained PS3 game files are required.
No original game assets are distributed.

## Credits
- PS3Recomp: https://github.com/sp00nznet/ps3recomp
- Original game: Bandai Namco

## Required Game Version

- Game: Tekken Tag Tournament HD
- Platform: PlayStation 3 (PSN)
- Title ID: NPUB30590
- Region: North America (USA)

### Required PKG File

- Filename: Tekken-Tag-Tournament-HD.pkg
- Size: 1,460,247,024 bytes
- SHA256: 5AAF2A656E5846F9C35B77F31CE39E8803900763BB88C808B417F0B8F18F7C63
- SHA1: 65A28D10A1FDCF4325CD69F3E4B304E8429A2A25
- MD5: BC8F1100A947FC6A5658B2D78654C394

### Required Decrypted EBOOT.elf

- Filename: EBOOT.elf
- Size: 4,512,712 bytes
- SHA256: 975ED9B03AA3A664D912534ACDF4D391FE2A2132EEAD3D51B3FD1CE52498C42B
- SHA1: C571D5693B2A67D9B5C21BC8A5E99EA61C0F6663
- MD5: 2C2D0423BAAFA41E9126ABF63CA20B81

### Installation Directory

The current launcher expects the following directory:

C:/Games/rpcs3/dev_hdd0/game/NPUB30590/

Required executable:

C:/Games/rpcs3/dev_hdd0/game/NPUB30590/USRDIR/EBOOT.elf

PS3 firmware files are expected under:

C:/Games/rpcs3/dev_flash/

### File Verification

Use PowerShell to verify your game package:

    Get-FileHash -LiteralPath "Tekken-Tag-Tournament-HD.pkg" -Algorithm SHA256

The hash should match the tested package listed above.

Other game versions have not been tested.

Users must provide their own legally obtained game files.
This repository does not distribute copyrighted game packages,
original game executables, firmware or game assets.

