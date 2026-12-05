param([Parameter(Mandatory=$true)][string]$Elf,[string]$Python='python',[string]$VulkanSdk=$env:VULKAN_SDK,[string]$FFmpegRoot=$env:FFMPEG_ROOT,[int]$Jobs=8,[switch]$GenerateOnly)
$ErrorActionPreference='Stop'
$root=(Resolve-Path "$PSScriptRoot\..").Path
$config="$PSScriptRoot\tekkenhd"
$title=Get-Content "$config\title.json" -Raw | ConvertFrom-Json
$Elf=(Resolve-Path $Elf).Path
if ((Get-FileHash $Elf).Hash -ne $title.elf_sha256) { throw 'Unsupported ELF SHA256' }
function Run([string]$Program) { & $Program @args; if ($LASTEXITCODE -ne 0) { throw "Failed: $Program $args" } }
if (!$GenerateOnly) {
 if (!$VulkanSdk -or !$FFmpegRoot) { throw 'Set VulkanSdk and FFmpegRoot' }
 foreach ($p in @("$VulkanSdk/Include/vulkan/vulkan.h","$FFmpegRoot/include/libavcodec/avcodec.h")) { if (!(Test-Path $p)) { throw "Missing $p" } }
}
$work="$root/build/tekkenhd-$(Get-Date -Format yyyyMMdd-HHmmss-fff)"
$ppu="$work/recompiled"; $spu="$work/spu"; $images="$work/images"; $registry="$work/registry"; $build="$work/engine"
New-Item -ItemType Directory -Force $ppu,"$spu/game_spu",$images,$registry | Out-Null
Push-Location $root
try {
 Run $Python "$config/Generate-PPUSeeds.py" $Elf "$work/ppu-seeds.json"
Run $Python tools/find_functions.py $Elf --no-opd --seed-json "$work/ppu-seeds.json" --output "$work/ppu.json"
 $map=Get-Content "$work/ppu.json" -Raw | ConvertFrom-Json
 if (@($map).Count -ne 4958) { throw 'PPU map mismatch' }
 Run $Python tools/gen_imports.py $Elf -o "$work/imports.json"
 Run $Python tools/ppu_lifter.py $Elf --functions "$work/ppu.json" --hle-stubs "$work/imports.json" --output $ppu
 Run $Python tools/gen_hle_nids.py --all --out "$ppu/ppu_hle_nids.cpp"
 Run $Python "$config/Apply-GameFixes.py" $ppu
 Run $Python tools/extract_spu_images.py $Elf --output $images
 $found=@(Get-ChildItem $images -Filter '*.elf' -File)
 if ($found.Count -ne 1) { throw 'SPU image count mismatch' }
 Copy-Item $found[0].FullName "$registry/game_spu.elf"
 Run $Python tools/find_spu_functions.py "$registry/game_spu.elf" --out "$work/spu.json"
 Run $Python "$config/Fix-SPU.py" "$work/spu.json" "$work/spu.fixed.json"
 Run $Python tools/spu_lifter.py "$registry/game_spu.elf" --offset 0x100 --base 0x3000 --length 0x104A0 --functions "$work/spu.fixed.json" --symbol-prefix game_spu_ --output "$spu/game_spu"
 Run $Python tools/build_spu_workloads.py --images $registry --lifted $spu --out "$spu/spu_workloads.c" --register-fn spu_register_all --constructor --skip-lift
 $text=Get-Content "$spu/spu_workloads.c" -Raw
 foreach ($h in @('B8D923CF62CDEAFF','F2A8F213F5550E0F')) { if ($text -notmatch $h) { throw 'SPU fingerprint mismatch' } }
 if ($GenerateOnly) { Write-Host "SOURCE GENERATION SUCCESS: $work"; return }
 $flags=@(Get-Content "$config/cmake-options.txt")
 $options=@('-S',"$root/templates/project",'-B',$build,'-G','Ninja','-DCMAKE_BUILD_TYPE=RelWithDebInfo','-DCMAKE_C_COMPILER=clang-cl','-DCMAKE_CXX_COMPILER=clang-cl',"-DCMAKE_PREFIX_PATH=$VulkanSdk;$VulkanSdk/Lib/cmake","-DRECOMP_DIR=$ppu","-DSPU_DIR=$spu","-DPS3RECOMP_DIR=$root",'-DPS3RECOMP_FIBER_BACKEND=ucontext',"-DPS3RECOMP_FFMPEG_INCLUDE_DIR=$FFmpegRoot/include","-DPS3RECOMP_VULKAN_INCLUDE_DIR=$VulkanSdk/Include","-Dglslang_DIR=$VulkanSdk/Lib/cmake/glslang/glslang","-DSPIRV-Tools_DIR=$VulkanSdk/Lib/cmake/SPIRV-Tools/cmake","-DSPIRV-Tools-opt_DIR=$VulkanSdk/Lib/cmake/SPIRV-Tools-opt/cmake")
 & cmake @options @flags
 if ($LASTEXITCODE -ne 0) { throw 'CMake configuration failed' }
 Run cmake --build $build --parallel $Jobs
 $dll="$build/atrac_decoder.dll"
 if (!(Test-Path $dll)) {
  $found=@(Get-ChildItem $build -Recurse -Filter atrac_decoder.dll -File)
  if (!$found.Count) { Run cmake --build $build --target atrac_decoder --parallel $Jobs; $found=@(Get-ChildItem $build -Recurse -Filter atrac_decoder.dll -File) }
  if ($found.Count -ne 1) { throw 'ATRAC output missing or ambiguous' }
  Copy-Item $found[0].FullName $dll
 }
 Get-FileHash "$build/MyGameRecomp.exe",$dll | Format-List Path,Hash
 Set-Content "$root/build/latest-engine.txt" $build -Encoding UTF8
 Write-Host 'ENGINE BUILD SUCCESS'
} finally { Pop-Location }
