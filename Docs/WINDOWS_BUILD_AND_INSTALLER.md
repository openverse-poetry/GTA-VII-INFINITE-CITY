# Native Windows build and installer

This repository is intended to become a Unity desktop game, not a browser game. The HTML/Three.js prototype is legacy and is not the target release.

1. Open the Unity project with Unity 2022.3 LTS.
2. Finish wiring the City scene, player, camera, prefabs, input, materials and gameplay references.
3. In Build Settings select Windows x86-64 and build to `Build/Windows`.
4. Ensure the executable is named `GTA_VII.exe`.
5. Install Inno Setup 6 and compile `Installer/GTA_VII.iss`.
6. The installer will be generated under `Installer/Output/GTA_VII_Setup.exe`.

The installer script is a template. No valid EXE can be claimed until Unity compiles a tested Windows build. This repository automation environment does not contain the Unity Editor/Windows build toolchain.