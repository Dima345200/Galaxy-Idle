#define MyAppName "Galaxy Idle"
#define MyAppVersion "Alpha 1"
#define MyAppPublisher "Dima345200"
#define MyAppExeName "Galaxy Idle.exe"

[Setup]
AppId={{0A33B233-D2A2-41AE-BFF4-DC89B0B76051}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
;AppVerName={#MyAppName} {#MyAppVersion}
AppPublisher={#MyAppPublisher}
DefaultDirName=C:\Program Files\Games\{#MyAppName}
UninstallDisplayIcon={app}\{#MyAppExeName}
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
DisableProgramGroupPage=yes
LicenseFile=C:\Users\Дмитрий\UnityProjects\Galaxy Idle\Builds\BuildTools\LICENSE.rtf
OutputDir=C:\Users\Дмитрий\UnityProjects\Galaxy Idle\Builds\BuildTools\Output
OutputBaseFilename=Galaxy Idle Setup
SetupIconFile=C:\Users\Дмитрий\UnityProjects\Galaxy Idle\Builds\BuildTools\icon.ico
SolidCompression=yes
WizardStyle=modern dynamic

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"
Name: "russian"; MessagesFile: "compiler:Languages\Russian.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"

[Files]
Source: "C:\Users\Дмитрий\UnityProjects\Galaxy Idle\Builds\BuildOutput\{#MyAppExeName}"; DestDir: "{app}"; Flags: ignoreversion
Source: "C:\Users\Дмитрий\UnityProjects\Galaxy Idle\Builds\BuildOutput\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{autoprograms}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon

[Code]
procedure CurUninstallStepChanged(CurUninstallStep: TUninstallStep);
var
  AppDataPath: string;
begin
  if CurUninstallStep = usUninstall then
  begin
    AppDataPath := ExpandConstant('{userappdata}\..\LocalLow\Dima345200\Galaxy Idle');
    if DirExists(AppDataPath) then
    begin
      if MsgBox('Оставить сохранённые данные приложения?', mbConfirmation, MB_YESNO or MB_DEFBUTTON1) = IDNO then
      begin
        DelTree(AppDataPath, True, True, True);
      end;
    end;
  end;
end;

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "{cm:LaunchProgram,{#StringChange(MyAppName, '&', '&&')}}"; Flags: nowait postinstall skipifsilent

