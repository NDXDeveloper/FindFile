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

Imports System.Globalization
Imports System.Runtime.InteropServices
Imports System.Text

''' <summary>
''' Helper functions of the FindFile unit.
''' </summary>
Public Module FindFileUtils

    Friend Const Delimiter As Char = ";"c
    Friend Const IncludeSign As Char = ">"c
    Friend Const ExcludeSign As Char = "<"c

    ''' <summary>
    ''' A subfolder is not searched when it has one of these attributes and the attribute
    ''' is required to be unset by the attributes criteria.
    ''' </summary>
    Friend Const SubfolderOffAttrsMask As Integer =
        NativeMethods.FILE_ATTRIBUTE_HIDDEN Or NativeMethods.FILE_ATTRIBUTE_SYSTEM Or
        NativeMethods.FILE_ATTRIBUTE_DEVICE Or NativeMethods.FILE_ATTRIBUTE_TEMPORARY Or
        NativeMethods.FILE_ATTRIBUTE_OFFLINE Or NativeMethods.FILE_ATTRIBUTE_ENCRYPTED Or
        NativeMethods.FILE_ATTRIBUTE_VIRTUAL

    ''' <summary>Greatest file time that can be converted to a <see cref="Date"/>.</summary>
    Private Const MaxFileTime As Long = 2650467743999999999L

    Private ReadOnly PathDelimiters As Char() = {"\"c, ":"c}

#Region "Public functions"

    ''' <summary>
    ''' Formats a file size as Bytes, KB, MB or GB.
    ''' </summary>
    Public Function FormatFileSize(size As Long) As String
        Const KB As Long = 1024
        Const MB As Long = 1024 * KB
        Const GB As Long = 1024 * MB
        If size < KB Then
            Return size.ToString("#,##0 'Bytes'", CultureInfo.CurrentCulture)
        ElseIf size < MB Then
            Return (size / KB).ToString("#,##0.0 'KB'", CultureInfo.CurrentCulture)
        ElseIf size < GB Then
            Return (size / MB).ToString("#,##0.0 'MB'", CultureInfo.CurrentCulture)
        Else
            Return (size / GB).ToString("#,##0.0 'GB'", CultureInfo.CurrentCulture)
        End If
    End Function

    ''' <summary>
    ''' Converts a Windows file time (UTC) to a local date and time.
    ''' Returns <see cref="Date.MinValue"/> when the file time is not valid.
    ''' </summary>
    Public Function FileTimeToDateTime(fileTime As Long) As Date
        If fileTime < 0 OrElse fileTime > MaxFileTime Then Return Date.MinValue
        Try
            Return Date.FromFileTime(fileTime)
        Catch ex As ArgumentOutOfRangeException
            Return Date.MinValue
        End Try
    End Function

    ''' <summary>
    ''' Determines whether a string matches a mask. The mask can contain the * and ? wildcards,
    ''' and the comparison is not case sensitive.
    ''' </summary>
    ''' <param name="s">The string to check.</param>
    ''' <param name="mask">The mask to compare the string with.</param>
    Public Function WildcardMatches(s As String, mask As String) As Boolean
        Return WildcardMatches(If(s, String.Empty), 0, If(mask, String.Empty), 0, CharMaps.Lower)
    End Function

    ''' <summary>
    ''' Determines whether a file contains a phrase. The file can be an ANSI file, or a Unicode
    ''' (little or big endian) or an UTF-8 file with a byte order mark.
    ''' </summary>
    ''' <param name="fileName">Full path of the file.</param>
    ''' <param name="phrase">The text to look for. An empty phrase is always found.</param>
    ''' <param name="options">The options of the search.</param>
    Public Function FileContains(fileName As String, phrase As String, options As ContentSearchOptions) As Boolean
        If String.IsNullOrEmpty(phrase) Then Return True
        Return New PhraseMatcher(phrase, options).FileContains(fileName, Nothing)
    End Function

#End Region

#Region "Internal functions"

    ' Direct translation of the recursive Delphi function, where both strings are zero terminated
    Private Function WildcardMatches(s As String, si As Integer, m As String, mi As Integer,
                                     charMap As Char()) As Boolean
        Dim sLen = s.Length
        Dim mLen = m.Length
        While si < sLen AndAlso mi < mLen AndAlso m(mi) <> "*"c
            If m(mi) <> "?"c AndAlso charMap(AscW(m(mi))) <> charMap(AscW(s(si))) Then Return False
            si += 1
            mi += 1
        End While
        If si >= sLen OrElse (mi < mLen AndAlso m(mi) = "*"c) Then
            While mi < mLen AndAlso (m(mi) = "*"c OrElse m(mi) = "?"c)
                mi += 1
            End While
            If si >= sLen OrElse mi >= mLen Then Return mi >= mLen
            Dim stopChar = charMap(AscW(m(mi)))
            mi += 1
            Dim result = False
            While si < sLen AndAlso Not result
                While si < sLen AndAlso charMap(AscW(s(si))) <> stopChar
                    si += 1
                End While
                If si < sLen Then
                    si += 1
                    result = WildcardMatches(s, si, m, mi, charMap)
                End If
            End While
            Return result
        End If
        Return False
    End Function

    ''' <summary>
    ''' Splits a delimited string. The items are trimmed; empty and duplicate items are ignored.
    ''' </summary>
    Friend Function StringListFromString(str As String, delimiter As Char) As List(Of String)
        Dim result As New List(Of String)()
        If String.IsNullOrEmpty(str) Then Return result
        For Each part In str.Split(delimiter)
            Dim item = DelphiTrim(part)
            If item.Length <> 0 AndAlso Not ContainsText(result, item) Then result.Add(item)
        Next
        Return result
    End Function

    Private Function ContainsText(list As List(Of String), item As String) As Boolean
        For Each s In list
            If String.Equals(s, item, StringComparison.OrdinalIgnoreCase) Then Return True
        Next
        Return False
    End Function

    ''' <summary>
    ''' Removes the leading and trailing spaces and control characters (Delphi Trim).
    ''' </summary>
    Friend Function DelphiTrim(s As String) As String
        Dim first = 0
        Dim last = s.Length - 1
        While first <= last AndAlso s(first) <= " "c
            first += 1
        End While
        While last >= first AndAlso s(last) <= " "c
            last -= 1
        End While
        Return s.Substring(first, last - first + 1)
    End Function

    ''' <summary>
    ''' Converts a string to an integer, or returns the default value when the string is
    ''' not a valid integer (Delphi StrToIntDef).
    ''' </summary>
    Friend Function StrToIntDef(s As String, defaultValue As Integer) As Integer
        Dim value As Integer
        If Integer.TryParse(s, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, value) Then Return value
        Return defaultValue
    End Function

    ''' <summary>Returns the name and extension part of a path (Delphi ExtractFileName).</summary>
    Friend Function ExtractFileName(fileName As String) As String
        Return fileName.Substring(fileName.LastIndexOfAny(PathDelimiters) + 1)
    End Function

    ''' <summary>Returns the drive and directory part of a path (Delphi ExtractFilePath).</summary>
    Friend Function ExtractFilePath(fileName As String) As String
        Return fileName.Substring(0, fileName.LastIndexOfAny(PathDelimiters) + 1)
    End Function

    ''' <summary>Ensures that a path ends with a backslash (Delphi IncludeTrailingPathDelimiter).</summary>
    Friend Function IncludeTrailingPathDelimiter(path As String) As String
        If path.Length = 0 OrElse path(path.Length - 1) <> "\"c Then Return path & "\"
        Return path
    End Function

    ''' <summary>
    ''' Returns the fully qualified path of a file name (Delphi ExpandFileName).
    ''' Returns an empty string when the path cannot be expanded.
    ''' </summary>
    Friend Function ExpandFileName(fileName As String) As String
        If fileName.Length = 0 Then Return String.Empty
        Dim buffer As New StringBuilder(NativeMethods.MAX_PATH)
        Dim length = NativeMethods.GetFullPathName(fileName, buffer.Capacity, buffer, IntPtr.Zero)
        If length > buffer.Capacity Then
            buffer = New StringBuilder(length)
            length = NativeMethods.GetFullPathName(fileName, buffer.Capacity, buffer, IntPtr.Zero)
        End If
        If length <= 0 OrElse length > buffer.Capacity Then Return String.Empty
        Return buffer.ToString()
    End Function

    ''' <summary>
    ''' Returns the fully qualified path of a file name, where a mapped network drive is
    ''' replaced by its UNC name (Delphi ExpandUNCFileName).
    ''' </summary>
    Friend Function ExpandUNCFileName(fileName As String) As String
        ' First get the local resource version of the file name
        Dim result = ExpandFileName(fileName)
        If result.Length >= 3 AndAlso result(1) = ":"c Then
            Dim drive = Char.ToUpperInvariant(result(0))
            If drive >= "A"c AndAlso drive <= "Z"c Then result = GetUniversalName(result)
        End If
        Return result
    End Function

    Private Function GetUniversalName(fileName As String) As String
        Dim size = 2048
        For attempt = 1 To 2
            Dim buffer = Marshal.AllocHGlobal(size)
            Try
                Dim status = NativeMethods.WNetGetUniversalName(
                    fileName, NativeMethods.UNIVERSAL_NAME_INFO_LEVEL, buffer, size)
                If status = NativeMethods.NO_ERROR Then
                    ' UNIVERSAL_NAME_INFO: a single pointer to the universal name
                    Dim universalName = Marshal.PtrToStringUni(Marshal.ReadIntPtr(buffer))
                    If Not String.IsNullOrEmpty(universalName) Then Return universalName
                    Return fileName
                End If
                If status <> NativeMethods.ERROR_MORE_DATA Then Return fileName
            Finally
                Marshal.FreeHGlobal(buffer)
            End Try
        Next
        Return fileName
    End Function

    ''' <summary>
    ''' Checks a date against an upper and a lower limit. A limit is ignored when it is
    ''' Date.MinValue. A limit without time part checks the date only, and a limit without
    ''' date part (0001-01-01) checks the time only.
    ''' </summary>
    Friend Function IsDateBetween(aDate As Date, before As Date, after As Date) As Boolean
        Dim result = True
        If before <> Date.MinValue Then
            If before.TimeOfDay = TimeSpan.Zero Then        ' Checks date only
                result = result AndAlso (aDate.Date <= before)
            ElseIf before.Date = Date.MinValue Then         ' Checks time only
                result = result AndAlso (aDate.TimeOfDay <= before.TimeOfDay)
            Else                                            ' Checks date and time
                result = result AndAlso (aDate <= before)
            End If
        End If
        If after <> Date.MinValue Then
            If after.TimeOfDay = TimeSpan.Zero Then         ' Checks date only
                result = result AndAlso (aDate.Date >= after)
            ElseIf after.Date = Date.MinValue Then          ' Checks time only
                result = result AndAlso (aDate.TimeOfDay >= after.TimeOfDay)
            Else                                            ' Checks date and time
                result = result AndAlso (aDate >= after)
            End If
        End If
        Return result
    End Function

#End Region

End Module
