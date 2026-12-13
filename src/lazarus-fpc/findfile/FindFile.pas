{------------------------------------------------------------------------------}
{                                                                              }
{  FindFile - search component (TFindFile) for Free Pascal and Lazarus         }
{                                                                              }
{  Based on TFindFile v4.12, a Delphi component by Kambiz R. Khojasteh:        }
{  this unit is a modified version of his Delphi unit.                         }
{                                                                              }
{  Free Pascal / Lazarus edition: copyright (c) 2026 NdxDev (ndxdev@gmail.com) }
{  Released under the MIT license, see LICENSE.txt                             }
{                                                                              }
{  What was changed in the Delphi unit:                                        }
{  - Free Pascal source, for Windows only. The code for the old versions of    }
{    Delphi and C++Builder was removed.                                        }
{  - The strings of the properties and of the events are UTF-8 strings, as     }
{    everywhere in Lazarus; the file names are handled in Unicode (UTF-16)     }
{    inside the unit, with the Unicode functions of Windows.                   }
{  - The content search was written again: it finds the phrases that overlap   }
{    a partial match, and it ignores the case of all the letters in the three  }
{    kinds of files (ANSI, UTF-8, UTF-16).                                     }
{  - In threaded mode the event handlers are called in the main thread by      }
{    default (SynchronizeEvents), so that they can use the controls.           }
{  - The dates of the files are converted with the daylight saving rules of    }
{    their own time, as the Windows Explorer does.                             }
{  - The component is registered on the System page of the component palette.  }
{                                                                              }
{------------------------------------------------------------------------------}

unit FindFile;

{$MODE DELPHI}{$H+}
{$POINTERMATH ON}
{$R-}{$Q-}
{$WARN 5024 off : Parameter "$1" not used}
{$WARN 6058 off : Call to subroutine "$1" marked as inline is not inlined}

interface

uses
  Windows, Classes, SysUtils;

const
  FILE_ATTRIBUTE_READONLY            = $00000001;
  FILE_ATTRIBUTE_HIDDEN              = $00000002;
  FILE_ATTRIBUTE_SYSTEM              = $00000004;
  FILE_ATTRIBUTE_DIRECTORY           = $00000010;
  FILE_ATTRIBUTE_ARCHIVE             = $00000020;
  FILE_ATTRIBUTE_DEVICE              = $00000040;
  FILE_ATTRIBUTE_NORMAL              = $00000080;
  FILE_ATTRIBUTE_TEMPORARY           = $00000100;
  FILE_ATTRIBUTE_SPARSE_FILE         = $00000200;
  FILE_ATTRIBUTE_REPARSE_POINT       = $00000400;
  FILE_ATTRIBUTE_COMPRESSED          = $00000800;
  FILE_ATTRIBUTE_OFFLINE             = $00001000;
  FILE_ATTRIBUTE_NOT_CONTENT_INDEXED = $00002000;
  FILE_ATTRIBUTE_ENCRYPTED           = $00004000;
  FILE_ATTRIBUTE_VIRTUAL             = $00010000;

type

  TFileSize = Int64;

  TUnicodeStringArray = array of UnicodeString;

  { A folder to search, with its file masks (used by the component itself) }
  TTargetPath = class(TObject)
  private
    fFolder: UnicodeString;
    fFileMasks: TUnicodeStringArray;
    fRecursive: Boolean;
    fMinLevel: Word;
    fMaxLevel: Word;
  public
    procedure AddFileMask(const FileMask: UnicodeString);
    property Folder: UnicodeString read fFolder write fFolder;
    property FileMasks: TUnicodeStringArray read fFileMasks;
    property Recursive: Boolean read fRecursive write fRecursive;
    property MinLevel: Word read fMinLevel write fMinLevel;
    property MaxLevel: Word read fMaxLevel write fMaxLevel;
  end;

  TTargetPaths = class(TList)
  private
    function GetItems(Index: Integer): TTargetPath;
  protected
    procedure Notify(Ptr: Pointer; Action: TListNotification); override;
    function ExtractMeta(const Info: UnicodeString; var Recursive: Boolean;
      var MinLevel, MaxLevel: Integer): UnicodeString;
  public
    function Find(const Folder: UnicodeString): TTargetPath;
    function AddPath(const PathInfo: UnicodeString; Recursive: Boolean;
      MinLevel, MaxLevel: Integer): TTargetPath;
    function AddFolderAndMasks(const FolderInfo: UnicodeString;
      const FileMasks: TUnicodeStringArray; Recursive: Boolean;
      MinLevel, MaxLevel: Integer): TTargetPath;
    property Items[Index: Integer]: TTargetPath read GetItems; default;
  end;

  TCustomCriteria = class(TPersistent)
  public
    procedure Clear; virtual; abstract;
  end;

  TFileCriteria = class(TCustomCriteria)
  private
    fFileName: String;
    fLocation: String;
    fPaths: TStringList;
    fSubfolders: Boolean;
    fMinLevel: Word;
    fMaxLevel: Word;
    fFilters: TStringList;
    fFilterMasks: TUnicodeStringArray;
    fFilterMasksReady: Boolean;
    fTargetPaths: TTargetPaths;
    function GetTargetPaths: TTargetPaths;
    procedure SetFileName(const Value: String);
    procedure SetLocation(const Value: String);
    procedure SetPaths(Value: TStringList);
    procedure SetMinLevel(Value: Word);
    procedure SetMaxLevel(Value: Word);
    procedure SetSubfolders(Value: Boolean);
    procedure SetFilters(Value: TStringList);
    procedure TargetPathsChanged(Sender: TObject);
    procedure FiltersChanged(Sender: TObject);
  protected
    property TargetPaths: TTargetPaths read GetTargetPaths;
  public
    constructor Create;
    destructor Destroy; override;
    procedure Clear; override;
    procedure Assign(Source: TPersistent); override;
    function Matches(const Folder, FileName: UnicodeString): Boolean;
  published
    property FileName: String read fFileName write SetFileName;
    property Location: String read fLocation write SetLocation;
    property Paths: TStringList read fPaths write SetPaths;
    property Subfolders: Boolean read fSubfolders write SetSubfolders default True;
    property MinLevel: Word read fMinLevel write SetMinLevel default 0;
    property MaxLevel: Word read fMaxLevel write SetMaxLevel default 0;
    property Filters: TStringList read fFilters write SetFilters;
  end;

  TFileAttributeStatus = (fsIgnore, fsSet, fsUnset, fsAnySet, fsAnyUnset);

  TAttributesCriteria = class(TCustomCriteria)
  private
    fOnAttributes: DWORD;
    fOffAttributes: DWORD;
    fAnyOnAttributes: DWORD;
    fAnyOffAttributes: DWORD;
    function GetAttribute(Index: Integer): TFileAttributeStatus;
    procedure SetAttribute(Index: Integer; Value: TFileAttributeStatus);
  protected
    property OnAttributes: DWORD read fOnAttributes write fOnAttributes;
    property OffAttributes: DWORD read fOffAttributes write fOffAttributes;
    property AnyOnAttributes: DWORD read fAnyOnAttributes write fAnyOnAttributes;
    property AnyOffAttributes: DWORD read fAnyOffAttributes write fAnyOffAttributes;
  public
    constructor Create;
    procedure Assign(Source: TPersistent); override;
    procedure Clear; override;
    function Matches(Attr: DWORD): Boolean;
  published
    property Readonly: TFileAttributeStatus index 1 read GetAttribute write SetAttribute default fsIgnore;
    property Hidden: TFileAttributeStatus index 2 read GetAttribute write SetAttribute default fsUnset;
    property System: TFileAttributeStatus index 3 read GetAttribute write SetAttribute default fsUnset;
    property Directory: TFileAttributeStatus index 5 read GetAttribute write SetAttribute default fsUnset;
    property Archive: TFileAttributeStatus index 6 read GetAttribute write SetAttribute default fsIgnore;
    property Device: TFileAttributeStatus index 7 read GetAttribute write SetAttribute default fsIgnore;
    property Normal: TFileAttributeStatus index 8 read GetAttribute write SetAttribute default fsIgnore;
    property Temporary: TFileAttributeStatus index 9 read GetAttribute write SetAttribute default fsIgnore;
    property SparseFile: TFileAttributeStatus index 10 read GetAttribute write SetAttribute default fsIgnore;
    property ReparsePoint: TFileAttributeStatus index 11 read GetAttribute write SetAttribute default fsIgnore;
    property Compressed: TFileAttributeStatus index 12 read GetAttribute write SetAttribute default fsIgnore;
    property Offline: TFileAttributeStatus index 13 read GetAttribute write SetAttribute default fsIgnore;
    property NotContentIndexed: TFileAttributeStatus index 14 read GetAttribute write SetAttribute default fsIgnore;
    property Encrypted: TFileAttributeStatus index 15 read GetAttribute write SetAttribute default fsIgnore;
    property Virtual: TFileAttributeStatus index 17 read GetAttribute write SetAttribute default fsIgnore;
  end;

  TDateTimeCriteria = class(TCustomCriteria)
  private
    fCreatedBefore: TDateTime;
    fCreatedAfter: TDateTime;
    fModifiedBefore: TDateTime;
    fModifiedAfter: TDateTime;
    fAccessedBefore: TDateTime;
    fAccessedAfter: TDateTime;
  public
    procedure Assign(Source: TPersistent); override;
    procedure Clear; override;
    function Matches(const Created, Modified, Accessed: TFileTime): Boolean;
  published
    property CreatedBefore: TDateTime read fCreatedBefore write fCreatedBefore;
    property CreatedAfter: TDateTime read fCreatedAfter write fCreatedAfter;
    property ModifiedBefore: TDateTime read fModifiedBefore write fModifiedBefore;
    property ModifiedAfter: TDateTime read fModifiedAfter write fModifiedAfter;
    property AccessedBefore: TDateTime read fAccessedBefore write fAccessedBefore;
    property AccessedAfter: TDateTime read fAccessedAfter write fAccessedAfter;
  end;

  TSizeCriteria = class(TCustomCriteria)
  private
    fMin: TFileSize;
    fMax: TFileSize;
  public
    procedure Assign(Source: TPersistent); override;
    procedure Clear; override;
    function Matches(const Size: TFileSize): Boolean;
  published
    property Min: TFileSize read fMin write fMin default 0;
    property Max: TFileSize read fMax write fMax default 0;
  end;

  TContentSearchOption = (csoCaseSensitive, csoWholeWord, csoNegate);
  TContentSearchOptions = set of TContentSearchOption;

  TContentCriteria = class(TCustomCriteria)
  private
    fPhrase: String;
    fOptions: TContentSearchOptions;
    fMatcher: TObject;
    procedure SetPhrase(const Value: String);
    procedure SetOptions(Value: TContentSearchOptions);
  public
    destructor Destroy; override;
    procedure Assign(Source: TPersistent); override;
    procedure Clear; override;
    { Aborted, when given, points to a flag which stops the reading of the file }
    function Matches(const FileName: UnicodeString; Aborted: PBoolean = nil): Boolean;
  published
    property Phrase: String read fPhrase write SetPhrase;
    property Options: TContentSearchOptions read fOptions write SetOptions default [];
  end;

  TSearchCriteria = class(TCustomCriteria)
  private
    fFiles: TFileCriteria;
    fAttributes: TAttributesCriteria;
    fTimeStamp: TDateTimeCriteria;
    fSize: TSizeCriteria;
    fContent: TContentCriteria;
    procedure SetFiles(Value: TFileCriteria);
    procedure SetAttributes(Value: TAttributesCriteria);
    procedure SetTimeStamp(Value: TDateTimeCriteria);
    procedure SetSize(Value: TSizeCriteria);
    procedure SetContent(Value: TContentCriteria);
  public
    constructor Create;
    destructor Destroy; override;
    procedure Assign(Source: TPersistent); override;
    procedure Clear; override;
    function Matches(const Folder: UnicodeString; const FindData: TWin32FindDataW;
      Aborted: PBoolean = nil): Boolean;
  published
    property Files: TFileCriteria read fFiles write SetFiles;
    property Attributes: TAttributesCriteria read fAttributes write SetAttributes;
    property TimeStamp: TDateTimeCriteria read fTimeStamp write SetTimeStamp;
    property Size: TSizeCriteria read fSize write SetSize;
    property Content: TContentCriteria read fContent write SetContent;
  end;

  TFolderIgnore = (fiNone, fiJustThis, fiJustSubfolders, fiThisAndSubfolders);

  TFolderChangeEvent = procedure (Sender: TObject; const Folder: String;
    var IgnoreFolder: TFolderIgnore) of object;

  PFileDetails = ^TFileDetails;
  TFileDetails = record
    Location: String;
    Name: String;
    Attributes: DWORD;
    Size: TFileSize;
    CreatedTime: TDateTime;
    ModifiedTime: TDateTime;
    AccessedTime: TDateTime;
  end;

  TFileMatchEvent = procedure (Sender: TObject; const FileInfo: TFileDetails) of object;

  TFindFile = class(TComponent)
  private
    fCriteria: TSearchCriteria;
    fThreaded: Boolean;
    fThreadPriority: TThreadPriority;
    fSynchronizeEvents: Boolean;
    fAborted: Boolean;
    fBusy: Boolean;
    fCurrentLevel: Word;
    fOnFileMatch: TFileMatchEvent;
    fOnFolderChange: TFolderChangeEvent;
    fOnSearchBegin: TNotifyEvent;
    fOnSearchFinish: TNotifyEvent;
    ActiveCriteria: TSearchCriteria;
    ActiveTarget: TTargetPath;
    SubfolderOffAttrs: DWORD;
    SearchThread: TThread;
    SyncFolder: String;
    SyncIgnore: TFolderIgnore;
    SyncFileInfo: TFileDetails;
    procedure SetCriteria(Value: TSearchCriteria);
    procedure InitializeSearch;
    procedure FinalizeSearch;
    procedure SearchForFiles;
    procedure SearchIn(const Path: UnicodeString);
    procedure SearchThreadTerminated(Sender: TObject);
    function EventsAreSynchronized: Boolean;
    procedure SyncFolderChange;
    procedure SyncFileMatch;
  protected
    procedure DoSearchBegin; virtual;
    procedure DoSearchFinish; virtual;
    function DoFolderChange(const Folder: UnicodeString): TFolderIgnore; virtual;
    procedure DoFileMatch(const Folder: UnicodeString; const FindData: TWin32FindDataW); virtual;
    function IsAcceptable(const Folder: UnicodeString; const FindData: TWin32FindDataW): Boolean; virtual;
  public
    constructor Create(AOwner: TComponent); override;
    destructor Destroy; override;
    procedure Execute;
    procedure Abort;
    property Busy: Boolean read fBusy;
    property Aborted: Boolean read fAborted;
    property CurrentLevel: Word read fCurrentLevel;
  published
    property Criteria: TSearchCriteria read fCriteria write SetCriteria;
    property Threaded: Boolean read fThreaded write fThreaded default False;
    property ThreadPriority: TThreadPriority read fThreadPriority write fThreadPriority default tpNormal;
    { In threaded mode, calls the handlers of OnFolderChange and OnFileMatch in the main
      thread. The main thread must then process its messages, as a Lazarus program does. }
    property SynchronizeEvents: Boolean read fSynchronizeEvents write fSynchronizeEvents default True;
    property OnFileMatch: TFileMatchEvent read fOnFileMatch write fOnFileMatch;
    property OnFolderChange: TFolderChangeEvent read fOnFolderChange write fOnFolderChange;
    property OnSearchBegin: TNotifyEvent read fOnSearchBegin write fOnSearchBegin;
    property OnSearchFinish: TNotifyEvent read fOnSearchFinish write fOnSearchFinish;
  end;

procedure Register;

function FormatFileSize(const Size: TFileSize): String;
function FileTimeToDateTime(const FileTime: TFileTime): TDateTime;
function WildcardMatches(const S, Mask: String): Boolean;
function FileContains(const FileName: String; const Phrase: String;
  Options: TContentSearchOptions): Boolean;

implementation

uses
  Character;

const
  Delimiter   = WideChar(';');
  IncludeSign = WideChar('>');
  ExcludeSign = WideChar('<');

const
  SubfolderOffAttrsMask =
    FILE_ATTRIBUTE_HIDDEN or FILE_ATTRIBUTE_SYSTEM or
    FILE_ATTRIBUTE_DEVICE or FILE_ATTRIBUTE_TEMPORARY or
    FILE_ATTRIBUTE_OFFLINE or FILE_ATTRIBUTE_ENCRYPTED or
    FILE_ATTRIBUTE_VIRTUAL;

{ Windows functions which the Windows unit does not declare }

const
  SEM_FAILCRITICALERRORS = $0001;
  UNIVERSAL_NAME_INFO_LEVEL = 1;
  LOCALE_INVARIANT = $007F;

type
  PUniversalNameInfoW = ^TUniversalNameInfoW;
  TUniversalNameInfoW = record
    lpUniversalName: PWideChar;
  end;

function SetThreadErrorMode(dwNewMode: DWORD; lpOldMode: PDWORD): BOOL; stdcall;
  external 'kernel32.dll' name 'SetThreadErrorMode';
function SystemTimeToTzSpecificLocalTimeEx(lpTimeZoneInformation: Pointer;
  const lpUniversalTime: TSystemTime; var lpLocalTime: TSystemTime): BOOL; stdcall;
  external 'kernel32.dll' name 'SystemTimeToTzSpecificLocalTimeEx';
function WNetGetUniversalNameW(lpLocalPath: PWideChar; dwInfoLevel: DWORD;
  lpBuffer: Pointer; var lpBufferSize: DWORD): DWORD; stdcall;
  external 'mpr.dll' name 'WNetGetUniversalNameW';
function GetFullPathNameW(lpFileName: PWideChar; nBufferLength: DWORD;
  lpBuffer: PWideChar; lpFilePart: Pointer): DWORD; stdcall;
  external 'kernel32.dll' name 'GetFullPathNameW';

{ Character maps for faster case-insensitive search }

type
  PWideCharMap = ^TWideCharMap;
  TWideCharMap = array[WideChar] of WideChar;

var
  WideCharMap: TWideCharMap;        // each character mapped to itself
  WideLowerCharMap: TWideCharMap;   // each character mapped to its lower case
  WideUpperCharMap: TWideCharMap;   // each character mapped to its upper case
  WideIsDelimiter: array[WideChar] of Boolean;  // not a letter or a digit

procedure InitFastContentSearch;
var
  WC: WideChar;
begin
  for WC := Low(TWideCharMap) to High(TWideCharMap) do
  begin
    WideCharMap[WC] := WC;
    WideIsDelimiter[WC] := not TCharacter.IsLetterOrDigit(WC);
  end;
  // The case of the invariant locale does not depend on the settings of the user
  if LCMapStringW(LOCALE_INVARIANT, LCMAP_LOWERCASE, PWideChar(@WideCharMap),
    Length(WideCharMap), PWideChar(@WideLowerCharMap), Length(WideLowerCharMap)) = 0
  then
    WideLowerCharMap := WideCharMap;
  if LCMapStringW(LOCALE_INVARIANT, LCMAP_UPPERCASE, PWideChar(@WideCharMap),
    Length(WideCharMap), PWideChar(@WideUpperCharMap), Length(WideUpperCharMap)) = 0
  then
    WideUpperCharMap := WideCharMap;
end;

{ Helper Functions }

{ Tells whether two strings are the same, whatever the case of their letters }
function SameTextW(const S1, S2: UnicodeString): Boolean;
var
  I: Integer;
begin
  Result := False;
  if Length(S1) <> Length(S2) then
    Exit;
  for I := 1 to Length(S1) do
    if WideUpperCharMap[S1[I]] <> WideUpperCharMap[S2[I]] then
      Exit;
  Result := True;
end;

{ Removes the leading and trailing spaces and control characters }
function TrimW(const S: UnicodeString): UnicodeString;
var
  First, Last: Integer;
begin
  First := 1;
  Last := Length(S);
  while (First <= Last) and (S[First] <= ' ') do
    Inc(First);
  while (Last >= First) and (S[Last] <= ' ') do
    Dec(Last);
  Result := Copy(S, First, Last - First + 1);
end;

{ Converts a decimal number, with an optional sign, to an integer }
function StrToIntDefW(const S: UnicodeString; Default: Integer): Integer;
var
  I: Integer;
  Negative: Boolean;
  Value: Int64;
begin
  Result := Default;
  I := 1;
  Negative := False;
  if (I <= Length(S)) and ((S[I] = '+') or (S[I] = '-')) then
  begin
    Negative := (S[I] = '-');
    Inc(I);
  end;
  if I > Length(S) then
    Exit;
  Value := 0;
  while I <= Length(S) do
  begin
    if (S[I] < '0') or (S[I] > '9') then
      Exit;
    Value := Value * 10 + (Ord(S[I]) - Ord('0'));
    if Value > Int64(High(Integer)) + 1 then
      Exit;
    Inc(I);
  end;
  if Negative then
    Value := -Value;
  if (Value >= Low(Integer)) and (Value <= High(Integer)) then
    Result := Integer(Value);
end;

{ Position of the last backslash or colon of a path, 0 if there is none }
function LastPathDelimiter(const S: UnicodeString): Integer;
begin
  Result := Length(S);
  while (Result > 0) and (S[Result] <> '\') and (S[Result] <> ':') do
    Dec(Result);
end;

function ExtractFileNameW(const FileName: UnicodeString): UnicodeString;
begin
  Result := Copy(FileName, LastPathDelimiter(FileName) + 1, MaxInt);
end;

function ExtractFilePathW(const FileName: UnicodeString): UnicodeString;
begin
  Result := Copy(FileName, 1, LastPathDelimiter(FileName));
end;

function IncludeTrailingBackslashW(const Path: UnicodeString): UnicodeString;
begin
  Result := Path;
  if (Length(Result) = 0) or (Result[Length(Result)] <> '\') then
    Result := Result + '\';
end;

{ Fully qualified path of a file name; empty when the path cannot be expanded }
function ExpandFileNameW(const FileName: UnicodeString): UnicodeString;
var
  Len: DWORD;
begin
  Result := '';
  if FileName = '' then
    Exit;
  SetLength(Result, MAX_PATH);
  Len := GetFullPathNameW(PWideChar(FileName), Length(Result) + 1, PWideChar(Result), nil);
  if Len > DWORD(Length(Result)) then
  begin
    SetLength(Result, Len);
    Len := GetFullPathNameW(PWideChar(FileName), Length(Result) + 1, PWideChar(Result), nil);
  end;
  if (Len = 0) or (Len > DWORD(Length(Result))) then
    Result := ''
  else
    SetLength(Result, Len);
end;

function GetUniversalNameW(const FileName: UnicodeString): UnicodeString;
var
  Buffer: array of Byte;
  Size: DWORD;
  Status: DWORD;
  Attempt: Integer;
  Name: PWideChar;
begin
  Result := FileName;
  Buffer := nil;
  Size := 2048;
  for Attempt := 1 to 2 do
  begin
    SetLength(Buffer, Size);
    Status := WNetGetUniversalNameW(PWideChar(FileName), UNIVERSAL_NAME_INFO_LEVEL, @Buffer[0], Size);
    if Status = NO_ERROR then
    begin
      Name := PUniversalNameInfoW(@Buffer[0])^.lpUniversalName;
      if (Name <> nil) and (Name^ <> #0) then
        Result := Name;
      Exit;
    end;
    if Status <> ERROR_MORE_DATA then
      Exit;
  end;
end;

{ Fully qualified path of a file name, where a mapped network drive is replaced
  by its UNC name }
function ExpandUNCFileNameW(const FileName: UnicodeString): UnicodeString;
begin
  Result := ExpandFileNameW(FileName);
  if (Length(Result) >= 3) and (Result[2] = ':') and
     (((Result[1] >= 'A') and (Result[1] <= 'Z')) or ((Result[1] >= 'a') and (Result[1] <= 'z')))
  then
    Result := GetUniversalNameW(Result);
end;

function FormatFileSize(const Size: TFileSize): String;
const
  KB = 1024;
  MB = 1024 * KB;
  GB = 1024 * MB;
begin
  if Size < KB then
    Result := FormatFloat('#,##0 "Bytes"', Size)
  else if Size < MB then
    Result := FormatFloat('#,##0.0 "KB"', Size / KB)
  else if Size < GB then
    Result := FormatFloat('#,##0.0 "MB"', Size / MB)
  else
    Result := FormatFloat('#,##0.0 "GB"', Size / GB);
end;

{ The local time is the one of the date of the file: summer time applies to a
  file of July, even when the function is called in December }
function FileTimeToDateTime(const FileTime: TFileTime): TDateTime;
var
  UniversalTime, LocalTime: TSystemTime;
  LocalFileTime: TFileTime;
  DatePart: TDateTime;
begin
  Result := 0;
  UniversalTime := Default(TSystemTime);
  LocalTime := Default(TSystemTime);
  LocalFileTime := Default(TFileTime);
  if not FileTimeToSystemTime(FileTime, UniversalTime) then
    Exit;
  // The years the time zone has no rule for are converted with the standard offset
  if not SystemTimeToTzSpecificLocalTimeEx(nil, UniversalTime, LocalTime) and
     not SystemTimeToTzSpecificLocalTime(nil, UniversalTime, LocalTime) then
  begin
    if not FileTimeToLocalFileTime(FileTime, LocalFileTime) or
       not FileTimeToSystemTime(LocalFileTime, LocalTime) then
      Exit;
  end;
  if TryEncodeDate(LocalTime.wYear, LocalTime.wMonth, LocalTime.wDay, DatePart) then
    Result := ComposeDateTime(DatePart, EncodeTime(LocalTime.wHour, LocalTime.wMinute,
      LocalTime.wSecond, LocalTime.wMilliseconds));
end;

function IsDateBetween(const aDate, Before, After: TDateTime): Boolean;
begin
  Result := True;
  if Before <> 0 then
    if Frac(Before) = 0 then      { Checks date only }
      Result := Result and (Int(aDate) <= Before)
    else if Int(Before) = 0 then  { Checks time only }
      Result := Result and (Frac(aDate) <= Before)
    else                          { Checks date and time }
      Result := Result and (aDate <= Before);
  if After <> 0 then
    if Frac(After) = 0 then       { Checks date only }
      Result := Result and (Int(aDate) >= After)
    else if Int(After) = 0 then   { Checks time only }
      Result := Result and (Frac(aDate) >= After)
    else                          { Checks date and time }
      Result := Result and (aDate >= After);
end;

function WildcardMatchesW(S, M: PWideChar): Boolean;
var
  Stop: WideChar;
begin
  Result := False;
  while (S^ <> #0) and (M^ <> #0) and (M^ <> '*') do
  begin
    if (M^ <> '?') and (WideLowerCharMap[M^] <> WideLowerCharMap[S^]) then
      Exit;
    Inc(S);
    Inc(M);
  end;
  if (S^ = #0) or (M^ = '*') then
  begin
    while (M^ = '*') or (M^ = '?') do
      Inc(M);
    if (S^ = #0) or (M^ = #0) then
      Result := (M^ = #0)
    else
    begin
      Stop := WideLowerCharMap[M^];
      Inc(M);
      while (S^ <> #0) and not Result do
      begin
        while (WideLowerCharMap[S^] <> Stop) and (S^ <> #0) do
          Inc(S);
        if S^ <> #0 then
        begin
          Inc(S);
          Result := WildcardMatchesW(S, M);
        end;
      end;
    end;
  end;
end;

function WildcardMatches(const S, Mask: String): Boolean;
begin
  Result := WildcardMatchesW(PWideChar(UTF8Decode(S)), PWideChar(UTF8Decode(Mask)));
end;

{ Splits a delimited string. The items are trimmed; the empty items and the
  items already in the list are ignored. }
function StringListFromString(const Str: UnicodeString; Delimiter: WideChar): TUnicodeStringArray;
var
  Item: UnicodeString;
  StartIndex: Integer;
  DelimiterPos: Integer;
  StrLen: Integer;
  I: Integer;
  Known: Boolean;
begin
  Result := nil;
  StrLen := Length(Str);
  StartIndex := 1;
  while StartIndex <= StrLen do
  begin
    DelimiterPos := StartIndex;
    while (DelimiterPos <= StrLen) and (Str[DelimiterPos] <> Delimiter) do
      Inc(DelimiterPos);
    if StartIndex <> DelimiterPos then
    begin
      Item := TrimW(Copy(Str, StartIndex, DelimiterPos - StartIndex));
      if Item <> '' then
      begin
        Known := False;
        for I := 0 to High(Result) do
          if SameTextW(Result[I], Item) then
          begin
            Known := True;
            Break;
          end;
        if not Known then
        begin
          SetLength(Result, Length(Result) + 1);
          Result[High(Result)] := Item;
        end;
      end;
    end;
    StartIndex := DelimiterPos + 1;
  end;
end;

{ TPhraseMatcher }

{ Looks for a phrase in the content of files. The encoding of a file is given by
  its byte order mark: UTF-16 (little or big endian) or UTF-8; a file without
  byte order mark is read as an ANSI file. The file is decoded block by block,
  and the phrase is looked for in the decoded text. }

type
  TTextEncoding = (teAnsi, teUtf8, teUtf16LE, teUtf16BE);

  TPhraseMatcher = class(TObject)
  private
    const BufferSize = $F000;
  private
    fPattern: UnicodeString;      // the phrase, mapped through the character map
    fFail: array of Integer;      // where to resume in the phrase after a mismatch
    fCharMap: PWideCharMap;
    fWholeWord: Boolean;
    fNegate: Boolean;
    fBytes: array of Byte;
    fChars: array of WideChar;
    fAnsiIsMultiByte: Boolean;
    function CompleteEnd(Encoding: TTextEncoding; First, Last: Integer): Integer;
    function Decode(Encoding: TTextEncoding; Offset, Count: Integer; Target: PWideChar): Integer;
    function StreamContainsPhrase(Handle: THandle; Aborted: PBoolean): Boolean;
  public
    constructor Create(const Phrase: UnicodeString; Options: TContentSearchOptions);
    function FileContains(const FileName: UnicodeString; Aborted: PBoolean): Boolean;
  end;

constructor TPhraseMatcher.Create(const Phrase: UnicodeString; Options: TContentSearchOptions);
var
  I, K: Integer;
  Info: TCPInfo;
begin
  inherited Create;
  if csoCaseSensitive in Options then
    fCharMap := @WideCharMap
  else
    fCharMap := @WideLowerCharMap;
  fWholeWord := csoWholeWord in Options;
  fNegate := csoNegate in Options;
  SetLength(fPattern, Length(Phrase));
  for I := 1 to Length(Phrase) do
    fPattern[I] := fCharMap^[Phrase[I]];
  // For each position of the phrase, length of the longest beginning of the phrase
  // which also ends at this position: this is what allows the search to resume after
  // a mismatch without missing a match that overlaps the characters already compared
  SetLength(fFail, Length(fPattern));
  K := 0;
  for I := 1 to Length(fPattern) - 1 do
  begin
    while (K > 0) and (fPattern[I + 1] <> fPattern[K + 1]) do
      K := fFail[K - 1];
    if fPattern[I + 1] = fPattern[K + 1] then
      Inc(K);
    fFail[I] := K;
  end;
  SetLength(fBytes, BufferSize);
  // A block of bytes never gives more characters than it has bytes; in whole word
  // mode the end of each block is kept in front of the next one
  SetLength(fChars, BufferSize + Length(fPattern) + 1);
  Info := Default(TCPInfo);
  fAnsiIsMultiByte := GetCPInfo(CP_ACP, Info) and (Info.MaxCharSize > 1);
end;

{ The bytes of the buffer from First to Last - 1 hold text. Returns the position after
  the last complete character: the bytes of a character cut by the end of the block
  wait for the next block. }
function TPhraseMatcher.CompleteEnd(Encoding: TTextEncoding; First, Last: Integer): Integer;
var
  I, Tail, Needed: Integer;
  B: Byte;
begin
  Result := Last;
  case Encoding of
    teUtf16LE, teUtf16BE:
      Result := Last - ((Last - First) and 1);
    teUtf8:
      begin
        // Looks for the lead byte of the last character, at most 3 bytes back
        Tail := 0;
        while (Tail < 3) and (Last - 1 - Tail >= First) do
        begin
          B := fBytes[Last - 1 - Tail];
          if (B and $C0) <> $80 then
          begin
            if B >= $F0 then Needed := 4
            else if B >= $E0 then Needed := 3
            else if B >= $C0 then Needed := 2
            else Needed := 1;
            if Needed > Tail + 1 then
              Result := Last - 1 - Tail;
            Exit;
          end;
          Inc(Tail);
        end;
      end;
    teAnsi:
      if fAnsiIsMultiByte then
      begin
        I := First;
        while I < Last do
          if IsDBCSLeadByteEx(CP_ACP, fBytes[I]) then
          begin
            if I + 1 >= Last then
            begin
              Result := I;
              Exit;
            end;
            Inc(I, 2);
          end
          else
            Inc(I);
      end;
  end;
end;

{ Decodes Count bytes of the buffer, from Offset, and returns the number of characters }
function TPhraseMatcher.Decode(Encoding: TTextEncoding; Offset, Count: Integer; Target: PWideChar): Integer;
var
  I: Integer;
  Source: PByte;
begin
  Result := 0;
  if Count <= 0 then
    Exit;
  Source := @fBytes[Offset];
  case Encoding of
    teAnsi:
      Result := MultiByteToWideChar(CP_ACP, 0, PAnsiChar(Source), Count, Target, Count);
    teUtf8:
      Result := MultiByteToWideChar(CP_UTF8, 0, PAnsiChar(Source), Count, Target, Count);
    teUtf16LE:
      begin
        Result := Count div 2;
        Move(Source^, Target^, Result * SizeOf(WideChar));
      end;
    teUtf16BE:
      begin
        Result := Count div 2;
        for I := 0 to Result - 1 do
          Target[I] := WideChar((Word(Source[2 * I]) shl 8) or Source[2 * I + 1]);
      end;
  end;
end;

function TPhraseMatcher.StreamContainsPhrase(Handle: THandle; Aborted: PBoolean): Boolean;
var
  Encoding: TTextEncoding;
  Count, Offset, Complete, Kept: Integer;
  BytesRead: DWORD;
  Chars: PWideChar;
  CharMap: PWideCharMap;
  Pattern: PWideChar;
  PatternLength: Integer;
  FirstChar, C: WideChar;
  Carry, Matched, CharCount, Limit, I, Previous: Integer;
  Pending: Boolean;
begin
  Result := False;
  // The first block of the file tells its encoding
  Count := 0;
  BytesRead := 0;
  while Count < 3 do
  begin
    if not ReadFile(Handle, fBytes[Count], BufferSize - Count, BytesRead, nil) then
      RaiseLastOSError;
    if BytesRead = 0 then
      Break;
    Inc(Count, BytesRead);
  end;
  Encoding := teAnsi;
  Offset := 0;
  if Count >= 2 then
  begin
    if (fBytes[0] = $FF) and (fBytes[1] = $FE) then
    begin
      Encoding := teUtf16LE;
      Offset := 2;
    end
    else if (fBytes[0] = $FE) and (fBytes[1] = $FF) then
    begin
      Encoding := teUtf16BE;
      Offset := 2;
    end
    else if (Count >= 3) and (fBytes[0] = $EF) and (fBytes[1] = $BB) and (fBytes[2] = $BF) then
    begin
      Encoding := teUtf8;
      Offset := 3;
    end;
  end;

  Chars := @fChars[0];
  CharMap := fCharMap;
  Pattern := PWideChar(fPattern);
  PatternLength := Length(fPattern);
  FirstChar := Pattern[0];
  Carry := 0;         // characters kept from the previous blocks
  Matched := 0;       // characters of the phrase matched so far
  Pending := False;   // a match at the very end of a block waits for the next character

  while Count > 0 do
  begin
    Complete := CompleteEnd(Encoding, Offset, Count);
    CharCount := Decode(Encoding, Offset, Complete - Offset, @Chars[Carry]);
    if CharCount > 0 then
    begin
      Limit := Carry + CharCount;
      I := Carry;
      if Pending then
      begin
        Pending := False;
        if WideIsDelimiter[Chars[I]] then
        begin
          Result := True;
          Exit;
        end;
      end;
      while I < Limit do
      begin
        if Matched = 0 then
        begin
          // Skips to the next occurrence of the first character of the phrase
          while (I < Limit) and (CharMap^[Chars[I]] <> FirstChar) do
            Inc(I);
          if I >= Limit then
            Break;
          Matched := 1;
        end
        else
        begin
          C := CharMap^[Chars[I]];
          while (Matched > 0) and (C <> Pattern[Matched]) do
            Matched := fFail[Matched - 1];
          if C = Pattern[Matched] then
            Inc(Matched);
        end;
        if Matched = PatternLength then
        begin
          // The phrase ends at position I
          if not fWholeWord then
          begin
            Result := True;
            Exit;
          end;
          Previous := I - PatternLength;
          if (Previous < 0) or WideIsDelimiter[Chars[Previous]] then
          begin
            if I + 1 < Limit then
            begin
              if WideIsDelimiter[Chars[I + 1]] then
              begin
                Result := True;
                Exit;
              end;
            end
            else
              Pending := True;
          end;
          Matched := fFail[PatternLength - 1];
        end;
        Inc(I);
      end;
      if fWholeWord then
      begin
        Carry := PatternLength;
        if Carry > Limit then
          Carry := Limit;
        if Limit > Carry then
          Move(Chars[Limit - Carry], Chars[0], Carry * SizeOf(WideChar));
      end;
    end;
    if (Aborted <> nil) and Aborted^ then
      Exit;
    // The bytes of a character cut by the end of the block come first in the next one
    Kept := Count - Complete;
    if Kept > 0 then
      Move(fBytes[Complete], fBytes[0], Kept);
    if not ReadFile(Handle, fBytes[Kept], BufferSize - Kept, BytesRead, nil) then
      RaiseLastOSError;
    if BytesRead = 0 then
      Break;
    Count := Kept + Integer(BytesRead);
    Offset := 0;
  end;
  // The end of the file delimits a word
  Result := Pending;
end;

function TPhraseMatcher.FileContains(const FileName: UnicodeString; Aborted: PBoolean): Boolean;
var
  Handle: THandle;
begin
  Handle := CreateFileW(PWideChar(FileName), GENERIC_READ,
    FILE_SHARE_READ or FILE_SHARE_WRITE or FILE_SHARE_DELETE, nil, OPEN_EXISTING,
    FILE_FLAG_SEQUENTIAL_SCAN, 0);
  if Handle = INVALID_HANDLE_VALUE then
    RaiseLastOSError;
  try
    Result := StreamContainsPhrase(Handle, Aborted) <> fNegate;
  finally
    CloseHandle(Handle);
  end;
end;

function FileContains(const FileName: String; const Phrase: String;
  Options: TContentSearchOptions): Boolean;
var
  Matcher: TPhraseMatcher;
begin
  Result := True;
  if Length(Phrase) = 0 then
    Exit;
  Matcher := TPhraseMatcher.Create(UTF8Decode(Phrase), Options);
  try
    Result := Matcher.FileContains(UTF8Decode(FileName), nil);
  finally
    Matcher.Free;
  end;
end;

{ TTargetPath }

procedure TTargetPath.AddFileMask(const FileMask: UnicodeString);
var
  I: Integer;
begin
  // The same mask twice would report each file twice
  for I := 0 to High(fFileMasks) do
    if SameTextW(fFileMasks[I], FileMask) then
      Exit;
  SetLength(fFileMasks, Length(fFileMasks) + 1);
  fFileMasks[High(fFileMasks)] := FileMask;
end;

{ TTargetPaths }

procedure TTargetPaths.Notify(Ptr: Pointer; Action: TListNotification);
begin
  if (Action = lnDeleted) and Assigned(Ptr) then
    TTargetPath(Ptr).Free;
end;

function TTargetPaths.Find(const Folder: UnicodeString): TTargetPath;
var
  I: Integer;
begin
  for I := 0 to Count - 1 do
  begin
    Result := Items[I];
    if SameTextW(Result.Folder, Folder) then
      Exit;
  end;
  Result := nil;
end;

function TTargetPaths.AddPath(const PathInfo: UnicodeString; Recursive: Boolean;
  MinLevel, MaxLevel: Integer): TTargetPath;
var
  FileMask: UnicodeString;
  Folder: UnicodeString;
begin
  FileMask := ExtractFileNameW(PathInfo);
  Folder := ExtractMeta(ExtractFilePathW(PathInfo), Recursive, MinLevel, MaxLevel);
  Result := Find(Folder);
  if not Assigned(Result) then
  begin
    Result := TTargetPath.Create;
    Add(Result);
  end;
  Result.Folder := Folder;
  Result.Recursive := Recursive;
  Result.MinLevel := Word(MinLevel and $FFFF);
  Result.MaxLevel := Word(MaxLevel and $FFFF);
  if FileMask <> '' then
    Result.AddFileMask(FileMask)
  else
    Result.AddFileMask('*.*');
end;

function TTargetPaths.AddFolderAndMasks(const FolderInfo: UnicodeString;
  const FileMasks: TUnicodeStringArray; Recursive: Boolean;
  MinLevel, MaxLevel: Integer): TTargetPath;
var
  Folder: UnicodeString;
  I: Integer;
begin
  Folder := ExtractMeta(FolderInfo, Recursive, MinLevel, MaxLevel);
  Result := Find(Folder);
  if not Assigned(Result) then
  begin
    Result := TTargetPath.Create;
    Add(Result);
  end;
  Result.Folder := Folder;
  Result.Recursive := Recursive;
  Result.MinLevel := Word(MinLevel and $FFFF);
  Result.MaxLevel := Word(MaxLevel and $FFFF);
  if Length(FileMasks) > 0 then
    for I := 0 to High(FileMasks) do
      Result.AddFileMask(FileMasks[I])
  else
    Result.AddFileMask('*.*');
end;

function TTargetPaths.ExtractMeta(const Info: UnicodeString; var Recursive: Boolean;
  var MinLevel, MaxLevel: Integer): UnicodeString;
var
  P, L: Integer;
  Level: UnicodeString;
begin
  Result := Info;
  P := Pos(IncludeSign, Info);
  if P <> 0 then
  begin
    System.Delete(Result, 1, P);
    Recursive := True;
    if P > 1 then
    begin
      Level := TrimW(Copy(Info, 1, P - 1));
      P := Pos(WideChar('-'), Level);
      if P = 0 then
      begin
        L := StrToIntDefW(Level, MaxLevel);
        MinLevel := 0;
        MaxLevel := L;
      end
      else
      begin
        MinLevel := StrToIntDefW(TrimW(Copy(Level, 1, P - 1)), MinLevel);
        MaxLevel := StrToIntDefW(TrimW(Copy(Level, P + 1, Length(Level) - P)), MaxLevel);
      end;
    end;
  end
  else
  begin
    P := Pos(ExcludeSign, Info);
    if P <> 0 then
    begin
      System.Delete(Result, 1, P);
      Recursive := False;
    end;
  end;
  Result := IncludeTrailingBackslashW(ExpandUNCFileNameW(TrimW(Result)));
end;

function TTargetPaths.GetItems(Index: Integer): TTargetPath;
begin
  Result := TTargetPath(Get(Index));
end;

{ TFileCriteria }

constructor TFileCriteria.Create;
begin
  inherited Create;
  fPaths := TStringList.Create;
  fPaths.OnChange := TargetPathsChanged;
  fSubfolders := True;
  fMinLevel := 0;
  fMaxLevel := 0;
  fFilters := TStringList.Create;
  fFilters.OnChange := FiltersChanged;
end;

destructor TFileCriteria.Destroy;
begin
  fPaths.Free;
  fFilters.Free;
  if Assigned(fTargetPaths) then
    fTargetPaths.Free;
  inherited Destroy;
end;

procedure TFileCriteria.Assign(Source: TPersistent);
begin
  if Source is TFileCriteria then
  begin
    FileName := TFileCriteria(Source).FileName;
    Location := TFileCriteria(Source).Location;
    Paths := TFileCriteria(Source).Paths;
    Filters := TFileCriteria(Source).Filters;
    Subfolders := TFileCriteria(Source).Subfolders;
    MinLevel := TFileCriteria(Source).MinLevel;
    MaxLevel := TFileCriteria(Source).MaxLevel;
  end
  else
    inherited Assign(Source);
end;

procedure TFileCriteria.Clear;
begin
  FileName := '';
  Location := '';
  Paths.Clear;
  Subfolders := True;
  MinLevel := 0;
  MaxLevel := 0;
  Filters.Clear;
end;

function TFileCriteria.Matches(const Folder, FileName: UnicodeString): Boolean;
var
  I: Integer;
  Path: UnicodeString;
  Mask: PWideChar;
begin
  Result := True;
  if not fFilterMasksReady then
  begin
    SetLength(fFilterMasks, fFilters.Count);
    for I := 0 to fFilters.Count - 1 do
      fFilterMasks[I] := UTF8Decode(fFilters[I]);
    fFilterMasksReady := True;
  end;
  if Length(fFilterMasks) <> 0 then
  begin
    Path := Folder + FileName;
    if Pos(WideChar('.'), FileName) = 0 then    // the file has no extension
      Path := Path + '.';
    for I := 0 to High(fFilterMasks) do
    begin
      Mask := PWideChar(fFilterMasks[I]);
      if Mask^ = IncludeSign then
      begin
        Inc(Mask);
        if WildcardMatchesW(PWideChar(Path), Mask) then
          Exit;
      end
      else
      begin
        if Mask^ = ExcludeSign then
          Inc(Mask);
        if WildcardMatchesW(PWideChar(Path), Mask) then
        begin
          Result := False;
          Exit;
        end;
      end;
    end;
  end;
end;

function TFileCriteria.GetTargetPaths: TTargetPaths;
var
  I: Integer;
  Files: TUnicodeStringArray;
  Folders: TUnicodeStringArray;
  Path: UnicodeString;
begin
  if not Assigned(fTargetPaths) then
  begin
    fTargetPaths := TTargetPaths.Create;
    // Add FileName and Location properties
    Files := StringListFromString(UTF8Decode(FileName), Delimiter);
    if Length(Files) = 0 then
    begin
      SetLength(Files, 1);
      Files[0] := '*.*';
    end;
    Folders := StringListFromString(UTF8Decode(Location), Delimiter);
    for I := 0 to High(Folders) do
      fTargetPaths.AddFolderAndMasks(Folders[I], Files, Subfolders, MinLevel, MaxLevel);
    // Add Paths property
    for I := 0 to Paths.Count - 1 do
    begin
      Path := TrimW(UTF8Decode(Paths[I]));
      if Path <> '' then
        fTargetPaths.AddPath(Path, Subfolders, MinLevel, MaxLevel);
    end;
  end;
  Result := fTargetPaths;
end;

procedure TFileCriteria.SetFileName(const Value: String);
begin
  if fFileName <> Value then
  begin
    fFileName := Value;
    TargetPathsChanged(nil);
  end;
end;

procedure TFileCriteria.SetLocation(const Value: String);
begin
  if fLocation <> Value then
  begin
    fLocation := Value;
    TargetPathsChanged(nil);
  end;
end;

procedure TFileCriteria.SetPaths(Value: TStringList);
begin
  fPaths.Assign(Value);
end;

procedure TFileCriteria.SetFilters(Value: TStringList);
begin
  fFilters.Assign(Value);
end;

procedure TFileCriteria.SetSubfolders(Value: Boolean);
begin
  if fSubfolders <> Value then
  begin
    fSubfolders := Value;
    TargetPathsChanged(nil);
  end;
end;

procedure TFileCriteria.SetMinLevel(Value: Word);
begin
  if fMinLevel <> Value then
  begin
    fMinLevel := Value;
    TargetPathsChanged(nil);
  end;
end;

procedure TFileCriteria.SetMaxLevel(Value: Word);
begin
  if fMaxLevel <> Value then
  begin
    fMaxLevel := Value;
    TargetPathsChanged(nil);
  end;
end;

procedure TFileCriteria.TargetPathsChanged(Sender: TObject);
begin
  if Assigned(fTargetPaths) then
  begin
    fTargetPaths.Free;
    fTargetPaths := nil;
  end;
end;

procedure TFileCriteria.FiltersChanged(Sender: TObject);
begin
  fFilterMasksReady := False;
end;

{ TAttributesCriteria }

constructor TAttributesCriteria.Create;
begin
  inherited Create;
  fOnAttributes := 0;
  fOffAttributes := FILE_ATTRIBUTE_HIDDEN or FILE_ATTRIBUTE_SYSTEM or FILE_ATTRIBUTE_DIRECTORY;
  fAnyOnAttributes := 0;
  fAnyOffAttributes := 0;
end;

procedure TAttributesCriteria.Assign(Source: TPersistent);
begin
  if Source is TAttributesCriteria then
  begin
    OnAttributes := TAttributesCriteria(Source).OnAttributes;
    OffAttributes := TAttributesCriteria(Source).OffAttributes;
    AnyOnAttributes := TAttributesCriteria(Source).AnyOnAttributes;
    AnyOffAttributes := TAttributesCriteria(Source).AnyOffAttributes;
  end
  else
    inherited Assign(Source);
end;

procedure TAttributesCriteria.Clear;
begin
  OnAttributes := 0;
  OffAttributes := 0;
  AnyOnAttributes := 0;
  AnyOffAttributes := 0;
end;

function TAttributesCriteria.Matches(Attr: DWORD): Boolean;
begin
  Result := False;
  if ((Attr and OnAttributes) = OnAttributes) and
     ((not Attr and OffAttributes) = OffAttributes) then
  begin
    if (AnyOnAttributes <> 0) and ((Attr and AnyOnAttributes) = 0) then
      Exit;
    if (AnyOffAttributes <> 0) and ((not Attr and AnyOffAttributes) = 0) then
      Exit;
    Result := True;
  end;
end;

function TAttributesCriteria.GetAttribute(Index: Integer): TFileAttributeStatus;
var
  Attr: DWORD;
begin
  Attr := DWORD(1) shl (Index - 1);
  if (Attr and fOnAttributes) <> 0 then
    Result := fsSet
  else if (Attr and fOffAttributes) <> 0 then
    Result := fsUnset
  else if (Attr and fAnyOnAttributes) <> 0 then
    Result := fsAnySet
  else if (Attr and fAnyOffAttributes) <> 0 then
    Result := fsAnyUnset
  else
    Result := fsIgnore;
end;

procedure TAttributesCriteria.SetAttribute(Index: Integer; Value: TFileAttributeStatus);
var
  Attr: DWORD;
begin
  Attr := DWORD(1) shl (Index - 1);
  fOnAttributes := fOnAttributes and not Attr;
  fOffAttributes := fOffAttributes and not Attr;
  fAnyOnAttributes := fAnyOnAttributes and not Attr;
  fAnyOffAttributes := fAnyOffAttributes and not Attr;
  case Value of
    fsSet: fOnAttributes := fOnAttributes or Attr;
    fsUnset: fOffAttributes := fOffAttributes or Attr;
    fsAnySet: fAnyOnAttributes := fAnyOnAttributes or Attr;
    fsAnyUnset: fAnyOffAttributes := fAnyOffAttributes or Attr;
  end;
end;

{ TDateTimeCriteria }

procedure TDateTimeCriteria.Assign(Source: TPersistent);
begin
  if Source is TDateTimeCriteria then
  begin
    CreatedBefore := TDateTimeCriteria(Source).CreatedBefore;
    CreatedAfter := TDateTimeCriteria(Source).CreatedAfter;
    ModifiedBefore := TDateTimeCriteria(Source).ModifiedBefore;
    ModifiedAfter := TDateTimeCriteria(Source).ModifiedAfter;
    AccessedBefore := TDateTimeCriteria(Source).AccessedBefore;
    AccessedAfter := TDateTimeCriteria(Source).AccessedAfter;
  end
  else
    inherited Assign(Source);
end;

procedure TDateTimeCriteria.Clear;
begin
  CreatedBefore := 0;
  CreatedAfter := 0;
  ModifiedBefore := 0;
  ModifiedAfter := 0;
  AccessedBefore := 0;
  AccessedAfter := 0;
end;

function TDateTimeCriteria.Matches(const Created, Modified, Accessed: TFileTime): Boolean;
var
  DateTime: TDateTime;
begin
  Result := False;
  if (CreatedBefore <> 0) or (CreatedAfter <> 0) then
  begin
    DateTime := FileTimeToDateTime(Created);
    if not IsDateBetween(DateTime, CreatedBefore, CreatedAfter) then Exit;
  end;
  if (ModifiedBefore <> 0) or (ModifiedAfter <> 0) then
  begin
    DateTime := FileTimeToDateTime(Modified);
    if not IsDateBetween(DateTime, ModifiedBefore, ModifiedAfter) then Exit;
  end;
  if (AccessedBefore <> 0) or (AccessedAfter <> 0) then
  begin
    DateTime := FileTimeToDateTime(Accessed);
    if not IsDateBetween(DateTime, AccessedBefore, AccessedAfter) then Exit;
  end;
  Result := True;
end;

{ TSizeCriteria }

procedure TSizeCriteria.Assign(Source: TPersistent);
begin
  if Source is TSizeCriteria then
  begin
    Min := TSizeCriteria(Source).Min;
    Max := TSizeCriteria(Source).Max;
  end
  else
    inherited Assign(Source);
end;

procedure TSizeCriteria.Clear;
begin
  fMin := 0;
  fMax := 0;
end;

function TSizeCriteria.Matches(const Size: TFileSize): Boolean;
begin
  Result := ((Min = 0) or (Size >= Min)) and ((Max = 0) or (Size <= Max));
end;

{ TContentCriteria }

destructor TContentCriteria.Destroy;
begin
  fMatcher.Free;
  inherited Destroy;
end;

procedure TContentCriteria.Assign(Source: TPersistent);
begin
  if Source is TContentCriteria then
  begin
    Phrase := TContentCriteria(Source).Phrase;
    Options := TContentCriteria(Source).Options;
  end
  else
    inherited Assign(Source);
end;

procedure TContentCriteria.Clear;
begin
  Phrase := '';
  Options := [];
end;

function TContentCriteria.Matches(const FileName: UnicodeString; Aborted: PBoolean): Boolean;
var
  Text: UnicodeString;
begin
  Result := True;
  if Length(Phrase) = 0 then
    Exit;
  try
    if fMatcher = nil then
    begin
      Text := UTF8Decode(Phrase);
      if Text = '' then
        Exit;
      fMatcher := TPhraseMatcher.Create(Text, Options);
    end;
    Result := TPhraseMatcher(fMatcher).FileContains(FileName, Aborted);
  except
    Result := False;
  end;
end;

procedure TContentCriteria.SetPhrase(const Value: String);
begin
  if fPhrase <> Value then
  begin
    fPhrase := Value;
    FreeAndNil(fMatcher);
  end;
end;

procedure TContentCriteria.SetOptions(Value: TContentSearchOptions);
begin
  if fOptions <> Value then
  begin
    fOptions := Value;
    FreeAndNil(fMatcher);
  end;
end;

{ TSearchCriteria }

constructor TSearchCriteria.Create;
begin
  inherited Create;
  fFiles := TFileCriteria.Create;
  fAttributes := TAttributesCriteria.Create;
  fTimeStamp := TDateTimeCriteria.Create;
  fSize := TSizeCriteria.Create;
  fContent := TContentCriteria.Create;
end;

destructor TSearchCriteria.Destroy;
begin
  fFiles.Free;
  fAttributes.Free;
  fTimeStamp.Free;
  fSize.Free;
  fContent.Free;
  inherited Destroy;
end;

procedure TSearchCriteria.Assign(Source: TPersistent);
begin
  if Source is TSearchCriteria then
  begin
    Files := TSearchCriteria(Source).Files;
    Attributes := TSearchCriteria(Source).Attributes;
    TimeStamp := TSearchCriteria(Source).TimeStamp;
    Size := TSearchCriteria(Source).Size;
    Content := TSearchCriteria(Source).Content;
  end
  else
    inherited Assign(Source);
end;

procedure TSearchCriteria.Clear;
begin
  Files.Clear;
  Attributes.Clear;
  TimeStamp.Clear;
  Size.Clear;
  Content.Clear;
end;

function TSearchCriteria.Matches(const Folder: UnicodeString;
  const FindData: TWin32FindDataW; Aborted: PBoolean): Boolean;
var
  Name: UnicodeString;
begin
  Result := False;
  if not Attributes.Matches(FindData.dwFileAttributes) then
    Exit;
  if not Size.Matches(Int64(FindData.nFileSizeLow) or (Int64(FindData.nFileSizeHigh) shl 32)) then
    Exit;
  if not TimeStamp.Matches(FindData.ftCreationTime, FindData.ftLastWriteTime, FindData.ftLastAccessTime) then
    Exit;
  Name := FindData.cFileName;
  Result := Files.Matches(Folder, Name) and Content.Matches(Folder + Name, Aborted);
end;

procedure TSearchCriteria.SetFiles(Value: TFileCriteria);
begin
  Files.Assign(Value);
end;

procedure TSearchCriteria.SetAttributes(Value: TAttributesCriteria);
begin
  Attributes.Assign(Value);
end;

procedure TSearchCriteria.SetTimeStamp(Value: TDateTimeCriteria);
begin
  TimeStamp.Assign(Value);
end;

procedure TSearchCriteria.SetSize(Value: TSizeCriteria);
begin
  Size.Assign(Value);
end;

procedure TSearchCriteria.SetContent(Value: TContentCriteria);
begin
  Content.Assign(Value);
end;

{ TSearchThread }

type
  TSearchThread = class(TThread)
  private
    Owner: TFindFile;
  protected
    procedure Execute; override;
  public
    constructor Create(AOwner: TFindFile);
  end;

constructor TSearchThread.Create(AOwner: TFindFile);
begin
  inherited Create(True);
  Owner := AOwner;
  FreeOnTerminate := True;
  Priority := Owner.ThreadPriority;
  // Called in the main thread once the search is over
  OnTerminate := Owner.SearchThreadTerminated;
end;

procedure TSearchThread.Execute;
begin
  try
    Owner.SearchForFiles;
  except
    ShowException(ExceptObject, ExceptAddr);
  end;
end;

{ TFindFile }

constructor TFindFile.Create(AOwner: TComponent);
begin
  inherited Create(AOwner);
  fCriteria := TSearchCriteria.Create;
  fThreaded := False;
  fThreadPriority := tpNormal;
  fSynchronizeEvents := True;
  fAborted := False;
  fBusy := False;
end;

destructor TFindFile.Destroy;
begin
  Destroying;
  if Busy then Abort;
  // The search thread ends as soon as it sees that the search is aborted. It can be
  // waiting for the main thread to call an event handler: these calls are let through
  // until the thread is over.
  while Assigned(SearchThread) do
    if GetCurrentThreadId = MainThreadID then
      CheckSynchronize(10)
    else
      Sleep(10);
  fCriteria.Free;
  inherited Destroy;
end;

procedure TFindFile.Abort;
begin
  if Busy then
    fAborted := True;
end;

function TFindFile.EventsAreSynchronized: Boolean;
begin
  Result := fSynchronizeEvents and Assigned(SearchThread) and
    (GetCurrentThreadId = SearchThread.ThreadID);
end;

procedure TFindFile.SyncFolderChange;
begin
  if not Aborted and Assigned(fOnFolderChange) then
    fOnFolderChange(Self, SyncFolder, SyncIgnore);
end;

procedure TFindFile.SyncFileMatch;
begin
  if not Aborted and Assigned(fOnFileMatch) then
    fOnFileMatch(Self, SyncFileInfo);
end;

procedure TFindFile.DoFileMatch(const Folder: UnicodeString;
  const FindData: TWin32FindDataW);
var
  Name: UnicodeString;
begin
  if not Aborted and Assigned(fOnFileMatch) then
  begin
    Name := FindData.cFileName;
    SyncFileInfo.Location := UTF8Encode(Folder);
    SyncFileInfo.Name := UTF8Encode(Name);
    SyncFileInfo.Attributes := FindData.dwFileAttributes;
    SyncFileInfo.Size := Int64(FindData.nFileSizeLow) or (Int64(FindData.nFileSizeHigh) shl 32);
    SyncFileInfo.CreatedTime := FileTimeToDateTime(FindData.ftCreationTime);
    SyncFileInfo.ModifiedTime := FileTimeToDateTime(FindData.ftLastWriteTime);
    SyncFileInfo.AccessedTime := FileTimeToDateTime(FindData.ftLastAccessTime);
    if EventsAreSynchronized then
      TThread.Synchronize(SearchThread, SyncFileMatch)
    else
      fOnFileMatch(Self, SyncFileInfo);
  end;
end;

function TFindFile.DoFolderChange(const Folder: UnicodeString): TFolderIgnore;
begin
  Result := fiNone;
  if not Aborted and Assigned(fOnFolderChange) then
  begin
    SyncFolder := UTF8Encode(Folder);
    SyncIgnore := fiNone;
    if EventsAreSynchronized then
      TThread.Synchronize(SearchThread, SyncFolderChange)
    else
      fOnFolderChange(Self, SyncFolder, SyncIgnore);
    Result := SyncIgnore;
  end;
end;

procedure TFindFile.DoSearchBegin;
begin
  if Assigned(fOnSearchBegin) then
    fOnSearchBegin(Self);
end;

procedure TFindFile.DoSearchFinish;
begin
  if Assigned(fOnSearchFinish) and not (csDestroying in ComponentState) then
    fOnSearchFinish(Self);
end;

function TFindFile.IsAcceptable(const Folder: UnicodeString;
  const FindData: TWin32FindDataW): Boolean;
begin
  Result := not Aborted and ActiveCriteria.Matches(Folder, FindData, @fAborted);
end;

procedure TFindFile.InitializeSearch;
begin
  fBusy := True;
  fAborted := False;
  ActiveCriteria := TSearchCriteria.Create;
  ActiveCriteria.Assign(fCriteria);
  SubfolderOffAttrs := ActiveCriteria.Attributes.OffAttributes and SubfolderOffAttrsMask;
  DoSearchBegin;
end;

procedure TFindFile.FinalizeSearch;
begin
  ActiveCriteria.Free;
  ActiveCriteria := nil;
  fBusy := False;
  DoSearchFinish;
end;

procedure TFindFile.SearchForFiles;
var
  I: Integer;
  OldMode: DWORD;
  ModeChanged: Boolean;
begin
  // Prevents the system from asking to insert a disk in an empty removable drive
  OldMode := 0;
  ModeChanged := SetThreadErrorMode(SEM_FAILCRITICALERRORS, @OldMode);
  try
    if ModeChanged and ((OldMode and not SEM_FAILCRITICALERRORS) <> 0) then
      SetThreadErrorMode(OldMode or SEM_FAILCRITICALERRORS, nil);
    with ActiveCriteria.Files.TargetPaths do
      for I := 0 to Count - 1 do
      begin
        if Aborted then Exit;
        fCurrentLevel := 0;
        ActiveTarget := Items[I];
        SearchIn(ActiveTarget.Folder);
      end;
  finally
    if ModeChanged then
      SetThreadErrorMode(OldMode, nil);
  end;
end;

{ Tells whether a found item is a real one, not the "." or ".." entry of a folder }
function IsRealEntry(const FindData: TWin32FindDataW): Boolean;
begin
  Result := ((FindData.dwFileAttributes and FILE_ATTRIBUTE_DIRECTORY) = 0) or
    (FindData.cFileName[0] <> '.') or ((FindData.cFileName[1] <> #0) and
    ((FindData.cFileName[1] <> '.') or (FindData.cFileName[2] <> #0)));
end;

procedure TFindFile.SearchIn(const Path: UnicodeString);
var
  I: Integer;
  FindData: TWin32FindDataW;
  IgnoreFolder: TFolderIgnore;
  Handle: THandle;
  Name: UnicodeString;
begin
  if Aborted then Exit;
  FindData := Default(TWin32FindDataW);
  Inc(fCurrentLevel);
  try
    IgnoreFolder := DoFolderChange(Path);
    with ActiveTarget do
    begin
      // Searches in the current folder for all file masks
      if (IgnoreFolder in [fiNone, fiJustSubfolders]) and (CurrentLevel >= MinLevel) then
      begin
        for I := 0 to High(FileMasks) do
        begin
          Handle := FindFirstFileW(PWideChar(Path + FileMasks[I]), FindData);
          if Handle <> INVALID_HANDLE_VALUE then
            try
              repeat
                if Aborted then Exit;
                if IsRealEntry(FindData) and IsAcceptable(Path, FindData) then
                  DoFileMatch(Path, FindData);
              until not FindNextFileW(Handle, FindData);
            finally
              Windows.FindClose(Handle);
            end;
        end;
      end;
      // Searches in subfolders
      if Recursive and (IgnoreFolder in [fiNone, fiJustThis]) and
        ((MaxLevel = 0) or (CurrentLevel < MaxLevel)) then
      begin
        Handle := FindFirstFileW(PWideChar(Path + '*.*'), FindData);
        if Handle <> INVALID_HANDLE_VALUE then
          try
            repeat
              if Aborted then Exit;
              if ((FindData.dwFileAttributes and FILE_ATTRIBUTE_DIRECTORY) <> 0) and
                 ((FindData.dwFileAttributes and SubfolderOffAttrs) = 0) and
                 IsRealEntry(FindData) then
              begin
                Name := FindData.cFileName;
                SearchIn(Path + Name + '\');
              end;
            until not FindNextFileW(Handle, FindData);
          finally
            Windows.FindClose(Handle);
          end;
      end;
    end;
  finally
    Dec(fCurrentLevel);
  end;
end;

procedure TFindFile.Execute;
begin
  if not Busy then
  begin
    if not Threaded then
    begin
      InitializeSearch;
      try
        SearchForFiles;
      finally
        FinalizeSearch;
      end;
    end
    else
    begin
      InitializeSearch;
      try
        SearchThread := TSearchThread.Create(Self);
        SearchThread.Start;
      except
        SearchThread := nil;
        FinalizeSearch;
        raise;
      end;
    end;
  end;
end;

procedure TFindFile.SetCriteria(Value: TSearchCriteria);
begin
  Criteria.Assign(Value);
end;

procedure TFindFile.SearchThreadTerminated(Sender: TObject);
begin
  SearchThread := nil;
  FinalizeSearch;
end;

procedure Register;
begin
  RegisterComponents('System', [TFindFile]);
end;

initialization
  InitFastContentSearch;
end.
