🔝 Back to the [table of contents](../TOC.md)

# 🧱 Using the search engine in your own project

**The search engine of FindFile is a component which does not depend on the window of the
program: the `FindFile` class in VB.NET and in C#, the `TFindFile` component in Free
Pascal. This page explains how to add it to a project and how to use its criteria and its
events.**

---

## 📖 Contents

- [📦 Adding the component to a project](#-adding-the-component-to-a-project)
- [🚀 A complete example](#-a-complete-example)
- [🎯 Criteria](#-criteria)
- [🔤 Masks and wildcards](#-masks-and-wildcards)
- [🔔 Events](#-events)
- [🧵 Searching in a thread](#-searching-in-a-thread)
- [⏹ Stopping and skipping](#-stopping-and-skipping)
- [🛠 Helper functions](#-helper-functions)

---

## 📦 Adding the component to a project

| | VB.NET | C# | Free Pascal |
| --- | --- | --- | --- |
| **Source** | The files of `FindFile\FindFile` in [`src/vbnet-net472`](../src/vbnet-net472) or [`src/vbnet-net10`](../src/vbnet-net10) | The files of `FindFile\FindFile` in [`src/csharp-net10`](../src/csharp-net10) | The unit `findfile\FindFile.pas` in [`src/lazarus-fpc`](../src/lazarus-fpc) |
| **Type** | `FindFile`, a regular .NET component | `FindFile`, a regular .NET component | `TFindFile`, a `TComponent` |
| **How** | Add the files of the folder to a Windows Forms project | Add the files of the folder to a Windows Forms project, and write `using FindFileApp;` where you use them | Add the unit to the project (`uses FindFile`) |
| **Designer** | Can be dropped on a form in Visual Studio | Can be dropped on a form in Visual Studio | Add the unit to a package: its `Register` procedure puts the component on the System page of the palette |
| **Depends on** | Windows Forms and the Windows API | Windows Forms and the Windows API | The Windows API only: the unit does not use the LCL |
| **Strings** | .NET strings | .NET strings | UTF-8 strings, as everywhere in Lazarus |

Take the VB.NET files from the edition which targets the same .NET as your project. The
C# files are written for .NET 10; they compile whatever the nullable and implicit usings
settings of your project. The component is specific to Windows in the three languages,
because of the Windows API functions it calls.

The VB.NET and the C# components have the same classes, properties, methods and events,
under the same names: what this page says about VB.NET holds for C#, with the syntax of
C#.

---

## 🚀 A complete example

### VB.NET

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

### C#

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

### Free Pascal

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

`Location` always ends with a backslash: `Location` followed by `Name` is the full path
of the file.

---

## 🎯 Criteria

The `Criteria` property groups five sets of conditions. A file is reported when it
satisfies all of them. Each set has a `Clear` method which puts it back to its default
values.

### `Criteria.Files`: where to search and which names

| Property | Default | Meaning |
| --- | --- | --- |
| `FileName` | empty | File masks separated by semicolons. Empty means `*.*` |
| `Location` | empty | Folders to search, separated by semicolons |
| `Paths` | empty list | Complete search paths, one per item: folder and mask together, such as `C:\Projects\*.pas`. They are added to what `FileName` and `Location` give |
| `Subfolders` | `True` | Searches the subfolders too |
| `MinLevel` | `0` | First folder level whose files are examined. `0` means from the start |
| `MaxLevel` | `0` | Last folder level which is searched. `0` means no limit |
| `Filters` | empty list | Masks applied to the full path of each file: see [Masks and wildcards](#-masks-and-wildcards) |

The folder given in `Location` is level 1, its subfolders are level 2, and so on. With
`MinLevel = 2`, the files of the folder itself are left out; with `MaxLevel = 2`, the
search does not go deeper than its direct subfolders.

A folder of `Location`, or an item of `Paths`, can carry its own rule in front of it:

| Written as | Effect |
| --- | --- |
| `>C:\Data` | `Subfolders` is true for this folder |
| `<C:\Data` | `Subfolders` is false for this folder |
| `2>C:\Data` | `MinLevel` 0 and `MaxLevel` 2 for this folder |
| `2-3>C:\Data` | `MinLevel` 2 and `MaxLevel` 3 for this folder |

### `Criteria.Content`: text inside the files

| Property | Default | Meaning |
| --- | --- | --- |
| `Phrase` | empty | Text to find in the files. Empty means that the content is not examined |
| `Options` | none | A combination of the three options below |

| Option | VB.NET and C# | Free Pascal |
| --- | --- | --- |
| Upper and lower case letters are different | `ContentSearchOptions.CaseSensitive` | `csoCaseSensitive` |
| The text must be a whole word | `ContentSearchOptions.WholeWord` | `csoWholeWord` |
| Accepts the files which do **not** contain the text | `ContentSearchOptions.Negate` | `csoNegate` |

The files are read as ANSI, UTF-8 or UTF-16 text.

### `Criteria.Attributes`: file attributes

One property per attribute: `ReadOnly`, `Hidden`, `System`, `Directory`, `Archive`,
`Device`, `Normal`, `Temporary`, `SparseFile`, `ReparsePoint`, `Compressed`, `Offline`,
`NotContentIndexed`, `Encrypted` and `Virtual`. Each one takes one of these values:

| VB.NET and C# | Free Pascal | The file |
| --- | --- | --- |
| `FileAttributeStatus.Ignore` | `fsIgnore` | May have the attribute or not |
| `FileAttributeStatus.Set` | `fsSet` | Must have the attribute |
| `FileAttributeStatus.Unset` | `fsUnset` | Must not have the attribute |
| `FileAttributeStatus.AnySet` | `fsAnySet` | Must have at least one of the attributes flagged this way |
| `FileAttributeStatus.AnyUnset` | `fsAnyUnset` | Must lack at least one of the attributes flagged this way |

By default `Hidden`, `System` and `Directory` are `Unset` and all the others are
`Ignore`: the search reports files only, and leaves out what is hidden or belongs to the
system. A subfolder is not searched when it has one of the attributes Hidden, System,
Device, Temporary, Offline, Encrypted or Virtual and this attribute is `Unset`.

To report the folders as well, set `Directory` to `Ignore`; to report only folders, set
it to `Set`.

### `Criteria.TimeStamp`: dates

`CreatedBefore`, `CreatedAfter`, `ModifiedBefore`, `ModifiedAfter`, `AccessedBefore` and
`AccessedAfter`. The limits are inclusive, and a limit which is not set is ignored: its
value is `Date.MinValue` in VB.NET, `DateTime.MinValue` in C# and `0` in Free Pascal.

| The limit holds | It is compared with |
| --- | --- |
| A date without time | The day of the file |
| A time without date | The time of the day of the file, whatever the day |
| A date and a time | The exact date and time of the file |

A time without date is written `Date.MinValue + New TimeSpan(18, 30, 0)` in VB.NET,
`DateTime.MinValue + new TimeSpan(18, 30, 0)` in C# and `EncodeTime(18, 30, 0, 0)` in
Free Pascal.

### `Criteria.Size`: size

`Min` and `Max`, in bytes. `0` means no limit.

---

## 🔤 Masks and wildcards

The same rules apply to the file masks of `FileName` and `Paths` and to the masks of
`Filters`.

| Wildcard | Meaning |
| --- | --- |
| `*` | Any run of characters, even empty |
| `?` | Exactly one character |

The comparison ignores the case of the letters.

**Filters** are compared with the full path of the file, folder and name. A file which
has no extension is compared as if its name ended with a dot. The items of the list are
examined in order, and the first one which matches decides:

| The item | A file which matches it is |
| --- | --- |
| Begins with `>` | Accepted |
| Begins with `<`, or has no sign | Rejected |

A file which matches no item is accepted.

```vb
finder.Criteria.Files.Filters.Add(">*\vendor\keep\*")   ' kept, although it is under vendor
finder.Criteria.Files.Filters.Add("*\vendor\*")          ' left out
finder.Criteria.Files.Filters.Add("*.tmp")               ' left out
```

```csharp
finder.Criteria.Files.Filters.Add(@">*\vendor\keep\*");   // kept, although it is under vendor
finder.Criteria.Files.Filters.Add(@"*\vendor\*");          // left out
finder.Criteria.Files.Filters.Add("*.tmp");                // left out
```

---

## 🔔 Events

| VB.NET and C# | Free Pascal | Raised |
| --- | --- | --- |
| `SearchBegin` | `OnSearchBegin` | When the search is about to begin |
| `FolderChange` | `OnFolderChange` | Each time the search enters a folder |
| `FileMatch` | `OnFileMatch` | For each file which satisfies the criteria |
| `SearchFinish` | `OnSearchFinish` | When the search is over, completed or cancelled |

`FileMatch` gives the details of the file (`e.FileInfo` in VB.NET and C#, the `FileInfo`
parameter in Free Pascal):

| Member | Content |
| --- | --- |
| `Location` | Folder of the file, with its final backslash |
| `Name` | Name of the file |
| `Attributes` | Attributes of the file |
| `Size` | Size in bytes |
| `CreatedTime`, `ModifiedTime`, `AccessedTime` | Dates of the file, in local time |

`FolderChange` gives the folder which is about to be searched, and lets the handler skip
it: see [Stopping and skipping](#-stopping-and-skipping).

---

## 🧵 Searching in a thread

`Execute` runs the search in the calling thread by default, and returns when it is
finished. With `Threaded` set to true, `Execute` starts a thread and returns at once;
the `SearchFinish` event tells when the search is over. `ThreadPriority` sets the
priority of this thread.

What matters then is the thread in which the handlers of `FileMatch` and `FolderChange`
run:

| | VB.NET and C# | Free Pascal |
| --- | --- | --- |
| **Property** | `SynchronizingObject` | `SynchronizeEvents` |
| **Default** | `Nothing` (`null` in C#) | `True` |
| **Handlers run in the thread of the window when** | It is set, usually to the form | It is `True` |
| **Otherwise** | They run in the search thread and must be thread safe | They run in the search thread and must be thread safe |

```vb
finder.SynchronizingObject = Me     ' the form: the handlers can then use its controls
finder.Threaded = True
finder.Execute()
```

```csharp
finder.SynchronizingObject = this;   // the form: the handlers can then use its controls
finder.Threaded = true;
finder.Execute();
```

In Free Pascal, `SynchronizeEvents` relies on the main thread processing its messages,
as every Lazarus program with a window does.

---

## ⏹ Stopping and skipping

- `Abort` cancels the search which is running. `SearchFinish` is still raised.
- `Busy` is true while a search is running.
- `Aborted` is true when the current search, or the last one, was cancelled.
- `CurrentLevel` gives the folder level which is being searched.

The handler of `FolderChange` can leave a folder out of the search:

| VB.NET and C# (`e.IgnoreFolder`) | Free Pascal (`IgnoreFolder`) | Effect |
| --- | --- | --- |
| `FolderIgnore.None` | `fiNone` | The folder and its subfolders are searched |
| `FolderIgnore.JustThis` | `fiJustThis` | The folder is skipped, its subfolders are searched |
| `FolderIgnore.JustSubfolders` | `fiJustSubfolders` | The folder is searched, its subfolders are skipped |
| `FolderIgnore.ThisAndSubfolders` | `fiThisAndSubfolders` | The folder and its subfolders are skipped |

```csharp
finder.FolderChange += (sender, e) =>
{
    if (e.Folder.Contains(@"\node_modules\")) e.IgnoreFolder = FolderIgnore.ThisAndSubfolders;
};
```

```pascal
procedure TLister.FolderChange(Sender: TObject; const Folder: String;
  var IgnoreFolder: TFolderIgnore);
begin
  if Pos('\node_modules\', Folder) > 0 then
    IgnoreFolder := fiThisAndSubfolders;
end;
```

---

## 🛠 Helper functions

Four functions of the component can be used on their own. In VB.NET they belong to the
`FindFileUtils` module; in C# they are static methods of the `FindFileUtils` class,
called as `FindFileUtils.FormatFileSize(size)`; in Free Pascal they are functions of the
unit.

| Function | Returns |
| --- | --- |
| `FormatFileSize(size)` | The size as text, in Bytes, KB, MB or GB |
| `FileTimeToDateTime(fileTime)` | The local date and time of a Windows file time |
| `WildcardMatches(s, mask)` | Whether a text matches a mask |
| `FileContains(fileName, phrase, options)` | Whether a file contains a text |

---

🔝 Back to the [table of contents](../TOC.md) · ⏮ [Using the program](USAGE.md) · [The four editions](EDITIONS.md) ⏭
