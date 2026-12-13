# FindFile

FindFile is a file search tool for Windows, written in Free Pascal with Lazarus.

It is a port to Free Pascal of **TFindFile v4.12**, a Delphi component by
Kambiz R. Khojasteh, and of its demo program.

**FindFile is specific to Windows**: it relies on the Windows API and does not run on
other systems (see [Requirements](#requirements)).

## Features

- Search by name with wildcards, in one or several folders, with or without subfolders
- Search by content (ANSI, UTF-8 and UTF-16 files; case sensitive, whole word, excluded text)
- Criteria on dates (created, modified, accessed), size and file attributes
- Inclusion and exclusion filters on the full path
- Search in a background thread or in the thread of the window
- Results sortable by name, location, size and date, with the system icons of the files
- Export of the results to CSV or to the clipboard

## Requirements

Windows. The program is a single native executable (64-bit with the default settings of
the project): there is nothing else to install.

FindFile does not run on Linux or macOS, although Lazarus exists for these systems. It
calls the Windows API directly: the search engine reads the folders with `FindFirstFileW`
and `FindNextFileW` and uses `WNetGetUniversalNameW` for the network drives, and the main
window takes the icons of the files from the Windows shell (`SHGetFileInfoW`).

## Files

| File | Content |
| --- | --- |
| `FindFileApp.lpi`, `FindFileApp.lpr` | Lazarus project and program |
| `Main.pas`, `Main.lfm` | Main window |
| `findfile\FindFile.pas` | Search engine: the `TFindFile` component |
| `progress.png`, `FindFileApp.ico` | Frames of the progress animation, icon of the program |
| `setup\FindFile.iss`, `setup\build.cmd` | Script of the installer, and the command which builds the program then the installer |

The program is named `FindFileApp` in the source code because `FindFile` is the name of
the unit of the component; the executable is `FindFile.exe`.

## Using the search engine in your own project

The search engine is the `TFindFile` component, in the unit `findfile\FindFile.pas`. This
unit does not depend on the rest of the program, nor on the LCL: add it to your project
and create the component in code. To have it on the component palette of Lazarus, add the
unit to a package: its `Register` procedure puts the component on the System page.
Like the program, it is specific to Windows.

The strings of the properties and of the events are UTF-8 strings, as in any Lazarus
program.

```pascal
uses
  FindFile;

type
  TLister = class
    procedure FileMatch(Sender: TObject; const FileInfo: TFileDetails);
    procedure ListTodoFiles;
  end;

procedure TLister.FileMatch(Sender: TObject; const FileInfo: TFileDetails);
begin
  WriteLn(FileInfo.Location, FileInfo.Name);
end;

procedure TLister.ListTodoFiles;
var
  Finder: TFindFile;
begin
  Finder := TFindFile.Create(nil);
  try
    Finder.Criteria.Files.Location := 'C:\Projects';
    Finder.Criteria.Files.FileName := '*.pas;*.lpr';
    Finder.Criteria.Content.Phrase := 'TODO';
    Finder.OnFileMatch := @FileMatch;
    Finder.Execute;    // returns when the search is finished, unless Threaded is True
  finally
    Finder.Free;
  end;
end;
```

## Building

Open `FindFileApp.lpi` in Lazarus and build (Run > Build), or run `lazbuild FindFileApp.lpi`
in this folder. The executable is written to `bin\FindFile.exe`. The project has two build
modes: Release (the default one) and Debug.

The project was written with Lazarus 4.8 and Free Pascal 3.2.2. Besides the LCL, it uses
the package DateTimeCtrls, which is part of Lazarus.

To build the installer, install [Inno Setup](https://www.innosetup.com) 6.3 or later
and run `setup\build.cmd`. The installer is written to `setup\Output`.

## Acknowledgments

FindFile would not exist without **TFindFile**, the Delphi component written by
Kambiz R. Khojasteh: the search engine, its criteria and the layout of the main
window come from it. Many thanks to him for his work, and for kindly giving
his permission (December 2026) to release this port under the MIT license.

The unit `findfile\FindFile.pas` is a modified version of his Delphi unit: its header
lists what was changed.

## License

FindFile is released under the [MIT license](LICENSE.txt).

Copyright (c) 2026 NdxDev (<ndxdev@gmail.com>)
