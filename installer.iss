[Setup]
AppName=Tekken Tag HD
AppVersion=0.1.0-alpha
AppPublisher=Seamaster44
AppPublisherURL=https://github.com/Seamaster44/TekkenTagHD-ps3-Recomp
DefaultDirName={localappdata}\Programs\TekkenTagHD
DefaultGroupName=Tekken Tag HD
OutputDir=dist
OutputBaseFilename=TekkenTagHD-v0.1.0-alpha-Setup
Compression=lzma2/ultra64
SolidCompression=yes
WizardStyle=modern
PrivilegesRequired=lowest
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
UninstallDisplayIcon={app}\TekkenTagHD.exe
DisableProgramGroupPage=yes

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"
Name: "turkish"; MessagesFile: "compiler:Languages\Turkish.isl"

[Tasks]
Name: "desktopicon"; Description: "Create a desktop shortcut"

[Files]
Source: "dist\TekkenTagHD\*"; DestDir: "{app}"; Excludes: "config.ini"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{group}\Tekken Tag HD"; Filename: "{app}\TekkenTagHD.exe"
Name: "{autodesktop}\Tekken Tag HD"; Filename: "{app}\TekkenTagHD.exe"; Tasks: desktopicon

[Run]
Filename: "{app}\TekkenTagHD.exe"; Description: "Launch Tekken Tag HD"; Flags: nowait postinstall skipifsilent
