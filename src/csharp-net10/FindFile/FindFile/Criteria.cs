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
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Drawing.Design;
using System.IO;
using System.Security;
using static FindFileApp.FindFileUtils;

namespace FindFileApp;

/// <summary>
/// Base class of the search criteria (TCustomCriteria).
/// </summary>
[TypeConverter(typeof(ExpandableObjectConverter))]
public abstract class CustomCriteria
{
    /// <summary>Resets the criteria.</summary>
    public abstract void Clear();

    public override string ToString()
    {
        return string.Empty;
    }
}

/// <summary>
/// File and folder criteria (TFileCriteria).
/// </summary>
public class FileCriteria : CustomCriteria
{
    private const string StringCollectionEditor =
        "System.Windows.Forms.Design.StringCollectionEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a";

    /// <summary>A filter of the Filters property, ready to be applied.</summary>
    private struct FilterItem
    {
        public bool Include;
        public string Mask;
    }

    private string _fileName = string.Empty;
    private string _location = string.Empty;
    private readonly StringList _paths = new StringList();
    private bool _subfolders = true;
    private int _minLevel;
    private int _maxLevel;
    private readonly StringList _filters = new StringList();
    private FilterItem[]? _filterItems;
    private TargetPaths? _targetPaths;

    public FileCriteria()
    {
        _paths.Changed += TargetPathsChanged;
        _filters.Changed += FiltersChanged;
    }

    /// <summary>
    /// Target file names separated by semicolon. The file names can contain * and ? wildcards.
    /// </summary>
    [DefaultValue("")]
    [Description("Target file names separated by semicolon. The file names can contain * and ? wildcards.")]
    [AllowNull]
    public string FileName
    {
        get
        {
            return _fileName;
        }
        set
        {
            value ??= string.Empty;
            if (!string.Equals(_fileName, value, StringComparison.Ordinal))
            {
                _fileName = value;
                TargetPathsChanged(null, EventArgs.Empty);
            }
        }
    }

    /// <summary>
    /// Target folders separated by semicolon. Each folder can be preceded by meta parameters:
    /// "&lt;folder" excludes its subfolders, "&gt;folder" includes its subfolders and
    /// "min-max&gt;folder" includes its subfolders of the given directory levels.
    /// </summary>
    [DefaultValue("")]
    [Description("Target folders separated by semicolon.")]
    [AllowNull]
    public string Location
    {
        get
        {
            return _location;
        }
        set
        {
            value ??= string.Empty;
            if (!string.Equals(_location, value, StringComparison.Ordinal))
            {
                _location = value;
                TargetPathsChanged(null, EventArgs.Empty);
            }
        }
    }

    /// <summary>
    /// List of target files as full path. The file name part of the paths can contain * and ?
    /// wildcards. Can be used alternative to or in conjunction with the FileName and Location
    /// properties. The paths accept the same meta parameters as the folders of Location.
    /// </summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    [Editor(StringCollectionEditor, typeof(UITypeEditor))]
    [Description("List of target files as full path. The file name part of the paths can contain * and ? wildcards.")]
    public StringList Paths
    {
        get
        {
            return _paths;
        }
    }

    /// <summary>
    /// If true, the subfolders of the target folders are included in the search.
    /// </summary>
    [DefaultValue(true)]
    [Description("If True, the subfolders of the target folders are included in the search.")]
    public bool Subfolders
    {
        get
        {
            return _subfolders;
        }
        set
        {
            if (_subfolders != value)
            {
                _subfolders = value;
                TargetPathsChanged(null, EventArgs.Empty);
            }
        }
    }

    /// <summary>
    /// Minimum directory level from the base folder for the target files (0 to 65535).
    /// Zero disables this condition.
    /// </summary>
    [DefaultValue(0)]
    [Description("Minimum directory level from the base folder for the target files. Zero disables this condition.")]
    public int MinLevel
    {
        get
        {
            return _minLevel;
        }
        set
        {
            if (value < 0 || value > ushort.MaxValue) throw new ArgumentOutOfRangeException(nameof(value));
            if (_minLevel != value)
            {
                _minLevel = value;
                TargetPathsChanged(null, EventArgs.Empty);
            }
        }
    }

    /// <summary>
    /// Maximum directory level from the base folder for the target files (0 to 65535).
    /// Zero disables this condition.
    /// </summary>
    [DefaultValue(0)]
    [Description("Maximum directory level from the base folder for the target files. Zero disables this condition.")]
    public int MaxLevel
    {
        get
        {
            return _maxLevel;
        }
        set
        {
            if (value < 0 || value > ushort.MaxValue) throw new ArgumentOutOfRangeException(nameof(value));
            if (_maxLevel != value)
            {
                _maxLevel = value;
                TargetPathsChanged(null, EventArgs.Empty);
            }
        }
    }

    /// <summary>
    /// List of wildcards that filter the files based on their full path. A file that matches
    /// a filter does not appear in the search result. A filter preceded by a right angle
    /// sign (&gt;) accepts the files that match it instead. The filters apply in the order
    /// they appear in the list.
    /// </summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    [Editor(StringCollectionEditor, typeof(UITypeEditor))]
    [Description("List of wildcards that filter the files based on their full path. Put a > sign in front of a filter to make it an inclusion filter.")]
    public StringList Filters
    {
        get
        {
            return _filters;
        }
    }

    /// <summary>Copies the criteria of another object.</summary>
    public void Assign(FileCriteria source)
    {
        if (source == null) throw new ArgumentNullException(nameof(source));
        if (ReferenceEquals(source, this)) return;
        FileName = source.FileName;
        Location = source.Location;
        Paths.Assign(source.Paths);
        Filters.Assign(source.Filters);
        Subfolders = source.Subfolders;
        MinLevel = source.MinLevel;
        MaxLevel = source.MaxLevel;
    }

    public override void Clear()
    {
        FileName = string.Empty;
        Location = string.Empty;
        Paths.Clear();
        Subfolders = true;
        MinLevel = 0;
        MaxLevel = 0;
        Filters.Clear();
    }

    /// <summary>
    /// Determines whether a file is accepted by the filters.
    /// </summary>
    /// <param name="folder">Folder of the file, including the trailing backslash.</param>
    /// <param name="fileName">Name of the file.</param>
    public bool Matches(string folder, string fileName)
    {
        if (_filters.Count == 0) return true;
        _filterItems ??= BuildFilterItems();
        string path = folder + fileName;
        if (fileName.IndexOf('.') < 0) path += ".";     // the file has no extension
        foreach (FilterItem filterItem in _filterItems)
        {
            if (WildcardMatches(path, filterItem.Mask)) return filterItem.Include;
        }
        return true;
    }

    private FilterItem[] BuildFilterItems()
    {
        var items = new FilterItem[_filters.Count];
        for (int i = 0; i < items.Length; i++)
        {
            string mask = _filters[i];
            if (mask.Length > 0 && mask[0] == IncludeSign)
            {
                items[i].Include = true;
                items[i].Mask = mask.Substring(1);
            }
            else if (mask.Length > 0 && mask[0] == ExcludeSign)
            {
                items[i].Mask = mask.Substring(1);
            }
            else
            {
                items[i].Mask = mask;
            }
        }
        return items;
    }

    /// <summary>
    /// Returns the folders to search in, along with their file masks.
    /// </summary>
    internal TargetPaths GetTargetPaths()
    {
        if (_targetPaths == null)
        {
            var result = new TargetPaths();
            // Add FileName and Location properties
            List<string> files = StringListFromString(_fileName, Delimiter);
            if (files.Count == 0) files.Add("*.*");
            foreach (string folder in StringListFromString(_location, Delimiter))
            {
                result.AddFolderAndMasks(folder, files, _subfolders, _minLevel, _maxLevel);
            }
            // Add Paths property
            foreach (string pathInfo in _paths)
            {
                string path = DelphiTrim(pathInfo);
                if (path.Length != 0) result.AddPath(path, _subfolders, _minLevel, _maxLevel);
            }
            _targetPaths = result;
        }
        return _targetPaths;
    }

    private void TargetPathsChanged(object? sender, EventArgs e)
    {
        _targetPaths = null;
    }

    private void FiltersChanged(object? sender, EventArgs e)
    {
        _filterItems = null;
    }
}

/// <summary>
/// File attributes criteria (TAttributesCriteria).
/// Each property represents a single file attribute.
/// </summary>
public class AttributesCriteria : CustomCriteria
{
    // NOTE: This class has a property named System, which hides the System namespace
    // inside the class.

    private int _onAttributes;
    private int _offAttributes = NativeMethods.FILE_ATTRIBUTE_HIDDEN |
                                 NativeMethods.FILE_ATTRIBUTE_SYSTEM |
                                 NativeMethods.FILE_ATTRIBUTE_DIRECTORY;
    private int _anyOnAttributes;
    private int _anyOffAttributes;

    /// <summary>Attributes that the file must not have.</summary>
    internal int OffAttributes
    {
        get
        {
            return _offAttributes;
        }
    }

    /// <summary>The file or directory is read-only.</summary>
    [DefaultValue(FileAttributeStatus.Ignore)]
    [Description("Desired status of the read-only attribute for the target files.")]
    public FileAttributeStatus ReadOnly
    {
        get { return GetAttribute(NativeMethods.FILE_ATTRIBUTE_READONLY); }
        set { SetAttribute(NativeMethods.FILE_ATTRIBUTE_READONLY, value); }
    }

    /// <summary>The file or directory is hidden.</summary>
    [DefaultValue(FileAttributeStatus.Unset)]
    [Description("Desired status of the hidden attribute for the target files.")]
    public FileAttributeStatus Hidden
    {
        get { return GetAttribute(NativeMethods.FILE_ATTRIBUTE_HIDDEN); }
        set { SetAttribute(NativeMethods.FILE_ATTRIBUTE_HIDDEN, value); }
    }

    /// <summary>The file or directory is part of, or used exclusively by, the operating system.</summary>
    [DefaultValue(FileAttributeStatus.Unset)]
    [Description("Desired status of the system attribute for the target files.")]
    public FileAttributeStatus System
    {
        get { return GetAttribute(NativeMethods.FILE_ATTRIBUTE_SYSTEM); }
        set { SetAttribute(NativeMethods.FILE_ATTRIBUTE_SYSTEM, value); }
    }

    /// <summary>The target identifies a directory.</summary>
    [DefaultValue(FileAttributeStatus.Unset)]
    [Description("Desired status of the directory attribute for the target files.")]
    public FileAttributeStatus Directory
    {
        get { return GetAttribute(NativeMethods.FILE_ATTRIBUTE_DIRECTORY); }
        set { SetAttribute(NativeMethods.FILE_ATTRIBUTE_DIRECTORY, value); }
    }

    /// <summary>The file or directory is an archive file.</summary>
    [DefaultValue(FileAttributeStatus.Ignore)]
    [Description("Desired status of the archive attribute for the target files.")]
    public FileAttributeStatus Archive
    {
        get { return GetAttribute(NativeMethods.FILE_ATTRIBUTE_ARCHIVE); }
        set { SetAttribute(NativeMethods.FILE_ATTRIBUTE_ARCHIVE, value); }
    }

    /// <summary>Reserved attribute.</summary>
    [DefaultValue(FileAttributeStatus.Ignore)]
    [Description("Desired status of the device attribute for the target files.")]
    public FileAttributeStatus Device
    {
        get { return GetAttribute(NativeMethods.FILE_ATTRIBUTE_DEVICE); }
        set { SetAttribute(NativeMethods.FILE_ATTRIBUTE_DEVICE, value); }
    }

    /// <summary>The file or directory does not have other attributes set.</summary>
    [DefaultValue(FileAttributeStatus.Ignore)]
    [Description("Desired status of the normal attribute for the target files.")]
    public FileAttributeStatus Normal
    {
        get { return GetAttribute(NativeMethods.FILE_ATTRIBUTE_NORMAL); }
        set { SetAttribute(NativeMethods.FILE_ATTRIBUTE_NORMAL, value); }
    }

    /// <summary>The file is being used for temporary storage.</summary>
    [DefaultValue(FileAttributeStatus.Ignore)]
    [Description("Desired status of the temporary attribute for the target files.")]
    public FileAttributeStatus Temporary
    {
        get { return GetAttribute(NativeMethods.FILE_ATTRIBUTE_TEMPORARY); }
        set { SetAttribute(NativeMethods.FILE_ATTRIBUTE_TEMPORARY, value); }
    }

    /// <summary>The file is a sparse file.</summary>
    [DefaultValue(FileAttributeStatus.Ignore)]
    [Description("Desired status of the sparse file attribute for the target files.")]
    public FileAttributeStatus SparseFile
    {
        get { return GetAttribute(NativeMethods.FILE_ATTRIBUTE_SPARSE_FILE); }
        set { SetAttribute(NativeMethods.FILE_ATTRIBUTE_SPARSE_FILE, value); }
    }

    /// <summary>The file or directory has an associated reparse point.</summary>
    [DefaultValue(FileAttributeStatus.Ignore)]
    [Description("Desired status of the reparse point attribute for the target files.")]
    public FileAttributeStatus ReparsePoint
    {
        get { return GetAttribute(NativeMethods.FILE_ATTRIBUTE_REPARSE_POINT); }
        set { SetAttribute(NativeMethods.FILE_ATTRIBUTE_REPARSE_POINT, value); }
    }

    /// <summary>The file or directory is compressed.</summary>
    [DefaultValue(FileAttributeStatus.Ignore)]
    [Description("Desired status of the compressed attribute for the target files.")]
    public FileAttributeStatus Compressed
    {
        get { return GetAttribute(NativeMethods.FILE_ATTRIBUTE_COMPRESSED); }
        set { SetAttribute(NativeMethods.FILE_ATTRIBUTE_COMPRESSED, value); }
    }

    /// <summary>The data of the file is not immediately available (offline storage).</summary>
    [DefaultValue(FileAttributeStatus.Ignore)]
    [Description("Desired status of the offline attribute for the target files.")]
    public FileAttributeStatus Offline
    {
        get { return GetAttribute(NativeMethods.FILE_ATTRIBUTE_OFFLINE); }
        set { SetAttribute(NativeMethods.FILE_ATTRIBUTE_OFFLINE, value); }
    }

    /// <summary>The file is not to be indexed by the content indexing service.</summary>
    [DefaultValue(FileAttributeStatus.Ignore)]
    [Description("Desired status of the not content indexed attribute for the target files.")]
    public FileAttributeStatus NotContentIndexed
    {
        get { return GetAttribute(NativeMethods.FILE_ATTRIBUTE_NOT_CONTENT_INDEXED); }
        set { SetAttribute(NativeMethods.FILE_ATTRIBUTE_NOT_CONTENT_INDEXED, value); }
    }

    /// <summary>The file or directory is encrypted.</summary>
    [DefaultValue(FileAttributeStatus.Ignore)]
    [Description("Desired status of the encrypted attribute for the target files.")]
    public FileAttributeStatus Encrypted
    {
        get { return GetAttribute(NativeMethods.FILE_ATTRIBUTE_ENCRYPTED); }
        set { SetAttribute(NativeMethods.FILE_ATTRIBUTE_ENCRYPTED, value); }
    }

    /// <summary>The file is a virtual file.</summary>
    [DefaultValue(FileAttributeStatus.Ignore)]
    [Description("Desired status of the virtual attribute for the target files.")]
    public FileAttributeStatus Virtual
    {
        get { return GetAttribute(NativeMethods.FILE_ATTRIBUTE_VIRTUAL); }
        set { SetAttribute(NativeMethods.FILE_ATTRIBUTE_VIRTUAL, value); }
    }

    /// <summary>Copies the criteria of another object.</summary>
    public void Assign(AttributesCriteria source)
    {
        if (source == null) throw new ArgumentNullException(nameof(source));
        _onAttributes = source._onAttributes;
        _offAttributes = source._offAttributes;
        _anyOnAttributes = source._anyOnAttributes;
        _anyOffAttributes = source._anyOffAttributes;
    }

    /// <summary>Sets all the attributes to be ignored.</summary>
    public override void Clear()
    {
        _onAttributes = 0;
        _offAttributes = 0;
        _anyOnAttributes = 0;
        _anyOffAttributes = 0;
    }

    /// <summary>
    /// Determines whether the attributes of a file satisfy the criteria.
    /// </summary>
    public bool Matches(FileAttributes attributes)
    {
        int attr = (int)attributes;
        if ((attr & _onAttributes) == _onAttributes &&
            (~attr & _offAttributes) == _offAttributes)
        {
            if (_anyOnAttributes != 0 && (attr & _anyOnAttributes) == 0) return false;
            if (_anyOffAttributes != 0 && (~attr & _anyOffAttributes) == 0) return false;
            return true;
        }
        return false;
    }

    private FileAttributeStatus GetAttribute(int attr)
    {
        if ((attr & _onAttributes) != 0)
        {
            return FileAttributeStatus.Set;
        }
        else if ((attr & _offAttributes) != 0)
        {
            return FileAttributeStatus.Unset;
        }
        else if ((attr & _anyOnAttributes) != 0)
        {
            return FileAttributeStatus.AnySet;
        }
        else if ((attr & _anyOffAttributes) != 0)
        {
            return FileAttributeStatus.AnyUnset;
        }
        else
        {
            return FileAttributeStatus.Ignore;
        }
    }

    private void SetAttribute(int attr, FileAttributeStatus value)
    {
        _onAttributes &= ~attr;
        _offAttributes &= ~attr;
        _anyOnAttributes &= ~attr;
        _anyOffAttributes &= ~attr;
        switch (value)
        {
            case FileAttributeStatus.Set:
                _onAttributes |= attr;
                break;
            case FileAttributeStatus.Unset:
                _offAttributes |= attr;
                break;
            case FileAttributeStatus.AnySet:
                _anyOnAttributes |= attr;
                break;
            case FileAttributeStatus.AnyUnset:
                _anyOffAttributes |= attr;
                break;
        }
    }
}

/// <summary>
/// File date and time criteria (TDateTimeCriteria).
/// <para>A limit set to DateTime.MinValue is ignored. To check the date only, leave the time
/// part to midnight. To check the time only, leave the date part to 0001-01-01
/// (for instance DateTime.MinValue + new TimeSpan(18, 30, 0)).</para>
/// </summary>
public class DateTimeCriteria : CustomCriteria
{
    /// <summary>Upper range of the file creation date and time.</summary>
    [DefaultValue(typeof(DateTime), "")]
    [Description("Upper range of the file creation date and time.")]
    public DateTime CreatedBefore { get; set; }

    /// <summary>Lower range of the file creation date and time.</summary>
    [DefaultValue(typeof(DateTime), "")]
    [Description("Lower range of the file creation date and time.")]
    public DateTime CreatedAfter { get; set; }

    /// <summary>Upper range of the file last modified date and time.</summary>
    [DefaultValue(typeof(DateTime), "")]
    [Description("Upper range of the file last modified date and time.")]
    public DateTime ModifiedBefore { get; set; }

    /// <summary>Lower range of the file last modified date and time.</summary>
    [DefaultValue(typeof(DateTime), "")]
    [Description("Lower range of the file last modified date and time.")]
    public DateTime ModifiedAfter { get; set; }

    /// <summary>Upper range of the file last accessed date and time.</summary>
    [DefaultValue(typeof(DateTime), "")]
    [Description("Upper range of the file last accessed date and time.")]
    public DateTime AccessedBefore { get; set; }

    /// <summary>Lower range of the file last accessed date and time.</summary>
    [DefaultValue(typeof(DateTime), "")]
    [Description("Lower range of the file last accessed date and time.")]
    public DateTime AccessedAfter { get; set; }

    /// <summary>Copies the criteria of another object.</summary>
    public void Assign(DateTimeCriteria source)
    {
        if (source == null) throw new ArgumentNullException(nameof(source));
        CreatedBefore = source.CreatedBefore;
        CreatedAfter = source.CreatedAfter;
        ModifiedBefore = source.ModifiedBefore;
        ModifiedAfter = source.ModifiedAfter;
        AccessedBefore = source.AccessedBefore;
        AccessedAfter = source.AccessedAfter;
    }

    public override void Clear()
    {
        CreatedBefore = DateTime.MinValue;
        CreatedAfter = DateTime.MinValue;
        ModifiedBefore = DateTime.MinValue;
        ModifiedAfter = DateTime.MinValue;
        AccessedBefore = DateTime.MinValue;
        AccessedAfter = DateTime.MinValue;
    }

    /// <summary>
    /// Determines whether the dates and times of a file (local time) satisfy the criteria.
    /// </summary>
    public bool Matches(DateTime created, DateTime modified, DateTime accessed)
    {
        return IsDateBetween(created, CreatedBefore, CreatedAfter) &&
               IsDateBetween(modified, ModifiedBefore, ModifiedAfter) &&
               IsDateBetween(accessed, AccessedBefore, AccessedAfter);
    }

    /// <summary>
    /// Same as Matches, for Windows file times. A file time is converted only when
    /// there is a criterion about it.
    /// </summary>
    internal bool MatchesFileTimes(long created, long modified, long accessed)
    {
        if (CreatedBefore != DateTime.MinValue || CreatedAfter != DateTime.MinValue)
        {
            if (!IsDateBetween(FileTimeToDateTime(created), CreatedBefore, CreatedAfter)) return false;
        }
        if (ModifiedBefore != DateTime.MinValue || ModifiedAfter != DateTime.MinValue)
        {
            if (!IsDateBetween(FileTimeToDateTime(modified), ModifiedBefore, ModifiedAfter)) return false;
        }
        if (AccessedBefore != DateTime.MinValue || AccessedAfter != DateTime.MinValue)
        {
            if (!IsDateBetween(FileTimeToDateTime(accessed), AccessedBefore, AccessedAfter)) return false;
        }
        return true;
    }
}

/// <summary>
/// File size criteria (TSizeCriteria).
/// </summary>
public class SizeCriteria : CustomCriteria
{
    /// <summary>Lower range of the file size in bytes. Zero disables this condition.</summary>
    [DefaultValue(0L)]
    [Description("Lower range of the file size in bytes. Zero disables this condition.")]
    public long Min { get; set; }

    /// <summary>Upper range of the file size in bytes. Zero disables this condition.</summary>
    [DefaultValue(0L)]
    [Description("Upper range of the file size in bytes. Zero disables this condition.")]
    public long Max { get; set; }

    /// <summary>Copies the criteria of another object.</summary>
    public void Assign(SizeCriteria source)
    {
        if (source == null) throw new ArgumentNullException(nameof(source));
        Min = source.Min;
        Max = source.Max;
    }

    public override void Clear()
    {
        Min = 0;
        Max = 0;
    }

    /// <summary>
    /// Determines whether the size of a file satisfies the criteria.
    /// </summary>
    public bool Matches(long size)
    {
        return (Min == 0 || size >= Min) && (Max == 0 || size <= Max);
    }
}

/// <summary>
/// Criteria about the content of the files (TContentCriteria).
/// </summary>
public class ContentCriteria : CustomCriteria
{
    private string _phrase = string.Empty;
    private ContentSearchOptions _options = ContentSearchOptions.None;
    private PhraseMatcher? _matcher;

    /// <summary>
    /// Function that returns true when reading a file must be given up.
    /// Set by the component for the duration of a search.
    /// </summary>
    internal Func<bool>? AbortCheck { get; set; }

    /// <summary>
    /// The text that should be in the content of the files. Empty disables this condition.
    /// </summary>
    [DefaultValue("")]
    [Description("The text that should be in the content of the files. Empty disables this condition.")]
    [AllowNull]
    public string Phrase
    {
        get
        {
            return _phrase;
        }
        set
        {
            value ??= string.Empty;
            if (!string.Equals(_phrase, value, StringComparison.Ordinal))
            {
                _phrase = value;
                _matcher = null;
            }
        }
    }

    /// <summary>The options of the content search.</summary>
    [DefaultValue(ContentSearchOptions.None)]
    [Description("The options of the content search.")]
    public ContentSearchOptions Options
    {
        get
        {
            return _options;
        }
        set
        {
            if (_options != value)
            {
                _options = value;
                _matcher = null;
            }
        }
    }

    /// <summary>Copies the criteria of another object.</summary>
    public void Assign(ContentCriteria source)
    {
        if (source == null) throw new ArgumentNullException(nameof(source));
        Phrase = source.Phrase;
        Options = source.Options;
    }

    public override void Clear()
    {
        Phrase = string.Empty;
        Options = ContentSearchOptions.None;
    }

    /// <summary>
    /// Determines whether the content of a file satisfies the criteria.
    /// A file that cannot be read does not satisfy the criteria.
    /// </summary>
    /// <param name="fileName">Full path of the file.</param>
    public bool Matches(string fileName)
    {
        if (_phrase.Length == 0) return true;
        try
        {
            _matcher ??= new PhraseMatcher(_phrase, _options);
            return _matcher.FileContains(fileName, AbortCheck);
        }
        catch (IOException)
        {
            return false;
        }
        catch (UnauthorizedAccessException)
        {
            return false;
        }
        catch (SecurityException)
        {
            return false;
        }
        catch (ArgumentException)
        {
            return false;
        }
        catch (NotSupportedException)
        {
            return false;
        }
    }
}

/// <summary>
/// The search criteria (TSearchCriteria).
/// </summary>
public class SearchCriteria : CustomCriteria
{
    /// <summary>File and folder criteria.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    [Description("File and folder criteria.")]
    public FileCriteria Files { get; } = new FileCriteria();

    /// <summary>File attributes criteria.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    [Description("File attributes criteria.")]
    public AttributesCriteria Attributes { get; } = new AttributesCriteria();

    /// <summary>File date and time criteria.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    [Description("File date and time criteria.")]
    public DateTimeCriteria TimeStamp { get; } = new DateTimeCriteria();

    /// <summary>File size criteria.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    [Description("File size criteria.")]
    public SizeCriteria Size { get; } = new SizeCriteria();

    /// <summary>Criteria about the content of the files.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    [Description("Criteria about the content of the files.")]
    public ContentCriteria Content { get; } = new ContentCriteria();

    /// <summary>Copies the criteria of another object.</summary>
    public void Assign(SearchCriteria source)
    {
        if (source == null) throw new ArgumentNullException(nameof(source));
        Files.Assign(source.Files);
        Attributes.Assign(source.Attributes);
        TimeStamp.Assign(source.TimeStamp);
        Size.Assign(source.Size);
        Content.Assign(source.Content);
    }

    public override void Clear()
    {
        Files.Clear();
        Attributes.Clear();
        TimeStamp.Clear();
        Size.Clear();
        Content.Clear();
    }

    /// <summary>
    /// Determines whether a file found in a folder satisfies all the criteria.
    /// </summary>
    internal bool Matches(string folder, ref NativeMethods.WIN32_FIND_DATA findData)
    {
        return Attributes.Matches((FileAttributes)findData.dwFileAttributes) &&
               Size.Matches(findData.FileSize) &&
               TimeStamp.MatchesFileTimes(findData.ftCreationTime, findData.ftLastWriteTime,
                                          findData.ftLastAccessTime) &&
               Files.Matches(folder, findData.cFileName) &&
               Content.Matches(folder + findData.cFileName);
    }
}
