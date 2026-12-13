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
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;

namespace FindFileApp;

/// <summary>
/// Helper functions of the FindFile unit.
/// </summary>
public static class FindFileUtils
{
    internal const char Delimiter = ';';
    internal const char IncludeSign = '>';
    internal const char ExcludeSign = '<';

    /// <summary>
    /// A subfolder is not searched when it has one of these attributes and the attribute
    /// is required to be unset by the attributes criteria.
    /// </summary>
    internal const int SubfolderOffAttrsMask =
        NativeMethods.FILE_ATTRIBUTE_HIDDEN | NativeMethods.FILE_ATTRIBUTE_SYSTEM |
        NativeMethods.FILE_ATTRIBUTE_DEVICE | NativeMethods.FILE_ATTRIBUTE_TEMPORARY |
        NativeMethods.FILE_ATTRIBUTE_OFFLINE | NativeMethods.FILE_ATTRIBUTE_ENCRYPTED |
        NativeMethods.FILE_ATTRIBUTE_VIRTUAL;

    /// <summary>Greatest file time that can be converted to a <see cref="DateTime"/>.</summary>
    private const long MaxFileTime = 2650467743999999999L;

    private static readonly char[] PathDelimiters = { '\\', ':' };

    #region Public functions

    /// <summary>
    /// Formats a file size as Bytes, KB, MB or GB.
    /// </summary>
    public static string FormatFileSize(long size)
    {
        const long KB = 1024;
        const long MB = 1024 * KB;
        const long GB = 1024 * MB;
        if (size < KB)
        {
            return size.ToString("#,##0 'Bytes'", CultureInfo.CurrentCulture);
        }
        else if (size < MB)
        {
            return ((double)size / KB).ToString("#,##0.0 'KB'", CultureInfo.CurrentCulture);
        }
        else if (size < GB)
        {
            return ((double)size / MB).ToString("#,##0.0 'MB'", CultureInfo.CurrentCulture);
        }
        else
        {
            return ((double)size / GB).ToString("#,##0.0 'GB'", CultureInfo.CurrentCulture);
        }
    }

    /// <summary>
    /// Converts a Windows file time (UTC) to a local date and time.
    /// Returns <see cref="DateTime.MinValue"/> when the file time is not valid.
    /// </summary>
    public static DateTime FileTimeToDateTime(long fileTime)
    {
        if (fileTime < 0 || fileTime > MaxFileTime) return DateTime.MinValue;
        try
        {
            return DateTime.FromFileTime(fileTime);
        }
        catch (ArgumentOutOfRangeException)
        {
            return DateTime.MinValue;
        }
    }

    /// <summary>
    /// Determines whether a string matches a mask. The mask can contain the * and ? wildcards,
    /// and the comparison is not case sensitive.
    /// </summary>
    /// <param name="s">The string to check.</param>
    /// <param name="mask">The mask to compare the string with.</param>
    public static bool WildcardMatches(string? s, string? mask)
    {
        return WildcardMatches(s ?? string.Empty, 0, mask ?? string.Empty, 0, CharMaps.Lower);
    }

    /// <summary>
    /// Determines whether a file contains a phrase. The file can be an ANSI file, or a Unicode
    /// (little or big endian) or an UTF-8 file with a byte order mark.
    /// </summary>
    /// <param name="fileName">Full path of the file.</param>
    /// <param name="phrase">The text to look for. An empty phrase is always found.</param>
    /// <param name="options">The options of the search.</param>
    public static bool FileContains(string fileName, string? phrase, ContentSearchOptions options)
    {
        if (string.IsNullOrEmpty(phrase)) return true;
        return new PhraseMatcher(phrase, options).FileContains(fileName, null);
    }

    #endregion

    #region Internal functions

    // Direct translation of the recursive Delphi function, where both strings are zero terminated
    private static bool WildcardMatches(string s, int si, string m, int mi, char[] charMap)
    {
        int sLen = s.Length;
        int mLen = m.Length;
        while (si < sLen && mi < mLen && m[mi] != '*')
        {
            if (m[mi] != '?' && charMap[m[mi]] != charMap[s[si]]) return false;
            si++;
            mi++;
        }
        if (si >= sLen || (mi < mLen && m[mi] == '*'))
        {
            while (mi < mLen && (m[mi] == '*' || m[mi] == '?'))
            {
                mi++;
            }
            if (si >= sLen || mi >= mLen) return mi >= mLen;
            char stopChar = charMap[m[mi]];
            mi++;
            bool result = false;
            while (si < sLen && !result)
            {
                while (si < sLen && charMap[s[si]] != stopChar)
                {
                    si++;
                }
                if (si < sLen)
                {
                    si++;
                    result = WildcardMatches(s, si, m, mi, charMap);
                }
            }
            return result;
        }
        return false;
    }

    /// <summary>
    /// Splits a delimited string. The items are trimmed; empty and duplicate items are ignored.
    /// </summary>
    internal static List<string> StringListFromString(string? str, char delimiter)
    {
        var result = new List<string>();
        if (string.IsNullOrEmpty(str)) return result;
        foreach (string part in str.Split(delimiter))
        {
            string item = DelphiTrim(part);
            if (item.Length != 0 && !ContainsText(result, item)) result.Add(item);
        }
        return result;
    }

    private static bool ContainsText(List<string> list, string item)
    {
        foreach (string s in list)
        {
            if (string.Equals(s, item, StringComparison.OrdinalIgnoreCase)) return true;
        }
        return false;
    }

    /// <summary>
    /// Removes the leading and trailing spaces and control characters (Delphi Trim).
    /// </summary>
    internal static string DelphiTrim(string s)
    {
        int first = 0;
        int last = s.Length - 1;
        while (first <= last && s[first] <= ' ')
        {
            first++;
        }
        while (last >= first && s[last] <= ' ')
        {
            last--;
        }
        return s.Substring(first, last - first + 1);
    }

    /// <summary>
    /// Converts a string to an integer, or returns the default value when the string is
    /// not a valid integer (Delphi StrToIntDef).
    /// </summary>
    internal static int StrToIntDef(string s, int defaultValue)
    {
        if (int.TryParse(s, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out int value)) return value;
        return defaultValue;
    }

    /// <summary>Returns the name and extension part of a path (Delphi ExtractFileName).</summary>
    internal static string ExtractFileName(string fileName)
    {
        return fileName.Substring(fileName.LastIndexOfAny(PathDelimiters) + 1);
    }

    /// <summary>Returns the drive and directory part of a path (Delphi ExtractFilePath).</summary>
    internal static string ExtractFilePath(string fileName)
    {
        return fileName.Substring(0, fileName.LastIndexOfAny(PathDelimiters) + 1);
    }

    /// <summary>Ensures that a path ends with a backslash (Delphi IncludeTrailingPathDelimiter).</summary>
    internal static string IncludeTrailingPathDelimiter(string path)
    {
        if (path.Length == 0 || path[path.Length - 1] != '\\') return path + "\\";
        return path;
    }

    /// <summary>
    /// Returns the fully qualified path of a file name (Delphi ExpandFileName).
    /// Returns an empty string when the path cannot be expanded.
    /// </summary>
    internal static string ExpandFileName(string fileName)
    {
        if (fileName.Length == 0) return string.Empty;
        var buffer = new StringBuilder(NativeMethods.MAX_PATH);
        int length = NativeMethods.GetFullPathName(fileName, buffer.Capacity, buffer, IntPtr.Zero);
        if (length > buffer.Capacity)
        {
            buffer = new StringBuilder(length);
            length = NativeMethods.GetFullPathName(fileName, buffer.Capacity, buffer, IntPtr.Zero);
        }
        if (length <= 0 || length > buffer.Capacity) return string.Empty;
        return buffer.ToString();
    }

    /// <summary>
    /// Returns the fully qualified path of a file name, where a mapped network drive is
    /// replaced by its UNC name (Delphi ExpandUNCFileName).
    /// </summary>
    internal static string ExpandUNCFileName(string fileName)
    {
        // First get the local resource version of the file name
        string result = ExpandFileName(fileName);
        if (result.Length >= 3 && result[1] == ':')
        {
            char drive = char.ToUpperInvariant(result[0]);
            if (drive >= 'A' && drive <= 'Z') result = GetUniversalName(result);
        }
        return result;
    }

    private static string GetUniversalName(string fileName)
    {
        int size = 2048;
        for (int attempt = 1; attempt <= 2; attempt++)
        {
            IntPtr buffer = Marshal.AllocHGlobal(size);
            try
            {
                int status = NativeMethods.WNetGetUniversalName(
                    fileName, NativeMethods.UNIVERSAL_NAME_INFO_LEVEL, buffer, ref size);
                if (status == NativeMethods.NO_ERROR)
                {
                    // UNIVERSAL_NAME_INFO: a single pointer to the universal name
                    string? universalName = Marshal.PtrToStringUni(Marshal.ReadIntPtr(buffer));
                    if (!string.IsNullOrEmpty(universalName)) return universalName;
                    return fileName;
                }
                if (status != NativeMethods.ERROR_MORE_DATA) return fileName;
            }
            finally
            {
                Marshal.FreeHGlobal(buffer);
            }
        }
        return fileName;
    }

    /// <summary>
    /// Checks a date against an upper and a lower limit. A limit is ignored when it is
    /// DateTime.MinValue. A limit without time part checks the date only, and a limit without
    /// date part (0001-01-01) checks the time only.
    /// </summary>
    internal static bool IsDateBetween(DateTime aDate, DateTime before, DateTime after)
    {
        bool result = true;
        if (before != DateTime.MinValue)
        {
            if (before.TimeOfDay == TimeSpan.Zero)          // Checks date only
            {
                result = result && (aDate.Date <= before);
            }
            else if (before.Date == DateTime.MinValue)      // Checks time only
            {
                result = result && (aDate.TimeOfDay <= before.TimeOfDay);
            }
            else                                            // Checks date and time
            {
                result = result && (aDate <= before);
            }
        }
        if (after != DateTime.MinValue)
        {
            if (after.TimeOfDay == TimeSpan.Zero)           // Checks date only
            {
                result = result && (aDate.Date >= after);
            }
            else if (after.Date == DateTime.MinValue)       // Checks time only
            {
                result = result && (aDate.TimeOfDay >= after.TimeOfDay);
            }
            else                                            // Checks date and time
            {
                result = result && (aDate >= after);
            }
        }
        return result;
    }

    #endregion
}
