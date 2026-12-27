# GTA VII — Infinite City (Unity desktop prototype)

A native Unity 3D Windows game project. This repository is a development prototype, not an official Rockstar product and not a finished AAA release.

## Current playable foundation
- Third-person CharacterController movement and orbit camera.
- Procedurally generated greybox city scene (roads, building blocks and pickups).
- Cash wallet with an anti-duplicate transaction ledger.
- Wanted-level and session systems from the initial gameplay layer.
- Mission objective graph, vehicle damage model, interaction scanner and save service.
- Runtime HUD and editor scene generator.

## Requirements
- Unity Editor matching the version in `ProjectSettings/ProjectVersion.txt`.
- Windows 10/11 x64 for the desktop build.
- Inno Setup 6 only if you want to package the built player into a setup installer.

## Create the prototype scene
1. Open the repository folder in Unity Hub.
2. Wait for C# compilation to finish.
3. In the Unity menu choose **GTA VII → Build Playable City Prototype**.
4. Open `Assets/Scenes/InfiniteCityPrototype.unity`.
5. Press Play.

Controls: WASD move, Left Shift sprint, Space jump, mouse orbit, E interact. Escape releases the cursor.

## Build a Windows player
Set the `UNITY_EDITOR` environment variable to the full path of Unity.exe, then run `Build-Windows.bat`. The prototype scene must have been generated first. Output is written to `Build/Windows/GTA_VII.exe`.

To create an installer, open `Installer/GTA_VII.iss` with Inno Setup 6 after the Windows build exists.

## Important status
The scene is generated from primitive greybox geometry. This is a systems prototype, not a finished city with production art, voice acting, story missions, licensed music, full traffic simulation or polished animation. The code has not been compiled or play-tested in a Unity Editor in this environment. No executable installer is included until a Windows Unity build has actually been produced.
