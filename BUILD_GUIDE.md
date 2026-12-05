# Windows Build Guide

Supported title: Tekken Tag Tournament HD, NPUB30590, Windows x64.
Use your own legally obtained game and firmware. No game assets or generated game code are distributed.
Install the tools listed in DEPENDENCIES.md and open an x64 Visual Studio developer PowerShell.

    git clone -b update/cinemafix-v5 https://github.com/Seamaster44/TekkenTagHD-ps3-Recomp.git
    cd TekkenTagHD-ps3-Recomp
    .\scripts\Install-Dependencies.ps1 -InstallPythonPackages -DownloadFFmpeg
    .\scripts\Build-All.ps1 -Elf 'D:\YourGame\USRDIR\EBOOT.elf'

Set VULKAN_SDK and FFMPEG_ROOT to the installed SDK roots as needed. The engine path is recorded in build/latest-engine.txt. Add -Installer to Build-All for optional Inno Setup packaging; a clean packaging payload is required. Setup.exe configures game and firmware paths; Play.exe launches the configured installation. Without -Installer, launcher and engine are separate build outputs, not an assembled portable distribution.

Automated engine compilation, dependency installation, installer compilation and clean installation gameplay tests passed on 2026-12-05. Local OPD generation reproduces all 4715 seeds and the complete 4958-function PPU map. Independent clean-machine validation and a full rebuild with the final scripts remain pending.
