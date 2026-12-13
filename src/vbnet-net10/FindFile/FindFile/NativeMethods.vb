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

Imports System.Runtime.InteropServices
Imports System.Text
Imports Microsoft.Win32.SafeHandles

''' <summary>
''' Windows API (Win32) declarations used by the <see cref="FindFile"/> component.
''' They make the component specific to Windows.
''' </summary>
Friend NotInheritable Class NativeMethods

    Private Sub New()
    End Sub

    Friend Const MAX_PATH As Integer = 260

    Friend Const NO_ERROR As Integer = 0
    Friend Const ERROR_MORE_DATA As Integer = 234

    Friend Const UNIVERSAL_NAME_INFO_LEVEL As Integer = 1

    Friend Const SEM_FAILCRITICALERRORS As Integer = &H1

    ' File attributes (the Delphi unit declares the same FILE_ATTRIBUTE_xxx constants)
    Friend Const FILE_ATTRIBUTE_READONLY As Integer = &H1
    Friend Const FILE_ATTRIBUTE_HIDDEN As Integer = &H2
    Friend Const FILE_ATTRIBUTE_SYSTEM As Integer = &H4
    Friend Const FILE_ATTRIBUTE_DIRECTORY As Integer = &H10
    Friend Const FILE_ATTRIBUTE_ARCHIVE As Integer = &H20
    Friend Const FILE_ATTRIBUTE_DEVICE As Integer = &H40
    Friend Const FILE_ATTRIBUTE_NORMAL As Integer = &H80
    Friend Const FILE_ATTRIBUTE_TEMPORARY As Integer = &H100
    Friend Const FILE_ATTRIBUTE_SPARSE_FILE As Integer = &H200
    Friend Const FILE_ATTRIBUTE_REPARSE_POINT As Integer = &H400
    Friend Const FILE_ATTRIBUTE_COMPRESSED As Integer = &H800
    Friend Const FILE_ATTRIBUTE_OFFLINE As Integer = &H1000
    Friend Const FILE_ATTRIBUTE_NOT_CONTENT_INDEXED As Integer = &H2000
    Friend Const FILE_ATTRIBUTE_ENCRYPTED As Integer = &H4000
    Friend Const FILE_ATTRIBUTE_VIRTUAL As Integer = &H10000

    ''' <summary>
    ''' WIN32_FIND_DATAW. The FILETIME members are declared as 64-bit integers,
    ''' which is why the structure is packed on 4 bytes.
    ''' </summary>
    <StructLayout(LayoutKind.Sequential, CharSet:=CharSet.Unicode, Pack:=4)>
    Friend Structure WIN32_FIND_DATA
        Public dwFileAttributes As Integer
        Public ftCreationTime As Long
        Public ftLastAccessTime As Long
        Public ftLastWriteTime As Long
        Public nFileSizeHigh As UInteger
        Public nFileSizeLow As UInteger
        Public dwReserved0 As Integer
        Public dwReserved1 As Integer
        <MarshalAs(UnmanagedType.ByValTStr, SizeConst:=MAX_PATH)>
        Public cFileName As String
        <MarshalAs(UnmanagedType.ByValTStr, SizeConst:=14)>
        Public cAlternateFileName As String

        ''' <summary>Size of the file in bytes.</summary>
        Public ReadOnly Property FileSize As Long
            Get
                Return (CLng(nFileSizeHigh) << 32) Or CLng(nFileSizeLow)
            End Get
        End Property

        ''' <summary>Whether the entry is a directory.</summary>
        Public ReadOnly Property IsDirectory As Boolean
            Get
                Return (dwFileAttributes And FILE_ATTRIBUTE_DIRECTORY) <> 0
            End Get
        End Property

        ''' <summary>Whether the entry is one of the "." and ".." pseudo directories.</summary>
        Public ReadOnly Property IsDotOrDotDot As Boolean
            Get
                Dim name = cFileName
                Return name.Length > 0 AndAlso name.Length <= 2 AndAlso name(0) = "."c AndAlso
                       (name.Length = 1 OrElse name(1) = "."c)
            End Get
        End Property
    End Structure

    <DllImport("kernel32.dll", EntryPoint:="FindFirstFileW", CharSet:=CharSet.Unicode, SetLastError:=True)>
    Friend Shared Function FindFirstFile(lpFileName As String,
                                         <Out> ByRef lpFindFileData As WIN32_FIND_DATA) As SafeFindHandle
    End Function

    <DllImport("kernel32.dll", EntryPoint:="FindNextFileW", CharSet:=CharSet.Unicode, SetLastError:=True)>
    Friend Shared Function FindNextFile(hFindFile As SafeFindHandle,
                                        <Out> ByRef lpFindFileData As WIN32_FIND_DATA) As <MarshalAs(UnmanagedType.Bool)> Boolean
    End Function

    <DllImport("kernel32.dll", SetLastError:=True)>
    Friend Shared Function FindClose(hFindFile As IntPtr) As <MarshalAs(UnmanagedType.Bool)> Boolean
    End Function

    <DllImport("kernel32.dll", EntryPoint:="GetFullPathNameW", CharSet:=CharSet.Unicode, SetLastError:=True)>
    Friend Shared Function GetFullPathName(lpFileName As String, nBufferLength As Integer,
                                           lpBuffer As StringBuilder, lpFilePart As IntPtr) As Integer
    End Function

    <DllImport("kernel32.dll")>
    Friend Shared Function SetThreadErrorMode(dwNewMode As Integer,
                                              <Out> ByRef lpOldMode As Integer) As <MarshalAs(UnmanagedType.Bool)> Boolean
    End Function

    ''' <summary>Returns the identifier of the ANSI code page of Windows.</summary>
    <DllImport("kernel32.dll")>
    Friend Shared Function GetACP() As Integer
    End Function

    <DllImport("mpr.dll", EntryPoint:="WNetGetUniversalNameW", CharSet:=CharSet.Unicode)>
    Friend Shared Function WNetGetUniversalName(lpLocalPath As String, dwInfoLevel As Integer,
                                                lpBuffer As IntPtr, ByRef lpBufferSize As Integer) As Integer
    End Function

End Class

''' <summary>
''' Search handle returned by FindFirstFile, released with FindClose.
''' </summary>
Friend NotInheritable Class SafeFindHandle
    Inherits SafeHandleZeroOrMinusOneIsInvalid

    Private Sub New()
        MyBase.New(True)
    End Sub

    Protected Overrides Function ReleaseHandle() As Boolean
        Return NativeMethods.FindClose(handle)
    End Function

End Class
