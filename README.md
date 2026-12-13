# 🔎 FindFile

![License](https://img.shields.io/badge/License-MIT-blue.svg)  
![Platform](https://img.shields.io/badge/Platform-Windows-0078D6.svg)  
![VB.NET](https://img.shields.io/badge/VB.NET-.NET%20Framework%204.7.2%20%7C%20.NET%2010-512BD4.svg)  
![C#](https://img.shields.io/badge/C%23-.NET%2010-239120.svg)  
![Free Pascal](https://img.shields.io/badge/Free%20Pascal-Lazarus-orange.svg)  
![Version](https://img.shields.io/badge/Version-1.0-green.svg)  
![Docs](https://img.shields.io/badge/Docs-English%20%7C%20Fran%C3%A7ais-lightgrey.svg)

**A file search tool for Windows, by name, content, date, size and attributes, with the search component behind it. One program, four editions: VB.NET for the .NET Framework 4.7.2, VB.NET and C# for .NET 10, and Free Pascal with Lazarus.**

🇬🇧 **English** · 🇫🇷 [Français](README.fr.md)

![FindFile main window](docs/images/findfile-main.png)

---

## 📖 Table of contents

- [📋 About](#-about)
- [✨ Features](#-features)
- [🧩 The four editions](#-the-four-editions)
- [🚀 Quick start](#-quick-start)
- [📁 Project structure](#-project-structure)
- [🔧 Using the search engine in your own project](#-using-the-search-engine-in-your-own-project)
- [📦 Installers](#-installers)
- [📚 Documentation](#-documentation)
- [❓ FAQ](#-faq)
- [📝 License](#-license)
- [👤 Author](#-author)
- [🙏 Acknowledgments](#-acknowledgments)

---

## 📋 About

**FindFile** looks for files on the drives of a Windows computer. It reads the folders
with the Windows API directly, which makes it fast, and it combines many criteria: name
masks, text inside the files, dates, size, attributes, and filters on the full path.

It is a port of **TFindFile v4.12**, a Delphi component written by Kambiz R. Khojasteh,
and of its demo program. This repository holds the port **four times**, as four
independent editions of the same program:

- 🟣 **VB.NET, .NET Framework 4.7.2**, for Visual Studio 2019 and 2022
- 🟣 **VB.NET, .NET 10**, for Visual Studio 2026 (recommended) or 2022, and the .NET 10 SDK
- 🟢 **C#, .NET 10**, for Visual Studio 2026 (recommended) or 2022, and the .NET 10 SDK
- 🟠 **Free Pascal, Lazarus**, a native program which needs no runtime

The four editions have the same window, the same criteria and the same search engine
design, and they give the same results. Each one also comes with the script of its
installer.

**FindFile is specific to Windows**: it relies on the Windows API and does not run on
other systems.

---

## ✨ Features

- 🔤 Search by **name** with wildcards, in one or several folders, with or without subfolders
- 📄 Search by **content**: ANSI, UTF-8 and UTF-16 files; case sensitive, whole word, excluded text
- 📅 Criteria on **dates** (created, modified, accessed), **size** and **file attributes**
- 🚦 **Inclusion and exclusion filters** on the full path
- 🧵 Search in a **background thread** or in the thread of the window
- 📊 Results **sortable** by name, location, size and date, with the system icons of the files
- 💾 **Export** of the results to CSV or to the clipboard
- 🧱 A **reusable search component** (`FindFile` class in VB.NET and C#, `TFindFile` in Pascal)

---

## 🧩 The four editions

| | 🟣 VB.NET, .NET Framework 4.7.2 | 🟣 VB.NET, .NET 10 | 🟢 C#, .NET 10 | 🟠 Free Pascal / Lazarus |
| --- | --- | --- | --- | --- |
| **Folder** | [`src/vbnet-net472`](src/vbnet-net472) | [`src/vbnet-net10`](src/vbnet-net10) | [`src/csharp-net10`](src/csharp-net10) | [`src/lazarus-fpc`](src/lazarus-fpc) |
| **Language** | VB.NET, Windows Forms | VB.NET, Windows Forms | C#, Windows Forms | Object Pascal, LCL |
| **Build with** | Visual Studio 2019 or 2022 | Visual Studio 2026 (recommended) or the .NET 10 SDK alone; Visual Studio 2022 [on two conditions](docs/EDITIONS.md#-visual-studio-2022-and-net-10) | Visual Studio 2026 (recommended) or the .NET 10 SDK alone; Visual Studio 2022 [on two conditions](docs/EDITIONS.md#-visual-studio-2022-and-net-10) | Lazarus 4.8 (Free Pascal 3.2.2) |
| **Needed to run it** | .NET Framework 4.7.2 or later: part of Windows 10 (1803 and later) and Windows 11 | .NET 10 Desktop Runtime (x64) | .NET 10 Desktop Runtime (x64) | Nothing: one native 64-bit executable |
| **Installer** | `FindFile-1.0-setup.exe` | `FindFile-1.0-net10-setup.exe`, which offers to download the runtime when it is missing | `FindFile-1.0-csharp-setup.exe`, which offers to download the runtime when it is missing | `FindFile-1.0-lazarus-setup.exe` |
| **Read more** | [README](src/vbnet-net472/README.md) | [README](src/vbnet-net10/README.md) | [README](src/csharp-net10/README.md) | [README](src/lazarus-fpc/README.md) |

The differences between the editions are described in [docs/EDITIONS.md](docs/EDITIONS.md).

---

## 🚀 Quick start

### Prerequisites

- Windows (64-bit)
- The tool of the edition you want to build: see the table above
- [Inno Setup](https://www.innosetup.com) 6.3 or later, only to build an installer

### Get the sources

```bat
git clone https://github.com/NDXDeveloper/FindFile.git
cd FindFile
```

### Build and run an edition

**VB.NET, .NET Framework 4.7.2**: open `src\vbnet-net472\FindFile.sln` in Visual Studio
2019 or 2022, then build and run (F5).

**VB.NET, .NET 10**: open `src\vbnet-net10\FindFile.sln` in Visual Studio 2026, which is
recommended, or use the .NET 10 SDK:

```bat
dotnet build src\vbnet-net10\FindFile.sln -c Release
```

**C#, .NET 10**: open `src\csharp-net10\FindFile.sln` in Visual Studio 2026, which is
recommended, or use the .NET 10 SDK:

```bat
dotnet build src\csharp-net10\FindFile.sln -c Release
```

Visual Studio 2022 can build the two .NET 10 editions too, provided it has the .NET SDK
10.0.1xx: the steps are in
[docs/EDITIONS.md](docs/EDITIONS.md#-visual-studio-2022-and-net-10).

**Free Pascal / Lazarus**: open `src\lazarus-fpc\FindFileApp.lpi` in Lazarus and choose
Run > Build, or use `lazbuild`:

```bat
cd src\lazarus-fpc
lazbuild FindFileApp.lpi
```

### Use the program

Type a file name with wildcards, a folder, and click **Find**. The other pages of the
window add criteria on dates, size, attributes and paths. The complete guide is in
[docs/USAGE.md](docs/USAGE.md).

---

## 📁 Project structure

```
FindFile/
├── README.md                  # This file
├── README.fr.md               # The same in French
├── TOC.md                     # Table of contents of the repository
├── CHANGELOG.md               # History of the versions
├── LICENSE                    # MIT license
├── docs/
│   ├── USAGE.md               # Using the program
│   ├── COMPONENT.md           # Using the search engine in your own project
│   ├── EDITIONS.md            # The four editions: differences, building, installers
│   └── images/                # Screenshots
└── src/
    ├── vbnet-net472/          # VB.NET edition for the .NET Framework 4.7.2
    │   ├── FindFile.sln
    │   ├── FindFile/          # Project: main window, and the component in FindFile/FindFile/
    │   └── setup/             # Inno Setup script and build command
    ├── vbnet-net10/           # VB.NET edition for .NET 10
    │   ├── FindFile.sln
    │   ├── FindFile/
    │   └── setup/
    ├── csharp-net10/          # C# edition for .NET 10
    │   ├── FindFile.sln
    │   ├── FindFile/
    │   └── setup/
    └── lazarus-fpc/           # Free Pascal edition
        ├── FindFileApp.lpi    # Lazarus project
        ├── Main.pas, Main.lfm # Main window
        ├── findfile/          # The component: FindFile.pas
        └── setup/
```

Each folder of `src` is complete on its own: it has its README, its copy of the license
and its `.gitignore`, and it builds without the others.

---

## 🔧 Using the search engine in your own project

The search engine does not depend on the window of the program. In VB.NET and in C# it
is the `FindFile` class (folder `FindFile\FindFile` of the three .NET editions); in Free
Pascal it is the `TFindFile` component (unit `findfile\FindFile.pas`).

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

```csharp
using (var finder = new FindFile())
{
    finder.Criteria.Files.Location = @"C:\Projects";
    finder.Criteria.Files.FileName = "*.vb;*.cs";
    finder.Criteria.Content.Phrase = "TODO";
    finder.FileMatch += (sender, e) => Console.WriteLine(e.FileInfo.Location + e.FileInfo.Name);
    finder.Execute();    // returns when the search is finished, unless Threaded is true
}
```

```pascal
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
```

Criteria, events, threading and the syntax of the masks are explained in
[docs/COMPONENT.md](docs/COMPONENT.md).

---

## 📦 Installers

Each edition has a `setup` folder with an [Inno Setup](https://www.innosetup.com) script
(`FindFile.iss`) and a command which builds the program, then its installer:

```bat
src\vbnet-net472\setup\build.cmd
src\vbnet-net10\setup\build.cmd
src\csharp-net10\setup\build.cmd
src\lazarus-fpc\setup\build.cmd
```

The installer is written to the `setup\Output` folder of the edition. The four
installers work the same way: French or English, installation for the current user or
for all users, optional desktop icon, optional copy of the source code.

They install **the same product**: installing an edition replaces the edition which is
already installed. More details in [docs/EDITIONS.md](docs/EDITIONS.md#-installers).

---

## 📚 Documentation

- 📑 [TOC.md](TOC.md): table of contents of the repository
- 📘 [docs/USAGE.md](docs/USAGE.md): using the program, page by page
- 🧱 [docs/COMPONENT.md](docs/COMPONENT.md): using the search engine in your own project
- 🧩 [docs/EDITIONS.md](docs/EDITIONS.md): the four editions, how to build them and their installers
- 🕘 [CHANGELOG.md](CHANGELOG.md): history of the versions
- 📄 The README of each edition: [VB.NET, .NET Framework 4.7.2](src/vbnet-net472/README.md), [VB.NET, .NET 10](src/vbnet-net10/README.md), [C#, .NET 10](src/csharp-net10/README.md), [Free Pascal / Lazarus](src/lazarus-fpc/README.md)

---

## ❓ FAQ

**Which edition should I choose?**  
To use the program, any of them: they do the same thing. The Lazarus edition needs
nothing else on the computer; the .NET Framework edition runs as it is on Windows 10
and 11; the two .NET 10 editions need the .NET 10 Desktop Runtime. To reuse the search
engine, take the edition written in the language of your project.

**Can I use Visual Studio 2022 for the .NET 10 editions?**  
Yes, but Visual Studio 2026 is recommended: it is the version in which Microsoft supports
.NET 10. Visual Studio 2022 must be in version 17.14 and needs a .NET SDK 10.0.1xx, not a
later one; it then builds the projects with a warning. The steps are in
[docs/EDITIONS.md](docs/EDITIONS.md#-visual-studio-2022-and-net-10).

**Why does FindFile run on Windows only?**  
The search engine reads the folders with `FindFirstFile` and `FindNextFile`, and the
window takes the icons of the files from the Windows shell. This is true for the
Lazarus edition too, although Lazarus exists for other systems.

**Why are the hidden and system files not found?**  
By default the search skips the files and the folders which have the Hidden or the
System attribute, as the original component does. On the **Size & Attributes** page,
set these two boxes to the "ignored" state to search them too.

**Can I use the search engine in a commercial program?**  
Yes. The MIT license allows it: keep the copyright notice and the license text with
the source files you reuse.

**Where is the program ready to install?**  
This repository contains the sources. Build the program or its installer as explained
above.

---

## 📝 License

FindFile is released under the **MIT license**: see [LICENSE](LICENSE).

Copyright (c) 2026 NdxDev

Each edition keeps a copy of the license (`LICENSE.txt`) in its folder, because its
installer delivers it with the program.

---

## 👤 Author

**NdxDev**

- 📧 Email: [ndxdev@gmail.com](mailto:ndxdev@gmail.com)
- 🐙 GitHub: [NDXDeveloper](https://github.com/NDXDeveloper)

---

## 🙏 Acknowledgments

FindFile would not exist without **TFindFile**, the Delphi component written by
Kambiz R. Khojasteh: the search engine, its criteria and the layout of the main
window were ported from it. Many thanks to him for his work, and for kindly giving
his permission (December 2026) to release this port under the MIT license.

---

<div align="center">

**🔎 Happy searching with FindFile! 🚀**

[![GitHub stars](https://img.shields.io/github/stars/NDXDeveloper/FindFile?style=social)](https://github.com/NDXDeveloper/FindFile)
[![GitHub followers](https://img.shields.io/github/followers/NDXDeveloper?style=social)](https://github.com/NDXDeveloper)

**[⬆ Back to top](#-findfile)**

*Last updated: December 2026*  
*FindFile version: 1.0*

</div>
