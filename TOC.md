# 📚 Table of contents - FindFile

**Everything this repository contains: the documentation, section by section, then the
source code of the four editions, file by file.**

---

## 📖 **[Documentation](README.md)**

### 1. [Presentation of the project](README.md)

- 1.1 [About](README.md#-about)
- 1.2 [Features](README.md#-features)
- 1.3 [The four editions](README.md#-the-four-editions)
- 1.4 [Quick start](README.md#-quick-start)
- 1.5 [Project structure](README.md#-project-structure)
- 1.6 [Using the search engine in your own project](README.md#-using-the-search-engine-in-your-own-project)
- 1.7 [Installers](README.md#-installers)
- 1.8 [FAQ](README.md#-faq)
- 1.9 [License](README.md#-license), [author](README.md#-author) and [acknowledgments](README.md#-acknowledgments)
- 🇫🇷 [The same presentation in French](README.fr.md)

### 2. [Using the program](docs/USAGE.md)

- 2.1 [A first search](docs/USAGE.md#-a-first-search)
- 2.2 [Name & Location](docs/USAGE.md#-name--location)
- 2.3 [Date & Time](docs/USAGE.md#-date--time)
- 2.4 [Size & Attributes](docs/USAGE.md#-size--attributes)
- 2.5 [Filters](docs/USAGE.md#-filters)
- 2.6 [Threaded Search](docs/USAGE.md#-threaded-search)
- 2.7 [The list of results](docs/USAGE.md#-the-list-of-results)
- 2.8 [Keyboard](docs/USAGE.md#-keyboard)

### 3. [Using the search engine in your own project](docs/COMPONENT.md)

- 3.1 [Adding the component to a project](docs/COMPONENT.md#-adding-the-component-to-a-project)
- 3.2 [A complete example](docs/COMPONENT.md#-a-complete-example)
- 3.3 [Criteria](docs/COMPONENT.md#-criteria)
- 3.4 [Masks and wildcards](docs/COMPONENT.md#-masks-and-wildcards)
- 3.5 [Events](docs/COMPONENT.md#-events)
- 3.6 [Searching in a thread](docs/COMPONENT.md#-searching-in-a-thread)
- 3.7 [Stopping and skipping](docs/COMPONENT.md#-stopping-and-skipping)
- 3.8 [Helper functions](docs/COMPONENT.md#-helper-functions)

### 4. [The four editions](docs/EDITIONS.md)

- 4.1 [What the editions share](docs/EDITIONS.md#-what-the-editions-share)
- 4.2 [Side by side](docs/EDITIONS.md#-side-by-side)
- 4.3 [VB.NET for the .NET Framework 4.7.2](docs/EDITIONS.md#-vbnet-for-the-net-framework-472)
- 4.4 [VB.NET for .NET 10](docs/EDITIONS.md#-vbnet-for-net-10)
- 4.5 [C# for .NET 10](docs/EDITIONS.md#-c-for-net-10)
- 4.6 [Free Pascal with Lazarus](docs/EDITIONS.md#-free-pascal-with-lazarus)
- 4.7 [Visual Studio 2022 and .NET 10](docs/EDITIONS.md#-visual-studio-2022-and-net-10)
- 4.8 [Installers](docs/EDITIONS.md#-installers)

### 5. [Changelog](CHANGELOG.md)

### 6. [License](LICENSE)

---

## 💻 **[Source code](src)**

### A. [VB.NET for the .NET Framework 4.7.2](src/vbnet-net472/README.md)

Folder [`src/vbnet-net472`](src/vbnet-net472)

- A.1 [`FindFile.sln`](src/vbnet-net472/FindFile.sln): solution for Visual Studio 2019 and 2022
- A.2 [`FindFile/`](src/vbnet-net472/FindFile): the project
    - [`FindFile.vbproj`](src/vbnet-net472/FindFile/FindFile.vbproj): project file
    - [`MainForm.vb`](src/vbnet-net472/FindFile/MainForm.vb): main window, with its designer file [`MainForm.Designer.vb`](src/vbnet-net472/FindFile/MainForm.Designer.vb) and its resources [`MainForm.resx`](src/vbnet-net472/FindFile/MainForm.resx)
    - [`My Project/`](src/vbnet-net472/FindFile/My%20Project): settings of the application and of the assembly
    - [`App.config`](src/vbnet-net472/FindFile/App.config), [`FindFile.ico`](src/vbnet-net472/FindFile/FindFile.ico): configuration and icon of the program
- A.3 [`FindFile/FindFile/`](src/vbnet-net472/FindFile/FindFile): the search engine
    - [`FindFile.vb`](src/vbnet-net472/FindFile/FindFile/FindFile.vb): the `FindFile` component
    - [`Criteria.vb`](src/vbnet-net472/FindFile/FindFile/Criteria.vb): the search criteria
    - [`ContentSearch.vb`](src/vbnet-net472/FindFile/FindFile/ContentSearch.vb): search of a text inside the files
    - [`Types.vb`](src/vbnet-net472/FindFile/FindFile/Types.vb): enumerations, event arguments, lists
    - [`Utils.vb`](src/vbnet-net472/FindFile/FindFile/Utils.vb): helper functions
    - [`NativeMethods.vb`](src/vbnet-net472/FindFile/FindFile/NativeMethods.vb): Windows API declarations
    - [`FindFile.bmp`](src/vbnet-net472/FindFile/FindFile/FindFile.bmp): icon of the component in the toolbox
- A.4 [`setup/`](src/vbnet-net472/setup): the installer
    - [`FindFile.iss`](src/vbnet-net472/setup/FindFile.iss): Inno Setup script
    - [`build.cmd`](src/vbnet-net472/setup/build.cmd): builds the program, then the installer
- A.5 [`README.md`](src/vbnet-net472/README.md), [`LICENSE.txt`](src/vbnet-net472/LICENSE.txt)

### B. [VB.NET for .NET 10](src/vbnet-net10/README.md)

Folder [`src/vbnet-net10`](src/vbnet-net10)

- B.1 [`FindFile.sln`](src/vbnet-net10/FindFile.sln): solution for Visual Studio 2026 (recommended) and 2022
- B.2 [`FindFile/`](src/vbnet-net10/FindFile): the project
    - [`FindFile.vbproj`](src/vbnet-net10/FindFile/FindFile.vbproj): project file
    - [`MainForm.vb`](src/vbnet-net10/FindFile/MainForm.vb): main window, with its designer file [`MainForm.Designer.vb`](src/vbnet-net10/FindFile/MainForm.Designer.vb) and its resources [`MainForm.resx`](src/vbnet-net10/FindFile/MainForm.resx)
    - [`ApplicationEvents.vb`](src/vbnet-net10/FindFile/ApplicationEvents.vb): settings applied when the program starts
    - [`SimpleStatusBar.vb`](src/vbnet-net10/FindFile/SimpleStatusBar.vb): status bar of the main window
    - [`My Project/`](src/vbnet-net10/FindFile/My%20Project): settings of the application
    - [`FindFile.ico`](src/vbnet-net10/FindFile/FindFile.ico): icon of the program
- B.3 [`FindFile/FindFile/`](src/vbnet-net10/FindFile/FindFile): the search engine
    - [`FindFile.vb`](src/vbnet-net10/FindFile/FindFile/FindFile.vb): the `FindFile` component
    - [`Criteria.vb`](src/vbnet-net10/FindFile/FindFile/Criteria.vb): the search criteria
    - [`ContentSearch.vb`](src/vbnet-net10/FindFile/FindFile/ContentSearch.vb): search of a text inside the files
    - [`Types.vb`](src/vbnet-net10/FindFile/FindFile/Types.vb): enumerations, event arguments, lists
    - [`Utils.vb`](src/vbnet-net10/FindFile/FindFile/Utils.vb): helper functions
    - [`NativeMethods.vb`](src/vbnet-net10/FindFile/FindFile/NativeMethods.vb): Windows API declarations
    - [`FindFile.bmp`](src/vbnet-net10/FindFile/FindFile/FindFile.bmp): icon of the component in the toolbox
- B.4 [`setup/`](src/vbnet-net10/setup): the installer
    - [`FindFile.iss`](src/vbnet-net10/setup/FindFile.iss): Inno Setup script, which checks that the .NET 10 Desktop Runtime is installed
    - [`build.cmd`](src/vbnet-net10/setup/build.cmd): publishes the program, then builds the installer
- B.5 [`README.md`](src/vbnet-net10/README.md), [`LICENSE.txt`](src/vbnet-net10/LICENSE.txt)

### C. [C# for .NET 10](src/csharp-net10/README.md)

Folder [`src/csharp-net10`](src/csharp-net10)

- C.1 [`FindFile.sln`](src/csharp-net10/FindFile.sln): solution for Visual Studio 2026 (recommended) and 2022
- C.2 [`FindFile/`](src/csharp-net10/FindFile): the project
    - [`FindFile.csproj`](src/csharp-net10/FindFile/FindFile.csproj): project file, with the settings applied when the program starts
    - [`Program.cs`](src/csharp-net10/FindFile/Program.cs): start of the program
    - [`MainForm.cs`](src/csharp-net10/FindFile/MainForm.cs): main window, with its designer file [`MainForm.Designer.cs`](src/csharp-net10/FindFile/MainForm.Designer.cs) and its resources [`MainForm.resx`](src/csharp-net10/FindFile/MainForm.resx)
    - [`SimpleStatusBar.cs`](src/csharp-net10/FindFile/SimpleStatusBar.cs): status bar of the main window
    - [`FindFile.ico`](src/csharp-net10/FindFile/FindFile.ico): icon of the program
- C.3 [`FindFile/FindFile/`](src/csharp-net10/FindFile/FindFile): the search engine
    - [`FindFile.cs`](src/csharp-net10/FindFile/FindFile/FindFile.cs): the `FindFile` component
    - [`Criteria.cs`](src/csharp-net10/FindFile/FindFile/Criteria.cs): the search criteria
    - [`ContentSearch.cs`](src/csharp-net10/FindFile/FindFile/ContentSearch.cs): search of a text inside the files
    - [`Types.cs`](src/csharp-net10/FindFile/FindFile/Types.cs): enumerations, event arguments, lists
    - [`Utils.cs`](src/csharp-net10/FindFile/FindFile/Utils.cs): helper functions
    - [`NativeMethods.cs`](src/csharp-net10/FindFile/FindFile/NativeMethods.cs): Windows API declarations
    - [`FindFile.bmp`](src/csharp-net10/FindFile/FindFile/FindFile.bmp): icon of the component in the toolbox
- C.4 [`setup/`](src/csharp-net10/setup): the installer
    - [`FindFile.iss`](src/csharp-net10/setup/FindFile.iss): Inno Setup script, which checks that the .NET 10 Desktop Runtime is installed
    - [`build.cmd`](src/csharp-net10/setup/build.cmd): publishes the program, then builds the installer
- C.5 [`README.md`](src/csharp-net10/README.md), [`LICENSE.txt`](src/csharp-net10/LICENSE.txt)

### D. [Free Pascal with Lazarus](src/lazarus-fpc/README.md)

Folder [`src/lazarus-fpc`](src/lazarus-fpc)

- D.1 [`FindFileApp.lpi`](src/lazarus-fpc/FindFileApp.lpi), [`FindFileApp.lpr`](src/lazarus-fpc/FindFileApp.lpr): Lazarus project and program
- D.2 [`Main.pas`](src/lazarus-fpc/Main.pas), [`Main.lfm`](src/lazarus-fpc/Main.lfm): main window
- D.3 [`findfile/FindFile.pas`](src/lazarus-fpc/findfile/FindFile.pas): the search engine, the `TFindFile` component
- D.4 [`progress.png`](src/lazarus-fpc/progress.png), [`FindFileApp.ico`](src/lazarus-fpc/FindFileApp.ico): frames of the progress animation, icon of the program
- D.5 [`setup/`](src/lazarus-fpc/setup): the installer
    - [`FindFile.iss`](src/lazarus-fpc/setup/FindFile.iss): Inno Setup script
    - [`build.cmd`](src/lazarus-fpc/setup/build.cmd): builds the program, then the installer
- D.6 [`README.md`](src/lazarus-fpc/README.md), [`LICENSE.txt`](src/lazarus-fpc/LICENSE.txt)

---

## ✅ Summary

- ✅ **4 editions** of the same program: VB.NET for the .NET Framework 4.7.2, VB.NET and C# for .NET 10, Free Pascal
- ✅ **1 search engine** in each edition, reusable in other projects
- ✅ **4 installers**, built from the scripts of the `setup` folders
- ✅ **Windows only**: the program relies on the Windows API

---

**Version**: 1.0 - December 2026  
**License**: MIT

**[⬅ Back to the README](README.md)**
