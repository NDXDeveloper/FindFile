'------------------------------------------------------------------------------
'
'  FindFile - search component
'
'  Copyright (c) 2026 NdxDev (ndxdev@gmail.com)
'  Released under the MIT license, see LICENSE.txt
'
'  VB.NET port of TFindFile v4.12, a Delphi component by Kambiz R. Khojasteh
'
'------------------------------------------------------------------------------

Imports System.Collections.ObjectModel
Imports System.IO

''' <summary>
''' Desired status of a file attribute for the target files (TFileAttributeStatus).
''' </summary>
Public Enum FileAttributeStatus
    ''' <summary>This file attribute has no effect on the search result.</summary>
    Ignore
    ''' <summary>The file must have this file attribute to satisfy the search conditions.</summary>
    [Set]
    ''' <summary>The file must not have this file attribute to satisfy the search conditions.</summary>
    Unset
    ''' <summary>The file must have at least one of the file attributes that are flagged AnySet.</summary>
    AnySet
    ''' <summary>The file must not have at least one of the file attributes that are flagged AnyUnset.</summary>
    AnyUnset
End Enum

''' <summary>
''' Options of the content search (TContentSearchOptions).
''' </summary>
<Flags>
Public Enum ContentSearchOptions
    ''' <summary>No option.</summary>
    None = 0
    ''' <summary>Performs a case sensitive search to locate the phrase inside the files.</summary>
    CaseSensitive = 1
    ''' <summary>Searches for whole words only.</summary>
    WholeWord = 2
    ''' <summary>Accepts the files that do not contain the phrase.</summary>
    Negate = 4
End Enum

''' <summary>
''' Tells the component how to bypass a folder and/or its subfolders (TFolderIgnore).
''' </summary>
Public Enum FolderIgnore
    ''' <summary>Search continues into the folder and its subfolders.</summary>
    None
    ''' <summary>The folder is ignored but the search continues into its subfolders.</summary>
    JustThis
    ''' <summary>The folder is searched but its subfolders are ignored.</summary>
    JustSubfolders
    ''' <summary>The folder and its subfolders are not searched.</summary>
    ThisAndSubfolders
End Enum

''' <summary>
''' Information regarding a matched file (TFileDetails).
''' </summary>
Public Structure FileDetails

    Public Sub New(location As String, name As String, attributes As FileAttributes, size As Long,
                   createdTime As Date, modifiedTime As Date, accessedTime As Date)
        Me.Location = location
        Me.Name = name
        Me.Attributes = attributes
        Me.Size = size
        Me.CreatedTime = createdTime
        Me.ModifiedTime = modifiedTime
        Me.AccessedTime = accessedTime
    End Sub

    ''' <summary>Folder of the file, including the trailing backslash.</summary>
    Public ReadOnly Property Location As String

    ''' <summary>Name of the file, without its folder.</summary>
    Public ReadOnly Property Name As String

    ''' <summary>Attributes of the file, as reported by the file system.</summary>
    Public ReadOnly Property Attributes As FileAttributes

    ''' <summary>Size of the file in bytes.</summary>
    Public ReadOnly Property Size As Long

    ''' <summary>Creation date and time of the file (local time).</summary>
    Public ReadOnly Property CreatedTime As Date

    ''' <summary>Last modification date and time of the file (local time).</summary>
    Public ReadOnly Property ModifiedTime As Date

    ''' <summary>Last access date and time of the file (local time).</summary>
    Public ReadOnly Property AccessedTime As Date

End Structure

''' <summary>
''' Data of the <see cref="FindFile.FileMatch"/> event.
''' </summary>
Public Class FileMatchEventArgs
    Inherits EventArgs

    Public Sub New(fileInfo As FileDetails)
        Me.FileInfo = fileInfo
    End Sub

    ''' <summary>Information regarding the matched file.</summary>
    Public ReadOnly Property FileInfo As FileDetails

End Class

''' <summary>
''' Data of the <see cref="FindFile.FolderChange"/> event.
''' </summary>
Public Class FolderChangeEventArgs
    Inherits EventArgs

    Public Sub New(folder As String)
        Me.Folder = folder
    End Sub

    ''' <summary>Folder the component begins to search in, including the trailing backslash.</summary>
    Public ReadOnly Property Folder As String

    ''' <summary>Set this property to bypass the folder and/or its subfolders.</summary>
    Public Property IgnoreFolder As FolderIgnore = FolderIgnore.None

End Class

''' <summary>Handler of the <see cref="FindFile.FileMatch"/> event (TFileMatchEvent).</summary>
Public Delegate Sub FileMatchEventHandler(sender As Object, e As FileMatchEventArgs)

''' <summary>Handler of the <see cref="FindFile.FolderChange"/> event (TFolderChangeEvent).</summary>
Public Delegate Sub FolderChangeEventHandler(sender As Object, e As FolderChangeEventArgs)

''' <summary>
''' List of strings that raises an event when its content changes
''' (plays the role of the Delphi TStringList and its OnChange event).
''' </summary>
Public Class StringList
    Inherits Collection(Of String)

    Private fUpdateCount As Integer
    Private fChangePending As Boolean

    ''' <summary>Occurs when the content of the list has changed.</summary>
    Public Event Changed As EventHandler

    ''' <summary>Adds several strings to the list.</summary>
    Public Sub AddRange(items As String())
        AddRange(DirectCast(items, IEnumerable(Of String)))
    End Sub

    ''' <summary>Adds several strings to the list.</summary>
    Public Sub AddRange(items As IEnumerable(Of String))
        If items Is Nothing Then Return
        fUpdateCount += 1
        Try
            For Each value In New List(Of String)(items)
                Add(value)
            Next
        Finally
            EndUpdate()
        End Try
    End Sub

    ''' <summary>Replaces the content of the list with the given strings.</summary>
    Public Sub Assign(items As IEnumerable(Of String))
        If items Is Me Then Return
        Dim copy = If(items Is Nothing, New List(Of String)(), New List(Of String)(items))
        fUpdateCount += 1
        Try
            Clear()
            For Each value In copy
                Add(value)
            Next
        Finally
            EndUpdate()
        End Try
    End Sub

    Private Sub EndUpdate()
        fUpdateCount -= 1
        If fUpdateCount = 0 AndAlso fChangePending Then OnChanged(EventArgs.Empty)
    End Sub

    ''' <summary>Raises the <see cref="Changed"/> event.</summary>
    Protected Overridable Sub OnChanged(e As EventArgs)
        If fUpdateCount > 0 Then
            fChangePending = True
        Else
            fChangePending = False
            RaiseEvent Changed(Me, e)
        End If
    End Sub

    Protected Overrides Sub InsertItem(index As Integer, item As String)
        MyBase.InsertItem(index, If(item, String.Empty))
        OnChanged(EventArgs.Empty)
    End Sub

    Protected Overrides Sub SetItem(index As Integer, item As String)
        MyBase.SetItem(index, If(item, String.Empty))
        OnChanged(EventArgs.Empty)
    End Sub

    Protected Overrides Sub RemoveItem(index As Integer)
        MyBase.RemoveItem(index)
        OnChanged(EventArgs.Empty)
    End Sub

    Protected Overrides Sub ClearItems()
        MyBase.ClearItems()
        OnChanged(EventArgs.Empty)
    End Sub

End Class

''' <summary>
''' A folder to search in, along with its file masks and directory levels (TTargetPath).
''' </summary>
Friend NotInheritable Class TargetPath

    Private ReadOnly fFileMasks As New List(Of String)()

    Public Property Folder As String = String.Empty
    Public Property Recursive As Boolean
    Public Property MinLevel As Integer
    Public Property MaxLevel As Integer

    Public ReadOnly Property FileMasks As List(Of String)
        Get
            Return fFileMasks
        End Get
    End Property

    ''' <summary>
    ''' Adds a file mask to the folder. A mask which is already in the list is ignored, so that
    ''' a file cannot be reported twice by the same mask (the Delphi code declares the list
    ''' with Duplicates = dupIgnore and CaseSensitive = False).
    ''' </summary>
    Public Sub AddFileMask(fileMask As String)
        For Each mask In fFileMasks
            If String.Equals(mask, fileMask, StringComparison.OrdinalIgnoreCase) Then Return
        Next
        fFileMasks.Add(fileMask)
    End Sub

End Class

''' <summary>
''' The folders to search in, built from the file criteria (TTargetPaths).
''' </summary>
Friend NotInheritable Class TargetPaths
    Inherits List(Of TargetPath)

    Public Function FindFolder(folder As String) As TargetPath
        For Each target In Me
            If String.Equals(target.Folder, folder, StringComparison.OrdinalIgnoreCase) Then Return target
        Next
        Return Nothing
    End Function

    Public Function AddPath(pathInfo As String, recursive As Boolean,
                            minLevel As Integer, maxLevel As Integer) As TargetPath
        Dim fileMask = ExtractFileName(pathInfo)
        Dim folder = ExtractMeta(ExtractFilePath(pathInfo), recursive, minLevel, maxLevel)
        Dim result = FindOrAdd(folder, recursive, minLevel, maxLevel)
        If fileMask.Length <> 0 Then
            result.AddFileMask(fileMask)
        Else
            result.AddFileMask("*.*")
        End If
        Return result
    End Function

    Public Function AddFolderAndMasks(folderInfo As String, fileMasks As ICollection(Of String), recursive As Boolean,
                                      minLevel As Integer, maxLevel As Integer) As TargetPath
        Dim folder = ExtractMeta(folderInfo, recursive, minLevel, maxLevel)
        Dim result = FindOrAdd(folder, recursive, minLevel, maxLevel)
        If fileMasks IsNot Nothing AndAlso fileMasks.Count > 0 Then
            For Each fileMask In fileMasks
                result.AddFileMask(fileMask)
            Next
        Else
            result.AddFileMask("*.*")
        End If
        Return result
    End Function

    Private Function FindOrAdd(folder As String, recursive As Boolean,
                               minLevel As Integer, maxLevel As Integer) As TargetPath
        Dim result = FindFolder(folder)
        If result Is Nothing Then
            result = New TargetPath()
            Add(result)
        End If
        result.Folder = folder
        result.Recursive = recursive
        ' The levels are 16-bit unsigned values (Word) in the Delphi component
        result.MinLevel = minLevel And &HFFFF
        result.MaxLevel = maxLevel And &HFFFF
        Return result
    End Function

    ''' <summary>
    ''' Extracts the meta parameters that can be in front of a folder and returns the expanded
    ''' folder, including the trailing backslash.
    ''' <para>"&lt;folder" excludes the subfolders, "&gt;folder" includes the subfolders and
    ''' "min-max&gt;folder" includes the subfolders of the given directory levels.</para>
    ''' </summary>
    Private Shared Function ExtractMeta(info As String, ByRef recursive As Boolean,
                                        ByRef minLevel As Integer, ByRef maxLevel As Integer) As String
        Dim result = info
        Dim p = info.IndexOf(IncludeSign)
        If p >= 0 Then
            result = info.Substring(p + 1)
            recursive = True
            If p > 0 Then
                Dim level = DelphiTrim(info.Substring(0, p))
                p = level.IndexOf("-"c)
                If p < 0 Then
                    Dim l = StrToIntDef(level, maxLevel)
                    minLevel = 0
                    maxLevel = l
                Else
                    minLevel = StrToIntDef(DelphiTrim(level.Substring(0, p)), minLevel)
                    maxLevel = StrToIntDef(DelphiTrim(level.Substring(p + 1)), maxLevel)
                End If
            End If
        Else
            p = info.IndexOf(ExcludeSign)
            If p >= 0 Then
                result = info.Substring(p + 1)
                recursive = False
            End If
        End If
        result = ExpandUNCFileName(DelphiTrim(result))
        Return IncludeTrailingPathDelimiter(result)
    End Function

End Class
