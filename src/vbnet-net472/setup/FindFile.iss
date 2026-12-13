; ------------------------------------------------------------------------------
;
;  Inno Setup script of FindFile (VB.NET port of TFindFile, by NdxDev)
;
;  Requires Inno Setup 6.3 or later (tested with Inno Setup 7.1).
;
;  How to build the installer:
;    - run build.cmd, which builds the Release configuration of the solution
;      then compiles this script, or
;    - build the Release configuration in Visual Studio, then open this file
;      in Inno Setup and press Ctrl+F9.
;
;  The installer is written to setup\Output\FindFile-<version>-setup.exe.
;  Its version number is read from FindFile.exe (see My Project\AssemblyInfo.vb).
;
; ------------------------------------------------------------------------------

#define AppName      "FindFile"
#define AppPublisher "NdxDev"
#define AppContact   "ndxdev@gmail.com"
; Address of the project page (GitHub repository): leave empty until it exists
#define AppURL       ""
#define AppExeName   "FindFile.exe"

; Folders, relative to the folder of this script
#define SolutionDir  ".."
#define ProjectDir   SolutionDir + "\FindFile"
#define ReleaseDir   ProjectDir + "\bin\Release"
#define AppExe       ReleaseDir + "\" + AppExeName

#if !FileExists(AppExe)
  #error FindFile.exe was not found: build the Release configuration first (or run build.cmd)
#endif

; Version of the program: "1.0.0.0" for the file properties, "1.0" for the texts
; (the third number is shown only when it is not zero)
#define AppVerMajor
#define AppVerMinor
#define AppVerRev
#define AppVerBuild
#define AppFullVersion GetVersionComponents(AppExe, AppVerMajor, AppVerMinor, AppVerRev, AppVerBuild)
#define AppVersion Str(AppVerMajor) + "." + Str(AppVerMinor) + (AppVerRev > 0 ? "." + Str(AppVerRev) : "")
#define AppCopyright GetStringFileInfo(AppExe, "LegalCopyright")

[Setup]
; NOTE: AppId identifies the program for updates and uninstallation.
; Never change it once an installer has been distributed.
AppId={{133A384A-89A5-4168-8D75-45AE5E239F37}
AppName={#AppName}
AppVersion={#AppVersion}
AppVerName={#AppName} {#AppVersion}
AppPublisher={#AppPublisher}
AppContact={#AppContact}
#if AppURL != ""
AppPublisherURL={#AppURL}
AppSupportURL={#AppURL}
AppUpdatesURL={#AppURL}
#endif
AppCopyright={#AppCopyright}

; Installation for the current user (no administrator rights needed) or for all
; the users: the choice is offered when the installer starts. It can also be made
; on the command line with /CURRENTUSER or /ALLUSERS.
PrivilegesRequired=lowest
PrivilegesRequiredOverridesAllowed=dialog commandline
DefaultDirName={autopf}\{#AppName}
DefaultGroupName={#AppName}
DisableProgramGroupPage=yes
AllowNoIcons=yes
UsePreviousAppDir=yes

; FindFile.exe is an AnyCPU program: it is installed in the 64-bit folders on 64-bit Windows.
ArchitecturesInstallIn64BitMode=x64compatible
; Windows 7 SP1 is the oldest system on which the .NET Framework 4.7.2 can be installed.
MinVersion=6.1sp1

LicenseFile={#SolutionDir}\LICENSE.txt
SetupIconFile={#ProjectDir}\FindFile.ico
WizardStyle=modern
ShowLanguageDialog=auto

; The running program is closed before its files are replaced (updates)
CloseApplications=yes
RestartApplications=no

OutputDir=Output
OutputBaseFilename=FindFile-{#AppVersion}-setup
Compression=lzma2/max
SolidCompression=yes

UninstallDisplayName={#AppName}
UninstallDisplayIcon={app}\{#AppExeName}
VersionInfoVersion={#AppFullVersion}
VersionInfoProductVersion={#AppFullVersion}
VersionInfoProductName={#AppName}
VersionInfoDescription={#AppName} Setup
VersionInfoCopyright={#AppCopyright}

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"
Name: "french"; MessagesFile: "compiler:Languages\French.isl"

[CustomMessages]
english.TypeStandard=Standard installation
english.TypeFull=Full installation
english.TypeCustom=Custom installation
english.ComponentProgram=Program
english.ComponentSource=VB.NET source code (Visual Studio 2019/2022 solution)
english.SourceIcon=Source code
english.DotNetMissing=This program requires the Microsoft .NET Framework 4.7.2 or later, which is not installed on this computer.%n%nDo you want to open the download page of the .NET Framework now?%n%nSetup will then exit: run it again once the .NET Framework is installed.

french.TypeStandard=Installation standard
french.TypeFull=Installation complète
french.TypeCustom=Installation personnalisée
french.ComponentProgram=Programme
french.ComponentSource=Code source VB.NET (solution Visual Studio 2019/2022)
french.SourceIcon=Code source
french.DotNetMissing=Ce programme nécessite Microsoft .NET Framework 4.7.2 ou une version ultérieure, qui n'est pas installé sur cet ordinateur.%n%nVoulez-vous ouvrir maintenant la page de téléchargement du .NET Framework ?%n%nL'installation va ensuite se terminer : relancez-la une fois le .NET Framework installé.

[Types]
Name: "standard"; Description: "{cm:TypeStandard}"
Name: "full"; Description: "{cm:TypeFull}"
Name: "custom"; Description: "{cm:TypeCustom}"; Flags: iscustom

[Components]
Name: "program"; Description: "{cm:ComponentProgram}"; Types: standard full custom; Flags: fixed
Name: "source"; Description: "{cm:ComponentSource}"; Types: full

[Tasks]
; Checked by default. When the program is updated, Setup proposes instead the choice
; made at the previous installation (UsePreviousTasks, which is enabled by default).
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"

[Files]
; Program
Source: "{#ReleaseDir}\{#AppExeName}"; DestDir: "{app}"; Components: program; Flags: ignoreversion
Source: "{#ReleaseDir}\{#AppExeName}.config"; DestDir: "{app}"; Components: program; Flags: ignoreversion
; The MIT license asks for its text to be distributed with the program
Source: "{#SolutionDir}\LICENSE.txt"; DestDir: "{app}"; Components: program; Flags: ignoreversion
; Source code (optional), without the build outputs and the user specific files
Source: "{#SolutionDir}\FindFile.sln"; DestDir: "{app}\Source"; Components: source; Flags: ignoreversion
Source: "{#SolutionDir}\README.md"; DestDir: "{app}\Source"; Components: source; Flags: ignoreversion
Source: "{#SolutionDir}\LICENSE.txt"; DestDir: "{app}\Source"; Components: source; Flags: ignoreversion
Source: "{#SolutionDir}\.gitignore"; DestDir: "{app}\Source"; Components: source; Flags: ignoreversion
Source: "{#SolutionDir}\setup\FindFile.iss"; DestDir: "{app}\Source\setup"; Components: source; Flags: ignoreversion
Source: "{#SolutionDir}\setup\build.cmd"; DestDir: "{app}\Source\setup"; Components: source; Flags: ignoreversion
Source: "{#ProjectDir}\*"; DestDir: "{app}\Source\FindFile"; Excludes: "\bin\*,\obj\*,\.vs\*,*.user,*.suo"; Components: source; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{group}\{#AppName}"; Filename: "{app}\{#AppExeName}"; WorkingDir: "{app}"
Name: "{group}\{cm:SourceIcon}"; Filename: "{app}\Source"; Components: source
Name: "{group}\{cm:UninstallProgram,{#AppName}}"; Filename: "{uninstallexe}"
Name: "{autodesktop}\{#AppName}"; Filename: "{app}\{#AppExeName}"; WorkingDir: "{app}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#AppExeName}"; Description: "{cm:LaunchProgram,{#StringChange(AppName, '&', '&&')}}"; Flags: nowait postinstall skipifsilent

[Code]
const
  DotNetDownloadURL = 'https://dotnet.microsoft.com/download/dotnet-framework/net472';

// The program cannot start without the .NET Framework 4.7.2 (it is part of Windows 10
// version 1803 and later, and of Windows 11): this is checked before anything is installed.
function InitializeSetup(): Boolean;
var
  ErrorCode: Integer;
begin
  Result := IsDotNetInstalled(net472, 0);
  if not Result then
  begin
    // In a silent installation the question is not shown and the answer is No
    if SuppressibleMsgBox(CustomMessage('DotNetMissing'), mbError, MB_YESNO, IDNO) = IDYES then
      ShellExec('open', DotNetDownloadURL, '', '', SW_SHOWNORMAL, ewNoWait, ErrorCode);
  end;
end;
