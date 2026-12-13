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
using System.IO;
using System.Text;

namespace FindFileApp;

/// <summary>
/// Character maps for faster case-insensitive search.
/// </summary>
internal static class CharMaps
{
    // Number of UTF-16 code units
    private const int CharCount = 65536;

    /// <summary>Maps each character to its lower case.</summary>
    internal static readonly char[] Lower = BuildLower();

    /// <summary>Tells whether a character delimits a word, i.e. is not a letter or a digit.</summary>
    internal static readonly bool[] IsDelimiter = BuildIsDelimiter();

    /// <summary>Maps each character to itself (case sensitive search).</summary>
    internal static char[] Identity => IdentityHolder.Map;

    // The identity map is built only when a case sensitive search needs it
    private static class IdentityHolder
    {
        internal static readonly char[] Map = BuildIdentity();

        // The static constructor makes the class initialized at its first use, not before
        static IdentityHolder()
        {
        }
    }

    private static char[] BuildIdentity()
    {
        var map = new char[CharCount];
        for (int i = 0; i < map.Length; i++)
        {
            map[i] = (char)i;
        }
        return map;
    }

    private static char[] BuildLower()
    {
        var map = new char[CharCount];
        for (int i = 0; i < map.Length; i++)
        {
            map[i] = char.ToLowerInvariant((char)i);
        }
        return map;
    }

    private static bool[] BuildIsDelimiter()
    {
        var map = new bool[CharCount];
        for (int i = 0; i < map.Length; i++)
        {
            map[i] = !char.IsLetterOrDigit((char)i);
        }
        return map;
    }
}

/// <summary>
/// Looks for a phrase in the content of files.
/// <para>The encoding of a file is given by its byte order mark: Unicode (little or big
/// endian) or UTF-8. A file without byte order mark is read as an ANSI file.</para>
/// </summary>
internal sealed class PhraseMatcher
{
    private const int BufferSize = 0xF000;

    private static readonly Encoding Utf16LE = new UnicodeEncoding(false, false);
    private static readonly Encoding Utf16BE = new UnicodeEncoding(true, false);
    private static readonly Encoding Utf8 = new UTF8Encoding(false);

    // Encoding of the files without byte order mark: the ANSI code page of Windows
    private static readonly Encoding Ansi = GetAnsiEncoding();

    // The buffers are reused from one file to the next
    [ThreadStatic] private static byte[]? t_bytes;
    [ThreadStatic] private static char[]? t_chars;

    private readonly char[] _pattern;       // the phrase, mapped through the character map
    private readonly int[] _fail;           // where to resume in the phrase after a mismatch
    private readonly char[] _charMap;
    private readonly bool _wholeWord;
    private readonly bool _negate;

    /// <param name="phrase">The text to look for; cannot be empty.</param>
    /// <param name="options">The options of the search.</param>
    public PhraseMatcher(string phrase, ContentSearchOptions options)
    {
        if (string.IsNullOrEmpty(phrase)) throw new ArgumentException("The phrase cannot be empty.", nameof(phrase));
        if ((options & ContentSearchOptions.CaseSensitive) != 0)
        {
            _charMap = CharMaps.Identity;
        }
        else
        {
            _charMap = CharMaps.Lower;
        }
        _wholeWord = (options & ContentSearchOptions.WholeWord) != 0;
        _negate = (options & ContentSearchOptions.Negate) != 0;
        _pattern = new char[phrase.Length];
        for (int i = 0; i < phrase.Length; i++)
        {
            _pattern[i] = _charMap[phrase[i]];
        }
        _fail = BuildFailureTable(_pattern);
    }

    /// <summary>
    /// For each position of the phrase, length of the longest beginning of the phrase which
    /// also ends at this position. This is what allows the search to resume after a mismatch
    /// without missing a match that overlaps the characters already compared.
    /// </summary>
    private static int[] BuildFailureTable(char[] pattern)
    {
        var fail = new int[pattern.Length];
        int k = 0;
        for (int i = 1; i < pattern.Length; i++)
        {
            while (k > 0 && pattern[i] != pattern[k])
            {
                k = fail[k - 1];
            }
            if (pattern[i] == pattern[k]) k++;
            fail[i] = k;
        }
        return fail;
    }

    /// <summary>
    /// Determines whether the file satisfies the content criteria: it contains the phrase,
    /// or it does not contain the phrase when the Negate option is set.
    /// </summary>
    /// <param name="fileName">Full path of the file.</param>
    /// <param name="abortCheck">Optional function that returns true to give up the search.</param>
    public bool FileContains(string fileName, Func<bool>? abortCheck)
    {
        using (var stream = new FileStream(fileName, FileMode.Open, FileAccess.Read,
                                           FileShare.ReadWrite | FileShare.Delete, 1, FileOptions.SequentialScan))
        {
            return StreamContainsPhrase(stream, abortCheck) != _negate;
        }
    }

    private bool StreamContainsPhrase(Stream stream, Func<bool>? abortCheck)
    {
        byte[]? bytes = t_bytes;
        if (bytes == null)
        {
            bytes = new byte[BufferSize];
            t_bytes = bytes;
        }

        // The first block of the file tells its encoding
        int count = ReadFirstBlock(stream, bytes);
        Decoder decoder = DetectEncoding(bytes, count, out int offset).GetDecoder();

        // Whole word search needs the character in front of a match, so the end of each block
        // is kept in front of the next one
        int patternLength = _pattern.Length;
        int charsNeeded = MaxCharCount(BufferSize);
        if (_wholeWord) charsNeeded += patternLength;
        char[]? chars = t_chars;
        if (chars == null || chars.Length < charsNeeded)
        {
            chars = new char[charsNeeded];
            t_chars = chars;
        }

        char[] pattern = _pattern;
        int[] fail = _fail;
        char[] charMap = _charMap;
        bool[] isDelimiter = CharMaps.IsDelimiter;
        char firstChar = pattern[0];
        int carry = 0;              // characters kept from the previous blocks
        int matched = 0;            // characters of the phrase matched so far
        bool pending = false;       // a match at the very end of a block waits for the next character

        while (count > 0)
        {
            int charCount = decoder.GetChars(bytes, offset, count - offset, chars, carry);
            if (charCount > 0)
            {
                int limit = carry + charCount;
                int i = carry;
                if (pending)
                {
                    pending = false;
                    if (isDelimiter[chars[i]]) return true;
                }
                while (i < limit)
                {
                    if (matched == 0)
                    {
                        // Skips to the next occurrence of the first character of the phrase
                        while (i < limit && charMap[chars[i]] != firstChar)
                        {
                            i++;
                        }
                        if (i >= limit) break;
                        matched = 1;
                    }
                    else
                    {
                        char c = charMap[chars[i]];
                        while (matched > 0 && c != pattern[matched])
                        {
                            matched = fail[matched - 1];
                        }
                        if (c == pattern[matched]) matched++;
                    }
                    if (matched == patternLength)
                    {
                        // The phrase ends at position i
                        if (!_wholeWord) return true;
                        int previous = i - patternLength;
                        if (previous < 0 || isDelimiter[chars[previous]])
                        {
                            if (i + 1 < limit)
                            {
                                if (isDelimiter[chars[i + 1]]) return true;
                            }
                            else
                            {
                                pending = true;
                            }
                        }
                        matched = fail[patternLength - 1];
                    }
                    i++;
                }
                if (_wholeWord)
                {
                    carry = Math.Min(patternLength, limit);
                    if (limit > carry) Array.Copy(chars, limit - carry, chars, 0, carry);
                }
            }
            if (abortCheck != null && abortCheck()) return false;
            count = stream.Read(bytes, 0, bytes.Length);
            offset = 0;
        }

        // The end of the file delimits a word
        return pending;
    }

    /// <summary>Greatest number of characters a block of bytes can be decoded to.</summary>
    private static int MaxCharCount(int byteCount)
    {
        return Math.Max(Math.Max(Utf16LE.GetMaxCharCount(byteCount), Utf8.GetMaxCharCount(byteCount)),
                        Ansi.GetMaxCharCount(byteCount));
    }

    /// <summary>
    /// Reads the first block of the file, with at least the bytes of a byte order mark.
    /// </summary>
    private static int ReadFirstBlock(Stream stream, byte[] bytes)
    {
        int total = 0;
        while (total < 3)
        {
            int count = stream.Read(bytes, total, bytes.Length - total);
            if (count == 0) break;
            total += count;
        }
        return total;
    }

    /// <summary>
    /// Returns the encoding given by the byte order mark of the file, and the size of the mark.
    /// </summary>
    private static Encoding DetectEncoding(byte[] bytes, int count, out int bomSize)
    {
        if (count >= 2)
        {
            if (bytes[0] == 0xFF && bytes[1] == 0xFE)
            {
                bomSize = 2;
                return Utf16LE;
            }
            if (bytes[0] == 0xFE && bytes[1] == 0xFF)
            {
                bomSize = 2;
                return Utf16BE;
            }
            if (count >= 3 && bytes[0] == 0xEF && bytes[1] == 0xBB && bytes[2] == 0xBF)
            {
                bomSize = 3;
                return Utf8;
            }
        }
        bomSize = 0;
        return Ansi;
    }

    /// <summary>
    /// Returns the encoding of the ANSI code page of Windows. In .NET it is not
    /// Encoding.Default any more, which is always UTF-8 (unlike the .NET Framework).
    /// </summary>
    private static Encoding GetAnsiEncoding()
    {
        int codePage = NativeMethods.GetACP();
        // The code pages of Windows are not built in .NET: this provider supplies them. It
        // returns null for the encodings that .NET has by itself, UTF-8 for instance.
        return CodePagesEncodingProvider.Instance.GetEncoding(codePage) ?? Encoding.GetEncoding(codePage);
    }
}
