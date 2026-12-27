#define AppName "GTA VII - Infinite City Prototype"
#define AppVersion "0.1.0"
#define AppExe "GTA_VII.exe"

[Setup]
AppId={{E74C4B6D-0D4A-4E9B-9B9D-3D2B7F6A7107}
AppName={#AppName}
AppVersion={#AppVersion}
DefaultDirName={autopf}\GTA VII Infinite City
DefaultGroupName={#AppName}
OutputDir=..\Build\Installer
OutputBaseFilename=GTA_VII_Setup
Compression=lzma2
SolidCompression=yes
ArchitecturesInstallIn64BitMode=x64
WizardStyle=modern
UninstallDisplayIcon={app}\{#AppExe}

[Files]
Source: "..\Build\Windows\*"; DestDir: "{app}"; Flags: recursesubdirs ignoreversion

[Icons]
Name: "{group}\{#AppName}"; Filename: "{app}\{#AppExe}"
Name: "{autodesktop}\{#AppName}"; Filename: "{app}\{#AppExe}"; Tasks: desktopicon

[Tasks]
Name: "desktopicon"; Description: "Create a desktop shortcut"; GroupDescription: "Additional icons:"
