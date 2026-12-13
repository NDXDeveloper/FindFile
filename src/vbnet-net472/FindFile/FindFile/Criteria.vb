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

Imports System.ComponentModel
Imports System.Drawing.Design
Imports System.IO
Imports System.Security

''' <summary>
''' Base class of the search criteria (TCustomCriteria).
''' </summary>
<TypeConverter(GetType(ExpandableObjectConverter))>
Public MustInherit Class CustomCriteria

    ''' <summary>Resets the criteria.</summary>
    Public MustOverride Sub Clear()

    Public Overrides Function ToString() As String
        Return String.Empty
    End Function

End Class

''' <summary>
''' File and folder criteria (TFileCriteria).
''' </summary>
Public Class FileCriteria
    Inherits CustomCriteria

    Private Const StringCollectionEditor As String =
        "System.Windows.Forms.Design.StringCollectionEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"

    ''' <summary>A filter of the Filters property, ready to be applied.</summary>
    Private Structure FilterItem
        Public Include As Boolean
        Public Mask As String
    End Structure

    Private fFileName As String = String.Empty
    Private fLocation As String = String.Empty
    Private ReadOnly fPaths As New StringList()
    Private fSubfolders As Boolean = True
    Private fMinLevel As Integer
    Private fMaxLevel As Integer
    Private ReadOnly fFilters As New StringList()
    Private fFilterItems As FilterItem()
    Private fTargetPaths As TargetPaths

    Public Sub New()
        AddHandler fPaths.Changed, AddressOf TargetPathsChanged
        AddHandler fFilters.Changed, AddressOf FiltersChanged
    End Sub

    ''' <summary>
    ''' Target file names separated by semicolon. The file names can contain * and ? wildcards.
    ''' </summary>
    <DefaultValue("")>
    <Description("Target file names separated by semicolon. The file names can contain * and ? wildcards.")>
    Public Property FileName As String
        Get
            Return fFileName
        End Get
        Set(value As String)
            If value Is Nothing Then value = String.Empty
            If Not String.Equals(fFileName, value, StringComparison.Ordinal) Then
                fFileName = value
                TargetPathsChanged(Nothing, EventArgs.Empty)
            End If
        End Set
    End Property

    ''' <summary>
    ''' Target folders separated by semicolon. Each folder can be preceded by meta parameters:
    ''' "&lt;folder" excludes its subfolders, "&gt;folder" includes its subfolders and
    ''' "min-max&gt;folder" includes its subfolders of the given directory levels.
    ''' </summary>
    <DefaultValue("")>
    <Description("Target folders separated by semicolon.")>
    Public Property Location As String
        Get
            Return fLocation
        End Get
        Set(value As String)
            If value Is Nothing Then value = String.Empty
            If Not String.Equals(fLocation, value, StringComparison.Ordinal) Then
                fLocation = value
                TargetPathsChanged(Nothing, EventArgs.Empty)
            End If
        End Set
    End Property

    ''' <summary>
    ''' List of target files as full path. The file name part of the paths can contain * and ?
    ''' wildcards. Can be used alternative to or in conjunction with the FileName and Location
    ''' properties. The paths accept the same meta parameters as the folders of Location.
    ''' </summary>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Content)>
    <Editor(StringCollectionEditor, GetType(UITypeEditor))>
    <Description("List of target files as full path. The file name part of the paths can contain * and ? wildcards.")>
    Public ReadOnly Property Paths As StringList
        Get
            Return fPaths
        End Get
    End Property

    ''' <summary>
    ''' If True, the subfolders of the target folders are included in the search.
    ''' </summary>
    <DefaultValue(True)>
    <Description("If True, the subfolders of the target folders are included in the search.")>
    Public Property Subfolders As Boolean
        Get
            Return fSubfolders
        End Get
        Set(value As Boolean)
            If fSubfolders <> value Then
                fSubfolders = value
                TargetPathsChanged(Nothing, EventArgs.Empty)
            End If
        End Set
    End Property

    ''' <summary>
    ''' Minimum directory level from the base folder for the target files (0 to 65535).
    ''' Zero disables this condition.
    ''' </summary>
    <DefaultValue(0)>
    <Description("Minimum directory level from the base folder for the target files. Zero disables this condition.")>
    Public Property MinLevel As Integer
        Get
            Return fMinLevel
        End Get
        Set(value As Integer)
            If value < 0 OrElse value > UShort.MaxValue Then Throw New ArgumentOutOfRangeException(NameOf(value))
            If fMinLevel <> value Then
                fMinLevel = value
                TargetPathsChanged(Nothing, EventArgs.Empty)
            End If
        End Set
    End Property

    ''' <summary>
    ''' Maximum directory level from the base folder for the target files (0 to 65535).
    ''' Zero disables this condition.
    ''' </summary>
    <DefaultValue(0)>
    <Description("Maximum directory level from the base folder for the target files. Zero disables this condition.")>
    Public Property MaxLevel As Integer
        Get
            Return fMaxLevel
        End Get
        Set(value As Integer)
            If value < 0 OrElse value > UShort.MaxValue Then Throw New ArgumentOutOfRangeException(NameOf(value))
            If fMaxLevel <> value Then
                fMaxLevel = value
                TargetPathsChanged(Nothing, EventArgs.Empty)
            End If
        End Set
    End Property

    ''' <summary>
    ''' List of wildcards that filter the files based on their full path. A file that matches
    ''' a filter does not appear in the search result. A filter preceded by a right angle
    ''' sign (&gt;) accepts the files that match it instead. The filters apply in the order
    ''' they appear in the list.
    ''' </summary>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Content)>
    <Editor(StringCollectionEditor, GetType(UITypeEditor))>
    <Description("List of wildcards that filter the files based on their full path. Put a > sign in front of a filter to make it an inclusion filter.")>
    Public ReadOnly Property Filters As StringList
        Get
            Return fFilters
        End Get
    End Property

    ''' <summary>Copies the criteria of another object.</summary>
    Public Sub Assign(source As FileCriteria)
        If source Is Nothing Then Throw New ArgumentNullException(NameOf(source))
        If source Is Me Then Return
        FileName = source.FileName
        Location = source.Location
        Paths.Assign(source.Paths)
        Filters.Assign(source.Filters)
        Subfolders = source.Subfolders
        MinLevel = source.MinLevel
        MaxLevel = source.MaxLevel
    End Sub

    Public Overrides Sub Clear()
        FileName = String.Empty
        Location = String.Empty
        Paths.Clear()
        Subfolders = True
        MinLevel = 0
        MaxLevel = 0
        Filters.Clear()
    End Sub

    ''' <summary>
    ''' Determines whether a file is accepted by the filters.
    ''' </summary>
    ''' <param name="folder">Folder of the file, including the trailing backslash.</param>
    ''' <param name="fileName">Name of the file.</param>
    Public Function Matches(folder As String, fileName As String) As Boolean
        If fFilters.Count = 0 Then Return True
        If fFilterItems Is Nothing Then fFilterItems = BuildFilterItems()
        Dim path = folder & fileName
        If fileName.IndexOf("."c) < 0 Then path &= "."     ' the file has no extension
        For Each filterItem In fFilterItems
            If WildcardMatches(path, filterItem.Mask) Then Return filterItem.Include
        Next
        Return True
    End Function

    Private Function BuildFilterItems() As FilterItem()
        Dim items(fFilters.Count - 1) As FilterItem
        For i = 0 To items.Length - 1
            Dim mask = fFilters(i)
            If mask.Length > 0 AndAlso mask(0) = IncludeSign Then
                items(i).Include = True
                items(i).Mask = mask.Substring(1)
            ElseIf mask.Length > 0 AndAlso mask(0) = ExcludeSign Then
                items(i).Mask = mask.Substring(1)
            Else
                items(i).Mask = mask
            End If
        Next
        Return items
    End Function

    ''' <summary>
    ''' Returns the folders to search in, along with their file masks.
    ''' </summary>
    Friend Function GetTargetPaths() As TargetPaths
        If fTargetPaths Is Nothing Then
            Dim result As New TargetPaths()
            ' Add FileName and Location properties
            Dim files = StringListFromString(fFileName, Delimiter)
            If files.Count = 0 Then files.Add("*.*")
            For Each folder In StringListFromString(fLocation, Delimiter)
                result.AddFolderAndMasks(folder, files, fSubfolders, fMinLevel, fMaxLevel)
            Next
            ' Add Paths property
            For Each pathInfo In fPaths
                Dim path = DelphiTrim(pathInfo)
                If path.Length <> 0 Then result.AddPath(path, fSubfolders, fMinLevel, fMaxLevel)
            Next
            fTargetPaths = result
        End If
        Return fTargetPaths
    End Function

    Private Sub TargetPathsChanged(sender As Object, e As EventArgs)
        fTargetPaths = Nothing
    End Sub

    Private Sub FiltersChanged(sender As Object, e As EventArgs)
        fFilterItems = Nothing
    End Sub

End Class

''' <summary>
''' File attributes criteria (TAttributesCriteria).
''' Each property represents a single file attribute.
''' </summary>
Public Class AttributesCriteria
    Inherits CustomCriteria

    ' NOTE: This class has a property named System, which hides the System namespace
    ' inside the class.

    Private fOnAttributes As Integer
    Private fOffAttributes As Integer = NativeMethods.FILE_ATTRIBUTE_HIDDEN Or
                                        NativeMethods.FILE_ATTRIBUTE_SYSTEM Or
                                        NativeMethods.FILE_ATTRIBUTE_DIRECTORY
    Private fAnyOnAttributes As Integer
    Private fAnyOffAttributes As Integer

    ''' <summary>Attributes that the file must not have.</summary>
    Friend ReadOnly Property OffAttributes As Integer
        Get
            Return fOffAttributes
        End Get
    End Property

    ''' <summary>The file or directory is read-only.</summary>
    <DefaultValue(FileAttributeStatus.Ignore)>
    <Description("Desired status of the read-only attribute for the target files.")>
    Public Property [ReadOnly] As FileAttributeStatus
        Get
            Return GetAttribute(NativeMethods.FILE_ATTRIBUTE_READONLY)
        End Get
        Set(value As FileAttributeStatus)
            SetAttribute(NativeMethods.FILE_ATTRIBUTE_READONLY, value)
        End Set
    End Property

    ''' <summary>The file or directory is hidden.</summary>
    <DefaultValue(FileAttributeStatus.Unset)>
    <Description("Desired status of the hidden attribute for the target files.")>
    Public Property Hidden As FileAttributeStatus
        Get
            Return GetAttribute(NativeMethods.FILE_ATTRIBUTE_HIDDEN)
        End Get
        Set(value As FileAttributeStatus)
            SetAttribute(NativeMethods.FILE_ATTRIBUTE_HIDDEN, value)
        End Set
    End Property

    ''' <summary>The file or directory is part of, or used exclusively by, the operating system.</summary>
    <DefaultValue(FileAttributeStatus.Unset)>
    <Description("Desired status of the system attribute for the target files.")>
    Public Property System As FileAttributeStatus
        Get
            Return GetAttribute(NativeMethods.FILE_ATTRIBUTE_SYSTEM)
        End Get
        Set(value As FileAttributeStatus)
            SetAttribute(NativeMethods.FILE_ATTRIBUTE_SYSTEM, value)
        End Set
    End Property

    ''' <summary>The target identifies a directory.</summary>
    <DefaultValue(FileAttributeStatus.Unset)>
    <Description("Desired status of the directory attribute for the target files.")>
    Public Property Directory As FileAttributeStatus
        Get
            Return GetAttribute(NativeMethods.FILE_ATTRIBUTE_DIRECTORY)
        End Get
        Set(value As FileAttributeStatus)
            SetAttribute(NativeMethods.FILE_ATTRIBUTE_DIRECTORY, value)
        End Set
    End Property

    ''' <summary>The file or directory is an archive file.</summary>
    <DefaultValue(FileAttributeStatus.Ignore)>
    <Description("Desired status of the archive attribute for the target files.")>
    Public Property Archive As FileAttributeStatus
        Get
            Return GetAttribute(NativeMethods.FILE_ATTRIBUTE_ARCHIVE)
        End Get
        Set(value As FileAttributeStatus)
            SetAttribute(NativeMethods.FILE_ATTRIBUTE_ARCHIVE, value)
        End Set
    End Property

    ''' <summary>Reserved attribute.</summary>
    <DefaultValue(FileAttributeStatus.Ignore)>
    <Description("Desired status of the device attribute for the target files.")>
    Public Property Device As FileAttributeStatus
        Get
            Return GetAttribute(NativeMethods.FILE_ATTRIBUTE_DEVICE)
        End Get
        Set(value As FileAttributeStatus)
            SetAttribute(NativeMethods.FILE_ATTRIBUTE_DEVICE, value)
        End Set
    End Property

    ''' <summary>The file or directory does not have other attributes set.</summary>
    <DefaultValue(FileAttributeStatus.Ignore)>
    <Description("Desired status of the normal attribute for the target files.")>
    Public Property Normal As FileAttributeStatus
        Get
            Return GetAttribute(NativeMethods.FILE_ATTRIBUTE_NORMAL)
        End Get
        Set(value As FileAttributeStatus)
            SetAttribute(NativeMethods.FILE_ATTRIBUTE_NORMAL, value)
        End Set
    End Property

    ''' <summary>The file is being used for temporary storage.</summary>
    <DefaultValue(FileAttributeStatus.Ignore)>
    <Description("Desired status of the temporary attribute for the target files.")>
    Public Property Temporary As FileAttributeStatus
        Get
            Return GetAttribute(NativeMethods.FILE_ATTRIBUTE_TEMPORARY)
        End Get
        Set(value As FileAttributeStatus)
            SetAttribute(NativeMethods.FILE_ATTRIBUTE_TEMPORARY, value)
        End Set
    End Property

    ''' <summary>The file is a sparse file.</summary>
    <DefaultValue(FileAttributeStatus.Ignore)>
    <Description("Desired status of the sparse file attribute for the target files.")>
    Public Property SparseFile As FileAttributeStatus
        Get
            Return GetAttribute(NativeMethods.FILE_ATTRIBUTE_SPARSE_FILE)
        End Get
        Set(value As FileAttributeStatus)
            SetAttribute(NativeMethods.FILE_ATTRIBUTE_SPARSE_FILE, value)
        End Set
    End Property

    ''' <summary>The file or directory has an associated reparse point.</summary>
    <DefaultValue(FileAttributeStatus.Ignore)>
    <Description("Desired status of the reparse point attribute for the target files.")>
    Public Property ReparsePoint As FileAttributeStatus
        Get
            Return GetAttribute(NativeMethods.FILE_ATTRIBUTE_REPARSE_POINT)
        End Get
        Set(value As FileAttributeStatus)
            SetAttribute(NativeMethods.FILE_ATTRIBUTE_REPARSE_POINT, value)
        End Set
    End Property

    ''' <summary>The file or directory is compressed.</summary>
    <DefaultValue(FileAttributeStatus.Ignore)>
    <Description("Desired status of the compressed attribute for the target files.")>
    Public Property Compressed As FileAttributeStatus
        Get
            Return GetAttribute(NativeMethods.FILE_ATTRIBUTE_COMPRESSED)
        End Get
        Set(value As FileAttributeStatus)
            SetAttribute(NativeMethods.FILE_ATTRIBUTE_COMPRESSED, value)
        End Set
    End Property

    ''' <summary>The data of the file is not immediately available (offline storage).</summary>
    <DefaultValue(FileAttributeStatus.Ignore)>
    <Description("Desired status of the offline attribute for the target files.")>
    Public Property Offline As FileAttributeStatus
        Get
            Return GetAttribute(NativeMethods.FILE_ATTRIBUTE_OFFLINE)
        End Get
        Set(value As FileAttributeStatus)
            SetAttribute(NativeMethods.FILE_ATTRIBUTE_OFFLINE, value)
        End Set
    End Property

    ''' <summary>The file is not to be indexed by the content indexing service.</summary>
    <DefaultValue(FileAttributeStatus.Ignore)>
    <Description("Desired status of the not content indexed attribute for the target files.")>
    Public Property NotContentIndexed As FileAttributeStatus
        Get
            Return GetAttribute(NativeMethods.FILE_ATTRIBUTE_NOT_CONTENT_INDEXED)
        End Get
        Set(value As FileAttributeStatus)
            SetAttribute(NativeMethods.FILE_ATTRIBUTE_NOT_CONTENT_INDEXED, value)
        End Set
    End Property

    ''' <summary>The file or directory is encrypted.</summary>
    <DefaultValue(FileAttributeStatus.Ignore)>
    <Description("Desired status of the encrypted attribute for the target files.")>
    Public Property Encrypted As FileAttributeStatus
        Get
            Return GetAttribute(NativeMethods.FILE_ATTRIBUTE_ENCRYPTED)
        End Get
        Set(value As FileAttributeStatus)
            SetAttribute(NativeMethods.FILE_ATTRIBUTE_ENCRYPTED, value)
        End Set
    End Property

    ''' <summary>The file is a virtual file.</summary>
    <DefaultValue(FileAttributeStatus.Ignore)>
    <Description("Desired status of the virtual attribute for the target files.")>
    Public Property Virtual As FileAttributeStatus
        Get
            Return GetAttribute(NativeMethods.FILE_ATTRIBUTE_VIRTUAL)
        End Get
        Set(value As FileAttributeStatus)
            SetAttribute(NativeMethods.FILE_ATTRIBUTE_VIRTUAL, value)
        End Set
    End Property

    ''' <summary>Copies the criteria of another object.</summary>
    Public Sub Assign(source As AttributesCriteria)
        If source Is Nothing Then Throw New ArgumentNullException(NameOf(source))
        fOnAttributes = source.fOnAttributes
        fOffAttributes = source.fOffAttributes
        fAnyOnAttributes = source.fAnyOnAttributes
        fAnyOffAttributes = source.fAnyOffAttributes
    End Sub

    ''' <summary>Sets all the attributes to be ignored.</summary>
    Public Overrides Sub Clear()
        fOnAttributes = 0
        fOffAttributes = 0
        fAnyOnAttributes = 0
        fAnyOffAttributes = 0
    End Sub

    ''' <summary>
    ''' Determines whether the attributes of a file satisfy the criteria.
    ''' </summary>
    Public Function Matches(attributes As FileAttributes) As Boolean
        Dim attr = CInt(attributes)
        If (attr And fOnAttributes) = fOnAttributes AndAlso
           ((Not attr) And fOffAttributes) = fOffAttributes Then
            If fAnyOnAttributes <> 0 AndAlso (attr And fAnyOnAttributes) = 0 Then Return False
            If fAnyOffAttributes <> 0 AndAlso ((Not attr) And fAnyOffAttributes) = 0 Then Return False
            Return True
        End If
        Return False
    End Function

    Private Function GetAttribute(attr As Integer) As FileAttributeStatus
        If (attr And fOnAttributes) <> 0 Then
            Return FileAttributeStatus.Set
        ElseIf (attr And fOffAttributes) <> 0 Then
            Return FileAttributeStatus.Unset
        ElseIf (attr And fAnyOnAttributes) <> 0 Then
            Return FileAttributeStatus.AnySet
        ElseIf (attr And fAnyOffAttributes) <> 0 Then
            Return FileAttributeStatus.AnyUnset
        Else
            Return FileAttributeStatus.Ignore
        End If
    End Function

    Private Sub SetAttribute(attr As Integer, value As FileAttributeStatus)
        fOnAttributes = fOnAttributes And Not attr
        fOffAttributes = fOffAttributes And Not attr
        fAnyOnAttributes = fAnyOnAttributes And Not attr
        fAnyOffAttributes = fAnyOffAttributes And Not attr
        Select Case value
            Case FileAttributeStatus.Set
                fOnAttributes = fOnAttributes Or attr
            Case FileAttributeStatus.Unset
                fOffAttributes = fOffAttributes Or attr
            Case FileAttributeStatus.AnySet
                fAnyOnAttributes = fAnyOnAttributes Or attr
            Case FileAttributeStatus.AnyUnset
                fAnyOffAttributes = fAnyOffAttributes Or attr
        End Select
    End Sub

End Class

''' <summary>
''' File date and time criteria (TDateTimeCriteria).
''' <para>A limit set to Date.MinValue is ignored. To check the date only, leave the time
''' part to midnight. To check the time only, leave the date part to 0001-01-01
''' (for instance Date.MinValue + New TimeSpan(18, 30, 0)).</para>
''' </summary>
Public Class DateTimeCriteria
    Inherits CustomCriteria

    ''' <summary>Upper range of the file creation date and time.</summary>
    <DefaultValue(GetType(Date), "")>
    <Description("Upper range of the file creation date and time.")>
    Public Property CreatedBefore As Date

    ''' <summary>Lower range of the file creation date and time.</summary>
    <DefaultValue(GetType(Date), "")>
    <Description("Lower range of the file creation date and time.")>
    Public Property CreatedAfter As Date

    ''' <summary>Upper range of the file last modified date and time.</summary>
    <DefaultValue(GetType(Date), "")>
    <Description("Upper range of the file last modified date and time.")>
    Public Property ModifiedBefore As Date

    ''' <summary>Lower range of the file last modified date and time.</summary>
    <DefaultValue(GetType(Date), "")>
    <Description("Lower range of the file last modified date and time.")>
    Public Property ModifiedAfter As Date

    ''' <summary>Upper range of the file last accessed date and time.</summary>
    <DefaultValue(GetType(Date), "")>
    <Description("Upper range of the file last accessed date and time.")>
    Public Property AccessedBefore As Date

    ''' <summary>Lower range of the file last accessed date and time.</summary>
    <DefaultValue(GetType(Date), "")>
    <Description("Lower range of the file last accessed date and time.")>
    Public Property AccessedAfter As Date

    ''' <summary>Copies the criteria of another object.</summary>
    Public Sub Assign(source As DateTimeCriteria)
        If source Is Nothing Then Throw New ArgumentNullException(NameOf(source))
        CreatedBefore = source.CreatedBefore
        CreatedAfter = source.CreatedAfter
        ModifiedBefore = source.ModifiedBefore
        ModifiedAfter = source.ModifiedAfter
        AccessedBefore = source.AccessedBefore
        AccessedAfter = source.AccessedAfter
    End Sub

    Public Overrides Sub Clear()
        CreatedBefore = Date.MinValue
        CreatedAfter = Date.MinValue
        ModifiedBefore = Date.MinValue
        ModifiedAfter = Date.MinValue
        AccessedBefore = Date.MinValue
        AccessedAfter = Date.MinValue
    End Sub

    ''' <summary>
    ''' Determines whether the dates and times of a file (local time) satisfy the criteria.
    ''' </summary>
    Public Function Matches(created As Date, modified As Date, accessed As Date) As Boolean
        Return IsDateBetween(created, CreatedBefore, CreatedAfter) AndAlso
               IsDateBetween(modified, ModifiedBefore, ModifiedAfter) AndAlso
               IsDateBetween(accessed, AccessedBefore, AccessedAfter)
    End Function

    ''' <summary>
    ''' Same as Matches, for Windows file times. A file time is converted only when
    ''' there is a criterion about it.
    ''' </summary>
    Friend Function MatchesFileTimes(created As Long, modified As Long, accessed As Long) As Boolean
        If CreatedBefore <> Date.MinValue OrElse CreatedAfter <> Date.MinValue Then
            If Not IsDateBetween(FileTimeToDateTime(created), CreatedBefore, CreatedAfter) Then Return False
        End If
        If ModifiedBefore <> Date.MinValue OrElse ModifiedAfter <> Date.MinValue Then
            If Not IsDateBetween(FileTimeToDateTime(modified), ModifiedBefore, ModifiedAfter) Then Return False
        End If
        If AccessedBefore <> Date.MinValue OrElse AccessedAfter <> Date.MinValue Then
            If Not IsDateBetween(FileTimeToDateTime(accessed), AccessedBefore, AccessedAfter) Then Return False
        End If
        Return True
    End Function

End Class

''' <summary>
''' File size criteria (TSizeCriteria).
''' </summary>
Public Class SizeCriteria
    Inherits CustomCriteria

    ''' <summary>Lower range of the file size in bytes. Zero disables this condition.</summary>
    <DefaultValue(0L)>
    <Description("Lower range of the file size in bytes. Zero disables this condition.")>
    Public Property Min As Long

    ''' <summary>Upper range of the file size in bytes. Zero disables this condition.</summary>
    <DefaultValue(0L)>
    <Description("Upper range of the file size in bytes. Zero disables this condition.")>
    Public Property Max As Long

    ''' <summary>Copies the criteria of another object.</summary>
    Public Sub Assign(source As SizeCriteria)
        If source Is Nothing Then Throw New ArgumentNullException(NameOf(source))
        Min = source.Min
        Max = source.Max
    End Sub

    Public Overrides Sub Clear()
        Min = 0
        Max = 0
    End Sub

    ''' <summary>
    ''' Determines whether the size of a file satisfies the criteria.
    ''' </summary>
    Public Function Matches(size As Long) As Boolean
        Return (Min = 0 OrElse size >= Min) AndAlso (Max = 0 OrElse size <= Max)
    End Function

End Class

''' <summary>
''' Criteria about the content of the files (TContentCriteria).
''' </summary>
Public Class ContentCriteria
    Inherits CustomCriteria

    Private fPhrase As String = String.Empty
    Private fOptions As ContentSearchOptions = ContentSearchOptions.None
    Private fMatcher As PhraseMatcher

    ''' <summary>
    ''' Function that returns True when reading a file must be given up.
    ''' Set by the component for the duration of a search.
    ''' </summary>
    Friend Property AbortCheck As Func(Of Boolean)

    ''' <summary>
    ''' The text that should be in the content of the files. Empty disables this condition.
    ''' </summary>
    <DefaultValue("")>
    <Description("The text that should be in the content of the files. Empty disables this condition.")>
    Public Property Phrase As String
        Get
            Return fPhrase
        End Get
        Set(value As String)
            If value Is Nothing Then value = String.Empty
            If Not String.Equals(fPhrase, value, StringComparison.Ordinal) Then
                fPhrase = value
                fMatcher = Nothing
            End If
        End Set
    End Property

    ''' <summary>The options of the content search.</summary>
    <DefaultValue(ContentSearchOptions.None)>
    <Description("The options of the content search.")>
    Public Property Options As ContentSearchOptions
        Get
            Return fOptions
        End Get
        Set(value As ContentSearchOptions)
            If fOptions <> value Then
                fOptions = value
                fMatcher = Nothing
            End If
        End Set
    End Property

    ''' <summary>Copies the criteria of another object.</summary>
    Public Sub Assign(source As ContentCriteria)
        If source Is Nothing Then Throw New ArgumentNullException(NameOf(source))
        Phrase = source.Phrase
        Options = source.Options
    End Sub

    Public Overrides Sub Clear()
        Phrase = String.Empty
        Options = ContentSearchOptions.None
    End Sub

    ''' <summary>
    ''' Determines whether the content of a file satisfies the criteria.
    ''' A file that cannot be read does not satisfy the criteria.
    ''' </summary>
    ''' <param name="fileName">Full path of the file.</param>
    Public Function Matches(fileName As String) As Boolean
        If fPhrase.Length = 0 Then Return True
        Try
            If fMatcher Is Nothing Then fMatcher = New PhraseMatcher(fPhrase, fOptions)
            Return fMatcher.FileContains(fileName, AbortCheck)
        Catch ex As IOException
            Return False
        Catch ex As UnauthorizedAccessException
            Return False
        Catch ex As SecurityException
            Return False
        Catch ex As ArgumentException
            Return False
        Catch ex As NotSupportedException
            Return False
        End Try
    End Function

End Class

''' <summary>
''' The search criteria (TSearchCriteria).
''' </summary>
Public Class SearchCriteria
    Inherits CustomCriteria

    ''' <summary>File and folder criteria.</summary>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Content)>
    <Description("File and folder criteria.")>
    Public ReadOnly Property Files As New FileCriteria()

    ''' <summary>File attributes criteria.</summary>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Content)>
    <Description("File attributes criteria.")>
    Public ReadOnly Property Attributes As New AttributesCriteria()

    ''' <summary>File date and time criteria.</summary>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Content)>
    <Description("File date and time criteria.")>
    Public ReadOnly Property TimeStamp As New DateTimeCriteria()

    ''' <summary>File size criteria.</summary>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Content)>
    <Description("File size criteria.")>
    Public ReadOnly Property Size As New SizeCriteria()

    ''' <summary>Criteria about the content of the files.</summary>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Content)>
    <Description("Criteria about the content of the files.")>
    Public ReadOnly Property Content As New ContentCriteria()

    ''' <summary>Copies the criteria of another object.</summary>
    Public Sub Assign(source As SearchCriteria)
        If source Is Nothing Then Throw New ArgumentNullException(NameOf(source))
        Files.Assign(source.Files)
        Attributes.Assign(source.Attributes)
        TimeStamp.Assign(source.TimeStamp)
        Size.Assign(source.Size)
        Content.Assign(source.Content)
    End Sub

    Public Overrides Sub Clear()
        Files.Clear()
        Attributes.Clear()
        TimeStamp.Clear()
        Size.Clear()
        Content.Clear()
    End Sub

    ''' <summary>
    ''' Determines whether a file found in a folder satisfies all the criteria.
    ''' </summary>
    Friend Function Matches(folder As String, ByRef findData As NativeMethods.WIN32_FIND_DATA) As Boolean
        Return Attributes.Matches(CType(findData.dwFileAttributes, FileAttributes)) AndAlso
               Size.Matches(findData.FileSize) AndAlso
               TimeStamp.MatchesFileTimes(findData.ftCreationTime, findData.ftLastWriteTime,
                                          findData.ftLastAccessTime) AndAlso
               Files.Matches(folder, findData.cFileName) AndAlso
               Content.Matches(folder & findData.cFileName)
    End Function

End Class
