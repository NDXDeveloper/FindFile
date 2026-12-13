; ------------------------------------------------------------------------------
;
;  Inno Setup script of FindFile, Lazarus edition (Free Pascal port of TFindFile, by NdxDev)
;
;  Requires Inno Setup 6.3 or later (tested with Inno Setup 7.1).
;
;  How to build the installer:
;    - run build.cmd, which builds the Release mode of the project with lazbuild
;      then compiles this script, or
;    - build the project in Lazarus (build mode Release, Run > Build), then open
;      this file in Inno Setup and press Ctrl+F9.
;
;  The installer is written to setup\Output\FindFile-<version>-lazarus-setup.exe.
;  Its version number is read from FindFile.exe (see Project > Project Options >
;  Version Info in Lazarus).
;
;  The program is a single native executable: it needs nothing else to run, and
;  Setup has nothing to check or to download before it installs it.
;
; ------------------------------------------------------------------------------

#define AppName      "FindFile"
#define AppPublisher "NdxDev"
#define AppContact   "ndxdev@gmail.com"
; Address of the project page (GitHub repository): leave empty until it exists
#define AppURL       ""
#define AppExeName   "FindFile.exe"

; Folders, relative to the folder of this script
#define ProjectDir   ".."
#define AppExe       ProjectDir + "\bin\" + AppExeName

#if !FileExists(AppExe)
  #error FindFile.exe was not found: build the project first (or run build.cmd)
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
; It is the same as in the VB.NET editions of FindFile: for Setup, all the editions are
; the same program, and installing one of them replaces the other (see [InstallDelete]).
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

; FindFile.exe is a 64-bit program when it is built with the 64-bit Lazarus, as build.cmd
; expects: it needs a 64-bit Windows, which includes Windows on ARM since it runs the x64
; programs. (Remove these two lines to distribute a program built with the 32-bit Lazarus.)
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible

LicenseFile={#ProjectDir}\LICENSE.txt
SetupIconFile={#ProjectDir}\FindFileApp.ico
WizardStyle=modern
ShowLanguageDialog=auto

; The running program is closed before its files are replaced (updates)
CloseApplications=yes
RestartApplications=no

OutputDir=Output
OutputBaseFilename=FindFile-{#AppVersion}-lazarus-setup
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
english.ComponentSource=Free Pascal source code (Lazarus project)
english.SourceIcon=Source code

french.TypeStandard=Installation standard
french.TypeFull=Installation complète
french.TypeCustom=Installation personnalisée
french.ComponentProgram=Programme
french.ComponentSource=Code source Free Pascal (projet Lazarus)
french.SourceIcon=Code source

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

[InstallDelete]
; When this edition is installed over a VB.NET edition of FindFile (same AppId, same
; folder), the files that only the other editions have are removed: the files which go
; with their FindFile.exe, and, if the source code is installed, their source files.
; The source code of this edition takes their place: its folder "findfile" is, for
; Windows, the folder "FindFile" of the VB.NET project.
Type: files; Name: "{app}\{#AppExeName}.config"
Type: files; Name: "{app}\FindFile.dll"
Type: files; Name: "{app}\FindFile.runtimeconfig.json"
Type: files; Name: "{app}\FindFile.deps.json"
Type: files; Name: "{app}\Source\FindFile.sln"; Components: source
Type: files; Name: "{app}\Source\FindFile\*.vb"; Components: source
Type: files; Name: "{app}\Source\FindFile\FindFile.vbproj"; Components: source
Type: files; Name: "{app}\Source\FindFile\MainForm.resx"; Components: source
Type: files; Name: "{app}\Source\FindFile\App.config"; Components: source
Type: files; Name: "{app}\Source\FindFile\FindFile.ico"; Components: source
Type: files; Name: "{app}\Source\FindFile\FindFile\*.vb"; Components: source
Type: files; Name: "{app}\Source\FindFile\FindFile\FindFile.bmp"; Components: source
Type: dirifempty; Name: "{app}\Source\FindFile\FindFile"; Components: source
Type: files; Name: "{app}\Source\FindFile\My Project\*"; Components: source
Type: dirifempty; Name: "{app}\Source\FindFile\My Project"; Components: source
; Build outputs of the VB.NET project (their installers create these folders, empty)
Type: filesandordirs; Name: "{app}\Source\FindFile\bin"; Components: source
Type: filesandordirs; Name: "{app}\Source\FindFile\obj"; Components: source
Type: dirifempty; Name: "{app}\Source\FindFile"; Components: source

[Files]
; Program
Source: "{#AppExe}"; DestDir: "{app}"; Components: program; Flags: ignoreversion
; The MIT license asks for its text to be distributed with the program
Source: "{#ProjectDir}\LICENSE.txt"; DestDir: "{app}"; Components: program; Flags: ignoreversion
; Source code (optional). The files are named one by one, because the folder of the project
; also holds what Lazarus writes when it builds: a source file which is added to the project
; must be added here.
Source: "{#ProjectDir}\FindFileApp.lpi"; DestDir: "{app}\Source"; Components: source; Flags: ignoreversion
Source: "{#ProjectDir}\FindFileApp.lpr"; DestDir: "{app}\Source"; Components: source; Flags: ignoreversion
Source: "{#ProjectDir}\FindFileApp.ico"; DestDir: "{app}\Source"; Components: source; Flags: ignoreversion
Source: "{#ProjectDir}\Main.pas"; DestDir: "{app}\Source"; Components: source; Flags: ignoreversion
Source: "{#ProjectDir}\Main.lfm"; DestDir: "{app}\Source"; Components: source; Flags: ignoreversion
Source: "{#ProjectDir}\progress.png"; DestDir: "{app}\Source"; Components: source; Flags: ignoreversion
Source: "{#ProjectDir}\findfile\FindFile.pas"; DestDir: "{app}\Source\findfile"; Components: source; Flags: ignoreversion
Source: "{#ProjectDir}\README.md"; DestDir: "{app}\Source"; Components: source; Flags: ignoreversion
Source: "{#ProjectDir}\LICENSE.txt"; DestDir: "{app}\Source"; Components: source; Flags: ignoreversion
Source: "{#ProjectDir}\.gitignore"; DestDir: "{app}\Source"; Components: source; Flags: ignoreversion
Source: "{#ProjectDir}\setup\FindFile.iss"; DestDir: "{app}\Source\setup"; Components: source; Flags: ignoreversion
Source: "{#ProjectDir}\setup\build.cmd"; DestDir: "{app}\Source\setup"; Components: source; Flags: ignoreversion

[Icons]
Name: "{group}\{#AppName}"; Filename: "{app}\{#AppExeName}"; WorkingDir: "{app}"
Name: "{group}\{cm:SourceIcon}"; Filename: "{app}\Source"; Components: source
Name: "{group}\{cm:UninstallProgram,{#AppName}}"; Filename: "{uninstallexe}"
Name: "{autodesktop}\{#AppName}"; Filename: "{app}\{#AppExeName}"; WorkingDir: "{app}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#AppExeName}"; Description: "{cm:LaunchProgram,{#StringChange(AppName, '&', '&&')}}"; Flags: nowait postinstall skipifsilent
