param([Parameter(Mandatory=$true)][string]$Elf,[string]$VulkanSdk=$env:VULKAN_SDK,[string]$FFmpegRoot=$env:FFMPEG_ROOT,[int]$Jobs=8,[switch]$Installer)
# AUTOMATION_LOCATION_GUARD
Push-Location
try {

$ErrorActionPreference='Stop'
$root=(Resolve-Path "$PSScriptRoot/..").Path
$python='python'
if (Test-Path "$root/.venv/Scripts/python.exe") { $python="$root/.venv/Scripts/python.exe" }
if (!$FFmpegRoot -and (Test-Path "$root/build/dependencies/ffmpeg-root.txt")) { $FFmpegRoot=(Get-Content "$root/build/dependencies/ffmpeg-root.txt" -Raw).Trim() }
& "$PSScriptRoot/Build-Engine.ps1" -Elf $Elf -Python $python -VulkanSdk $VulkanSdk -FFmpegRoot $FFmpegRoot -Jobs $Jobs
$engine=(Get-Content "$root/build/latest-engine.txt" -Raw).Trim()
if ($Installer) { & "$root/packaging/NextGen/Build.ps1" -Engine "$engine/MyGameRecomp.exe" -AtracDll "$engine/atrac_decoder.dll" } else { & "$root/launcher/NextGen/Build.ps1" }
Write-Host "BUILD ALL COMPLETE: $engine"

} finally {
    Pop-Location
}
