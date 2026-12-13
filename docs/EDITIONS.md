🔝 Back to the [table of contents](../TOC.md)

# 🧩 The four editions

**FindFile exists four times in this repository: the same program, written in three
languages. This page tells what the editions share, where they differ, how to build each
one and how their installers work.**

---

## 📖 Contents

- [🤝 What the editions share](#-what-the-editions-share)
- [📋 Side by side](#-side-by-side)
- [🟣 VB.NET for the .NET Framework 4.7.2](#-vbnet-for-the-net-framework-472)
- [🟣 VB.NET for .NET 10](#-vbnet-for-net-10)
- [🟢 C# for .NET 10](#-c-for-net-10)
- [🟠 Free Pascal with Lazarus](#-free-pascal-with-lazarus)
- [🧰 Visual Studio 2022 and .NET 10](#-visual-studio-2022-and-net-10)
- [📦 Installers](#-installers)

---

## 🤝 What the editions share

- The same window: same pages, same boxes at the same places, same texts (in English).
- The same criteria and the same search engine design, ported from the Delphi component
  TFindFile v4.12.
- The same results: the editions were checked against each other, and the lists they
  produce for the same search are identical.
- The same behaviour of the list: sort on every column, system icons, export to CSV and
  to the clipboard.
- An Inno Setup installer built from the same model.

Each edition is complete on its own in its folder of `src`: none of them needs the
files of another one.

---

## 📋 Side by side

| | 🟣 VB.NET, .NET Framework 4.7.2 | 🟣 VB.NET, .NET 10 | 🟢 C#, .NET 10 | 🟠 Free Pascal / Lazarus |
| --- | --- | --- | --- | --- |
| **Folder** | `src/vbnet-net472` | `src/vbnet-net10` | `src/csharp-net10` | `src/lazarus-fpc` |
| **Project** | `FindFile.sln`, classic project | `FindFile.sln`, SDK-style project | `FindFile.sln`, SDK-style project | `FindFileApp.lpi` |
| **Toolkit** | Windows Forms | Windows Forms | Windows Forms | LCL |
| **Search engine** | `FindFile` class | `FindFile` class | `FindFile` class | `TFindFile` component |
| **Executable** | `FindFile.exe`, managed | `FindFile.exe` and `FindFile.dll`, managed | `FindFile.exe` and `FindFile.dll`, managed | `FindFile.exe`, native |
| **Process** | 64-bit on 64-bit Windows | 64-bit | 64-bit | 64-bit |
| **Runtime** | .NET Framework 4.7.2 or later | .NET 10 Desktop Runtime (x64) | .NET 10 Desktop Runtime (x64) | None |
| **Windows** | Windows 7 SP1 and later | Windows 10 and later | Windows 10 and later | 64-bit Windows |
| **Installer** | `FindFile-1.0-setup.exe` | `FindFile-1.0-net10-setup.exe` | `FindFile-1.0-csharp-setup.exe` | `FindFile-1.0-lazarus-setup.exe` |

As an indication, on the development computer, the search of `*.dll` in
`C:\Windows\System32` (4,761 files in 1,296 folders) took about 1.1 s with the VB.NET
editions and 1.3 s with the Lazarus edition when the search runs in the thread of the
window, and about 1.75 s and 1.4 s when it runs in a background thread. The C# edition
runs on the same runtime as the VB.NET edition for .NET 10, and takes the same time.

---

## 🟣 VB.NET for the .NET Framework 4.7.2

**Folder**: [`src/vbnet-net472`](../src/vbnet-net472) · [README](../src/vbnet-net472/README.md)

- Opens in **Visual Studio 2019 or 2022**: the project uses the classic project format
  and no language feature newer than these versions.
- No dependency other than the .NET Framework 4.7.2, which is part of Windows 10
  (version 1803 and later) and of Windows 11.
- "Prefer 32-bit" is turned off: on 64-bit Windows the program must be a 64-bit process,
  otherwise Windows shows it `C:\Windows\SysWOW64` in place of `C:\Windows\System32`.

**Build**: open `FindFile.sln` and build, or from a Developer Command Prompt:

```bat
msbuild src\vbnet-net472\FindFile.sln /t:Rebuild /p:Configuration=Release
```

---

## 🟣 VB.NET for .NET 10

**Folder**: [`src/vbnet-net10`](../src/vbnet-net10) · [README](../src/vbnet-net10/README.md)

- **Visual Studio 2026 is recommended**; the **.NET 10 SDK** alone builds the edition too
  (`dotnet build`).
- Visual Studio 2022 can be used on two conditions: see
  [Visual Studio 2022 and .NET 10](#-visual-studio-2022-and-net-10).
- The program is published for 64-bit Windows without the runtime: the computer needs
  the .NET 10 Desktop Runtime, which the installer offers to download.
- What differs from the .NET Framework edition, on purpose:
  - the status bar is a small wrapper of the Windows status bar (`SimpleStatusBar.vb`),
    because the `StatusBar` control of the .NET Framework can no longer be used in
    .NET 10;
  - when the content of the files is searched, the files without a byte order mark are
    read with the ANSI code page of Windows, as in the .NET Framework edition (.NET 10
    would read them as UTF-8);
  - the program asks Windows to scale its window, so that it looks the same as the
    .NET Framework edition on a screen with a scaling above 100 %.

**Build**:

```bat
dotnet build src\vbnet-net10\FindFile.sln -c Release
```

---

## 🟢 C# for .NET 10

**Folder**: [`src/csharp-net10`](../src/csharp-net10) · [README](../src/csharp-net10/README.md)

- **Visual Studio 2026 is recommended**, or the **.NET 10 SDK** alone, as for the VB.NET
  edition for .NET 10.
- Visual Studio 2022 can be used on the same two conditions: see
  [Visual Studio 2022 and .NET 10](#-visual-studio-2022-and-net-10). The project asks for
  C# 13, the latest version of the language that Visual Studio 2022 knows.
- It is the VB.NET edition for .NET 10 translated to C#: the same window, the same
  component with the same names, the same runtime. For the user of the program, the two
  editions cannot be told apart.
- What differs for the developer:
  - the component belongs to the namespace `FindFileApp`, which its files declare (in
    VB.NET, the files take the root namespace of the project they are added to);
  - the helper functions are the static methods of the `FindFileUtils` class, which is
    a module in VB.NET: they are called with the name of the class, as in
    `FindFileUtils.FormatFileSize(size)`;
  - the settings applied when the program starts are in the project file and in
    `Program.cs`, where VB.NET has `ApplicationEvents.vb`;
  - the source files use the nullable annotations of C#.

**Build**:

```bat
dotnet build src\csharp-net10\FindFile.sln -c Release
```

---

## 🟠 Free Pascal with Lazarus

**Folder**: [`src/lazarus-fpc`](../src/lazarus-fpc) · [README](../src/lazarus-fpc/README.md)

- Written with **Lazarus 4.8 and Free Pascal 3.2.2**. Besides the LCL, it uses the
  package DateTimeCtrls, which is part of Lazarus.
- One native executable, 64-bit with the 64-bit Lazarus: nothing else to install.
- The search engine, `findfile\FindFile.pas`, is the Delphi unit of the original
  component, modified; its header lists what was changed. It does not use the LCL.
- What differs from the VB.NET editions in the window:
  - the size boxes show their number without a thousands separator;
  - the date and time boxes are the ones of Lazarus;
  - the underlined access keys of the labels are always shown.

**Build**: open `FindFileApp.lpi` in Lazarus and choose Run > Build, or:

```bat
cd src\lazarus-fpc
lazbuild FindFileApp.lpi
```

The project has two build modes, Release (the default one) and Debug. The executable is
written to `bin\FindFile.exe`.

---

## 🧰 Visual Studio 2022 and .NET 10

**Visual Studio 2026 is recommended for the two .NET 10 editions**: it is the version in
which Microsoft supports .NET 10. Their solutions are nevertheless written in the format of
Visual Studio 2022, and Visual Studio 2022 builds them when two conditions are met:

| Condition | Why |
| --- | --- |
| Visual Studio 2022 is in version 17.14 | The earlier versions cannot load any .NET 10 SDK |
| A .NET SDK **10.0.1xx** is installed, 10.0.115 for instance | It is the only band of the .NET 10 SDK which Visual Studio 2022 can use: the later ones (10.0.2xx and above) require Visual Studio 2026 |

### Installing the SDK

1. Open the [.NET 10 download page](https://dotnet.microsoft.com/download/dotnet/10.0).
2. Get the Windows x64 installer of the latest "SDK 10.0.1xx", and run it. It asks for
   administrator rights.
3. Check the result in a terminal: `dotnet --list-sdks` must list a version 10.0.1xx.
4. Start Visual Studio 2022 again, open `FindFile.sln` and build.

This SDK installs beside the other ones: Visual Studio 2026 and the `dotnet` command go on
using the latest SDK. Visual Studio 2022 uses it for its other .NET projects too.

### What Visual Studio 2022 says

| Message | Meaning |
| --- | --- |
| Error `NETSDK1209`, or `NETSDK1045` with MSBuild on the command line | No 10.0.1xx SDK is installed: Visual Studio 2022 falls back to the .NET 9 SDK, which cannot target .NET 10 |
| Warning `NETSDK1233`, "Targeting .NET 10.0 or higher in Visual Studio 2022 17.14 is not supported" | Expected with the SDK 10.0.1xx: the program builds and runs, but Microsoft does not support this combination |

This was checked with Visual Studio 2022 17.14 and the SDK 10.0.115: both editions build
with this single warning, and the programs they give behave like those built with Visual
Studio 2026.

---

## 📦 Installers

Each edition has a `setup` folder:

| File | Role |
| --- | --- |
| `setup\FindFile.iss` | Script of the installer, for [Inno Setup](https://www.innosetup.com) 6.3 or later |
| `setup\build.cmd` | Builds the program, then the installer. `build.cmd /nobuild` builds the installer only |

The installer is written to `setup\Output`.

### What the installers do

- They speak **English and French**.
- They install for the **current user**, without administrator rights, or for **all the
  users**: the choice is offered when they start.
- They propose a **desktop icon**, checked by default, and the **source code** of the
  edition as an optional component.
- They install the license with the program, and an uninstaller.
- The installers of the two .NET 10 editions check that the **.NET 10 Desktop Runtime**
  is installed; when it is missing, they offer to download it from the Microsoft web
  site, then wait until it is installed.
- The installer of the Lazarus edition requires a 64-bit Windows.

### One product, four editions

The four installers share the same product identifier: for Windows, they install the
same program. Installing an edition **replaces** the edition which is already installed,
in the same folder, and there is a single entry in the list of installed programs.

An installer removes the files of the edition it replaces when it knows them: the
installer of the C# edition removes those of the three other editions, the installer of
the Lazarus edition those of the two VB.NET editions, and the installer of the VB.NET
edition for .NET 10 those which only the .NET Framework edition has. In the other cases,
a few files of the replaced edition can stay in the installation folder: for instance,
the source files of the C# edition stay in the `Source` folder when another edition is
installed over it, both with their source code. These files are not used, and they are
removed when the program is uninstalled.

### Command line

The installers accept the standard switches of Inno Setup, among which:

| Switch | Effect |
| --- | --- |
| `/CURRENTUSER`, `/ALLUSERS` | Installs for the current user or for all the users, without asking |
| `/SILENT`, `/VERYSILENT` | Installs without questions, with or without the progress window |
| `/DIR="folder"` | Installation folder |
| `/TYPE=full` | Installs the source code too |
| `/MERGETASKS="!desktopicon"` | Does not create the desktop icon |
| `/LANG=english`, `/LANG=french` | Language of the installer |

---

🔝 Back to the [table of contents](../TOC.md) · ⏮ [Using the search engine in your own project](COMPONENT.md)
