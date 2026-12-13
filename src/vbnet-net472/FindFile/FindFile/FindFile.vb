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
Imports System.ComponentModel.Design
Imports System.Drawing
Imports System.IO
Imports System.Runtime.ExceptionServices
Imports System.Threading
Imports System.Windows.Forms

''' <summary>
''' Non-visual component which locates files or folders in the file system and directory
''' tree with an extensive set of conditions: location (local or UNC path, with directory
''' level confining), file name with wildcards, file attributes, range of file size, range
''' of creation / last modification / last access date and time, and content of the file
''' (ANSI, Unicode little and big endian, and UTF-8 encodings).
''' <para>The component can use a separate and dedicated thread to do the search in
''' background (see <see cref="Threaded"/> and <see cref="SynchronizingObject"/>).</para>
''' <para>The component is specific to Windows: it reads the folders with the Windows API
''' (see <see cref="NativeMethods"/>).</para>
''' </summary>
<System.ComponentModel.DesignerCategory("Code")>
<DefaultEvent("FileMatch")>
<DefaultProperty("Criteria")>
<ToolboxBitmap(GetType(FindFile), "FindFile.bmp")>
<Description("Locates files or folders in the file system with an extensive set of conditions.")>
Public Class FindFile
    Inherits Component

    Private ReadOnly fCriteria As New SearchCriteria()
    Private fThreaded As Boolean
    Private fThreadPriority As ThreadPriority = Threading.ThreadPriority.Normal
    Private fSynchronizingObject As ISynchronizeInvoke
    Private fAborted As Boolean
    Private fBusy As Boolean
    Private fDisposed As Boolean
    Private fCurrentLevel As Integer

    Private ActiveCriteria As SearchCriteria
    Private ActiveTarget As TargetPath
    Private SubfolderOffAttrs As Integer
    Private SearchThread As Thread
    Private SearchOperation As AsyncOperation

    Private ReadOnly FileMatchInvoker As Action(Of FileMatchEventArgs)
    Private ReadOnly FolderChangeInvoker As Action(Of FolderChangeEventArgs)
    Private ReadOnly SearchBeginInvoker As Action(Of EventArgs)
    Private ReadOnly SearchFinishInvoker As Action(Of EventArgs)
    Private ReadOnly SearchThreadTerminatedCallback As SendOrPostCallback

#Region "Events"

    ''' <summary>
    ''' Occurs when a file is matched with the search criteria.
    ''' <para>NOTE: In threaded mode, the code of the event handler runs inside the search
    ''' thread and must be thread safe, unless <see cref="SynchronizingObject"/> is set.</para>
    ''' </summary>
    <Description("Occurs when a file is matched with the search criteria.")>
    Public Event FileMatch As FileMatchEventHandler

    ''' <summary>
    ''' Occurs when the component begins to search in a new folder. Helps to monitor the
    ''' current search location, and to bypass a folder and/or its subfolders.
    ''' <para>NOTE: In threaded mode, the code of the event handler runs inside the search
    ''' thread and must be thread safe, unless <see cref="SynchronizingObject"/> is set.</para>
    ''' </summary>
    <Description("Occurs when the component begins to search in a new folder.")>
    Public Event FolderChange As FolderChangeEventHandler

    ''' <summary>
    ''' Occurs when the search process is about to begin.
    ''' </summary>
    <Description("Occurs when the search process is about to begin.")>
    Public Event SearchBegin As EventHandler

    ''' <summary>
    ''' Occurs when the search is finished, because of either completion or calling
    ''' the <see cref="Abort"/> method.
    ''' </summary>
    <Description("Occurs when the search is finished, because of either completion or abortion.")>
    Public Event SearchFinish As EventHandler

#End Region

    Public Sub New()
        FileMatchInvoker = AddressOf OnFileMatch
        FolderChangeInvoker = AddressOf OnFolderChange
        SearchBeginInvoker = AddressOf OnSearchBegin
        SearchFinishInvoker = AddressOf OnSearchFinish
        SearchThreadTerminatedCallback = AddressOf SearchThreadTerminated
    End Sub

    Public Sub New(container As IContainer)
        Me.New()
        If container IsNot Nothing Then container.Add(Me)
    End Sub

#Region "Properties"

    ''' <summary>
    ''' Contains the search criteria.
    ''' </summary>
    <Category("Behavior")>
    <Description("The search criteria.")>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Content)>
    Public ReadOnly Property Criteria As SearchCriteria
        Get
            Return fCriteria
        End Get
    End Property

    ''' <summary>
    ''' If True, the component uses a separate thread for its process.
    ''' </summary>
    <Category("Behavior")>
    <DefaultValue(False)>
    <Description("If True, the component uses a separate thread for its process.")>
    Public Property Threaded As Boolean
        Get
            Return fThreaded
        End Get
        Set(value As Boolean)
            fThreaded = value
        End Set
    End Property

    ''' <summary>
    ''' Priority of the thread when the component is in the threaded mode.
    ''' </summary>
    <Category("Behavior")>
    <DefaultValue(Threading.ThreadPriority.Normal)>
    <Description("Priority of the thread when the component is in the threaded mode.")>
    Public Property ThreadPriority As ThreadPriority
        Get
            Return fThreadPriority
        End Get
        Set(value As ThreadPriority)
            fThreadPriority = value
        End Set
    End Property

    ''' <summary>
    ''' Object used to marshal the event handler calls, usually the form that hosts the
    ''' component. When it is set, the handlers of all the events run in the thread of this
    ''' object, even in threaded mode. When it is Nothing, the handlers of the
    ''' <see cref="FileMatch"/> and <see cref="FolderChange"/> events run inside the search
    ''' thread, as they do in the Delphi component.
    ''' </summary>
    <Browsable(False)>
    <DefaultValue(GetType(ISynchronizeInvoke), Nothing)>
    <Description("Object used to marshal the event handler calls issued by the search thread.")>
    Public Property SynchronizingObject As ISynchronizeInvoke
        Get
            ' At design time, the form that hosts the component is the default value
            If fSynchronizingObject Is Nothing AndAlso DesignMode Then
                Dim host = TryCast(GetService(GetType(IDesignerHost)), IDesignerHost)
                If host IsNot Nothing Then
                    fSynchronizingObject = TryCast(host.RootComponent, ISynchronizeInvoke)
                End If
            End If
            Return fSynchronizingObject
        End Get
        Set(value As ISynchronizeInvoke)
            fSynchronizingObject = value
        End Set
    End Property

    ''' <summary>
    ''' When it is True, means a search is running and it is not finished yet.
    ''' </summary>
    <Browsable(False)>
    Public ReadOnly Property Busy As Boolean
        Get
            Return Volatile.Read(fBusy)
        End Get
    End Property

    ''' <summary>
    ''' When it is True, indicates that the current (or last) search has been cancelled.
    ''' </summary>
    <Browsable(False)>
    Public ReadOnly Property Aborted As Boolean
        Get
            Return Volatile.Read(fAborted)
        End Get
    End Property

    ''' <summary>
    ''' Determines on which directory level the search is running now.
    ''' </summary>
    <Browsable(False)>
    Public ReadOnly Property CurrentLevel As Integer
        Get
            Return fCurrentLevel
        End Get
    End Property

#End Region

#Region "Methods"

    ''' <summary>
    ''' Starts the search process. In threaded mode the method returns immediately and the
    ''' <see cref="SearchFinish"/> event tells when the search is finished. Otherwise the
    ''' method returns when the search is finished.
    ''' </summary>
    Public Sub Execute()
        If fDisposed Then Throw New ObjectDisposedException([GetType]().Name)
        If Busy Then Return
        InitializeSearch()
        If Not fThreaded Then
            Try
                DoSearchBegin()
                SearchForFiles()
            Finally
                FinalizeSearch()
            End Try
        Else
            Try
                DoSearchBegin()
                SearchOperation = AsyncOperationManager.CreateOperation(Nothing)
                SearchThread = New Thread(AddressOf SearchThreadProc)
                SearchThread.Name = "FindFile"
                SearchThread.IsBackground = True
                SearchThread.Priority = fThreadPriority
                SearchThread.Start()
            Catch
                SearchThread = Nothing
                FinalizeSearch()
                Throw
            End Try
        End If
    End Sub

    ''' <summary>
    ''' Aborts the search and sets the <see cref="Aborted"/> property to True. Calling this
    ''' method does not mean that the search process halts immediately: use the
    ''' <see cref="SearchFinish"/> event to know exactly when the process is stopped.
    ''' </summary>
    Public Sub Abort()
        If Busy Then Volatile.Write(fAborted, True)
    End Sub

    Protected Overrides Sub Dispose(disposing As Boolean)
        If disposing Then
            Volatile.Write(fDisposed, True)
            If Busy Then Abort()
        End If
        MyBase.Dispose(disposing)
    End Sub

    ''' <summary>Raises the <see cref="FileMatch"/> event.</summary>
    Protected Overridable Sub OnFileMatch(e As FileMatchEventArgs)
        RaiseEvent FileMatch(Me, e)
    End Sub

    ''' <summary>Raises the <see cref="FolderChange"/> event.</summary>
    Protected Overridable Sub OnFolderChange(e As FolderChangeEventArgs)
        RaiseEvent FolderChange(Me, e)
    End Sub

    ''' <summary>Raises the <see cref="SearchBegin"/> event.</summary>
    Protected Overridable Sub OnSearchBegin(e As EventArgs)
        RaiseEvent SearchBegin(Me, e)
    End Sub

    ''' <summary>Raises the <see cref="SearchFinish"/> event.</summary>
    Protected Overridable Sub OnSearchFinish(e As EventArgs)
        RaiseEvent SearchFinish(Me, e)
    End Sub

#End Region

#Region "Search"

    Private Function IsAborted() As Boolean
        Return Volatile.Read(fAborted)
    End Function

    Private Sub InitializeSearch()
        Volatile.Write(fBusy, True)
        Volatile.Write(fAborted, False)
        ' The search works on a copy of the criteria
        ActiveCriteria = New SearchCriteria()
        ActiveCriteria.Assign(fCriteria)
        ActiveCriteria.Content.AbortCheck = AddressOf IsAborted
        SubfolderOffAttrs = ActiveCriteria.Attributes.OffAttributes And SubfolderOffAttrsMask
    End Sub

    Private Sub FinalizeSearch()
        ActiveCriteria = Nothing
        ActiveTarget = Nothing
        Volatile.Write(fBusy, False)
        DoSearchFinish()
    End Sub

    Private Sub SearchForFiles()
        ' Prevents the system from asking to insert a disk in an empty removable drive
        Dim oldMode As Integer
        Dim modeChanged = NativeMethods.SetThreadErrorMode(NativeMethods.SEM_FAILCRITICALERRORS, oldMode)
        Try
            If modeChanged AndAlso (oldMode And Not NativeMethods.SEM_FAILCRITICALERRORS) <> 0 Then
                Dim ignored As Integer
                NativeMethods.SetThreadErrorMode(oldMode Or NativeMethods.SEM_FAILCRITICALERRORS, ignored)
            End If
            For Each target In ActiveCriteria.Files.GetTargetPaths()
                If Aborted Then Return
                fCurrentLevel = 0
                ActiveTarget = target
                SearchIn(target.Folder)
            Next
        Finally
            If modeChanged Then NativeMethods.SetThreadErrorMode(oldMode, oldMode)
        End Try
    End Sub

    Private Sub SearchIn(path As String)
        If Aborted Then Return
        fCurrentLevel += 1
        Try
            Dim ignoreFolder = DoFolderChange(path)
            Dim target = ActiveTarget
            Dim findData As New NativeMethods.WIN32_FIND_DATA()
            ' Searches in the current folder for all file masks
            If (ignoreFolder = FolderIgnore.None OrElse ignoreFolder = FolderIgnore.JustSubfolders) AndAlso
               fCurrentLevel >= target.MinLevel Then
                For Each fileMask In target.FileMasks
                    Using handle = NativeMethods.FindFirstFile(path & fileMask, findData)
                        If Not handle.IsInvalid Then
                            Do
                                If Aborted Then Return
                                If (Not findData.IsDirectory OrElse Not findData.IsDotOrDotDot) AndAlso
                                   IsAcceptable(path, findData) Then
                                    DoFileMatch(path, findData)
                                End If
                            Loop While NativeMethods.FindNextFile(handle, findData)
                        End If
                    End Using
                Next
            End If
            ' Searches in subfolders
            If target.Recursive AndAlso
               (ignoreFolder = FolderIgnore.None OrElse ignoreFolder = FolderIgnore.JustThis) AndAlso
               (target.MaxLevel = 0 OrElse fCurrentLevel < target.MaxLevel) Then
                Using handle = NativeMethods.FindFirstFile(path & "*.*", findData)
                    If Not handle.IsInvalid Then
                        Do
                            If Aborted Then Return
                            If findData.IsDirectory AndAlso
                               (findData.dwFileAttributes And SubfolderOffAttrs) = 0 AndAlso
                               Not findData.IsDotOrDotDot Then
                                SearchIn(path & findData.cFileName & "\")
                            End If
                        Loop While NativeMethods.FindNextFile(handle, findData)
                    End If
                End Using
            End If
        Finally
            fCurrentLevel -= 1
        End Try
    End Sub

    Private Function IsAcceptable(folder As String, ByRef findData As NativeMethods.WIN32_FIND_DATA) As Boolean
        Return Not Aborted AndAlso ActiveCriteria.Matches(folder, findData)
    End Function

#End Region

#Region "Search thread"

    Private Sub SearchThreadProc()
        Dim failure As ExceptionDispatchInfo = Nothing
        Try
            SearchForFiles()
        Catch ex As Exception
            ' Reported by SearchThreadTerminated
            failure = ExceptionDispatchInfo.Capture(ex)
        End Try
        ' Tells that the search thread is terminated: to the thread of the synchronizing object
        ' when there is one, otherwise to the thread which started the search
        Dim operation = SearchOperation
        Dim sync = fSynchronizingObject
        Try
            If sync IsNot Nothing Then
                sync.BeginInvoke(SearchThreadTerminatedCallback, New Object() {failure})
                operation.OperationCompleted()
            Else
                operation.PostOperationCompleted(SearchThreadTerminatedCallback, failure)
            End If
        Catch ex As InvalidOperationException
            ' That thread does not process messages anymore: the application is closing
            SearchThread = Nothing
            SearchOperation = Nothing
            ActiveCriteria = Nothing
            ActiveTarget = Nothing
            Volatile.Write(fBusy, False)
        End Try
    End Sub

    Private Sub SearchThreadTerminated(state As Object)
        SearchThread = Nothing
        SearchOperation = Nothing
        FinalizeSearch()
        ' An exception raised inside the search thread (by an event handler for instance)
        ' is reported here, as it is when the search is not threaded
        Dim failure = TryCast(state, ExceptionDispatchInfo)
        If failure IsNot Nothing Then failure.Throw()
    End Sub

#End Region

#Region "Event dispatching"

    Private Sub DoSearchBegin()
        Dispatch(SearchBeginInvoker, EventArgs.Empty, SearchBeginEvent IsNot Nothing)
    End Sub

    Private Sub DoSearchFinish()
        If Volatile.Read(fDisposed) Then Return
        Dispatch(SearchFinishInvoker, EventArgs.Empty, SearchFinishEvent IsNot Nothing)
    End Sub

    Private Function DoFolderChange(folder As String) As FolderIgnore
        If Aborted Then Return FolderIgnore.None
        Dim e As New FolderChangeEventArgs(folder)
        Dispatch(FolderChangeInvoker, e, FolderChangeEvent IsNot Nothing)
        Return e.IgnoreFolder
    End Function

    Private Sub DoFileMatch(folder As String, ByRef findData As NativeMethods.WIN32_FIND_DATA)
        If Aborted Then Return
        Dim fileInfo As New FileDetails(
            folder,
            findData.cFileName,
            CType(findData.dwFileAttributes, FileAttributes),
            findData.FileSize,
            FileTimeToDateTime(findData.ftCreationTime),
            FileTimeToDateTime(findData.ftLastWriteTime),
            FileTimeToDateTime(findData.ftLastAccessTime))
        Dispatch(FileMatchInvoker, New FileMatchEventArgs(fileInfo), FileMatchEvent IsNot Nothing)
    End Sub

    ''' <summary>
    ''' Calls a method that raises an event. The call goes through the synchronizing object
    ''' when the event has handlers which have to run in another thread.
    ''' </summary>
    Private Sub Dispatch(Of T As EventArgs)(invoker As Action(Of T), e As T, hasHandlers As Boolean)
        Dim sync = fSynchronizingObject
        If sync IsNot Nothing AndAlso hasHandlers AndAlso sync.InvokeRequired Then
            Try
                sync.Invoke(invoker, New Object() {e})
            Catch ex As InvalidOperationException When IsSynchronizingObjectGone(sync)
                ' The handlers cannot be called anymore (the form is closed for instance)
                Volatile.Write(fAborted, True)
            Catch ex As InvalidAsynchronousStateException
                ' The thread of the synchronizing object is terminated
                Volatile.Write(fAborted, True)
            End Try
        Else
            invoker(e)
        End If
    End Sub

    Private Function IsSynchronizingObjectGone(sync As ISynchronizeInvoke) As Boolean
        If Volatile.Read(fDisposed) OrElse Aborted Then Return True
        Dim control = TryCast(sync, Control)
        Return control IsNot Nothing AndAlso
               (control.IsDisposed OrElse control.Disposing OrElse Not control.IsHandleCreated)
    End Function

#End Region

End Class
