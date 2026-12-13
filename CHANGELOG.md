🔝 Back to the [table of contents](TOC.md)

# 🕘 Changelog

**History of the versions of FindFile. The four editions carry the same version number.**

---

## 1.0 - December 2026

First public version.

### 🧩 Editions

- VB.NET edition for the .NET Framework 4.7.2 (Visual Studio 2019 and 2022)
- VB.NET edition for .NET 10 (Visual Studio 2026 recommended, 2022 possible; .NET 10 SDK)
- C# edition for .NET 10 (Visual Studio 2026 recommended, 2022 possible; .NET 10 SDK)
- Free Pascal edition (Lazarus 4.8, Free Pascal 3.2.2)
- An Inno Setup installer for each edition, in English and French

### 🔎 Search engine

Ported from the Delphi component TFindFile v4.12, with these changes:

- The content search was written again: it finds the phrases which overlap a partial
  match, and it ignores the case of all the letters in the three kinds of files it
  reads (ANSI, UTF-8 and UTF-16).
- In threaded mode, the event handlers can run in the thread of the window
  (`SynchronizingObject` in VB.NET and C#, `SynchronizeEvents` in Free Pascal).
- The dates of the files are converted with the daylight saving rules of their own
  time, as the Windows Explorer does.

### 🖥 Program

Ported from the demo program of the component, with these additions:

- The list is sorted on the real size and date of the files, with a sort arrow in the
  header of the sorted column
- System icons of the files in the list
- Export of the list to CSV and to the clipboard
- A **...** button which adds a folder to the locations with a folder dialog
- `F5` starts the search again

---

**Version**: 1.0 - December 2026  
**License**: MIT
