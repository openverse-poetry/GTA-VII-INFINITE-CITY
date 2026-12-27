@echo off
setlocal
if "%UNITY_EDITOR%"=="" (
  echo ERROR: Set UNITY_EDITOR to the full path of Unity.exe
  echo Example: set UNITY_EDITOR=C:\Program Files\Unity\Hub\Editor\2022.3.XXf1\Editor\Unity.exe
  exit /b 2
)
if not exist "%UNITY_EDITOR%" (
  echo ERROR: Unity Editor not found: "%UNITY_EDITOR%"
  exit /b 2
)
if not exist "Assets\Scenes\InfiniteCityPrototype.unity" (
  echo ERROR: Generate the prototype scene first in Unity:
  echo GTA VII ^> Build Playable City Prototype
  exit /b 3
)
if not exist "Build\Windows" mkdir "Build\Windows"
"%UNITY_EDITOR%" -batchmode -quit -projectPath "%~dp0" -buildTarget Win64 -executeMethod InfiniteCity.EditorTools.WindowsBuild.Build -logFile "%~dp0Build\windows-build.log"
if errorlevel 1 (
  echo BUILD FAILED. See Build\windows-build.log
  exit /b 1
)
echo Build finished. Check Build\Windows\GTA_VII.exe
exit /b 0
