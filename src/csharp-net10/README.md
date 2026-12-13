# FindFile

FindFile is a file search tool for Windows, written in C# (Windows Forms, .NET 10).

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

Windows, with the [.NET 10 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/10.0).
The installer of FindFile checks that it is installed, and offers to download it when it
is missing.

FindFile does not run on Linux or macOS, although .NET 10 exists for these systems. Besides
Windows Forms, it calls the Windows API directly: the search engine reads the folders with
`FindFirstFile` and `FindNextFile` and uses `WNetGetUniversalName` for the network drives,
and the main window takes the icons of the files from the Windows shell (`SHGetFileInfo`).

## Using the search engine in your own project

The search engine is the `FindFile` class, a component whose source files are in the
`FindFile\FindFile` folder. It does not depend on the rest of the program: add the
files of this folder to a C# Windows Forms project to use it. It is a regular .NET
component, which can be created in code or dropped on a form in the Visual Studio designer.
Like the program, it is specific to Windows, because of the Windows API functions
that it calls.

```csharp
using FindFileApp;

using (var finder = new FindFile())
{
    finder.Criteria.Files.Location = @"C:\Projects";
    finder.Criteria.Files.FileName = "*.vb;*.cs";
    finder.Criteria.Content.Phrase = "TODO";
    finder.FileMatch += (sender, e) => Console.WriteLine(e.FileInfo.Location + e.FileInfo.Name);
    finder.Execute();    // returns when the search is finished, unless Threaded is true
}
```

The files of the component declare the namespace `FindFileApp`. Each of them names the
namespaces it uses and turns the nullable annotations on for itself, so that they compile
whatever the settings of the project they are added to.

## Building

**Visual Studio 2026 is recommended**: it is the version in which Microsoft supports .NET 10.
Open `FindFile.sln` and build. Without Visual Studio, run `dotnet build -c Release` in this
folder with the .NET 10 SDK.

To build the installer, install [Inno Setup](https://www.innosetup.com) 6.3 or later
and run `setup\build.cmd`. The installer is written to `setup\Output`.

### With Visual Studio 2022

The solution is written in the format of Visual Studio 2022, so that it opens there too.
Two conditions must be met:

- Visual Studio 2022 is in version 17.14;
- a .NET SDK **10.0.1xx** is installed, 10.0.115 for instance. Visual Studio 2022 cannot use
  the later SDKs of .NET 10 (10.0.2xx and above), which require Visual Studio 2026: without
  a 10.0.1xx SDK, its build stops with the error NETSDK1209.

To install this SDK, get the Windows x64 installer of the latest "SDK 10.0.1xx" from the
[.NET 10 download page](https://dotnet.microsoft.com/download/dotnet/10.0) and run it; the
command `dotnet --list-sdks` must then list a version 10.0.1xx. It installs beside the other
SDKs: Visual Studio 2026 and the `dotnet` command go on using the latest one.

Visual Studio 2022 then builds the project with the warning NETSDK1233, "Targeting .NET 10.0
or higher in Visual Studio 2022 17.14 is not supported": the program builds and runs, but
Microsoft does not support this combination. This was checked with Visual Studio 2022
17.14 and the SDK 10.0.115.

## Acknowledgments

FindFile would not exist without **TFindFile**, the Delphi component written by
Kambiz R. Khojasteh: the search engine, its criteria and the layout of the main
window were ported from it. Many thanks to him for his work, and for kindly giving
his permission (December 2026) to release this port under the MIT license.

## License

FindFile is released under the [MIT license](LICENSE.txt).

Copyright (c) 2026 NdxDev (<ndxdev@gmail.com>)
