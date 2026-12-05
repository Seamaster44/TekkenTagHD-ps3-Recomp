$ErrorActionPreference = "Stop"

Set-Location $PSScriptRoot

$csc = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe"

if (!(Test-Path $csc)) {
    throw "C# compiler not found."
}

$icon = @()

if (Test-Path ".\TekkenTagHD.ico") {
    $icon = @("/win32icon:TekkenTagHD.ico")
}

& $csc /nologo /target:winexe /platform:x64 /optimize+ `
    /out:Setup.exe `
    /reference:System.Windows.Forms.dll `
    /reference:System.Drawing.dll `
    /reference:System.IO.Compression.dll `
    /reference:System.IO.Compression.FileSystem.dll `
    Setup.cs LauncherConfig.cs ControlConfig.cs `
    GamepadConfig.cs FFmpegRuntime.cs FFmpegInstaller.cs `
    GameMount.cs

if ($LASTEXITCODE -ne 0) {
    throw "Setup build failed."
}

& $csc /nologo /target:winexe /platform:x64 /optimize+ `
    @icon /out:Play.exe `
    /reference:System.Windows.Forms.dll `
    Play.cs LauncherConfig.cs ControlConfig.cs `
    GamepadConfig.cs FFmpegRuntime.cs

if ($LASTEXITCODE -ne 0) {
    throw "Play build failed."
}

Write-Host "NEXTGEN LAUNCHER BUILD SUCCESS" -ForegroundColor Green
