@echo off
setlocal
echo GTA VII native Windows build helper
echo Requires Unity 2022.3 LTS and a configured Windows x86-64 build target.
echo Open the project in Unity, select File ^> Build Settings ^> Windows, and build to Build\Windows.
echo Then compile Installer\GTA_VII.iss with Inno Setup 6.
echo This helper does not create a fake EXE. A real EXE must be built by Unity.
pause