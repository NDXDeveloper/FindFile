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
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.Win32.SafeHandles;

namespace FindFileApp;

/// <summary>
/// Windows API (Win32) declarations used by the <see cref="FindFile"/> component.
/// They make the component specific to Windows.
/// </summary>
internal static class NativeMethods
{
    internal const int MAX_PATH = 260;

    internal const int NO_ERROR = 0;
    internal const int ERROR_MORE_DATA = 234;

    internal const int UNIVERSAL_NAME_INFO_LEVEL = 1;

    internal const int SEM_FAILCRITICALERRORS = 0x1;

    // File attributes (the Delphi unit declares the same FILE_ATTRIBUTE_xxx constants)
    internal const int FILE_ATTRIBUTE_READONLY = 0x1;
    internal const int FILE_ATTRIBUTE_HIDDEN = 0x2;
    internal const int FILE_ATTRIBUTE_SYSTEM = 0x4;
    internal const int FILE_ATTRIBUTE_DIRECTORY = 0x10;
    internal const int FILE_ATTRIBUTE_ARCHIVE = 0x20;
    internal const int FILE_ATTRIBUTE_DEVICE = 0x40;
    internal const int FILE_ATTRIBUTE_NORMAL = 0x80;
    internal const int FILE_ATTRIBUTE_TEMPORARY = 0x100;
    internal const int FILE_ATTRIBUTE_SPARSE_FILE = 0x200;
    internal const int FILE_ATTRIBUTE_REPARSE_POINT = 0x400;
    internal const int FILE_ATTRIBUTE_COMPRESSED = 0x800;
    internal const int FILE_ATTRIBUTE_OFFLINE = 0x1000;
    internal const int FILE_ATTRIBUTE_NOT_CONTENT_INDEXED = 0x2000;
    internal const int FILE_ATTRIBUTE_ENCRYPTED = 0x4000;
    internal const int FILE_ATTRIBUTE_VIRTUAL = 0x10000;

    /// <summary>
    /// WIN32_FIND_DATAW. The FILETIME members are declared as 64-bit integers,
    /// which is why the structure is packed on 4 bytes.
    /// </summary>
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4)]
    internal struct WIN32_FIND_DATA
    {
        public int dwFileAttributes;
        public long ftCreationTime;
        public long ftLastAccessTime;
        public long ftLastWriteTime;
        public uint nFileSizeHigh;
        public uint nFileSizeLow;
        public int dwReserved0;
        public int dwReserved1;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = MAX_PATH)]
        public string cFileName;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 14)]
        public string cAlternateFileName;

        /// <summary>Size of the file in bytes.</summary>
        public long FileSize => ((long)nFileSizeHigh << 32) | nFileSizeLow;

        /// <summary>Whether the entry is a directory.</summary>
        public bool IsDirectory => (dwFileAttributes & FILE_ATTRIBUTE_DIRECTORY) != 0;

        /// <summary>Whether the entry is one of the "." and ".." pseudo directories.</summary>
        public bool IsDotOrDotDot
        {
            get
            {
                string name = cFileName;
                return name.Length > 0 && name.Length <= 2 && name[0] == '.' &&
                       (name.Length == 1 || name[1] == '.');
            }
        }
    }

    [DllImport("kernel32.dll", EntryPoint = "FindFirstFileW", CharSet = CharSet.Unicode, SetLastError = true)]
    internal static extern SafeFindHandle FindFirstFile(string lpFileName, out WIN32_FIND_DATA lpFindFileData);

    [DllImport("kernel32.dll", EntryPoint = "FindNextFileW", CharSet = CharSet.Unicode, SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static extern bool FindNextFile(SafeFindHandle hFindFile, out WIN32_FIND_DATA lpFindFileData);

    [DllImport("kernel32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static extern bool FindClose(IntPtr hFindFile);

    [DllImport("kernel32.dll", EntryPoint = "GetFullPathNameW", CharSet = CharSet.Unicode, SetLastError = true)]
    internal static extern int GetFullPathName(string lpFileName, int nBufferLength,
                                               StringBuilder lpBuffer, IntPtr lpFilePart);

    [DllImport("kernel32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static extern bool SetThreadErrorMode(int dwNewMode, out int lpOldMode);

    /// <summary>Returns the identifier of the ANSI code page of Windows.</summary>
    [DllImport("kernel32.dll")]
    internal static extern int GetACP();

    [DllImport("mpr.dll", EntryPoint = "WNetGetUniversalNameW", CharSet = CharSet.Unicode)]
    internal static extern int WNetGetUniversalName(string lpLocalPath, int dwInfoLevel,
                                                    IntPtr lpBuffer, ref int lpBufferSize);
}

/// <summary>
/// Search handle returned by FindFirstFile, released with FindClose.
/// </summary>
internal sealed class SafeFindHandle : SafeHandleZeroOrMinusOneIsInvalid
{
    private SafeFindHandle()
        : base(true)
    {
    }

    protected override bool ReleaseHandle()
    {
        return NativeMethods.FindClose(handle);
    }
}
