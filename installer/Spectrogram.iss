; Inno Setup for Spectrogram.
; At the start it asks: install only for me (no administrator, in %LOCALAPPDATA%\Programs, the default)
; or for all users (administrator, in Program Files). Command line: /CURRENTUSER or /ALLUSERS.
; The app updates itself by replacing Spectrogram.exe in its folder, so in an all-users install the
; folder is made writable for users; that way updates work without an administrator prompt.
#ifndef AppVersion
  #define AppVersion "1.0.0"
#endif
#ifndef SourceDir
  #define SourceDir "..\out"
#endif

[Setup]
AppId={{B7C4E1A2-5D3F-4E8B-9A6C-2F1D7E0B4C93}
AppName=Spectrogram
AppVersion={#AppVersion}
AppVerName=Spectrogram {#AppVersion}
AppPublisher=polemarxos
AppPublisherURL=https://polemarxos.github.io/app/spectrogram/
AppSupportURL=https://github.com/polemarxos/Spectrogram/issues
DefaultDirName={autopf}\Spectrogram
DefaultGroupName=Spectrogram
DisableProgramGroupPage=yes
PrivilegesRequired=lowest
PrivilegesRequiredOverridesAllowed=dialog commandline
UsePreviousPrivileges=yes
OutputDir=..\dist
OutputBaseFilename=Spectrogram-Setup-{#AppVersion}
SetupIconFile=..\src\Spectrogram\ico.ico
UninstallDisplayIcon={app}\Spectrogram.exe
Compression=lzma2/max
SolidCompression=yes
WizardStyle=modern
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
CloseApplications=yes
RestartApplications=no

[Languages]
#if FileExists(CompilerPath + "Languages\Unofficial\Greek.isl")
Name: "greek"; MessagesFile: "compiler:Languages\Unofficial\Greek.isl"
#elif FileExists(CompilerPath + "Languages\Greek.isl")
Name: "greek"; MessagesFile: "compiler:Languages\Greek.isl"
#endif
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"

[Dirs]
; Self-update replaces Spectrogram.exe here, also in an all-users install.
Name: "{app}"; Permissions: users-modify

[Files]
Source: "{#SourceDir}\Spectrogram.exe"; DestDir: "{app}"; Flags: ignoreversion

[UninstallDelete]
; Left over by a self-update
Type: files; Name: "{app}\Spectrogram.exe.old"

[Icons]
Name: "{group}\Spectrogram"; Filename: "{app}\Spectrogram.exe"
Name: "{group}\{cm:UninstallProgram,Spectrogram}"; Filename: "{uninstallexe}"
Name: "{autodesktop}\Spectrogram"; Filename: "{app}\Spectrogram.exe"; Tasks: desktopicon

[Run]
Filename: "{app}\Spectrogram.exe"; Description: "{cm:LaunchProgram,Spectrogram}"; Flags: nowait postinstall skipifsilent runasoriginaluser
