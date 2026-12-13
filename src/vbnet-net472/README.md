# FindFile

FindFile is a file search tool for Windows, written in VB.NET (Windows Forms,
.NET Framework 4.7.2).

It is a port of **TFindFile v4.12**, a Delphi component by Kambiz R. Khojasteh,
and of its demo program.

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

Windows, with the .NET Framework 4.7.2 or later (it is part of Windows 10 version 1803
and later, and of Windows 11).

On 64-bit Windows, FindFile runs as a 64-bit process ("Prefer 32-bit" is turned off in the
project): a 32-bit process would be shown `C:\Windows\SysWOW64` in place of
`C:\Windows\System32`, and would list files which are not the real ones.

FindFile does not run on Linux or macOS. Besides Windows Forms, it calls the Windows API
directly: the search engine reads the folders with `FindFirstFile` and `FindNextFile`
and uses `WNetGetUniversalName` for the network drives, and the main window takes the
icons of the files from the Windows shell (`SHGetFileInfo`).

## Using the search engine in your own project

The search engine is the `FindFile` class, a component whose source files are in the
`FindFile\FindFile` folder. It does not depend on the rest of the program: add the
files of this folder to a VB.NET Windows Forms project to use it. It is a regular .NET
component, which can be created in code or dropped on a form in the Visual Studio designer.
Like the program, it is specific to Windows, because of the Windows API functions
that it calls.

```vb
Using finder As New FindFile()
    finder.Criteria.Files.Location = "C:\Projects"
    finder.Criteria.Files.FileName = "*.vb;*.cs"
    finder.Criteria.Content.Phrase = "TODO"
    AddHandler finder.FileMatch,
        Sub(sender, e) Console.WriteLine(e.FileInfo.Location & e.FileInfo.Name)
    finder.Execute()    ' returns when the search is finished, unless Threaded is True
End Using
```

## Building

Open `FindFile.sln` in Visual Studio 2019 or 2022 and build. The program has no
dependency other than the .NET Framework 4.7.2.

To build the installer, install [Inno Setup](https://www.innosetup.com) 6.3 or later
and run `setup\build.cmd`. The installer is written to `setup\Output`.

## Acknowledgments

FindFile would not exist without **TFindFile**, the Delphi component written by
Kambiz R. Khojasteh: the search engine, its criteria and the layout of the main
window were ported from it. Many thanks to him for his work, and for kindly giving
his permission (December 2026) to release this port under the MIT license.

## License

FindFile is released under the [MIT license](LICENSE.txt).

Copyright (c) 2026 NdxDev (<ndxdev@gmail.com>)
