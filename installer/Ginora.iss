#define MyAppName "Ginora"
#define MyAppVersion "0.1.0-beta.1"
#define MyAppPublisher "Ginora"
#define MyAppExeName "Ginora.exe"

[Setup]
AppId={{A47B2C9E-5D3F-4E8A-9F1C-6E2B8D4A7C51}}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher={#MyAppPublisher}
DefaultDirName={autopf}\Ginora
DefaultGroupName=Ginora
DisableProgramGroupPage=yes
OutputDir=output
OutputBaseFilename=GinoraSetup-0.1.0-beta.1
Compression=lzma2/ultra64
SolidCompression=yes
WizardStyle=modern
; Sin UAC: instala por usuario en %LocalAppData%\Programs. Los datos
; (ginora.db, fotos) viven en %LocalAppData%\Ginora y sobreviven al desinstalar.
PrivilegesRequired=lowest
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
UninstallDisplayIcon={app}\Ginora.exe

[Languages]
Name: "spanish"; MessagesFile: "compiler:Languages\Spanish.isl"
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "Crear acceso directo en el escritorio"; GroupDescription: "Iconos:"

[Files]
Source: "publish\Ginora.exe"; DestDir: "{app}"; Flags: ignoreversion
Source: "publish\e_sqlite3.dll"; DestDir: "{app}"; Flags: ignoreversion
Source: "publish\Resources\*"; DestDir: "{app}\Resources"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{group}\Ginora"; Filename: "{app}\Ginora.exe"
Name: "{autodesktop}\Ginora"; Filename: "{app}\Ginora.exe"; Tasks: desktopicon

[Run]
Filename: "{app}\Ginora.exe"; Description: "Abrir Ginora"; Flags: nowait postinstall skipifsilent
