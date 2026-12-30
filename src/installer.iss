; Inno Setup 6 用。build.cmd のあとに ISCC.exe installer.iss
[Setup]
AppId={{6B0B6C1E-5B8E-4E0B-9B52-3D6C2F5B7A10}
AppName=無理やり歌わせ計算機
AppVersion=0.1.0
DefaultDirName={autopf}\MuriyariKeisanki
DisableProgramGroupPage=yes
PrivilegesRequired=lowest
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
MinVersion=10.0
InfoBeforeFile=readme.txt
OutputDir=..\build
OutputBaseFilename=MuriyariKeisanki_setup_0.1.0
SetupIconFile=app.ico
UninstallDisplayIcon={app}\MuriyariKeisanki.exe
WizardStyle=modern
[Languages]
Name: "ja"; MessagesFile: "compiler:Languages\Japanese.isl"
[Tasks]
Name: desktopicon; Description: "デスクトップにアイコンを作る"; Flags: unchecked
[Files]
Source: "..\build\files\*"; DestDir: "{app}"; Flags: recursesubdirs ignoreversion
Source: "..\LICENSE"; DestDir: "{app}"; DestName: "LICENSE.txt"; Flags: ignoreversion
[Icons]
Name: "{autoprograms}\無理やり歌わせ計算機"; Filename: "{app}\MuriyariKeisanki.exe"
Name: "{autodesktop}\無理やり歌わせ計算機"; Filename: "{app}\MuriyariKeisanki.exe"; Tasks: desktopicon
[Run]
Filename: "{app}\MuriyariKeisanki.exe"; Description: "起動する"; Flags: nowait postinstall skipifsilent
