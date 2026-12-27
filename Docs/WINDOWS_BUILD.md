# Windows build and installer

1. Generate `Assets/Scenes/InfiniteCityPrototype.unity` from the Unity Editor menu.
2. Set `UNITY_EDITOR` to the absolute path of Unity.exe.
3. Run `Build-Windows.bat` from the project root.
4. Inspect `Build/windows-build.log` if the build fails.
5. Confirm `Build/Windows/GTA_VII.exe` exists and launch it.
6. Optional: compile `Installer/GTA_VII.iss` using Inno Setup 6.

The build method uses Unity's Windows x64 Standalone target. Unity must have the Windows Build Support module installed. A successful script run is not proof of a release-ready game: test on a clean Windows machine, verify input settings, save paths, graphics quality and all scene references before distribution.
