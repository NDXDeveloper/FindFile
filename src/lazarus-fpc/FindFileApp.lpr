{------------------------------------------------------------------------------}
{                                                                              }
{  FindFile - file search tool for Windows, Free Pascal / Lazarus edition      }
{                                                                              }
{  Copyright (c) 2026 NdxDev (ndxdev@gmail.com)                                }
{  Released under the MIT license, see LICENSE.txt                             }
{                                                                              }
{  The program is named FindFileApp in the source code because FindFile is     }
{  the name of the unit of the search component; the executable is             }
{  FindFile.exe (see the project options).                                     }
{                                                                              }
{------------------------------------------------------------------------------}

program FindFileApp;

{$mode objfpc}{$H+}

uses
  Interfaces, // this includes the LCL widgetset
  Forms, datetimectrls, Main;

{$R *.res}

begin
  RequireDerivedFormResource := True;
  Application.Title := 'FindFile';
  Application.Scaled := True;
  Application.Initialize;
  Application.CreateForm(TMainForm, MainForm);
  Application.Run;
end.
