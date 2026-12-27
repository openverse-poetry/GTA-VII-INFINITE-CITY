[Setup]
AppId={{B1E2D95B-AC11-4D77-9F3A-GTAVII000001}
AppName=GTA VII - Infinite City
AppVersion=0.1.0
DefaultDirName={autopf}\GTA VII Infinite City
DefaultGroupName=GTA VII - Infinite City
OutputDir=Output
OutputBaseFilename=GTA_VII_Setup
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
[Files]
; Copy a completed Unity Windows build into Build\Windows before compiling.
Source: "Build\Windows\*"; DestDir: "{app}"; Flags: recursesubdirs ignoreversion
[Icons]
Name: "{group}\GTA VII - Infinite City"; Filename: "{app}\GTA_VII.exe"
Name: "{autodesktop}\GTA VII - Infinite City"; Filename: "{app}\GTA_VII.exe"; Tasks: desktopicon
[Tasks]
Name: "desktopicon"; Description: "Create a desktop shortcut"; GroupDescription: "Additional icons:"