; Danisan Duygu Takip ve Analiz Sistemi - Inno Setup kurulum betigi
; YMH219 OOP Donem Projesi

#define MyAppName "Danisan Duygu Takip ve Analiz Sistemi"
#define MyAppVersion "1.0.0"
#define MyAppPublisher "Elif Ikra Cakmak"
#define MyAppExeName "DuyguTakipSistemi.exe"
#define MyPublishDir "..\src\DuyguTakipSistemi.UI\bin\Release\net8.0-windows\publish"

[Setup]
AppId={{B6E4F1A2-7C3D-4E5F-9A1B-2D3C4E5F6A7B}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher={#MyAppPublisher}
DefaultDirName={userappdata}\DuyguTakipSistemi
DefaultGroupName={#MyAppName}
DisableProgramGroupPage=yes
PrivilegesRequired=lowest
OutputDir=Output
OutputBaseFilename=DuyguTakipSistemiKurulum
Compression=lzma
SolidCompression=yes
WizardStyle=modern
ArchitecturesInstallIn64BitMode=x64compatible

[Languages]
Name: "turkish"; MessagesFile: "compiler:Languages\Turkish.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"

[Files]
Source: "{#MyPublishDir}\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{group}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "{cm:LaunchProgram,{#MyAppName}}"; Flags: nowait postinstall skipifsilent
