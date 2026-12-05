param(
    [Parameter(Mandatory=$true)]
    [string]$Engine,

    [Parameter(Mandatory=$true)]
    [string]$AtracDll
)

$ErrorActionPreference = "Stop"

$Engine = (Resolve-Path $Engine).Path
$AtracDll = (Resolve-Path $AtracDll).Path

$root = (Resolve-Path "$PSScriptRoot\..\..").Path
$launcher = "$root\launcher\NextGen"
$payload = "$PSScriptRoot\payload"

if (Test-Path $payload) {
    throw "Payload already exists. Move it before rebuilding."
}

& "$launcher\Build.ps1"

Set-Location $PSScriptRoot

New-Item -ItemType Directory $payload | Out-Null

Copy-Item $Engine "$payload\MyGameRecomp.exe"
Copy-Item $AtracDll "$payload\atrac_decoder.dll"

Copy-Item "$launcher\Setup.exe" $payload
Copy-Item "$launcher\Play.exe" $payload

Copy-Item "$PSScriptRoot\settings.ini" $payload
Copy-Item "$PSScriptRoot\README.txt" $payload
Copy-Item "$PSScriptRoot\LICENSES" $payload -Recurse
Copy-Item "$PSScriptRoot\SOURCES" $payload -Recurse

$iscc = "$env:LOCALAPPDATA\Programs\Inno Setup 6\ISCC.exe"

if (!(Test-Path $iscc)) {
    throw "Inno Setup compiler not found."
}

& $iscc "$PSScriptRoot\installer.iss"

if ($LASTEXITCODE -ne 0) {
    throw "Installer build failed."
}

Write-Host "INSTALLER BUILD SUCCESS" -ForegroundColor Green
