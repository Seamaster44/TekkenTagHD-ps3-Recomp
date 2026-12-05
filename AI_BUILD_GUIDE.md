# AI-assisted build guide

Give your coding assistant the repository URL and ask it to read BUILD_GUIDE.md, DEPENDENCIES.md, scripts/Build-All.ps1, scripts/Build-Engine.ps1 and scripts/tekkenhd/title.json.

Suggested prompt: Help me build this project on Windows x64 using my own NPUB30590 game and firmware. Verify dependencies and the ELF SHA256. Follow the documented PowerShell workflow, check exit codes and troubleshoot using my local command output. Do not upload or download copyrighted game assets or bypass the ELF check.

Do not assume the assistant has access to your computer. Never share passwords or tokens. Automated engine build and clean installer gameplay tests passed on 2026-12-05. Independent clean-machine validation remains pending.
