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

Imports System.IO
Imports System.Text

''' <summary>
''' Character maps for faster case-insensitive search.
''' </summary>
Friend NotInheritable Class CharMaps

    Private Sub New()
    End Sub

    ''' <summary>Maps each character to its lower case.</summary>
    Friend Shared ReadOnly Lower As Char() = BuildLower()

    ''' <summary>Tells whether a character delimits a word, i.e. is not a letter or a digit.</summary>
    Friend Shared ReadOnly IsDelimiter As Boolean() = BuildIsDelimiter()

    ''' <summary>Maps each character to itself (case sensitive search).</summary>
    Friend Shared ReadOnly Property Identity As Char()
        Get
            Return IdentityHolder.Map
        End Get
    End Property

    ' The identity map is built only when a case sensitive search needs it
    Private NotInheritable Class IdentityHolder
        Friend Shared ReadOnly Map As Char() = BuildIdentity()
    End Class

    ' Number of UTF-16 code units
    Private Const CharCount As Integer = 65536

    Private Shared Function BuildIdentity() As Char()
        Dim map(CharCount - 1) As Char
        For i = 0 To map.Length - 1
            map(i) = ChrW(i)
        Next
        Return map
    End Function

    Private Shared Function BuildLower() As Char()
        Dim map(CharCount - 1) As Char
        For i = 0 To map.Length - 1
            map(i) = Char.ToLowerInvariant(ChrW(i))
        Next
        Return map
    End Function

    Private Shared Function BuildIsDelimiter() As Boolean()
        Dim map(CharCount - 1) As Boolean
        For i = 0 To map.Length - 1
            map(i) = Not Char.IsLetterOrDigit(ChrW(i))
        Next
        Return map
    End Function

End Class

''' <summary>
''' Looks for a phrase in the content of files.
''' <para>The encoding of a file is given by its byte order mark: Unicode (little or big
''' endian) or UTF-8. A file without byte order mark is read as an ANSI file.</para>
''' </summary>
Friend NotInheritable Class PhraseMatcher

    Private Const BufferSize As Integer = &HF000

    Private Shared ReadOnly Utf16LE As Encoding = New UnicodeEncoding(False, False)
    Private Shared ReadOnly Utf16BE As Encoding = New UnicodeEncoding(True, False)
    Private Shared ReadOnly Utf8 As Encoding = New UTF8Encoding(False)

    ' Encoding of the files without byte order mark: the ANSI code page of Windows
    Private Shared ReadOnly Ansi As Encoding = GetAnsiEncoding()

    ' The buffers are reused from one file to the next
    <ThreadStatic> Private Shared tlsBytes As Byte()
    <ThreadStatic> Private Shared tlsChars As Char()

    Private ReadOnly fPattern As Char()     ' the phrase, mapped through the character map
    Private ReadOnly fFail As Integer()     ' where to resume in the phrase after a mismatch
    Private ReadOnly fCharMap As Char()
    Private ReadOnly fWholeWord As Boolean
    Private ReadOnly fNegate As Boolean

    ''' <param name="phrase">The text to look for; cannot be empty.</param>
    ''' <param name="options">The options of the search.</param>
    Public Sub New(phrase As String, options As ContentSearchOptions)
        If String.IsNullOrEmpty(phrase) Then Throw New ArgumentException("The phrase cannot be empty.", NameOf(phrase))
        If (options And ContentSearchOptions.CaseSensitive) <> 0 Then
            fCharMap = CharMaps.Identity
        Else
            fCharMap = CharMaps.Lower
        End If
        fWholeWord = (options And ContentSearchOptions.WholeWord) <> 0
        fNegate = (options And ContentSearchOptions.Negate) <> 0
        fPattern = New Char(phrase.Length - 1) {}
        For i = 0 To phrase.Length - 1
            fPattern(i) = fCharMap(AscW(phrase(i)))
        Next
        fFail = BuildFailureTable(fPattern)
    End Sub

    ''' <summary>
    ''' For each position of the phrase, length of the longest beginning of the phrase which
    ''' also ends at this position. This is what allows the search to resume after a mismatch
    ''' without missing a match that overlaps the characters already compared.
    ''' </summary>
    Private Shared Function BuildFailureTable(pattern As Char()) As Integer()
        Dim fail(pattern.Length - 1) As Integer
        Dim k = 0
        For i = 1 To pattern.Length - 1
            While k > 0 AndAlso pattern(i) <> pattern(k)
                k = fail(k - 1)
            End While
            If pattern(i) = pattern(k) Then k += 1
            fail(i) = k
        Next
        Return fail
    End Function

    ''' <summary>
    ''' Determines whether the file satisfies the content criteria: it contains the phrase,
    ''' or it does not contain the phrase when the Negate option is set.
    ''' </summary>
    ''' <param name="fileName">Full path of the file.</param>
    ''' <param name="abortCheck">Optional function that returns True to give up the search.</param>
    Public Function FileContains(fileName As String, abortCheck As Func(Of Boolean)) As Boolean
        Using stream As New FileStream(fileName, FileMode.Open, FileAccess.Read,
                                       FileShare.ReadWrite Or FileShare.Delete, 1, FileOptions.SequentialScan)
            Return StreamContainsPhrase(stream, abortCheck) <> fNegate
        End Using
    End Function

    Private Function StreamContainsPhrase(stream As Stream, abortCheck As Func(Of Boolean)) As Boolean
        Dim bytes = tlsBytes
        If bytes Is Nothing Then
            bytes = New Byte(BufferSize - 1) {}
            tlsBytes = bytes
        End If

        ' The first block of the file tells its encoding
        Dim count = ReadFirstBlock(stream, bytes)
        Dim offset = 0
        Dim decoder = DetectEncoding(bytes, count, offset).GetDecoder()

        ' Whole word search needs the character in front of a match, so the end of each block
        ' is kept in front of the next one
        Dim patternLength = fPattern.Length
        Dim charsNeeded = MaxCharCount(BufferSize)
        If fWholeWord Then charsNeeded += patternLength
        Dim chars = tlsChars
        If chars Is Nothing OrElse chars.Length < charsNeeded Then
            chars = New Char(charsNeeded - 1) {}
            tlsChars = chars
        End If

        Dim pattern = fPattern
        Dim fail = fFail
        Dim charMap = fCharMap
        Dim isDelimiter = CharMaps.IsDelimiter
        Dim firstChar = pattern(0)
        Dim carry = 0           ' characters kept from the previous blocks
        Dim matched = 0         ' characters of the phrase matched so far
        Dim pending = False     ' a match at the very end of a block waits for the next character

        While count > 0
            Dim charCount = decoder.GetChars(bytes, offset, count - offset, chars, carry)
            If charCount > 0 Then
                Dim limit = carry + charCount
                Dim i = carry
                If pending Then
                    pending = False
                    If isDelimiter(AscW(chars(i))) Then Return True
                End If
                While i < limit
                    If matched = 0 Then
                        ' Skips to the next occurrence of the first character of the phrase
                        While i < limit AndAlso charMap(AscW(chars(i))) <> firstChar
                            i += 1
                        End While
                        If i >= limit Then Exit While
                        matched = 1
                    Else
                        Dim c = charMap(AscW(chars(i)))
                        While matched > 0 AndAlso c <> pattern(matched)
                            matched = fail(matched - 1)
                        End While
                        If c = pattern(matched) Then matched += 1
                    End If
                    If matched = patternLength Then
                        ' The phrase ends at position i
                        If Not fWholeWord Then Return True
                        Dim previous = i - patternLength
                        If previous < 0 OrElse isDelimiter(AscW(chars(previous))) Then
                            If i + 1 < limit Then
                                If isDelimiter(AscW(chars(i + 1))) Then Return True
                            Else
                                pending = True
                            End If
                        End If
                        matched = fail(patternLength - 1)
                    End If
                    i += 1
                End While
                If fWholeWord Then
                    carry = Math.Min(patternLength, limit)
                    If limit > carry Then Array.Copy(chars, limit - carry, chars, 0, carry)
                End If
            End If
            If abortCheck IsNot Nothing AndAlso abortCheck() Then Return False
            count = stream.Read(bytes, 0, bytes.Length)
            offset = 0
        End While

        ' The end of the file delimits a word
        Return pending
    End Function

    ''' <summary>Greatest number of characters a block of bytes can be decoded to.</summary>
    Private Shared Function MaxCharCount(byteCount As Integer) As Integer
        Return Math.Max(Math.Max(Utf16LE.GetMaxCharCount(byteCount), Utf8.GetMaxCharCount(byteCount)),
                        Ansi.GetMaxCharCount(byteCount))
    End Function

    ''' <summary>
    ''' Reads the first block of the file, with at least the bytes of a byte order mark.
    ''' </summary>
    Private Shared Function ReadFirstBlock(stream As Stream, bytes As Byte()) As Integer
        Dim total = 0
        While total < 3
            Dim count = stream.Read(bytes, total, bytes.Length - total)
            If count = 0 Then Exit While
            total += count
        End While
        Return total
    End Function

    ''' <summary>
    ''' Returns the encoding given by the byte order mark of the file, and the size of the mark.
    ''' </summary>
    Private Shared Function DetectEncoding(bytes As Byte(), count As Integer, ByRef bomSize As Integer) As Encoding
        If count >= 2 Then
            If bytes(0) = &HFF AndAlso bytes(1) = &HFE Then
                bomSize = 2
                Return Utf16LE
            End If
            If bytes(0) = &HFE AndAlso bytes(1) = &HFF Then
                bomSize = 2
                Return Utf16BE
            End If
            If count >= 3 AndAlso bytes(0) = &HEF AndAlso bytes(1) = &HBB AndAlso bytes(2) = &HBF Then
                bomSize = 3
                Return Utf8
            End If
        End If
        bomSize = 0
        Return Ansi
    End Function

    ''' <summary>
    ''' Returns the encoding of the ANSI code page of Windows. In .NET it is not
    ''' Encoding.Default any more, which is always UTF-8 (unlike the .NET Framework).
    ''' </summary>
    Private Shared Function GetAnsiEncoding() As Encoding
        Dim codePage = NativeMethods.GetACP()
        ' The code pages of Windows are not built in .NET: this provider supplies them. It
        ' returns Nothing for the encodings that .NET has by itself, UTF-8 for instance.
        Return If(CodePagesEncodingProvider.Instance.GetEncoding(codePage), Encoding.GetEncoding(codePage))
    End Function

End Class
