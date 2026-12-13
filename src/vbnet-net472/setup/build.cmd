@echo off
rem ----------------------------------------------------------------------------
rem  Builds the Release configuration of FindFile.sln, then the installer.
rem  Result: setup\Output\FindFile-<version>-setup.exe
rem
rem  Requires Visual Studio 2019 or 2022 (or the Build Tools) and Inno Setup 6.3+.
rem  Usage: build.cmd            build the program, then the installer
rem         build.cmd /nobuild   installer only (uses the existing bin\Release)
rem ----------------------------------------------------------------------------
setlocal EnableExtensions
set "SETUPDIR=%~dp0"
set "SOLUTION=%SETUPDIR%..\FindFile.sln"

if /i "%~1"=="/nobuild" goto :installer

rem --- MSBuild: found with vswhere, which is installed with Visual Studio 2017+ ---
set "VSWHERE=%ProgramFiles(x86)%\Microsoft Visual Studio\Installer\vswhere.exe"
if not exist "%VSWHERE%" set "VSWHERE=%ProgramFiles%\Microsoft Visual Studio\Installer\vswhere.exe"
set "MSBUILD="
if exist "%VSWHERE%" (
  for /f "usebackq delims=" %%i in (`"%VSWHERE%" -latest -products * -requires Microsoft.Component.MSBuild -find MSBuild\**\Bin\MSBuild.exe`) do (
    if not defined MSBUILD set "MSBUILD=%%i"
  )
)
if not defined MSBUILD (
  echo ERROR: MSBuild was not found. Install Visual Studio 2019/2022 or the Build Tools.
  exit /b 1
)

echo === Building %SOLUTION% (Release)
"%MSBUILD%" "%SOLUTION%" /nologo /v:minimal /t:Rebuild /p:Configuration=Release "/p:Platform=Any CPU"
if errorlevel 1 (
  echo ERROR: the build of the solution failed.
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
