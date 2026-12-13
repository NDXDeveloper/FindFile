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
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Drawing;
using System.IO;
using System.Runtime.ExceptionServices;
using System.Threading;
using System.Windows.Forms;
using static FindFileApp.FindFileUtils;

namespace FindFileApp;

/// <summary>
/// Non-visual component which locates files or folders in the file system and directory
/// tree with an extensive set of conditions: location (local or UNC path, with directory
/// level confining), file name with wildcards, file attributes, range of file size, range
/// of creation / last modification / last access date and time, and content of the file
/// (ANSI, Unicode little and big endian, and UTF-8 encodings).
/// <para>The component can use a separate and dedicated thread to do the search in
/// background (see <see cref="Threaded"/> and <see cref="SynchronizingObject"/>).</para>
/// <para>The component is specific to Windows: it reads the folders with the Windows API
/// (see <see cref="NativeMethods"/>).</para>
/// </summary>
[DesignerCategory("Code")]
[DefaultEvent("FileMatch")]
[DefaultProperty("Criteria")]
[ToolboxBitmap(typeof(FindFile), "FindFile.bmp")]
[Description("Locates files or folders in the file system with an extensive set of conditions.")]
public class FindFile : Component
{
    private readonly SearchCriteria _criteria = new SearchCriteria();
    private bool _threaded;
    private ThreadPriority _threadPriority = System.Threading.ThreadPriority.Normal;
    private ISynchronizeInvoke? _synchronizingObject;
    private bool _aborted;
    private bool _busy;
    private bool _disposed;
    private int _currentLevel;

    private SearchCriteria? _activeCriteria;
    private TargetPath? _activeTarget;
    private int _subfolderOffAttrs;
    private Thread? _searchThread;
    private AsyncOperation? _searchOperation;

    private readonly Action<FileMatchEventArgs> _fileMatchInvoker;
    private readonly Action<FolderChangeEventArgs> _folderChangeInvoker;
    private readonly Action<EventArgs> _searchBeginInvoker;
    private readonly Action<EventArgs> _searchFinishInvoker;
    private readonly SendOrPostCallback _searchThreadTerminatedCallback;

    #region Events

    /// <summary>
    /// Occurs when a file is matched with the search criteria.
    /// <para>NOTE: In threaded mode, the code of the event handler runs inside the search
    /// thread and must be thread safe, unless <see cref="SynchronizingObject"/> is set.</para>
    /// </summary>
    [Description("Occurs when a file is matched with the search criteria.")]
    public event FileMatchEventHandler? FileMatch;

    /// <summary>
    /// Occurs when the component begins to search in a new folder. Helps to monitor the
    /// current search location, and to bypass a folder and/or its subfolders.
    /// <para>NOTE: In threaded mode, the code of the event handler runs inside the search
    /// thread and must be thread safe, unless <see cref="SynchronizingObject"/> is set.</para>
    /// </summary>
    [Description("Occurs when the component begins to search in a new folder.")]
    public event FolderChangeEventHandler? FolderChange;

    /// <summary>
    /// Occurs when the search process is about to begin.
    /// </summary>
    [Description("Occurs when the search process is about to begin.")]
    public event EventHandler? SearchBegin;

    /// <summary>
    /// Occurs when the search is finished, because of either completion or calling
    /// the <see cref="Abort"/> method.
    /// </summary>
    [Description("Occurs when the search is finished, because of either completion or abortion.")]
    public event EventHandler? SearchFinish;

    #endregion

    public FindFile()
    {
        _fileMatchInvoker = OnFileMatch;
        _folderChangeInvoker = OnFolderChange;
        _searchBeginInvoker = OnSearchBegin;
        _searchFinishInvoker = OnSearchFinish;
        _searchThreadTerminatedCallback = SearchThreadTerminated;
    }

    public FindFile(IContainer? container)
        : this()
    {
        if (container != null) container.Add(this);
    }

    #region Properties

    /// <summary>
    /// Contains the search criteria.
    /// </summary>
    [Category("Behavior")]
    [Description("The search criteria.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public SearchCriteria Criteria
    {
        get
        {
            return _criteria;
        }
    }

    /// <summary>
    /// If true, the component uses a separate thread for its process.
    /// </summary>
    [Category("Behavior")]
    [DefaultValue(false)]
    [Description("If True, the component uses a separate thread for its process.")]
    public bool Threaded
    {
        get
        {
            return _threaded;
        }
        set
        {
            _threaded = value;
        }
    }

    /// <summary>
    /// Priority of the thread when the component is in the threaded mode.
    /// </summary>
    [Category("Behavior")]
    [DefaultValue(System.Threading.ThreadPriority.Normal)]
    [Description("Priority of the thread when the component is in the threaded mode.")]
    public ThreadPriority ThreadPriority
    {
        get
        {
            return _threadPriority;
        }
        set
        {
            _threadPriority = value;
        }
    }

    /// <summary>
    /// Object used to marshal the event handler calls, usually the form that hosts the
    /// component. When it is set, the handlers of all the events run in the thread of this
    /// object, even in threaded mode. When it is null, the handlers of the
    /// <see cref="FileMatch"/> and <see cref="FolderChange"/> events run inside the search
    /// thread, as they do in the Delphi component.
    /// </summary>
    [Browsable(false)]
    [DefaultValue(typeof(ISynchronizeInvoke), null)]
    [Description("Object used to marshal the event handler calls issued by the search thread.")]
    public ISynchronizeInvoke? SynchronizingObject
    {
        get
        {
            // At design time, the form that hosts the component is the default value
            if (_synchronizingObject == null && DesignMode)
            {
                if (GetService(typeof(IDesignerHost)) is IDesignerHost host)
                {
                    _synchronizingObject = host.RootComponent as ISynchronizeInvoke;
                }
            }
            return _synchronizingObject;
        }
        set
        {
            _synchronizingObject = value;
        }
    }

    /// <summary>
    /// When it is true, means a search is running and it is not finished yet.
    /// </summary>
    [Browsable(false)]
    public bool Busy
    {
        get
        {
            return Volatile.Read(ref _busy);
        }
    }

    /// <summary>
    /// When it is true, indicates that the current (or last) search has been cancelled.
    /// </summary>
    [Browsable(false)]
    public bool Aborted
    {
        get
        {
            return Volatile.Read(ref _aborted);
        }
    }

    /// <summary>
    /// Determines on which directory level the search is running now.
    /// </summary>
    [Browsable(false)]
    public int CurrentLevel
    {
        get
        {
            return _currentLevel;
        }
    }

    #endregion

    #region Methods

    /// <summary>
    /// Starts the search process. In threaded mode the method returns immediately and the
    /// <see cref="SearchFinish"/> event tells when the search is finished. Otherwise the
    /// method returns when the search is finished.
    /// </summary>
    public void Execute()
    {
        if (_disposed) throw new ObjectDisposedException(GetType().Name);
        if (Busy) return;
        InitializeSearch();
        if (!_threaded)
        {
            try
            {
                DoSearchBegin();
                SearchForFiles();
            }
            finally
            {
                FinalizeSearch();
            }
        }
        else
        {
            try
            {
                DoSearchBegin();
                _searchOperation = AsyncOperationManager.CreateOperation(null);
                _searchThread = new Thread(SearchThreadProc);
                _searchThread.Name = "FindFile";
                _searchThread.IsBackground = true;
                _searchThread.Priority = _threadPriority;
                _searchThread.Start();
            }
            catch
            {
                _searchThread = null;
                FinalizeSearch();
                throw;
            }
        }
    }

    /// <summary>
    /// Aborts the search and sets the <see cref="Aborted"/> property to true. Calling this
    /// method does not mean that the search process halts immediately: use the
    /// <see cref="SearchFinish"/> event to know exactly when the process is stopped.
    /// </summary>
    public void Abort()
    {
        if (Busy) Volatile.Write(ref _aborted, true);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            Volatile.Write(ref _disposed, true);
            if (Busy) Abort();
        }
        base.Dispose(disposing);
    }

    /// <summary>Raises the <see cref="FileMatch"/> event.</summary>
    protected virtual void OnFileMatch(FileMatchEventArgs e)
    {
        FileMatch?.Invoke(this, e);
    }

    /// <summary>Raises the <see cref="FolderChange"/> event.</summary>
    protected virtual void OnFolderChange(FolderChangeEventArgs e)
    {
        FolderChange?.Invoke(this, e);
    }

    /// <summary>Raises the <see cref="SearchBegin"/> event.</summary>
    protected virtual void OnSearchBegin(EventArgs e)
    {
        SearchBegin?.Invoke(this, e);
    }

    /// <summary>Raises the <see cref="SearchFinish"/> event.</summary>
    protected virtual void OnSearchFinish(EventArgs e)
    {
        SearchFinish?.Invoke(this, e);
    }

    #endregion

    #region Search

    private bool IsAborted()
    {
        return Volatile.Read(ref _aborted);
    }

    private void InitializeSearch()
    {
        Volatile.Write(ref _busy, true);
        Volatile.Write(ref _aborted, false);
        // The search works on a copy of the criteria
        _activeCriteria = new SearchCriteria();
        _activeCriteria.Assign(_criteria);
        _activeCriteria.Content.AbortCheck = IsAborted;
        _subfolderOffAttrs = _activeCriteria.Attributes.OffAttributes & SubfolderOffAttrsMask;
    }

    private void FinalizeSearch()
    {
        _activeCriteria = null;
        _activeTarget = null;
        Volatile.Write(ref _busy, false);
        DoSearchFinish();
    }

    private void SearchForFiles()
    {
        // Prevents the system from asking to insert a disk in an empty removable drive
        bool modeChanged = NativeMethods.SetThreadErrorMode(NativeMethods.SEM_FAILCRITICALERRORS, out int oldMode);
        try
        {
            if (modeChanged && (oldMode & ~NativeMethods.SEM_FAILCRITICALERRORS) != 0)
            {
                NativeMethods.SetThreadErrorMode(oldMode | NativeMethods.SEM_FAILCRITICALERRORS, out _);
            }
            foreach (TargetPath target in _activeCriteria!.Files.GetTargetPaths())
            {
                if (Aborted) return;
                _currentLevel = 0;
                _activeTarget = target;
                SearchIn(target.Folder);
            }
        }
        finally
        {
            if (modeChanged) NativeMethods.SetThreadErrorMode(oldMode, out _);
        }
    }

    private void SearchIn(string path)
    {
        if (Aborted) return;
        _currentLevel++;
        try
        {
            FolderIgnore ignoreFolder = DoFolderChange(path);
            TargetPath target = _activeTarget!;
            NativeMethods.WIN32_FIND_DATA findData;
            // Searches in the current folder for all file masks
            if ((ignoreFolder == FolderIgnore.None || ignoreFolder == FolderIgnore.JustSubfolders) &&
                _currentLevel >= target.MinLevel)
            {
                foreach (string fileMask in target.FileMasks)
                {
                    using (SafeFindHandle handle = NativeMethods.FindFirstFile(path + fileMask, out findData))
                    {
                        if (!handle.IsInvalid)
                        {
                            do
                            {
                                if (Aborted) return;
                                if ((!findData.IsDirectory || !findData.IsDotOrDotDot) &&
                                    IsAcceptable(path, ref findData))
                                {
                                    DoFileMatch(path, ref findData);
                                }
                            }
                            while (NativeMethods.FindNextFile(handle, out findData));
                        }
                    }
                }
            }
            // Searches in subfolders
            if (target.Recursive &&
                (ignoreFolder == FolderIgnore.None || ignoreFolder == FolderIgnore.JustThis) &&
                (target.MaxLevel == 0 || _currentLevel < target.MaxLevel))
            {
                using (SafeFindHandle handle = NativeMethods.FindFirstFile(path + "*.*", out findData))
                {
                    if (!handle.IsInvalid)
                    {
                        do
                        {
                            if (Aborted) return;
                            if (findData.IsDirectory &&
                                (findData.dwFileAttributes & _subfolderOffAttrs) == 0 &&
                                !findData.IsDotOrDotDot)
                            {
                                SearchIn(path + findData.cFileName + "\\");
                            }
                        }
                        while (NativeMethods.FindNextFile(handle, out findData));
                    }
                }
            }
        }
        finally
        {
            _currentLevel--;
        }
    }

    private bool IsAcceptable(string folder, ref NativeMethods.WIN32_FIND_DATA findData)
    {
        return !Aborted && _activeCriteria!.Matches(folder, ref findData);
    }

    #endregion

    #region Search thread

    private void SearchThreadProc()
    {
        ExceptionDispatchInfo? failure = null;
        try
        {
            SearchForFiles();
        }
        catch (Exception ex)
        {
            // Reported by SearchThreadTerminated
            failure = ExceptionDispatchInfo.Capture(ex);
        }
        // Tells that the search thread is terminated: to the thread of the synchronizing object
        // when there is one, otherwise to the thread which started the search
        AsyncOperation operation = _searchOperation!;
        ISynchronizeInvoke? sync = _synchronizingObject;
        try
        {
            if (sync != null)
            {
                sync.BeginInvoke(_searchThreadTerminatedCallback, new object?[] { failure });
                operation.OperationCompleted();
            }
            else
            {
                operation.PostOperationCompleted(_searchThreadTerminatedCallback, failure);
            }
        }
        catch (InvalidOperationException)
        {
            // That thread does not process messages anymore: the application is closing
            _searchThread = null;
            _searchOperation = null;
            _activeCriteria = null;
            _activeTarget = null;
            Volatile.Write(ref _busy, false);
        }
    }

    private void SearchThreadTerminated(object? state)
    {
        _searchThread = null;
        _searchOperation = null;
        FinalizeSearch();
        // An exception raised inside the search thread (by an event handler for instance)
        // is reported here, as it is when the search is not threaded
        if (state is ExceptionDispatchInfo failure) failure.Throw();
    }

    #endregion

    #region Event dispatching

    private void DoSearchBegin()
    {
        Dispatch(_searchBeginInvoker, EventArgs.Empty, SearchBegin != null);
    }

    private void DoSearchFinish()
    {
        if (Volatile.Read(ref _disposed)) return;
        Dispatch(_searchFinishInvoker, EventArgs.Empty, SearchFinish != null);
    }

    private FolderIgnore DoFolderChange(string folder)
    {
        if (Aborted) return FolderIgnore.None;
        var e = new FolderChangeEventArgs(folder);
        Dispatch(_folderChangeInvoker, e, FolderChange != null);
        return e.IgnoreFolder;
    }

    private void DoFileMatch(string folder, ref NativeMethods.WIN32_FIND_DATA findData)
    {
        if (Aborted) return;
        var fileInfo = new FileDetails(
            folder,
            findData.cFileName,
            (FileAttributes)findData.dwFileAttributes,
            findData.FileSize,
            FileTimeToDateTime(findData.ftCreationTime),
            FileTimeToDateTime(findData.ftLastWriteTime),
            FileTimeToDateTime(findData.ftLastAccessTime));
        Dispatch(_fileMatchInvoker, new FileMatchEventArgs(fileInfo), FileMatch != null);
    }

    /// <summary>
    /// Calls a method that raises an event. The call goes through the synchronizing object
    /// when the event has handlers which have to run in another thread.
    /// </summary>
    private void Dispatch<T>(Action<T> invoker, T e, bool hasHandlers)
        where T : EventArgs
    {
        ISynchronizeInvoke? sync = _synchronizingObject;
        if (sync != null && hasHandlers && sync.InvokeRequired)
        {
            try
            {
                sync.Invoke(invoker, new object[] { e });
            }
            catch (InvalidOperationException) when (IsSynchronizingObjectGone(sync))
            {
                // The handlers cannot be called anymore (the form is closed for instance)
                Volatile.Write(ref _aborted, true);
            }
            catch (InvalidAsynchronousStateException)
            {
                // The thread of the synchronizing object is terminated
                Volatile.Write(ref _aborted, true);
            }
        }
        else
        {
            invoker(e);
        }
    }

    private bool IsSynchronizingObjectGone(ISynchronizeInvoke sync)
    {
        if (Volatile.Read(ref _disposed) || Aborted) return true;
        return sync is Control control &&
               (control.IsDisposed || control.Disposing || !control.IsHandleCreated);
    }

    #endregion
}
