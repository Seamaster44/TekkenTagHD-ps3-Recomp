# Tekken Tag Tournament HD - Native PC Port

Tekken Tag HD (TTT HD) for Windows PC using PS3 static recompilation. Vulkan graphics, 60 FPS target, cinematic and audio support, keyboard and gamepad controls, and automated installation with ChatGPT.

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


## CinemaFix and NextGen Launcher

Development update:

- Improved cinematic playback and audio synchronization.
- Vulkan rendering and frame pacing improvements.
- Independent Player 1 and Player 2 controls.
- Configurable keyboard and gamepad mappings.
- Portable game and firmware paths.
- Automatic NTFS junction management.
- Optional shared ATRAC decoder library.
- Automatic FFmpeg runtime download with SHA256 verification.
- Windows installer with selectable installation directory.

### Shared ATRAC configuration

Enable these options in the existing CMake build configuration:

    -DPS3RECOMP_ATRAC_LGPL=ON
    -DPS3RECOMP_ATRAC_SHARED=ON
    -DPORT_ENABLE_SPU=ON

### Build the Windows launcher

    powershell -ExecutionPolicy Bypass -File launcher/NextGen/Build.ps1

### Build a local installer

    powershell -ExecutionPolicy Bypass -File packaging/NextGen/Build.ps1 -Engine "PATH_TO_ENGINE_EXE" -AtracDll "PATH_TO_ATRAC_DLL"

The installer requires locally built engine binaries.
Game files, firmware and FFmpeg binaries are not included
in the installer source package.

Users must provide their own lawfully obtained game and
firmware files.

The Windows launcher has been rebuilt successfully.
The complete engine rebuild from this repository update
still requires verification.

This is an unofficial development project.


## Automated Windows Build

[Build Guide](BUILD_GUIDE.md) | [AI Build Guide](AI_BUILD_GUIDE.md) | [Dependencies](DEPENDENCIES.md) | [Validation](BUILD_VALIDATION.md)

Manual clean build passed gameplay testing. Automated engine build and clean installer gameplay tests passed on 2026-12-05. Independent clean-machine validation remains pending.

## How to Install

### Install and Build with ChatGPT

Open [ChatGPT](https://chatgpt.com/) and copy the following prompt:

> Help me build and install Tekken Tag Tournament HD as a native Windows x64 application using this repository:
>
> https://github.com/Seamaster44/TekkenTagHD-ps3-Recomp/tree/update/cinemafix-v5
>
> Read BUILD_GUIDE.md, AI_BUILD_GUIDE.md, DEPENDENCIES.md and BUILD_VALIDATION.md.
>
> Guide me through the automated PowerShell build process using my own legally obtained NPUB30590 game files and PS3 firmware.
>
> Help me install dependencies, generate PPU/SPU code, compile the engine, build Setup.exe and Play.exe, and create the Windows installer.
>
> Provide consolidated PowerShell commands, verify each build result and troubleshoot errors.

After building and installing:

1. Open Setup.exe.
2. Configure your game and firmware paths.
3. Configure keyboard and gamepad controls.
4. Launch the game with Play.exe.

Developer-tested performance: 57-61 FPS with working cinematics, audio and controls.

System-level development tools must be installed separately. Game and firmware files are not included. Independent clean-machine validation remains pending.

See [Build Guide](BUILD_GUIDE.md) and [AI Build Guide](AI_BUILD_GUIDE.md) for details.

## Platform Support and Validation

- Windows x64: developer-tested, 8/8 gameplay checks passed.
- Performance: 57-61 FPS on the developer's test system.
- Opening cinematics, audio, keyboard and gamepad: working.
- Windows Debug and Release CI: passing.
- Linux Vulkan CI: passing.
- Linux and macOS gameplay: not validated.
- Six Linux/macOS CI checks remain failing.
- Independent clean-machine validation remains pending.

This project currently targets Windows x64.
Game files, firmware and generated game executables are not included.
