@echo off
rem ----------------------------------------------------------------------------
rem  Builds the Release mode of FindFileApp.lpi with lazbuild, then the installer.
rem  Result: setup\Output\FindFile-<version>-lazarus-setup.exe
rem
rem  Requires Lazarus (64-bit) and Inno Setup 6.3+.
rem  Usage: build.cmd            build the program, then the installer
rem         build.cmd /nobuild   installer only (uses the existing bin\FindFile.exe)
rem ----------------------------------------------------------------------------
setlocal EnableExtensions
set "SETUPDIR=%~dp0"
set "PROJECT=%SETUPDIR%..\FindFileApp.lpi"

if /i "%~1"=="/nobuild" goto :installer

rem --- lazbuild: PATH first, then the usual installation folders of Lazarus ---
set "LAZBUILD="
for %%i in (lazbuild.exe) do if not "%%~$PATH:i"=="" set "LAZBUILD=%%~$PATH:i"
if not defined LAZBUILD if exist "%SystemDrive%\lazarus\lazbuild.exe" set "LAZBUILD=%SystemDrive%\lazarus\lazbuild.exe"
if not defined LAZBUILD if exist "%ProgramFiles%\Lazarus\lazbuild.exe" set "LAZBUILD=%ProgramFiles%\Lazarus\lazbuild.exe"
if not defined LAZBUILD (
  echo ERROR: lazbuild.exe was not found. Install Lazarus, or add its folder to the PATH.
  exit /b 1
)

rem Everything is compiled again: lazbuild does not always see that a form (.lfm) changed
echo === Building %PROJECT% (Release)
"%LAZBUILD%" --quiet --build-mode=Release --build-all "%PROJECT%"
if errorlevel 1 (
  echo ERROR: the build of the project failed.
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
