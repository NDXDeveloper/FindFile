//------------------------------------------------------------------------------
//
//  FindFile - search component
//
//  Copyright (c) 2026 NdxDev (ndxdev@gmail.com)
//  Released under the MIT license, see LICENSE.txt
//
//  C# port of TFindFile v4.12, a Delphi component by Kambiz R. Khojasteh
//
//------------------------------------------------------------------------------

// The nullable annotations are turned on here, so that the file compiles in any project
#nullable enable

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using static FindFileApp.FindFileUtils;

namespace FindFileApp;

/// <summary>
/// Desired status of a file attribute for the target files (TFileAttributeStatus).
/// </summary>
public enum FileAttributeStatus
{
    /// <summary>This file attribute has no effect on the search result.</summary>
    Ignore,
    /// <summary>The file must have this file attribute to satisfy the search conditions.</summary>
    Set,
    /// <summary>The file must not have this file attribute to satisfy the search conditions.</summary>
    Unset,
    /// <summary>The file must have at least one of the file attributes that are flagged AnySet.</summary>
    AnySet,
    /// <summary>The file must not have at least one of the file attributes that are flagged AnyUnset.</summary>
    AnyUnset
}

/// <summary>
/// Options of the content search (TContentSearchOptions).
/// </summary>
[Flags]
public enum ContentSearchOptions
{
    /// <summary>No option.</summary>
    None = 0,
    /// <summary>Performs a case sensitive search to locate the phrase inside the files.</summary>
    CaseSensitive = 1,
    /// <summary>Searches for whole words only.</summary>
    WholeWord = 2,
    /// <summary>Accepts the files that do not contain the phrase.</summary>
    Negate = 4
}

/// <summary>
/// Tells the component how to bypass a folder and/or its subfolders (TFolderIgnore).
/// </summary>
public enum FolderIgnore
{
    /// <summary>Search continues into the folder and its subfolders.</summary>
    None,
    /// <summary>The folder is ignored but the search continues into its subfolders.</summary>
    JustThis,
    /// <summary>The folder is searched but its subfolders are ignored.</summary>
    JustSubfolders,
    /// <summary>The folder and its subfolders are not searched.</summary>
    ThisAndSubfolders
}

/// <summary>
/// Information regarding a matched file (TFileDetails).
/// </summary>
public readonly struct FileDetails
{
    public FileDetails(string location, string name, FileAttributes attributes, long size,
                       DateTime createdTime, DateTime modifiedTime, DateTime accessedTime)
    {
        Location = location;
        Name = name;
        Attributes = attributes;
        Size = size;
        CreatedTime = createdTime;
        ModifiedTime = modifiedTime;
        AccessedTime = accessedTime;
    }

    /// <summary>Folder of the file, including the trailing backslash.</summary>
    public string Location { get; }

    /// <summary>Name of the file, without its folder.</summary>
    public string Name { get; }

    /// <summary>Attributes of the file, as reported by the file system.</summary>
    public FileAttributes Attributes { get; }

    /// <summary>Size of the file in bytes.</summary>
    public long Size { get; }

    /// <summary>Creation date and time of the file (local time).</summary>
    public DateTime CreatedTime { get; }

    /// <summary>Last modification date and time of the file (local time).</summary>
    public DateTime ModifiedTime { get; }

    /// <summary>Last access date and time of the file (local time).</summary>
    public DateTime AccessedTime { get; }
}

/// <summary>
/// Data of the <see cref="FindFile.FileMatch"/> event.
/// </summary>
public class FileMatchEventArgs : EventArgs
{
    public FileMatchEventArgs(FileDetails fileInfo)
    {
        FileInfo = fileInfo;
    }

    /// <summary>Information regarding the matched file.</summary>
    public FileDetails FileInfo { get; }
}

/// <summary>
/// Data of the <see cref="FindFile.FolderChange"/> event.
/// </summary>
public class FolderChangeEventArgs : EventArgs
{
    public FolderChangeEventArgs(string folder)
    {
        Folder = folder;
    }

    /// <summary>Folder the component begins to search in, including the trailing backslash.</summary>
    public string Folder { get; }

    /// <summary>Set this property to bypass the folder and/or its subfolders.</summary>
    public FolderIgnore IgnoreFolder { get; set; } = FolderIgnore.None;
}

/// <summary>Handler of the <see cref="FindFile.FileMatch"/> event (TFileMatchEvent).</summary>
public delegate void FileMatchEventHandler(object? sender, FileMatchEventArgs e);

/// <summary>Handler of the <see cref="FindFile.FolderChange"/> event (TFolderChangeEvent).</summary>
public delegate void FolderChangeEventHandler(object? sender, FolderChangeEventArgs e);

/// <summary>
/// List of strings that raises an event when its content changes
/// (plays the role of the Delphi TStringList and its OnChange event).
/// </summary>
public class StringList : Collection<string>
{
    private int _updateCount;
    private bool _changePending;

    /// <summary>Occurs when the content of the list has changed.</summary>
    public event EventHandler? Changed;

    /// <summary>Adds several strings to the list.</summary>
    public void AddRange(string[]? items)
    {
        AddRange((IEnumerable<string>?)items);
    }

    /// <summary>Adds several strings to the list.</summary>
    public void AddRange(IEnumerable<string>? items)
    {
        if (items == null) return;
        _updateCount++;
        try
        {
            foreach (string value in new List<string>(items))
            {
                Add(value);
            }
        }
        finally
        {
            EndUpdate();
        }
    }

    /// <summary>Replaces the content of the list with the given strings.</summary>
    public void Assign(IEnumerable<string>? items)
    {
        if (ReferenceEquals(items, this)) return;
        List<string> copy = items == null ? new List<string>() : new List<string>(items);
        _updateCount++;
        try
        {
            Clear();
            foreach (string value in copy)
            {
                Add(value);
            }
        }
        finally
        {
            EndUpdate();
        }
    }

    private void EndUpdate()
    {
        _updateCount--;
        if (_updateCount == 0 && _changePending) OnChanged(EventArgs.Empty);
    }

    /// <summary>Raises the <see cref="Changed"/> event.</summary>
    protected virtual void OnChanged(EventArgs e)
    {
        if (_updateCount > 0)
        {
            _changePending = true;
        }
        else
        {
            _changePending = false;
            Changed?.Invoke(this, e);
        }
    }

    protected override void InsertItem(int index, string item)
    {
        base.InsertItem(index, item ?? string.Empty);
        OnChanged(EventArgs.Empty);
    }

    protected override void SetItem(int index, string item)
    {
        base.SetItem(index, item ?? string.Empty);
        OnChanged(EventArgs.Empty);
    }

    protected override void RemoveItem(int index)
    {
        base.RemoveItem(index);
        OnChanged(EventArgs.Empty);
    }

    protected override void ClearItems()
    {
        base.ClearItems();
        OnChanged(EventArgs.Empty);
    }
}

/// <summary>
/// A folder to search in, along with its file masks and directory levels (TTargetPath).
/// </summary>
internal sealed class TargetPath
{
    private readonly List<string> _fileMasks = new List<string>();

    public string Folder { get; set; } = string.Empty;
    public bool Recursive { get; set; }
    public int MinLevel { get; set; }
    public int MaxLevel { get; set; }

    public List<string> FileMasks => _fileMasks;

    /// <summary>
    /// Adds a file mask to the folder. A mask which is already in the list is ignored, so that
    /// a file cannot be reported twice by the same mask (the Delphi code declares the list
    /// with Duplicates = dupIgnore and CaseSensitive = False).
    /// </summary>
    public void AddFileMask(string fileMask)
    {
        foreach (string mask in _fileMasks)
        {
            if (string.Equals(mask, fileMask, StringComparison.OrdinalIgnoreCase)) return;
        }
        _fileMasks.Add(fileMask);
    }
}

/// <summary>
/// The folders to search in, built from the file criteria (TTargetPaths).
/// </summary>
internal sealed class TargetPaths : List<TargetPath>
{
    public TargetPath? FindFolder(string folder)
    {
        foreach (TargetPath target in this)
        {
            if (string.Equals(target.Folder, folder, StringComparison.OrdinalIgnoreCase)) return target;
        }
        return null;
    }

    public TargetPath AddPath(string pathInfo, bool recursive, int minLevel, int maxLevel)
    {
        string fileMask = ExtractFileName(pathInfo);
        string folder = ExtractMeta(ExtractFilePath(pathInfo), ref recursive, ref minLevel, ref maxLevel);
        TargetPath result = FindOrAdd(folder, recursive, minLevel, maxLevel);
        if (fileMask.Length != 0)
        {
            result.AddFileMask(fileMask);
        }
        else
        {
            result.AddFileMask("*.*");
        }
        return result;
    }

    public TargetPath AddFolderAndMasks(string folderInfo, ICollection<string>? fileMasks, bool recursive,
                                        int minLevel, int maxLevel)
    {
        string folder = ExtractMeta(folderInfo, ref recursive, ref minLevel, ref maxLevel);
        TargetPath result = FindOrAdd(folder, recursive, minLevel, maxLevel);
        if (fileMasks != null && fileMasks.Count > 0)
        {
            foreach (string fileMask in fileMasks)
            {
                result.AddFileMask(fileMask);
            }
        }
        else
        {
            result.AddFileMask("*.*");
        }
        return result;
    }

    private TargetPath FindOrAdd(string folder, bool recursive, int minLevel, int maxLevel)
    {
        TargetPath? result = FindFolder(folder);
        if (result == null)
        {
            result = new TargetPath();
            Add(result);
        }
        result.Folder = folder;
        result.Recursive = recursive;
        // The levels are 16-bit unsigned values (Word) in the Delphi component
        result.MinLevel = minLevel & 0xFFFF;
        result.MaxLevel = maxLevel & 0xFFFF;
        return result;
    }

    /// <summary>
    /// Extracts the meta parameters that can be in front of a folder and returns the expanded
    /// folder, including the trailing backslash.
    /// <para>"&lt;folder" excludes the subfolders, "&gt;folder" includes the subfolders and
    /// "min-max&gt;folder" includes the subfolders of the given directory levels.</para>
    /// </summary>
    private static string ExtractMeta(string info, ref bool recursive, ref int minLevel, ref int maxLevel)
    {
        string result = info;
        int p = info.IndexOf(IncludeSign);
        if (p >= 0)
        {
            result = info.Substring(p + 1);
            recursive = true;
            if (p > 0)
            {
                string level = DelphiTrim(info.Substring(0, p));
                p = level.IndexOf('-');
                if (p < 0)
                {
                    int l = StrToIntDef(level, maxLevel);
                    minLevel = 0;
                    maxLevel = l;
                }
                else
                {
                    minLevel = StrToIntDef(DelphiTrim(level.Substring(0, p)), minLevel);
                    maxLevel = StrToIntDef(DelphiTrim(level.Substring(p + 1)), maxLevel);
                }
            }
        }
        else
        {
            p = info.IndexOf(ExcludeSign);
            if (p >= 0)
            {
                result = info.Substring(p + 1);
                recursive = false;
            }
        }
        result = ExpandUNCFileName(DelphiTrim(result));
        return IncludeTrailingPathDelimiter(result);
    }
}
