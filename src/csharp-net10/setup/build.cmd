@echo off
rem ----------------------------------------------------------------------------
rem  Publishes the Release configuration of FindFile (C#, .NET 10, 64-bit Windows),
rem  then builds the installer.
rem  Result: setup\Output\FindFile-<version>-csharp-setup.exe
rem
rem  Requires the .NET 10 SDK and Inno Setup 6.3+.
rem  Usage: build.cmd            publish the program, then build the installer
rem         build.cmd /nobuild   installer only (uses the files already published)
rem ----------------------------------------------------------------------------
setlocal EnableExtensions
set "SETUPDIR=%~dp0"
set "PROJECT=%SETUPDIR%..\FindFile\FindFile.csproj"

if /i "%~1"=="/nobuild" goto :installer

rem --- .NET SDK: PATH first, then the usual installation folder ---
set "DOTNET="
for %%i in (dotnet.exe) do if not "%%~$PATH:i"=="" set "DOTNET=%%~$PATH:i"
if not defined DOTNET if exist "%ProgramFiles%\dotnet\dotnet.exe" set "DOTNET=%ProgramFiles%\dotnet\dotnet.exe"
if not defined DOTNET (
  echo ERROR: the .NET SDK ^(dotnet.exe^) was not found. Get the .NET 10 SDK from https://dotnet.microsoft.com/download
  exit /b 1
)

rem The program is published without the .NET runtime, which the installer asks for
echo === Publishing %PROJECT% (Release, win-x64)
"%DOTNET%" publish "%PROJECT%" --nologo -v:minimal -c Release -r win-x64 --self-contained false
if errorlevel 1 (
  echo ERROR: the publication of the project failed.
  exit /b 1
)

:installer
rem --- Inno Setup compiler: PATH first, then the usual installation folders ---
set "ISCC="
for %%i in (ISCC.exe) do if not "%%~$PATH:i"=="" set "ISCC=%%~$PATH:i"
if not defined ISCC if exist "%ProgramFiles%\Inno Setup 7\ISCC.exe" set "ISCC=%ProgramFiles%\Inno Setup 7\ISCC.exe"
if not defined ISCC if exist "%ProgramFiles(x86)%\Inno Setup 7\ISCC.exe" set "ISCC=%ProgramFiles(x86)%\Inno Setup 7\ISCC.exe"
if not defined ISCC if exist "%ProgramFiles(x86)%\Inno Setup 6\ISCC.exe" set "ISCC=%ProgramFiles(x86)%\Inno Setup 6\ISCC.exe"
if not defined ISCC if exist "%ProgramFiles%\Inno Setup 6\ISCC.exe" set "ISCC=%ProgramFiles%\Inno Setup 6\ISCC.exe"
if not defined ISCC (
  echo ERROR: the Inno Setup compiler ^(ISCC.exe^) was not found. Get it from https://www.innosetup.com
  exit /b 1
)

echo === Compiling the installer
"%ISCC%" /Qp "%SETUPDIR%FindFile.iss"
if errorlevel 1 (
  echo ERROR: the compilation of the installer failed.
  exit /b 1
)

echo === Done: the installer is in %SETUPDIR%Output
endlocal
exit /b 0
