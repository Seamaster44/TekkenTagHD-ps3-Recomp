[Setup]
DisableDirPage=no
AppName=Tekken Tag Tournament HD
AppVersion=0.1.0-alpha
AppPublisher=Seamaster44
AppPublisherURL=https://github.com/Seamaster44/TekkenTagHD-ps3-Recomp
DefaultDirName={localappdata}\Programs\TekkenTagHD
DefaultGroupName=Tekken Tag HD
OutputDir=dist
OutputBaseFilename=TekkenTagHD-v0.1.0-alpha-V5-Setup
Compression=lzma2/ultra64
SolidCompression=yes
WizardStyle=modern
PrivilegesRequired=lowest
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
UninstallDisplayIcon={app}\Play.exe
DisableProgramGroupPage=yes

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "Create a desktop shortcut"

[Files]
Source: "payload\*"; DestDir: "{app}"; Excludes: "settings.ini"; Flags: ignoreversion recursesubdirs createallsubdirs
Source: "payload\settings.ini"; DestDir: "{app}"; Flags: onlyifdoesntexist uninsneveruninstall

[Icons]
Name: "{group}\Tekken Tag HD"; Filename: "{app}\Play.exe"
Name: "{group}\Controller and Game Settings"; Filename: "{app}\Setup.exe"
Name: "{autodesktop}\Tekken Tag HD"; Filename: "{app}\Play.exe"; Tasks: desktopicon

[Run]
Filename: "{app}\Setup.exe"; Description: "Configure Tekken Tag HD"; Flags: nowait postinstall skipifsilent
