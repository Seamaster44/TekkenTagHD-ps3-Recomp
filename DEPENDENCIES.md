# Dependencies

Tested development tools: CMake 4.5.0, Ninja 1.13.2, clang-cl 23.1.6, Python 3.14.8, Windows SDK 10.0.26100.0, Vulkan SDK 1.4.363.1 (glslang 16.6), FFmpeg 9.0 LGPL shared, optional Inno Setup 6.7.3.

Install Git, Python, CMake, Ninja, LLVM, Visual Studio C++ Build Tools and Windows SDK separately. Vulkan SDK must include glslang and SPIRV-Tools CMake packages. FFmpeg development headers and matching runtime DLLs are required. The dependency script optionally installs Python packages and downloads a pinned FFmpeg archive with SHA256 verification. Other versions are not validated.

Official sources: https://git-scm.com/ ; https://python.org/ ; https://cmake.org/ ; https://ninja-build.org/ ; https://llvm.org/ ; https://visualstudio.microsoft.com/downloads/ ; https://vulkan.lunarg.com/ ; https://ffmpeg.org/ ; https://jrsoftware.org/isinfo.php . Review applicable licenses before distributing binaries.
