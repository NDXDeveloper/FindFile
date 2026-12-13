; ------------------------------------------------------------------------------
;
;  Inno Setup script of FindFile, C# edition (C# port of TFindFile, by NdxDev)
;
;  Requires Inno Setup 6.3 or later (tested with Inno Setup 7.1).
;
;  How to build the installer:
;    - run build.cmd, which publishes the Release configuration of the project
;      then compiles this script, or
;    - publish the project yourself, from the folder of the solution:
;        dotnet publish FindFile\FindFile.csproj -c Release -r win-x64 --self-contained false
;      then open this file in Inno Setup and press Ctrl+F9.
;
;  The installer is written to setup\Output\FindFile-<version>-csharp-setup.exe.
;  Its version number is read from FindFile.exe (see Version in FindFile.csproj).
;
;  The .NET runtime is not part of the installer: Setup checks that the .NET 10
;  Desktop Runtime is installed, and offers to download it when it is missing
;  (see the [Code] section).
;
; ------------------------------------------------------------------------------

#define AppName      "FindFile"
#define AppPublisher "NdxDev"
#define AppContact   "ndxdev@gmail.com"
; Address of the project page (GitHub repository): leave empty until it exists
#define AppURL       ""
#define AppExeName   "FindFile.exe"

; Version of .NET the program needs, and address of the installer of its Desktop Runtime
; (the latest release of this version, on the Microsoft web site).
; Both can be given on the command line of the compiler: ISCC /DDotNetMajor=... /DDotNetDownloadURL=...
#ifndef DotNetMajor
  #define DotNetMajor 10
#endif
#ifndef DotNetDownloadURL
  #define DotNetDownloadURL "https://aka.ms/dotnet/" + Str(DotNetMajor) + ".0/windowsdesktop-runtime-win-x64.exe"
#endif

; Folders, relative to the folder of this script. PublishDir is where "dotnet publish"
; writes the program for the target framework of FindFile.csproj and the win-x64 runtime.
#define SolutionDir  ".."
#define ProjectDir   SolutionDir + "\FindFile"
#define PublishDir   ProjectDir + "\bin\Release\net10.0-windows\win-x64\publish"
#define AppExe       PublishDir + "\" + AppExeName

#if !FileExists(AppExe)
  #error FindFile.exe was not found: publish the project first (or run build.cmd)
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
; It is the same as in the other editions of FindFile: for Setup, all the editions are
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

; FindFile.exe is published for the 64-bit Windows (win-x64), which includes Windows on
; ARM since it runs the x64 programs.
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
; .NET 10 does not exist for the versions of Windows before Windows 10.
MinVersion=10.0

LicenseFile={#SolutionDir}\LICENSE.txt
SetupIconFile={#ProjectDir}\FindFile.ico
WizardStyle=modern
ShowLanguageDialog=auto

; The running program is closed before its files are replaced (updates)
CloseApplications=yes
RestartApplications=no

OutputDir=Output
OutputBaseFilename=FindFile-{#AppVersion}-csharp-setup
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
english.ComponentSource=C# source code (Visual Studio 2022/2026 solution, .NET {#DotNetMajor})
english.SourceIcon=Source code
english.DotNetMissing={#AppName} requires the Microsoft .NET {#DotNetMajor} Desktop Runtime (x64), which is not installed on this computer.%n%nDo you want to download it from the Microsoft web site now?
english.DotNetWaiting=Your web browser downloads the installer of the .NET {#DotNetMajor} Desktop Runtime.%n%nRun the downloaded file to install the runtime, then click OK to continue the installation of {#AppName}.%n%nIf the download did not start, use this address:%n%1
english.DotNetStillMissing=The .NET {#DotNetMajor} Desktop Runtime is still not installed.%n%nInstall it, then click OK to continue the installation of {#AppName}, or click Cancel to exit Setup.%n%nAddress of the download:%n%1

french.TypeStandard=Installation standard
french.TypeFull=Installation complète
french.TypeCustom=Installation personnalisée
french.ComponentProgram=Programme
french.ComponentSource=Code source C# (solution Visual Studio 2022/2026, .NET {#DotNetMajor})
french.SourceIcon=Code source
french.DotNetMissing={#AppName} nécessite Microsoft .NET {#DotNetMajor} Desktop Runtime (x64), qui n'est pas installé sur cet ordinateur.%n%nVoulez-vous le télécharger maintenant depuis le site de Microsoft ?
french.DotNetWaiting=Votre navigateur télécharge le programme d'installation de .NET {#DotNetMajor} Desktop Runtime.%n%nLancez le fichier téléchargé pour installer le runtime, puis cliquez sur OK pour poursuivre l'installation de {#AppName}.%n%nSi le téléchargement n'a pas démarré, utilisez cette adresse :%n%1
french.DotNetStillMissing=.NET {#DotNetMajor} Desktop Runtime n'est toujours pas installé.%n%nInstallez-le, puis cliquez sur OK pour poursuivre l'installation de {#AppName}, ou sur Annuler pour quitter l'installation.%n%nAdresse du téléchargement :%n%1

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
; When this edition is installed over another edition of FindFile (same AppId, same
; folder), the files that only the other editions have are removed: the configuration
; file of the .NET Framework edition, and, if the source code is installed, their source
; files. The source code of this edition takes their place.
Type: files; Name: "{app}\{#AppExeName}.config"
; - VB.NET editions
Type: files; Name: "{app}\Source\FindFile\*.vb"; Components: source
Type: files; Name: "{app}\Source\FindFile\FindFile.vbproj"; Components: source
Type: files; Name: "{app}\Source\FindFile\App.config"; Components: source
Type: files; Name: "{app}\Source\FindFile\FindFile\*.vb"; Components: source
Type: files; Name: "{app}\Source\FindFile\My Project\*"; Components: source
Type: dirifempty; Name: "{app}\Source\FindFile\My Project"; Components: source
; Build outputs of the VB.NET projects (their installers create these folders, empty)
Type: dirifempty; Name: "{app}\Source\FindFile\bin"; Components: source
Type: dirifempty; Name: "{app}\Source\FindFile\obj"; Components: source
; - Lazarus edition (its folder "findfile" is, for Windows, the folder "FindFile" of this project)
Type: files; Name: "{app}\Source\FindFileApp.lpi"; Components: source
Type: files; Name: "{app}\Source\FindFileApp.lpr"; Components: source
Type: files; Name: "{app}\Source\FindFileApp.ico"; Components: source
Type: files; Name: "{app}\Source\Main.pas"; Components: source
Type: files; Name: "{app}\Source\Main.lfm"; Components: source
Type: files; Name: "{app}\Source\progress.png"; Components: source
Type: files; Name: "{app}\Source\FindFile\FindFile.pas"; Components: source

[Files]
; Program: the executable which starts it, the program itself and what tells the .NET
; runtime how to load it
Source: "{#PublishDir}\{#AppExeName}"; DestDir: "{app}"; Components: program; Flags: ignoreversion
Source: "{#PublishDir}\FindFile.dll"; DestDir: "{app}"; Components: program; Flags: ignoreversion
Source: "{#PublishDir}\FindFile.runtimeconfig.json"; DestDir: "{app}"; Components: program; Flags: ignoreversion
Source: "{#PublishDir}\FindFile.deps.json"; DestDir: "{app}"; Components: program; Flags: ignoreversion
; The MIT license asks for its text to be distributed with the program
Source: "{#SolutionDir}\LICENSE.txt"; DestDir: "{app}"; Components: program; Flags: ignoreversion
; Source code (optional), without the build outputs and the user specific files
Source: "{#SolutionDir}\FindFile.sln"; DestDir: "{app}\Source"; Components: source; Flags: ignoreversion
Source: "{#SolutionDir}\README.md"; DestDir: "{app}\Source"; Components: source; Flags: ignoreversion
Source: "{#SolutionDir}\LICENSE.txt"; DestDir: "{app}\Source"; Components: source; Flags: ignoreversion
Source: "{#SolutionDir}\.gitignore"; DestDir: "{app}\Source"; Components: source; Flags: ignoreversion
Source: "{#SolutionDir}\setup\FindFile.iss"; DestDir: "{app}\Source\setup"; Components: source; Flags: ignoreversion
Source: "{#SolutionDir}\setup\build.cmd"; DestDir: "{app}\Source\setup"; Components: source; Flags: ignoreversion
Source: "{#ProjectDir}\*"; DestDir: "{app}\Source\FindFile"; Excludes: "\bin\*,\obj\*,\.vs\*,*.user,*.suo"; Components: source; Flags: ignoreversion recursesubdirs

[Icons]
Name: "{group}\{#AppName}"; Filename: "{app}\{#AppExeName}"; WorkingDir: "{app}"
Name: "{group}\{cm:SourceIcon}"; Filename: "{app}\Source"; Components: source
Name: "{group}\{cm:UninstallProgram,{#AppName}}"; Filename: "{uninstallexe}"
Name: "{autodesktop}\{#AppName}"; Filename: "{app}\{#AppExeName}"; WorkingDir: "{app}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#AppExeName}"; Description: "{cm:LaunchProgram,{#StringChange(AppName, '&', '&&')}}"; Flags: nowait postinstall skipifsilent

[Code]
const
  DotNetMajor = {#DotNetMajor};
  DotNetDownloadURL = '{#DotNetDownloadURL}';

// Tells whether a folder of .NET holds the Desktop Runtime of the wanted version. Each
// installed version of the runtime has its own folder, named after it; the versions which
// came before the final release (10.0.0-rc.1 for instance) do not count, FindFile.exe
// does not use them.
function HasDesktopRuntime(DotNetFolder: String): Boolean;
var
  FindRec: TFindRec;
begin
  Result := False;
  if DotNetFolder = '' then
    Exit;
  if FindFirst(AddBackslash(DotNetFolder) + 'shared\Microsoft.WindowsDesktop.App\' + IntToStr(DotNetMajor) + '.*', FindRec) then
  try
    repeat
      if ((FindRec.Attributes and FILE_ATTRIBUTE_DIRECTORY) <> 0) and (Pos('-', FindRec.Name) = 0) then
        Result := True;
    until Result or not FindNext(FindRec);
  finally
    FindClose(FindRec);
  end;
end;

// Looks for the runtime where FindFile.exe looks for it when it starts: the folder given by
// the DOTNET_ROOT environment variable, the folder registered by the installer of .NET for
// the x64 programs (in the 32-bit view of the registry), then the usual folder.
function DesktopRuntimeInstalled(): Boolean;
var
  Registered: String;
begin
  Registered := '';
  RegQueryStringValue(HKLM32, 'SOFTWARE\dotnet\Setup\InstalledVersions\x64', 'InstallLocation', Registered);
  Result := HasDesktopRuntime(GetEnv('DOTNET_ROOT')) or HasDesktopRuntime(Registered) or
            HasDesktopRuntime(ExpandConstant('{commonpf64}\dotnet'));
end;

// The program cannot start without the .NET Desktop Runtime: this is checked before
// anything is installed. When the runtime is missing, Setup offers to download its
// installer from the Microsoft web site, then waits until the user has installed it.
function InitializeSetup(): Boolean;
var
  ErrorCode: Integer;
  Text: String;
begin
  Result := DesktopRuntimeInstalled();
  if Result then
    Exit;
  // In a silent installation the question is not shown: the answer is No and Setup exits
  if SuppressibleMsgBox(CustomMessage('DotNetMissing'), mbConfirmation, MB_YESNO, IDNO) <> IDYES then
    Exit;
  ShellExec('open', DotNetDownloadURL, '', '', SW_SHOWNORMAL, ewNoWait, ErrorCode);
  Text := FmtMessage(CustomMessage('DotNetWaiting'), [DotNetDownloadURL]);
  repeat
    if MsgBox(Text, mbInformation, MB_OKCANCEL) <> IDOK then
      Exit;
    Result := DesktopRuntimeInstalled();
    Text := FmtMessage(CustomMessage('DotNetStillMissing'), [DotNetDownloadURL]);
  until Result;
end;
