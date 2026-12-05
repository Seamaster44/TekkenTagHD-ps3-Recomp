$ErrorActionPreference = "Stop"

$missing = @()

foreach ($tool in @("git","cmake","ninja","clang-cl","python")) {
    if (Get-Command $tool -ErrorAction SilentlyContinue) {
        Write-Host "[OK] $tool" -ForegroundColor Green
        & $tool --version | Select-Object -First 1
    } else {
        Write-Host "[MISSING] $tool" -ForegroundColor Red
        $missing += $tool
    }
}

if ($env:VULKAN_SDK -and
    (Test-Path "$env:VULKAN_SDK\Include\vulkan\vulkan.h")) {
    Write-Host "[OK] Vulkan SDK: $env:VULKAN_SDK"
} else {
    $missing += "Vulkan SDK"
}

if ($env:FFMPEG_ROOT -and
    (Test-Path "$env:FFMPEG_ROOT\include\libavcodec\avcodec.h")) {
    Write-Host "[OK] FFmpeg development headers"
} else {
    $missing += "FFmpeg development headers / FFMPEG_ROOT"
}

if ($missing.Count -gt 0) {
    Write-Host "`nMissing dependencies:" -ForegroundColor Yellow
    $missing | ForEach-Object { Write-Host " - $_" }
    exit 1
}

Write-Host "DEPENDENCY CHECK PASSED" -ForegroundColor Green
