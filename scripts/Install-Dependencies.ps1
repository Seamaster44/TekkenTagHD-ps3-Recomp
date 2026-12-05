param([switch]$InstallPythonPackages,[switch]$DownloadFFmpeg)
$ErrorActionPreference='Stop'
$root=(Resolve-Path "$PSScriptRoot/..").Path
if ($InstallPythonPackages) {
 python -m venv "$root/.venv"
 if ($LASTEXITCODE -ne 0) { throw 'venv failed' }
 & "$root/.venv/Scripts/python.exe" -m pip install -r "$root/tools/requirements.txt"
 if ($LASTEXITCODE -ne 0) { throw 'pip failed' }
}
if ($DownloadFFmpeg) {
 $dest="$root/build/dependencies"
 New-Item -ItemType Directory -Force $dest | Out-Null
 $zip="$dest/ffmpeg-lgpl.zip"
 if (!(Test-Path $zip)) { Invoke-WebRequest 'https://github.com/FFmpeg-Builds/FFmpeg-Builds/releases/download/autobuild-2026-10-31-12-59/ffmpeg-n9.0.2-39-g7adfbe40dc-win64-lgpl-shared-9.0.zip' -OutFile $zip }
 if ((Get-FileHash $zip).Hash -ne 'E907B01FA4783913151237E37DF2A10FA97D99A1598A021BF59D4AE62FFED4C0') { throw 'FFmpeg SHA256 mismatch' }
 Expand-Archive $zip "$dest/ffmpeg" -Force
 $headers=@(Get-ChildItem "$dest/ffmpeg" -Recurse -Filter avcodec.h -File | Where-Object {$_.Directory.Name -eq 'libavcodec'})
 if ($headers.Count -ne 1) { throw 'FFmpeg headers missing or ambiguous' }
 $env:FFMPEG_ROOT=$headers[0].Directory.Parent.Parent.FullName
 Set-Content "$dest/ffmpeg-root.txt" $env:FFMPEG_ROOT -Encoding UTF8
}
& "$PSScriptRoot/Check-Dependencies.ps1"
