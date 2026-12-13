//------------------------------------------------------------------------------
//
//  FindFile - main window
//
//  Copyright (c) 2026 NdxDev (ndxdev@gmail.com)
//  Released under the MIT license, see LICENSE.txt
//
//  Based on the demo of TFindFile v4.12, a Delphi component by Kambiz R. Khojasteh
//
//------------------------------------------------------------------------------

using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security;
using System.Text;
using System.Windows.Forms;
using static FindFileApp.FindFileUtils;

namespace FindFileApp;

public partial class MainForm : Form
{
    private int _folders;
    private readonly Stopwatch _searchWatch = new Stopwatch();
    private int _sortedColumn = -1;
    private bool _descending;
    private Image[] _progressFrames = Array.Empty<Image>();
    private int _progressFrame;
    private bool _updatingColumns;

    // Files found by the search which are not in the list yet. A Windows Forms list view is
    // very slow when the items are added one by one, so the found files are added in batches
    // while the search is running (see ShowPendingFiles).
    private readonly List<ListViewItem> _pendingFiles = new List<ListViewItem>();

    public MainForm()
    {
        InitializeComponent();
    }

    private static FileAttributeStatus GetAttributeStatus(CheckBox cb)
    {
        switch (cb.CheckState)
        {
            case CheckState.Unchecked:
                return FileAttributeStatus.Unset;
            case CheckState.Checked:
                return FileAttributeStatus.Set;
            default:
                return FileAttributeStatus.Ignore;
        }
    }

    private void FindButton_Click(object? sender, EventArgs e)
    {
        // Sets FindFile properties
        FindFile.Threaded = Threaded.Checked;
        // - Name & Location
        FileCriteria files = FindFile.Criteria.Files;
        files.FileName = FileNameEdit.Text;
        files.Location = LocationEdit.Text;
        files.Subfolders = Subfolders.Checked;
        files.Filters.Assign(Filters.Lines);
        // - Containing Text
        ContentCriteria content = FindFile.Criteria.Content;
        content.Phrase = PhraseEdit.Text;
        content.Options = ContentSearchOptions.None;
        if (CaseSensitive.Checked) content.Options |= ContentSearchOptions.CaseSensitive;
        if (WholeWord.Checked) content.Options |= ContentSearchOptions.WholeWord;
        if (Negate.Checked) content.Options |= ContentSearchOptions.Negate;
        // - Attributes
        AttributesCriteria attributes = FindFile.Criteria.Attributes;
        attributes.Archive = GetAttributeStatus(ArchiveAttr);
        attributes.ReadOnly = GetAttributeStatus(ReadonlyAttr);
        attributes.Hidden = GetAttributeStatus(HiddenAttr);
        attributes.System = GetAttributeStatus(SystemAttr);
        attributes.Directory = GetAttributeStatus(DirectoryAttr);
        attributes.Compressed = GetAttributeStatus(CompressedAttr);
        attributes.Encrypted = GetAttributeStatus(EncryptedAttr);
        attributes.Offline = GetAttributeStatus(OfflineAttr);
        attributes.ReparsePoint = GetAttributeStatus(ReparsePointAttr);
        attributes.SparseFile = GetAttributeStatus(SparseFileAttr);
        attributes.Temporary = GetAttributeStatus(TemporaryAttr);
        attributes.Device = GetAttributeStatus(DeviceAttr);
        attributes.Normal = GetAttributeStatus(NormalAttr);
        attributes.Virtual = GetAttributeStatus(VirtualAttr);
        attributes.NotContentIndexed = GetAttributeStatus(NotContentIndexedAttr);
        // - Size ranges
        SizeCriteria size = FindFile.Criteria.Size;
        size.Min = Convert.ToInt64(SizeMin.Value);
        switch (SizeMinUnit.SelectedIndex)
        {
            case 1: size.Min *= 1024L; break;
            case 2: size.Min *= 1024L * 1024L; break;
            case 3: size.Min *= 1024L * 1024L * 1024L; break;
        }
        size.Max = Convert.ToInt64(SizeMax.Value);
        switch (SizeMaxUnit.SelectedIndex)
        {
            case 1: size.Max *= 1024L; break;
            case 2: size.Max *= 1024L * 1024L; break;
            case 3: size.Max *= 1024L * 1024L * 1024L; break;
        }
        // - TimeStamp ranges
        DateTimeCriteria timeStamp = FindFile.Criteria.TimeStamp;
        timeStamp.Clear();
        // Created on
        if (CBD.Checked) timeStamp.CreatedBefore = CreatedBeforeDate.Value.Date;
        if (CBT.Checked) timeStamp.CreatedBefore = timeStamp.CreatedBefore + CreatedBeforeTime.Value.TimeOfDay;
        if (CAD.Checked) timeStamp.CreatedAfter = CreatedAfterDate.Value.Date;
        if (CAT.Checked) timeStamp.CreatedAfter = timeStamp.CreatedAfter + CreatedAfterTime.Value.TimeOfDay;
        // Modified on
        if (MBD.Checked) timeStamp.ModifiedBefore = ModifiedBeforeDate.Value.Date;
        if (MBT.Checked) timeStamp.ModifiedBefore = timeStamp.ModifiedBefore + ModifiedBeforeTime.Value.TimeOfDay;
        if (MAD.Checked) timeStamp.ModifiedAfter = ModifiedAfterDate.Value.Date;
        if (MAT.Checked) timeStamp.ModifiedAfter = timeStamp.ModifiedAfter + ModifiedAfterTime.Value.TimeOfDay;
        // Accessed on
        if (ABD.Checked) timeStamp.AccessedBefore = AccessedBeforeDate.Value.Date;
        if (ABT.Checked) timeStamp.AccessedBefore = timeStamp.AccessedBefore + AccessedBeforeTime.Value.TimeOfDay;
        if (AAD.Checked) timeStamp.AccessedAfter = AccessedAfterDate.Value.Date;
        if (AAT.Checked) timeStamp.AccessedAfter = timeStamp.AccessedAfter + AccessedAfterTime.Value.TimeOfDay;
        PageControl.Enabled = false;

        // Begins search
        FindFile.Execute();
    }

    private void StopButton_Click(object? sender, EventArgs e)
    {
        FindFile.Abort();
        StatusBar.Text = "Cancelling search, please wait...";
    }

    private void FindFile_SearchBegin(object? sender, EventArgs e)
    {
        _folders = 0;
        _sortedColumn = -1;
        FoundFiles.ListViewItemSorter = null;
        UpdateSortArrow();
        _pendingFiles.Clear();
        FoundFiles.BeginUpdate();
        FoundFiles.Items.Clear();
        FoundFiles.EndUpdate();
        FindButton.Enabled = false;
        StopButton.Enabled = true;
        Threaded.Enabled = false;
        ProgressImagePanel.Visible = true;
        ProgressImageTimer.Enabled = true;
        _searchWatch.Restart();
    }

    private void FindFile_SearchFinish(object? sender, EventArgs e)
    {
        ShowPendingFiles();
        string status = string.Format("{0} folder(s) searched and {1} file(s) found - {2:F3} second(s)",
                                      _folders, FoundFiles.Items.Count, _searchWatch.Elapsed.TotalSeconds);
        if (FindFile.Aborted) status = "Search cancelled - " + status;
        StatusBar.Text = status;
        ProgressImageTimer.Enabled = false;
        ProgressImagePanel.Visible = false;
        Threaded.Enabled = true;
        StopButton.Enabled = false;
        FindButton.Enabled = true;
        PageControl.Enabled = true;
    }

    // NOTE: FindFile.SynchronizingObject is set to the form (see the designer file). Thanks
    // to this the handlers of the FolderChange and FileMatch events run in the thread of
    // the form, even in threaded mode, and they can use the controls.

    private void FindFile_FolderChange(object? sender, FolderChangeEventArgs e)
    {
        _folders++;
        StatusBar.Text = e.Folder;
        if (!FindFile.Threaded) Application.DoEvents();
    }

    private void FindFile_FileMatch(object? sender, FileMatchEventArgs e)
    {
        FileDetails fileInfo = e.FileInfo;
        var item = new ListViewItem(fileInfo.Name, GetIconIndex(fileInfo));
        // The details are kept for sorting and exporting on the real size and date
        item.Tag = fileInfo;
        item.SubItems.Add(fileInfo.Location);
        if ((fileInfo.Attributes & FileAttributes.Directory) != 0)
        {
            item.SubItems.Add("Folder");
        }
        else
        {
            item.SubItems.Add(FormatFileSize(fileInfo.Size));
        }
        item.SubItems.Add(fileInfo.ModifiedTime.ToString("G"));
        _pendingFiles.Add(item);
        if (!FindFile.Threaded) Application.DoEvents();
    }

    /// <summary>
    /// Adds to the list the files found since the last call. Called by the timer of the
    /// progress animation, and when the search is finished.
    /// </summary>
    private void ShowPendingFiles()
    {
        if (_pendingFiles.Count == 0) return;
        FoundFiles.BeginUpdate();
        FoundFiles.Items.AddRange(_pendingFiles.ToArray());
        FoundFiles.EndUpdate();
        _pendingFiles.Clear();
    }

    private void FoundFiles_ColumnClick(object? sender, ColumnClickEventArgs e)
    {
        if (!FindFile.Busy)
        {
            if (e.Column != _sortedColumn)
            {
                _sortedColumn = e.Column;
                _descending = false;
            }
            else
            {
                _descending = !_descending;
            }
            // Assigning the sorter sorts the list
            FoundFiles.ListViewItemSorter = new FoundFilesComparer(_sortedColumn, _descending);
            UpdateSortArrow();
        }
        else
        {
            MessageBox.Show(this, "Cannot sort the list while a search is in progress.", "Warning",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    /// <summary>
    /// Compares the items of the list on the sorted column: the Size and Modified columns
    /// are compared on the real size and date of the files, the other ones on their text.
    /// </summary>
    private sealed class FoundFilesComparer : IComparer
    {
        private const int SizeColumnIndex = 2;
        private const int ModifiedColumnIndex = 3;

        private readonly int _column;
        private readonly bool _descending;

        public FoundFilesComparer(int column, bool descending)
        {
            _column = column;
            _descending = descending;
        }

        // Folders have no size: they come before the files
        private static long SizeKey(FileDetails info)
        {
            if ((info.Attributes & FileAttributes.Directory) != 0) return -1;
            return info.Size;
        }

        public int Compare(object? x, object? y)
        {
            var item1 = (ListViewItem)x!;
            var item2 = (ListViewItem)y!;
            int result;
            if ((_column == SizeColumnIndex || _column == ModifiedColumnIndex) &&
                item1.Tag is FileDetails info1 && item2.Tag is FileDetails info2)
            {
                if (_column == SizeColumnIndex)
                {
                    result = SizeKey(info1).CompareTo(SizeKey(info2));
                }
                else
                {
                    result = info1.ModifiedTime.CompareTo(info2.ModifiedTime);
                }
            }
            else
            {
                // SubItems[0] is the caption of the item
                result = string.Compare(item1.SubItems[_column].Text, item2.SubItems[_column].Text,
                                        StringComparison.OrdinalIgnoreCase);
            }
            if (_descending) result = -result;
            // Equal items are always listed by name, then by location
            if (result == 0) result = string.Compare(item1.Text, item2.Text, StringComparison.OrdinalIgnoreCase);
            if (result == 0)
            {
                result = string.Compare(item1.SubItems[1].Text, item2.SubItems[1].Text,
                                        StringComparison.OrdinalIgnoreCase);
            }
            return result;
        }
    }

    /// <summary>
    /// Shows the sort arrow in the header of the sorted column, and removes it from the others.
    /// </summary>
    private void UpdateSortArrow()
    {
        if (!FoundFiles.IsHandleCreated) return;
        IntPtr header = UnsafeNativeMethods.SendMessage(FoundFiles.Handle, UnsafeNativeMethods.LVM_GETHEADER,
                                                        IntPtr.Zero, IntPtr.Zero);
        if (header == IntPtr.Zero) return;
        for (int i = 0; i < FoundFiles.Columns.Count; i++)
        {
            var headerItem = new UnsafeNativeMethods.HDITEM();
            headerItem.mask = UnsafeNativeMethods.HDI_FORMAT;
            if (UnsafeNativeMethods.SendMessage(header, UnsafeNativeMethods.HDM_GETITEM, new IntPtr(i), ref headerItem) == IntPtr.Zero)
            {
                continue;
            }
            headerItem.fmt = headerItem.fmt & ~(UnsafeNativeMethods.HDF_SORTUP | UnsafeNativeMethods.HDF_SORTDOWN);
            if (i == _sortedColumn)
            {
                headerItem.fmt = headerItem.fmt |
                    (_descending ? UnsafeNativeMethods.HDF_SORTDOWN : UnsafeNativeMethods.HDF_SORTUP);
            }
            UnsafeNativeMethods.SendMessage(header, UnsafeNativeMethods.HDM_SETITEM, new IntPtr(i), ref headerItem);
        }
    }

    // --- Icons of the files ---

    // Index in FileIcons of the icon of each extension already met (lower case)
    private readonly Dictionary<string, int> _iconIndexes = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
    private const string FolderIconKey = "\\";
    private const int MaxFileIcons = 500;

    /// <summary>
    /// Returns the index of the system icon for the kind of the file (by extension, the file
    /// itself is not read), or -1 when there is none.
    /// </summary>
    private int GetIconIndex(FileDetails info)
    {
        bool isFolder = (info.Attributes & FileAttributes.Directory) != 0;
        string key = FolderIconKey;
        if (!isFolder)
        {
            int dot = info.Name.LastIndexOf('.');
            key = dot >= 0 ? info.Name.Substring(dot) : string.Empty;
        }
        if (_iconIndexes.TryGetValue(key, out int index)) return index;
        // Beyond a reasonable number of different extensions, the generic icon is used
        if (_iconIndexes.Count >= MaxFileIcons && !isFolder && key.Length > 0)
        {
            key = string.Empty;
            if (_iconIndexes.TryGetValue(key, out index)) return index;
        }
        index = -1;
        var shellInfo = new UnsafeNativeMethods.SHFILEINFO();
        IntPtr result = UnsafeNativeMethods.SHGetFileInfo(
            isFolder ? "folder" : "file" + key,
            isFolder ? UnsafeNativeMethods.FILE_ATTRIBUTE_DIRECTORY : UnsafeNativeMethods.FILE_ATTRIBUTE_NORMAL,
            ref shellInfo, Marshal.SizeOf<UnsafeNativeMethods.SHFILEINFO>(),
            UnsafeNativeMethods.SHGFI_ICON | UnsafeNativeMethods.SHGFI_SMALLICON | UnsafeNativeMethods.SHGFI_USEFILEATTRIBUTES);
        if (result != IntPtr.Zero && shellInfo.hIcon != IntPtr.Zero)
        {
            try
            {
                using (Icon fileIcon = Icon.FromHandle(shellInfo.hIcon))
                {
                    FileIcons.Images.Add(fileIcon);
                }
                index = FileIcons.Images.Count - 1;
            }
            finally
            {
                UnsafeNativeMethods.DestroyIcon(shellInfo.hIcon);
            }
        }
        _iconIndexes[key] = index;
        return index;
    }

    // --- Browse button ---

    private void BrowseButton_Click(object? sender, EventArgs e)
    {
        if (FolderDialog.ShowDialog(this) != DialogResult.OK) return;
        string folder = FolderDialog.SelectedPath;
        string locations = LocationEdit.Text.Trim();
        if (locations.Length == 0)
        {
            LocationEdit.Text = folder;
        }
        else
        {
            // The folder is added to the list, unless it is already there
            foreach (string existing in locations.Split(';'))
            {
                if (string.Equals(existing.Trim().TrimEnd('\\'), folder.TrimEnd('\\'), StringComparison.OrdinalIgnoreCase))
                {
                    LocationEdit.Focus();
                    return;
                }
            }
            LocationEdit.Text = locations.TrimEnd(';') + ";" + folder;
        }
        LocationEdit.Focus();
        LocationEdit.SelectionStart = LocationEdit.TextLength;
    }

    // --- F5 starts the search again ---

    private void MainForm_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.F5 && e.Modifiers == Keys.None)
        {
            e.Handled = true;
            if (FindButton.Enabled && !FindFile.Busy) FindButton.PerformClick();
        }
    }

    // --- Export of the list ---

    /// <summary>
    /// Returns the list as text, one file per line, in the order shown. The size is in bytes
    /// (empty for a folder) and the date is written as yyyy-MM-dd HH:mm:ss.
    /// </summary>
    private string BuildListText(string separator)
    {
        var text = new StringBuilder();
        text.Append("Name").Append(separator).Append("Location").Append(separator);
        text.Append("Size (bytes)").Append(separator).Append("Modified").AppendLine();
        foreach (ListViewItem item in FoundFiles.Items)
        {
            string size = string.Empty;
            string modified = item.SubItems[3].Text;
            if (item.Tag is FileDetails info)
            {
                if ((info.Attributes & FileAttributes.Directory) == 0)
                {
                    size = info.Size.ToString(CultureInfo.InvariantCulture);
                }
                modified = info.ModifiedTime.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
            }
            text.Append(QuoteField(item.Text, separator)).Append(separator);
            text.Append(QuoteField(item.SubItems[1].Text, separator)).Append(separator);
            text.Append(size).Append(separator).Append(modified).AppendLine();
        }
        return text.ToString();
    }

    private static string QuoteField(string value, string separator)
    {
        if (value.IndexOf(separator, StringComparison.Ordinal) < 0 &&
            value.IndexOfAny(new char[] { '"', '\r', '\n' }) < 0) return value;
        return "\"" + value.Replace("\"", "\"\"") + "\"";
    }

    private void ExportCsvItem_Click(object? sender, EventArgs e)
    {
        if (FoundFiles.Items.Count == 0 || FindFile.Busy) return;
        if (ExportDialog.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            // The list separator of Windows is the one Excel expects (";" in French);
            // UTF-8 with a byte order mark keeps the accented characters in Excel
            string separator = CultureInfo.CurrentCulture.TextInfo.ListSeparator;
            File.WriteAllText(ExportDialog.FileName, BuildListText(separator), new UTF8Encoding(true));
            StatusBar.Text = string.Format("{0} file(s) exported to {1}", FoundFiles.Items.Count, ExportDialog.FileName);
        }
        catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException ||
                                   ex is NotSupportedException || ex is SecurityException)
        {
            MessageBox.Show(this, "Cannot write the file:" + Environment.NewLine + ex.Message, "Export",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void CopyListItem_Click(object? sender, EventArgs e)
    {
        if (FoundFiles.Items.Count == 0 || FindFile.Busy) return;
        try
        {
            // Tab separated: can be pasted in a spreadsheet as it is
            Clipboard.SetText(BuildListText("\t"));
            StatusBar.Text = string.Format("{0} file(s) copied to the clipboard", FoundFiles.Items.Count);
        }
        catch (ExternalException ex)
        {
            MessageBox.Show(this, "Cannot access the clipboard:" + Environment.NewLine + ex.Message, "Copy",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    /// <summary>
    /// Windows functions used by the form (sort arrow of the header, icons of the files).
    /// </summary>
    private static class UnsafeNativeMethods
    {
        public const int LVM_GETHEADER = 0x101F;
        public const int HDM_GETITEM = 0x120B;
        public const int HDM_SETITEM = 0x120C;
        public const int HDI_FORMAT = 0x4;
        public const int HDF_SORTUP = 0x400;
        public const int HDF_SORTDOWN = 0x200;
        public const int SHGFI_ICON = 0x100;
        public const int SHGFI_SMALLICON = 0x1;
        public const int SHGFI_USEFILEATTRIBUTES = 0x10;
        public const int FILE_ATTRIBUTE_DIRECTORY = 0x10;
        public const int FILE_ATTRIBUTE_NORMAL = 0x80;

        [StructLayout(LayoutKind.Sequential)]
        public struct HDITEM
        {
            public int mask;
            public int cxy;
            public IntPtr pszText;
            public IntPtr hbm;
            public int cchTextMax;
            public int fmt;
            public IntPtr lParam;
            public int iImage;
            public int iOrder;
            public int type;
            public IntPtr pvFilter;
            public int state;
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        public struct SHFILEINFO
        {
            public IntPtr hIcon;
            public int iIcon;
            public int dwAttributes;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)] public string szDisplayName;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 80)] public string szTypeName;
        }

        [DllImport("user32.dll", EntryPoint = "SendMessageW")]
        public static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll", EntryPoint = "SendMessageW")]
        public static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, ref HDITEM lParam);

        [DllImport("shell32.dll", EntryPoint = "SHGetFileInfoW", CharSet = CharSet.Unicode)]
        public static extern IntPtr SHGetFileInfo(string pszPath, int dwFileAttributes, ref SHFILEINFO psfi,
                                                  int cbFileInfo, int uFlags);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool DestroyIcon(IntPtr hIcon);
    }

    private void FoundFiles_DoubleClick(object? sender, EventArgs e)
    {
        OpenFileItem_Click(null, EventArgs.Empty);
    }

    private void OpenFileItem_Click(object? sender, EventArgs e)
    {
        if (FoundFiles.SelectedItems.Count > 0)
        {
            ListViewItem item = FoundFiles.SelectedItems[0];
            var startInfo = new ProcessStartInfo(item.SubItems[1].Text + item.Text);
            startInfo.Verb = "open";
            startInfo.WorkingDirectory = item.SubItems[1].Text;
            ShellExecute(startInfo);
        }
    }

    private void OpenFileLocationItem_Click(object? sender, EventArgs e)
    {
        if (FoundFiles.SelectedItems.Count > 0)
        {
            ListViewItem item = FoundFiles.SelectedItems[0];
            string param = string.Format("/n,/select,\"{0}{1}\"", item.SubItems[1].Text, item.Text);
            ShellExecute(new ProcessStartInfo("explorer.exe", param));
        }
    }

    private void ShellExecute(ProcessStartInfo startInfo)
    {
        startInfo.UseShellExecute = true;
        startInfo.ErrorDialog = true;
        startInfo.ErrorDialogParentHandle = Handle;
        try
        {
            Process? process = Process.Start(startInfo);
            if (process != null) process.Dispose();
        }
        catch (Win32Exception)
        {
            // The shell has already told the user what is wrong
        }
    }

    private void PopupMenu_Opening(object? sender, CancelEventArgs e)
    {
        OpenFileItem.Enabled = (FoundFiles.SelectedItems.Count > 0);
        OpenFileLocationItem.Enabled = (FoundFiles.SelectedItems.Count > 0);
        bool canExport = (FoundFiles.Items.Count > 0 && !FindFile.Busy);
        ExportCsvItem.Enabled = canExport;
        CopyListItem.Enabled = canExport;
    }

    public void EnableDoubleBuffer(ListView lv)
    {
        PropertyInfo? prop = typeof(Control).GetProperty(
            "DoubleBuffered",
            BindingFlags.Instance |
            BindingFlags.NonPublic);

        prop!.SetValue(lv, true, null);
    }

    private void MainForm_Load(object? sender, EventArgs e)
    {
        // Icon of the program (also the icon of FindFile.exe, see the project file)
        using (Stream? iconStream = typeof(MainForm).Assembly.GetManifestResourceStream(typeof(MainForm), "FindFile.ico"))
        {
            if (iconStream != null) Icon = new Icon(iconStream);
        }
        EnableDoubleBuffer(FoundFiles);
        FileIcons.ImageSize = SystemInformation.SmallIconSize;
        CreatedBeforeDate.Value = DateTime.Today;
        CreatedAfterDate.Value = DateTime.Today;
        CreatedBeforeTime.Value = DateTime.Now;
        CreatedAfterTime.Value = DateTime.Now;
        ModifiedBeforeDate.Value = DateTime.Today;
        ModifiedAfterDate.Value = DateTime.Today;
        ModifiedBeforeTime.Value = DateTime.Now;
        ModifiedAfterTime.Value = DateTime.Now;
        AccessedBeforeDate.Value = DateTime.Today;
        AccessedAfterDate.Value = DateTime.Today;
        AccessedBeforeTime.Value = DateTime.Now;
        AccessedAfterTime.Value = DateTime.Now;
        SizeMinUnit.SelectedIndex = 1;
        SizeMaxUnit.SelectedIndex = 1;
        // "Open" is the default item of the popup menu
        OpenFileItem.Font = new Font(OpenFileItem.Font, FontStyle.Bold);
        // Frames of the progress animation
        _progressFrames = new Image[ProgressImages.Images.Count];
        for (int i = 0; i < _progressFrames.Length; i++)
        {
            _progressFrames[i] = ProgressImages.Images[i];
        }
        ProgressImage.Image = _progressFrames[0];
        UpdateLocationColumn();
    }

    private void CBD_CheckedChanged(object? sender, EventArgs e)
    {
        CreatedBeforeDate.Enabled = CBD.Checked;
    }

    private void CBT_CheckedChanged(object? sender, EventArgs e)
    {
        CreatedBeforeTime.Enabled = CBT.Checked;
    }

    private void CAD_CheckedChanged(object? sender, EventArgs e)
    {
        CreatedAfterDate.Enabled = CAD.Checked;
    }

    private void CAT_CheckedChanged(object? sender, EventArgs e)
    {
        CreatedAfterTime.Enabled = CAT.Checked;
    }

    private void MBD_CheckedChanged(object? sender, EventArgs e)
    {
        ModifiedBeforeDate.Enabled = MBD.Checked;
    }

    private void MBT_CheckedChanged(object? sender, EventArgs e)
    {
        ModifiedBeforeTime.Enabled = MBT.Checked;
    }

    private void MAD_CheckedChanged(object? sender, EventArgs e)
    {
        ModifiedAfterDate.Enabled = MAD.Checked;
    }

    private void MAT_CheckedChanged(object? sender, EventArgs e)
    {
        ModifiedAfterTime.Enabled = MAT.Checked;
    }

    private void ABD_CheckedChanged(object? sender, EventArgs e)
    {
        AccessedBeforeDate.Enabled = ABD.Checked;
    }

    private void ABT_CheckedChanged(object? sender, EventArgs e)
    {
        AccessedBeforeTime.Enabled = ABT.Checked;
    }

    private void AAD_CheckedChanged(object? sender, EventArgs e)
    {
        AccessedAfterDate.Enabled = AAD.Checked;
    }

    private void AAT_CheckedChanged(object? sender, EventArgs e)
    {
        AccessedAfterTime.Enabled = AAT.Checked;
    }

    private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        if (FindFile.Busy) FindFile.Abort();
    }

    private void ProgressImageTimer_Tick(object? sender, EventArgs e)
    {
        ShowPendingFiles();
        _progressFrame = (_progressFrame + 1) % _progressFrames.Length;
        ProgressImage.Image = _progressFrames[_progressFrame];
        ProgressImage.Refresh();
    }

    private void FoundFiles_ClientSizeChanged(object? sender, EventArgs e)
    {
        UpdateLocationColumn();
    }

    /// <summary>
    /// Gives the Location column the width which is left by the other columns
    /// (this column has AutoSize = True in the Delphi demo).
    /// </summary>
    private void UpdateLocationColumn()
    {
        if (_updatingColumns) return;
        _updatingColumns = true;
        try
        {
            // Changing the width of a column can show or hide the scroll bars of the list,
            // which changes the width of its client area: hence the passes
            for (int pass = 1; pass <= 3; pass++)
            {
                int width = FoundFiles.ClientSize.Width - NameColumn.Width - SizeColumn.Width - ModifiedColumn.Width;
                if (width <= 0 || LocationColumn.Width == width) break;
                LocationColumn.Width = width;
            }
        }
        finally
        {
            _updatingColumns = false;
        }
    }
}
