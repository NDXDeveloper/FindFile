'------------------------------------------------------------------------------
'
'  FindFile - main window
'
'  Copyright (c) 2026 NdxDev (ndxdev@gmail.com)
'  Released under the MIT license, see LICENSE.txt
'
'  Based on the demo of TFindFile v4.12, a Delphi component by Kambiz R. Khojasteh
'
'------------------------------------------------------------------------------

Imports System.ComponentModel
Imports System.IO
Imports System.Runtime.InteropServices
Imports System.Text

Public Class MainForm

    Private Folders As Integer
    Private ReadOnly SearchWatch As New Stopwatch()
    Private SortedColumn As Integer = -1
    Private Descending As Boolean
    Private ProgressFrames As Image()
    Private ProgressFrame As Integer
    Private UpdatingColumns As Boolean

    ' Files found by the search which are not in the list yet. A Windows Forms list view is
    ' very slow when the items are added one by one, so the found files are added in batches
    ' while the search is running (see ShowPendingFiles).
    Private ReadOnly PendingFiles As New List(Of ListViewItem)()

    Private Shared Function GetAttributeStatus(cb As CheckBox) As FileAttributeStatus
        Select Case cb.CheckState
            Case CheckState.Unchecked
                Return FileAttributeStatus.Unset
            Case CheckState.Checked
                Return FileAttributeStatus.Set
            Case Else
                Return FileAttributeStatus.Ignore
        End Select
    End Function

    Private Sub FindButton_Click(sender As Object, e As EventArgs) Handles FindButton.Click
        ' Sets FindFile properties
        FindFile.Threaded = Threaded.Checked
        ' - Name & Location
        With FindFile.Criteria.Files
            .FileName = FileNameEdit.Text
            .Location = LocationEdit.Text
            .Subfolders = Subfolders.Checked
            .Filters.Assign(Filters.Lines)
        End With
        ' - Containing Text
        With FindFile.Criteria.Content
            .Phrase = PhraseEdit.Text
            .Options = ContentSearchOptions.None
            If CaseSensitive.Checked Then .Options = .Options Or ContentSearchOptions.CaseSensitive
            If WholeWord.Checked Then .Options = .Options Or ContentSearchOptions.WholeWord
            If Negate.Checked Then .Options = .Options Or ContentSearchOptions.Negate
        End With
        ' - Attributes
        With FindFile.Criteria.Attributes
            .Archive = GetAttributeStatus(ArchiveAttr)
            .ReadOnly = GetAttributeStatus(ReadonlyAttr)
            .Hidden = GetAttributeStatus(HiddenAttr)
            .System = GetAttributeStatus(SystemAttr)
            .Directory = GetAttributeStatus(DirectoryAttr)
            .Compressed = GetAttributeStatus(CompressedAttr)
            .Encrypted = GetAttributeStatus(EncryptedAttr)
            .Offline = GetAttributeStatus(OfflineAttr)
            .ReparsePoint = GetAttributeStatus(ReparsePointAttr)
            .SparseFile = GetAttributeStatus(SparseFileAttr)
            .Temporary = GetAttributeStatus(TemporaryAttr)
            .Device = GetAttributeStatus(DeviceAttr)
            .Normal = GetAttributeStatus(NormalAttr)
            .Virtual = GetAttributeStatus(VirtualAttr)
            .NotContentIndexed = GetAttributeStatus(NotContentIndexedAttr)
        End With
        ' - Size ranges
        With FindFile.Criteria.Size
            .Min = CLng(SizeMin.Value)
            Select Case SizeMinUnit.SelectedIndex
                Case 1 : .Min *= 1024L
                Case 2 : .Min *= 1024L * 1024L
                Case 3 : .Min *= 1024L * 1024L * 1024L
            End Select
            .Max = CLng(SizeMax.Value)
            Select Case SizeMaxUnit.SelectedIndex
                Case 1 : .Max *= 1024L
                Case 2 : .Max *= 1024L * 1024L
                Case 3 : .Max *= 1024L * 1024L * 1024L
            End Select
        End With
        ' - TimeStamp ranges
        With FindFile.Criteria.TimeStamp
            .Clear()
            ' Created on
            If CBD.Checked Then .CreatedBefore = CreatedBeforeDate.Value.Date
            If CBT.Checked Then .CreatedBefore = .CreatedBefore + CreatedBeforeTime.Value.TimeOfDay
            If CAD.Checked Then .CreatedAfter = CreatedAfterDate.Value.Date
            If CAT.Checked Then .CreatedAfter = .CreatedAfter + CreatedAfterTime.Value.TimeOfDay
            ' Modified on
            If MBD.Checked Then .ModifiedBefore = ModifiedBeforeDate.Value.Date
            If MBT.Checked Then .ModifiedBefore = .ModifiedBefore + ModifiedBeforeTime.Value.TimeOfDay
            If MAD.Checked Then .ModifiedAfter = ModifiedAfterDate.Value.Date
            If MAT.Checked Then .ModifiedAfter = .ModifiedAfter + ModifiedAfterTime.Value.TimeOfDay
            ' Accessed on
            If ABD.Checked Then .AccessedBefore = AccessedBeforeDate.Value.Date
            If ABT.Checked Then .AccessedBefore = .AccessedBefore + AccessedBeforeTime.Value.TimeOfDay
            If AAD.Checked Then .AccessedAfter = AccessedAfterDate.Value.Date
            If AAT.Checked Then .AccessedAfter = .AccessedAfter + AccessedAfterTime.Value.TimeOfDay
        End With
        PageControl.Enabled = False

        ' Begins search
        FindFile.Execute()
    End Sub

    Private Sub StopButton_Click(sender As Object, e As EventArgs) Handles StopButton.Click
        FindFile.Abort()
        StatusBar.Text = "Cancelling search, please wait..."
    End Sub

    Private Sub FindFile_SearchBegin(sender As Object, e As EventArgs) Handles FindFile.SearchBegin
        Folders = 0
        SortedColumn = -1
        FoundFiles.ListViewItemSorter = Nothing
        UpdateSortArrow()
        PendingFiles.Clear()
        FoundFiles.BeginUpdate()
        FoundFiles.Items.Clear()
        FoundFiles.EndUpdate()
        FindButton.Enabled = False
        StopButton.Enabled = True
        Threaded.Enabled = False
        ProgressImagePanel.Visible = True
        ProgressImageTimer.Enabled = True
        SearchWatch.Restart()
    End Sub

    Private Sub FindFile_SearchFinish(sender As Object, e As EventArgs) Handles FindFile.SearchFinish
        ShowPendingFiles()
        Dim status = String.Format("{0} folder(s) searched and {1} file(s) found - {2:F3} second(s)",
                                   Folders, FoundFiles.Items.Count, SearchWatch.Elapsed.TotalSeconds)
        If FindFile.Aborted Then status = "Search cancelled - " & status
        StatusBar.Text = status
        ProgressImageTimer.Enabled = False
        ProgressImagePanel.Visible = False
        Threaded.Enabled = True
        StopButton.Enabled = False
        FindButton.Enabled = True
        PageControl.Enabled = True
    End Sub

    ' NOTE: FindFile.SynchronizingObject is set to the form (see the designer file). Thanks
    ' to this the handlers of the FolderChange and FileMatch events run in the thread of
    ' the form, even in threaded mode, and they can use the controls.

    Private Sub FindFile_FolderChange(sender As Object, e As FolderChangeEventArgs) Handles FindFile.FolderChange
        Folders += 1
        StatusBar.Text = e.Folder
        If Not FindFile.Threaded Then Application.DoEvents()
    End Sub

    Private Sub FindFile_FileMatch(sender As Object, e As FileMatchEventArgs) Handles FindFile.FileMatch
        Dim fileInfo = e.FileInfo
        Dim item As New ListViewItem(fileInfo.Name, GetIconIndex(fileInfo))
        ' The details are kept for sorting and exporting on the real size and date
        item.Tag = fileInfo
        item.SubItems.Add(fileInfo.Location)
        If (fileInfo.Attributes And FileAttributes.Directory) <> 0 Then
            item.SubItems.Add("Folder")
        Else
            item.SubItems.Add(FormatFileSize(fileInfo.Size))
        End If
        item.SubItems.Add(fileInfo.ModifiedTime.ToString("G"))
        PendingFiles.Add(item)
        If Not FindFile.Threaded Then Application.DoEvents()
    End Sub

    ''' <summary>
    ''' Adds to the list the files found since the last call. Called by the timer of the
    ''' progress animation, and when the search is finished.
    ''' </summary>
    Private Sub ShowPendingFiles()
        If PendingFiles.Count = 0 Then Return
        FoundFiles.BeginUpdate()
        FoundFiles.Items.AddRange(PendingFiles.ToArray())
        FoundFiles.EndUpdate()
        PendingFiles.Clear()
    End Sub

    Private Sub FoundFiles_ColumnClick(sender As Object, e As ColumnClickEventArgs) Handles FoundFiles.ColumnClick
        If Not FindFile.Busy Then
            If e.Column <> SortedColumn Then
                SortedColumn = e.Column
                Descending = False
            Else
                Descending = Not Descending
            End If
            ' Assigning the sorter sorts the list
            FoundFiles.ListViewItemSorter = New FoundFilesComparer(SortedColumn, Descending)
            UpdateSortArrow()
        Else
            MessageBox.Show(Me, "Cannot sort the list while a search is in progress.", "Warning",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    ''' <summary>
    ''' Compares the items of the list on the sorted column: the Size and Modified columns
    ''' are compared on the real size and date of the files, the other ones on their text.
    ''' </summary>
    Private NotInheritable Class FoundFilesComparer
        Implements IComparer

        Private Const SizeColumnIndex As Integer = 2
        Private Const ModifiedColumnIndex As Integer = 3

        Private ReadOnly fColumn As Integer
        Private ReadOnly fDescending As Boolean

        Public Sub New(column As Integer, descending As Boolean)
            fColumn = column
            fDescending = descending
        End Sub

        ' Folders have no size: they come before the files
        Private Shared Function SizeKey(info As FileDetails) As Long
            If (info.Attributes And FileAttributes.Directory) <> 0 Then Return -1
            Return info.Size
        End Function

        Public Function Compare(x As Object, y As Object) As Integer Implements IComparer.Compare
            Dim item1 = DirectCast(x, ListViewItem)
            Dim item2 = DirectCast(y, ListViewItem)
            Dim result = 0
            If (fColumn = SizeColumnIndex OrElse fColumn = ModifiedColumnIndex) AndAlso
               TypeOf item1.Tag Is FileDetails AndAlso TypeOf item2.Tag Is FileDetails Then
                Dim info1 = DirectCast(item1.Tag, FileDetails)
                Dim info2 = DirectCast(item2.Tag, FileDetails)
                If fColumn = SizeColumnIndex Then
                    result = SizeKey(info1).CompareTo(SizeKey(info2))
                Else
                    result = info1.ModifiedTime.CompareTo(info2.ModifiedTime)
                End If
            Else
                ' SubItems(0) is the caption of the item
                result = String.Compare(item1.SubItems(fColumn).Text, item2.SubItems(fColumn).Text,
                                        StringComparison.OrdinalIgnoreCase)
            End If
            If fDescending Then result = -result
            ' Equal items are always listed by name, then by location
            If result = 0 Then result = String.Compare(item1.Text, item2.Text, StringComparison.OrdinalIgnoreCase)
            If result = 0 Then
                result = String.Compare(item1.SubItems(1).Text, item2.SubItems(1).Text,
                                        StringComparison.OrdinalIgnoreCase)
            End If
            Return result
        End Function

    End Class

    ''' <summary>
    ''' Shows the sort arrow in the header of the sorted column, and removes it from the others.
    ''' </summary>
    Private Sub UpdateSortArrow()
        If Not FoundFiles.IsHandleCreated Then Return
        Dim header = UnsafeNativeMethods.SendMessage(FoundFiles.Handle, UnsafeNativeMethods.LVM_GETHEADER,
                                                     IntPtr.Zero, IntPtr.Zero)
        If header = IntPtr.Zero Then Return
        For i = 0 To FoundFiles.Columns.Count - 1
            Dim headerItem As New UnsafeNativeMethods.HDITEM()
            headerItem.mask = UnsafeNativeMethods.HDI_FORMAT
            If UnsafeNativeMethods.SendMessage(header, UnsafeNativeMethods.HDM_GETITEM, New IntPtr(i), headerItem) = IntPtr.Zero Then
                Continue For
            End If
            headerItem.fmt = headerItem.fmt And Not (UnsafeNativeMethods.HDF_SORTUP Or UnsafeNativeMethods.HDF_SORTDOWN)
            If i = SortedColumn Then
                headerItem.fmt = headerItem.fmt Or
                    If(Descending, UnsafeNativeMethods.HDF_SORTDOWN, UnsafeNativeMethods.HDF_SORTUP)
            End If
            UnsafeNativeMethods.SendMessage(header, UnsafeNativeMethods.HDM_SETITEM, New IntPtr(i), headerItem)
        Next
    End Sub

    ' --- Icons of the files ---

    ' Index in FileIcons of the icon of each extension already met (lower case)
    Private ReadOnly IconIndexes As New Dictionary(Of String, Integer)(StringComparer.OrdinalIgnoreCase)
    Private Const FolderIconKey As String = "\"
    Private Const MaxFileIcons As Integer = 500

    ''' <summary>
    ''' Returns the index of the system icon for the kind of the file (by extension, the file
    ''' itself is not read), or -1 when there is none.
    ''' </summary>
    Private Function GetIconIndex(info As FileDetails) As Integer
        Dim isFolder = (info.Attributes And FileAttributes.Directory) <> 0
        Dim key = FolderIconKey
        If Not isFolder Then
            Dim dot = info.Name.LastIndexOf("."c)
            key = If(dot >= 0, info.Name.Substring(dot), String.Empty)
        End If
        Dim index As Integer
        If IconIndexes.TryGetValue(key, index) Then Return index
        ' Beyond a reasonable number of different extensions, the generic icon is used
        If IconIndexes.Count >= MaxFileIcons AndAlso Not isFolder AndAlso key.Length > 0 Then
            key = String.Empty
            If IconIndexes.TryGetValue(key, index) Then Return index
        End If
        index = -1
        Dim shellInfo As New UnsafeNativeMethods.SHFILEINFO()
        Dim result = UnsafeNativeMethods.SHGetFileInfo(
            If(isFolder, "folder", "file" & key),
            If(isFolder, UnsafeNativeMethods.FILE_ATTRIBUTE_DIRECTORY, UnsafeNativeMethods.FILE_ATTRIBUTE_NORMAL),
            shellInfo, Marshal.SizeOf(GetType(UnsafeNativeMethods.SHFILEINFO)),
            UnsafeNativeMethods.SHGFI_ICON Or UnsafeNativeMethods.SHGFI_SMALLICON Or UnsafeNativeMethods.SHGFI_USEFILEATTRIBUTES)
        If result <> IntPtr.Zero AndAlso shellInfo.hIcon <> IntPtr.Zero Then
            Try
                Using fileIcon = Icon.FromHandle(shellInfo.hIcon)
                    FileIcons.Images.Add(fileIcon)
                End Using
                index = FileIcons.Images.Count - 1
            Finally
                UnsafeNativeMethods.DestroyIcon(shellInfo.hIcon)
            End Try
        End If
        IconIndexes(key) = index
        Return index
    End Function

    ' --- Browse button ---

    Private Sub BrowseButton_Click(sender As Object, e As EventArgs) Handles BrowseButton.Click
        If FolderDialog.ShowDialog(Me) <> DialogResult.OK Then Return
        Dim folder = FolderDialog.SelectedPath
        Dim locations = LocationEdit.Text.Trim()
        If locations.Length = 0 Then
            LocationEdit.Text = folder
        Else
            ' The folder is added to the list, unless it is already there
            For Each existing In locations.Split(";"c)
                If String.Equals(existing.Trim().TrimEnd("\"c), folder.TrimEnd("\"c), StringComparison.OrdinalIgnoreCase) Then
                    LocationEdit.Focus()
                    Return
                End If
            Next
            LocationEdit.Text = locations.TrimEnd(";"c) & ";" & folder
        End If
        LocationEdit.Focus()
        LocationEdit.SelectionStart = LocationEdit.TextLength
    End Sub

    ' --- F5 starts the search again ---

    Private Sub MainForm_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        If e.KeyCode = Keys.F5 AndAlso e.Modifiers = Keys.None Then
            e.Handled = True
            If FindButton.Enabled AndAlso Not FindFile.Busy Then FindButton.PerformClick()
        End If
    End Sub

    ' --- Export of the list ---

    ''' <summary>
    ''' Returns the list as text, one file per line, in the order shown. The size is in bytes
    ''' (empty for a folder) and the date is written as yyyy-MM-dd HH:mm:ss.
    ''' </summary>
    Private Function BuildListText(separator As String) As String
        Dim text As New StringBuilder()
        text.Append("Name").Append(separator).Append("Location").Append(separator)
        text.Append("Size (bytes)").Append(separator).Append("Modified").AppendLine()
        For Each item As ListViewItem In FoundFiles.Items
            Dim size = String.Empty
            Dim modified = item.SubItems(3).Text
            If TypeOf item.Tag Is FileDetails Then
                Dim info = DirectCast(item.Tag, FileDetails)
                If (info.Attributes And FileAttributes.Directory) = 0 Then
                    size = info.Size.ToString(Globalization.CultureInfo.InvariantCulture)
                End If
                modified = info.ModifiedTime.ToString("yyyy-MM-dd HH:mm:ss", Globalization.CultureInfo.InvariantCulture)
            End If
            text.Append(QuoteField(item.Text, separator)).Append(separator)
            text.Append(QuoteField(item.SubItems(1).Text, separator)).Append(separator)
            text.Append(size).Append(separator).Append(modified).AppendLine()
        Next
        Return text.ToString()
    End Function

    Private Shared Function QuoteField(value As String, separator As String) As String
        If value.IndexOf(separator, StringComparison.Ordinal) < 0 AndAlso
           value.IndexOfAny(New Char() {""""c, ControlChars.Cr, ControlChars.Lf}) < 0 Then Return value
        Return """" & value.Replace("""", """""") & """"
    End Function

    Private Sub ExportCsvItem_Click(sender As Object, e As EventArgs) Handles ExportCsvItem.Click
        If FoundFiles.Items.Count = 0 OrElse FindFile.Busy Then Return
        If ExportDialog.ShowDialog(Me) <> DialogResult.OK Then Return
        Try
            ' The list separator of Windows is the one Excel expects (";" in French);
            ' UTF-8 with a byte order mark keeps the accented characters in Excel
            Dim separator = Globalization.CultureInfo.CurrentCulture.TextInfo.ListSeparator
            File.WriteAllText(ExportDialog.FileName, BuildListText(separator), New UTF8Encoding(True))
            StatusBar.Text = String.Format("{0} file(s) exported to {1}", FoundFiles.Items.Count, ExportDialog.FileName)
        Catch ex As Exception When TypeOf ex Is IOException OrElse TypeOf ex Is UnauthorizedAccessException OrElse
                                   TypeOf ex Is NotSupportedException OrElse TypeOf ex Is Security.SecurityException
            MessageBox.Show(Me, "Cannot write the file:" & Environment.NewLine & ex.Message, "Export",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub CopyListItem_Click(sender As Object, e As EventArgs) Handles CopyListItem.Click
        If FoundFiles.Items.Count = 0 OrElse FindFile.Busy Then Return
        Try
            ' Tab separated: can be pasted in a spreadsheet as it is
            Clipboard.SetText(BuildListText(ControlChars.Tab))
            StatusBar.Text = String.Format("{0} file(s) copied to the clipboard", FoundFiles.Items.Count)
        Catch ex As ExternalException
            MessageBox.Show(Me, "Cannot access the clipboard:" & Environment.NewLine & ex.Message, "Copy",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ''' <summary>
    ''' Windows functions used by the form (sort arrow of the header, icons of the files).
    ''' </summary>
    Private NotInheritable Class UnsafeNativeMethods

        Private Sub New()
        End Sub

        Public Const LVM_GETHEADER As Integer = &H101F
        Public Const HDM_GETITEM As Integer = &H120B
        Public Const HDM_SETITEM As Integer = &H120C
        Public Const HDI_FORMAT As Integer = &H4
        Public Const HDF_SORTUP As Integer = &H400
        Public Const HDF_SORTDOWN As Integer = &H200
        Public Const SHGFI_ICON As Integer = &H100
        Public Const SHGFI_SMALLICON As Integer = &H1
        Public Const SHGFI_USEFILEATTRIBUTES As Integer = &H10
        Public Const FILE_ATTRIBUTE_DIRECTORY As Integer = &H10
        Public Const FILE_ATTRIBUTE_NORMAL As Integer = &H80

        <StructLayout(LayoutKind.Sequential)>
        Public Structure HDITEM
            Public mask As Integer
            Public cxy As Integer
            Public pszText As IntPtr
            Public hbm As IntPtr
            Public cchTextMax As Integer
            Public fmt As Integer
            Public lParam As IntPtr
            Public iImage As Integer
            Public iOrder As Integer
            Public type As Integer
            Public pvFilter As IntPtr
            Public state As Integer
        End Structure

        <StructLayout(LayoutKind.Sequential, CharSet:=CharSet.Unicode)>
        Public Structure SHFILEINFO
            Public hIcon As IntPtr
            Public iIcon As Integer
            Public dwAttributes As Integer
            <MarshalAs(UnmanagedType.ByValTStr, SizeConst:=260)> Public szDisplayName As String
            <MarshalAs(UnmanagedType.ByValTStr, SizeConst:=80)> Public szTypeName As String
        End Structure

        <DllImport("user32.dll", EntryPoint:="SendMessageW")>
        Public Shared Function SendMessage(hWnd As IntPtr, msg As Integer, wParam As IntPtr, lParam As IntPtr) As IntPtr
        End Function

        <DllImport("user32.dll", EntryPoint:="SendMessageW")>
        Public Shared Function SendMessage(hWnd As IntPtr, msg As Integer, wParam As IntPtr, ByRef lParam As HDITEM) As IntPtr
        End Function

        <DllImport("shell32.dll", EntryPoint:="SHGetFileInfoW", CharSet:=CharSet.Unicode)>
        Public Shared Function SHGetFileInfo(pszPath As String, dwFileAttributes As Integer, ByRef psfi As SHFILEINFO,
                                             cbFileInfo As Integer, uFlags As Integer) As IntPtr
        End Function

        <DllImport("user32.dll")>
        Public Shared Function DestroyIcon(hIcon As IntPtr) As <MarshalAs(UnmanagedType.Bool)> Boolean
        End Function

    End Class

    Private Sub FoundFiles_DoubleClick(sender As Object, e As EventArgs) Handles FoundFiles.DoubleClick
        OpenFileItem_Click(Nothing, EventArgs.Empty)
    End Sub

    Private Sub OpenFileItem_Click(sender As Object, e As EventArgs) Handles OpenFileItem.Click
        If FoundFiles.SelectedItems.Count > 0 Then
            With FoundFiles.SelectedItems(0)
                Dim startInfo As New ProcessStartInfo(.SubItems(1).Text & .Text)
                startInfo.Verb = "open"
                startInfo.WorkingDirectory = .SubItems(1).Text
                ShellExecute(startInfo)
            End With
        End If
    End Sub

    Private Sub OpenFileLocationItem_Click(sender As Object, e As EventArgs) Handles OpenFileLocationItem.Click
        If FoundFiles.SelectedItems.Count > 0 Then
            Dim param As String
            With FoundFiles.SelectedItems(0)
                param = String.Format("/n,/select,""{0}{1}""", .SubItems(1).Text, .Text)
            End With
            ShellExecute(New ProcessStartInfo("explorer.exe", param))
        End If
    End Sub

    Private Sub ShellExecute(startInfo As ProcessStartInfo)
        startInfo.UseShellExecute = True
        startInfo.ErrorDialog = True
        startInfo.ErrorDialogParentHandle = Handle
        Try
            Dim process = Diagnostics.Process.Start(startInfo)
            If process IsNot Nothing Then process.Dispose()
        Catch ex As Win32Exception
            ' The shell has already told the user what is wrong
        End Try
    End Sub

    Private Sub PopupMenu_Opening(sender As Object, e As CancelEventArgs) Handles PopupMenu.Opening
        OpenFileItem.Enabled = (FoundFiles.SelectedItems.Count > 0)
        OpenFileLocationItem.Enabled = (FoundFiles.SelectedItems.Count > 0)
        Dim canExport = (FoundFiles.Items.Count > 0 AndAlso Not FindFile.Busy)
        ExportCsvItem.Enabled = canExport
        CopyListItem.Enabled = canExport
    End Sub

    Public Sub EnableDoubleBuffer(lv As ListView)

        Dim prop = GetType(Control).GetProperty(
        "DoubleBuffered",
        Reflection.BindingFlags.Instance Or
        Reflection.BindingFlags.NonPublic)

        prop.SetValue(lv, True, Nothing)

    End Sub
    Private Sub MainForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Icon of the program (also the icon of FindFile.exe, see the project file)
        Using iconStream = GetType(MainForm).Assembly.GetManifestResourceStream(GetType(MainForm), "FindFile.ico")
            If iconStream IsNot Nothing Then Me.Icon = New System.Drawing.Icon(iconStream)
        End Using
        EnableDoubleBuffer(FoundFiles)
        FileIcons.ImageSize = SystemInformation.SmallIconSize
        CreatedBeforeDate.Value = Date.Today
        CreatedAfterDate.Value = Date.Today
        CreatedBeforeTime.Value = Date.Now
        CreatedAfterTime.Value = Date.Now
        ModifiedBeforeDate.Value = Date.Today
        ModifiedAfterDate.Value = Date.Today
        ModifiedBeforeTime.Value = Date.Now
        ModifiedAfterTime.Value = Date.Now
        AccessedBeforeDate.Value = Date.Today
        AccessedAfterDate.Value = Date.Today
        AccessedBeforeTime.Value = Date.Now
        AccessedAfterTime.Value = Date.Now
        SizeMinUnit.SelectedIndex = 1
        SizeMaxUnit.SelectedIndex = 1
        ' "Open" is the default item of the popup menu
        OpenFileItem.Font = New Font(OpenFileItem.Font, FontStyle.Bold)
        ' Frames of the progress animation
        ProgressFrames = New Image(ProgressImages.Images.Count - 1) {}
        For i = 0 To ProgressFrames.Length - 1
            ProgressFrames(i) = ProgressImages.Images(i)
        Next
        ProgressImage.Image = ProgressFrames(0)
        UpdateLocationColumn()
    End Sub

    Private Sub CBD_CheckedChanged(sender As Object, e As EventArgs) Handles CBD.CheckedChanged
        CreatedBeforeDate.Enabled = CBD.Checked
    End Sub

    Private Sub CBT_CheckedChanged(sender As Object, e As EventArgs) Handles CBT.CheckedChanged
        CreatedBeforeTime.Enabled = CBT.Checked
    End Sub

    Private Sub CAD_CheckedChanged(sender As Object, e As EventArgs) Handles CAD.CheckedChanged
        CreatedAfterDate.Enabled = CAD.Checked
    End Sub

    Private Sub CAT_CheckedChanged(sender As Object, e As EventArgs) Handles CAT.CheckedChanged
        CreatedAfterTime.Enabled = CAT.Checked
    End Sub

    Private Sub MBD_CheckedChanged(sender As Object, e As EventArgs) Handles MBD.CheckedChanged
        ModifiedBeforeDate.Enabled = MBD.Checked
    End Sub

    Private Sub MBT_CheckedChanged(sender As Object, e As EventArgs) Handles MBT.CheckedChanged
        ModifiedBeforeTime.Enabled = MBT.Checked
    End Sub

    Private Sub MAD_CheckedChanged(sender As Object, e As EventArgs) Handles MAD.CheckedChanged
        ModifiedAfterDate.Enabled = MAD.Checked
    End Sub

    Private Sub MAT_CheckedChanged(sender As Object, e As EventArgs) Handles MAT.CheckedChanged
        ModifiedAfterTime.Enabled = MAT.Checked
    End Sub

    Private Sub ABD_CheckedChanged(sender As Object, e As EventArgs) Handles ABD.CheckedChanged
        AccessedBeforeDate.Enabled = ABD.Checked
    End Sub

    Private Sub ABT_CheckedChanged(sender As Object, e As EventArgs) Handles ABT.CheckedChanged
        AccessedBeforeTime.Enabled = ABT.Checked
    End Sub

    Private Sub AAD_CheckedChanged(sender As Object, e As EventArgs) Handles AAD.CheckedChanged
        AccessedAfterDate.Enabled = AAD.Checked
    End Sub

    Private Sub AAT_CheckedChanged(sender As Object, e As EventArgs) Handles AAT.CheckedChanged
        AccessedAfterTime.Enabled = AAT.Checked
    End Sub

    Private Sub MainForm_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        If FindFile.Busy Then FindFile.Abort()
    End Sub

    Private Sub ProgressImageTimer_Tick(sender As Object, e As EventArgs) Handles ProgressImageTimer.Tick
        ShowPendingFiles()
        ProgressFrame = (ProgressFrame + 1) Mod ProgressFrames.Length
        ProgressImage.Image = ProgressFrames(ProgressFrame)
        ProgressImage.Refresh()
    End Sub

    Private Sub FoundFiles_ClientSizeChanged(sender As Object, e As EventArgs) Handles FoundFiles.ClientSizeChanged
        UpdateLocationColumn()
    End Sub

    ''' <summary>
    ''' Gives the Location column the width which is left by the other columns
    ''' (this column has AutoSize = True in the Delphi demo).
    ''' </summary>
    Private Sub UpdateLocationColumn()
        If UpdatingColumns Then Return
        UpdatingColumns = True
        Try
            ' Changing the width of a column can show or hide the scroll bars of the list,
            ' which changes the width of its client area: hence the passes
            For pass = 1 To 3
                Dim width = FoundFiles.ClientSize.Width - NameColumn.Width - SizeColumn.Width - ModifiedColumn.Width
                If width <= 0 OrElse LocationColumn.Width = width Then Exit For
                LocationColumn.Width = width
            Next
        Finally
            UpdatingColumns = False
        End Try
    End Sub

End Class
