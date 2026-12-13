{------------------------------------------------------------------------------}
{                                                                              }
{  FindFile - main window                                                      }
{                                                                              }
{  Copyright (c) 2026 NdxDev (ndxdev@gmail.com)                                }
{  Released under the MIT license, see LICENSE.txt                             }
{                                                                              }
{  Based on the demo of TFindFile v4.12, a Delphi component by                 }
{  Kambiz R. Khojasteh                                                         }
{                                                                              }
{------------------------------------------------------------------------------}

unit Main;

{$mode objfpc}{$H+}
{$WARN 5024 off : Parameter "$1" not used}

interface

uses
  Windows, Classes, SysUtils, Forms, Controls, Graphics, Dialogs, StdCtrls,
  ExtCtrls, ComCtrls, Menus, Spin, DateTimePicker, FindFile;

type

  { A file of the list. The list shows the rows of this table (see FoundFilesData):
    it does not hold a copy of them, which makes it fast with many files. }
  TFoundFile = record
    Name: String;
    Location: String;
    IsFolder: Boolean;
    Size: Int64;
    ModifiedTime: TDateTime;
    SizeText: String;
    ModifiedText: String;
    ImageIndex: Integer;
  end;
  PFoundFile = ^TFoundFile;

  { TMainForm }

  TMainForm = class(TForm)
    FindButton: TButton;
    StopButton: TButton;
    PageControl: TPageControl;
    TabSheet1: TTabSheet;
    Label1: TLabel;
    FileNameEdit: TEdit;
    Label2: TLabel;
    LocationEdit: TEdit;
    BrowseButton: TButton;
    Subfolders: TCheckBox;
    Label3: TLabel;
    PhraseEdit: TEdit;
    Negate: TCheckBox;
    WholeWord: TCheckBox;
    CaseSensitive: TCheckBox;
    TabSheet3: TTabSheet;
    PageControl1: TPageControl;
    TabSheet4: TTabSheet;
    CBD: TCheckBox;
    CreatedBeforeDate: TDateTimePicker;
    CBT: TCheckBox;
    CreatedBeforeTime: TDateTimePicker;
    CAD: TCheckBox;
    CreatedAfterDate: TDateTimePicker;
    CAT: TCheckBox;
    CreatedAfterTime: TDateTimePicker;
    TabSheet5: TTabSheet;
    MBD: TCheckBox;
    ModifiedBeforeDate: TDateTimePicker;
    MBT: TCheckBox;
    ModifiedBeforeTime: TDateTimePicker;
    MAD: TCheckBox;
    ModifiedAfterDate: TDateTimePicker;
    MAT: TCheckBox;
    ModifiedAfterTime: TDateTimePicker;
    TabSheet6: TTabSheet;
    ABD: TCheckBox;
    AccessedBeforeDate: TDateTimePicker;
    ABT: TCheckBox;
    AccessedBeforeTime: TDateTimePicker;
    AAD: TCheckBox;
    AccessedAfterDate: TDateTimePicker;
    AAT: TCheckBox;
    AccessedAfterTime: TDateTimePicker;
    TabSheet2: TTabSheet;
    FileSize: TGroupBox;
    Label11: TLabel;
    SizeMin: TSpinEdit;
    SizeMinUnit: TComboBox;
    Label10: TLabel;
    SizeMax: TSpinEdit;
    SizeMaxUnit: TComboBox;
    Attributes: TGroupBox;
    ArchiveAttr: TCheckBox;
    SystemAttr: TCheckBox;
    CompressedAttr: TCheckBox;
    ReparsePointAttr: TCheckBox;
    ReadonlyAttr: TCheckBox;
    HiddenAttr: TCheckBox;
    EncryptedAttr: TCheckBox;
    SparseFileAttr: TCheckBox;
    DirectoryAttr: TCheckBox;
    OfflineAttr: TCheckBox;
    TemporaryAttr: TCheckBox;
    DeviceAttr: TCheckBox;
    NormalAttr: TCheckBox;
    VirtualAttr: TCheckBox;
    NotContentIndexedAttr: TCheckBox;
    AttrLegend: TLabel;
    TabSheet7: TTabSheet;
    Label4: TLabel;
    Filters: TMemo;
    Label6: TLabel;
    Label5: TLabel;
    Threaded: TCheckBox;
    FoundFiles: TListView;
    ProgressImagePanel: TPanel;
    ProgressImage: TPaintBox;
    StatusBar: TStatusBar;
    FilesMenu: TPopupMenu;
    OpenFileItem: TMenuItem;
    OpenFileLocationItem: TMenuItem;
    PopupSeparator: TMenuItem;
    ExportCsvItem: TMenuItem;
    CopyListItem: TMenuItem;
    ProgressImageTimer: TTimer;
    FileIcons: TImageList;
    FolderDialog: TSelectDirectoryDialog;
    ExportDialog: TSaveDialog;
    procedure FormCreate(Sender: TObject);
    procedure FormShow(Sender: TObject);
    procedure FormDestroy(Sender: TObject);
    procedure FormCloseQuery(Sender: TObject; var CanClose: Boolean);
    procedure FormKeyDown(Sender: TObject; var Key: Word; Shift: TShiftState);
    procedure FindButtonClick(Sender: TObject);
    procedure StopButtonClick(Sender: TObject);
    procedure BrowseButtonClick(Sender: TObject);
    procedure DateCheckChange(Sender: TObject);
    procedure FoundFilesColumnClick(Sender: TObject; Column: TListColumn);
    procedure FoundFilesData(Sender: TObject; Item: TListItem);
    procedure FoundFilesDblClick(Sender: TObject);
    procedure FoundFilesResize(Sender: TObject);
    procedure FilesMenuPopup(Sender: TObject);
    procedure OpenFileItemClick(Sender: TObject);
    procedure OpenFileLocationItemClick(Sender: TObject);
    procedure ExportCsvItemClick(Sender: TObject);
    procedure CopyListItemClick(Sender: TObject);
    procedure ProgressImageTimerTimer(Sender: TObject);
    procedure ProgressImagePaint(Sender: TObject);
  private
    FindFile: TFindFile;
    Folders: Integer;
    StartTime: QWord;
    SortedColumn: Integer;
    Descending: Boolean;
    UpdatingColumns: Boolean;
    // What FoundFilesResize needs to tell who resized the list
    ChangingRowCount: Boolean;
    LocationColumnQueued: Boolean;
    ListWidth, ListHeight: Integer;
    // Files found, in the order of the search, and the row of the list of each of them
    Found: array of TFoundFile;
    FoundCount: Integer;
    Order: array of Integer;
    // Frames of the progress animation, side by side in one picture
    ProgressFrames: TBitmap;
    ProgressFrame: Integer;
    // Index in FileIcons of the icon of each extension already met
    IconIndexes: TStringList;
    procedure FindFileSearchBegin(Sender: TObject);
    procedure FindFileSearchFinish(Sender: TObject);
    procedure FindFileFolderChange(Sender: TObject; const Folder: String;
      var IgnoreFolder: TFolderIgnore);
    procedure FindFileFileMatch(Sender: TObject; const FileInfo: TFileDetails);
    procedure ShowPendingFiles;
    procedure SetRowCount(NewCount: Integer; Forget: Boolean = False);
    procedure SortFoundFiles;
    procedure UpdateSortArrow;
    procedure UpdateLocationColumn;
    procedure UpdateLocationColumnLater(Data: PtrInt);
    procedure AddSearchLocation(const Folder: String);
    function GetIconIndex(const FileInfo: TFileDetails): Integer;
    function SelectedFile(out FoundFile: TFoundFile): Boolean;
    function BuildListText(const Separator: String): String;
  end;

var
  MainForm: TMainForm;

implementation

{$R *.lfm}

uses
  ShellApi, CommCtrl, Clipbrd, LCLType, LazUTF8;

const
  FrameSize = 100;
  FolderIconKey = '\';
  MaxFileIcons = 500;
  LOCALE_INVARIANT = $007F;

function GetAttributeStatus(CB: TCheckBox): TFileAttributeStatus;
begin
  case CB.State of
    cbUnchecked: Result := fsUnset;
    cbChecked: Result := fsSet;
  else
    Result := fsIgnore;
  end;
end;

{ Upper case of a text, the same for every user: used to compare texts whatever
  the case of their letters }
function UpperKey(const S: String): UnicodeString;
var
  Source: UnicodeString;
begin
  Result := '';
  Source := UTF8Decode(S);
  SetLength(Result, Length(Source));
  if (Source <> '') and (LCMapStringW(LOCALE_INVARIANT, LCMAP_UPPERCASE,
    PWideChar(Source), Length(Source), PWideChar(Result), Length(Result)) = 0)
  then
    Result := Source;
end;

{ Compares two texts character by character }
function CompareKeys(const A, B: UnicodeString): Integer;
var
  I, Count: Integer;
begin
  Count := Length(A);
  if Length(B) < Count then
    Count := Length(B);
  for I := 1 to Count do
    if A[I] <> B[I] then
    begin
      Result := Ord(A[I]) - Ord(B[I]);
      Exit;
    end;
  Result := Length(A) - Length(B);
end;

function SameFileText(const A, B: String): Boolean;
begin
  Result := CompareKeys(UpperKey(A), UpperKey(B)) = 0;
end;

{ TMainForm }

procedure TMainForm.FormCreate(Sender: TObject);
var
  Png: TPortableNetworkGraphic;
begin
  // The search component
  FindFile := TFindFile.Create(Self);
  FindFile.OnSearchBegin := @FindFileSearchBegin;
  FindFile.OnSearchFinish := @FindFileSearchFinish;
  FindFile.OnFolderChange := @FindFileFolderChange;
  FindFile.OnFileMatch := @FindFileFileMatch;

  SortedColumn := -1;
  IconIndexes := TStringList.Create;
  IconIndexes.Sorted := True;
  FoundFiles.DoubleBuffered := True;
  // The status bar shows each folder which is searched: drawn through the double buffer
  // of the LCL (the default on Windows), it made the searches about 15 % slower
  StatusBar.DoubleBuffered := False;

  // Each check box of the dates enables the date or the time next to it
  CBD.Tag := PtrInt(CreatedBeforeDate);
  CBT.Tag := PtrInt(CreatedBeforeTime);
  CAD.Tag := PtrInt(CreatedAfterDate);
  CAT.Tag := PtrInt(CreatedAfterTime);
  MBD.Tag := PtrInt(ModifiedBeforeDate);
  MBT.Tag := PtrInt(ModifiedBeforeTime);
  MAD.Tag := PtrInt(ModifiedAfterDate);
  MAT.Tag := PtrInt(ModifiedAfterTime);
  ABD.Tag := PtrInt(AccessedBeforeDate);
  ABT.Tag := PtrInt(AccessedBeforeTime);
  AAD.Tag := PtrInt(AccessedAfterDate);
  AAT.Tag := PtrInt(AccessedAfterTime);
  CreatedBeforeDate.Date := Date;
  CreatedAfterDate.Date := Date;
  CreatedBeforeTime.Time := Time;
  CreatedAfterTime.Time := Time;
  ModifiedBeforeDate.Date := Date;
  ModifiedAfterDate.Date := Date;
  ModifiedBeforeTime.Time := Time;
  ModifiedAfterTime.Time := Time;
  AccessedBeforeDate.Date := Date;
  AccessedAfterDate.Date := Date;
  AccessedBeforeTime.Time := Time;
  AccessedAfterTime.Time := Time;
  SizeMinUnit.ItemIndex := 1;
  SizeMaxUnit.ItemIndex := 1;

  // Frames of the progress animation (resource of the program, see the project options)
  ProgressFrames := TBitmap.Create;
  Png := TPortableNetworkGraphic.Create;
  try
    Png.LoadFromResourceName(HInstance, 'PROGRESS');
    ProgressFrames.Assign(Png);
  finally
    Png.Free;
  end;
  ProgressImagePanel.DoubleBuffered := True;
end;

procedure TMainForm.FormShow(Sender: TObject);
begin
  // The columns of the list can be moved with the mouse
  ListView_SetExtendedListViewStyleEx(FoundFiles.Handle, LVS_EX_HEADERDRAGDROP, LVS_EX_HEADERDRAGDROP);
  UpdateLocationColumn;
end;

procedure TMainForm.FormDestroy(Sender: TObject);
begin
  Application.RemoveAsyncCalls(Self);
  // The component first: it waits for the end of a search which is still running
  FreeAndNil(FindFile);
  ProgressFrames.Free;
  IconIndexes.Free;
end;

procedure TMainForm.FormCloseQuery(Sender: TObject; var CanClose: Boolean);
begin
  if FindFile.Busy then FindFile.Abort;
end;

{ F5 starts the search again }
procedure TMainForm.FormKeyDown(Sender: TObject; var Key: Word; Shift: TShiftState);
begin
  if (Key = VK_F5) and (Shift = []) then
  begin
    Key := 0;
    if FindButton.Enabled and not FindFile.Busy then
      FindButton.Click;
  end;
end;

procedure TMainForm.DateCheckChange(Sender: TObject);
begin
  with TCheckBox(Sender) do
    TDateTimePicker(Tag).Enabled := Checked;
end;

procedure TMainForm.FindButtonClick(Sender: TObject);
var
  Options: TContentSearchOptions;
begin
  // Sets FindFile properties
  FindFile.Threaded := Threaded.Checked;
  // - Name & Location
  FindFile.Criteria.Files.FileName := FileNameEdit.Text;
  FindFile.Criteria.Files.Location := LocationEdit.Text;
  FindFile.Criteria.Files.Subfolders := Subfolders.Checked;
  FindFile.Criteria.Files.Filters.Assign(Filters.Lines);
  // - Containing Text
  Options := [];
  if CaseSensitive.Checked then
    Include(Options, csoCaseSensitive);
  if WholeWord.Checked then
    Include(Options, csoWholeWord);
  if Negate.Checked then
    Include(Options, csoNegate);
  FindFile.Criteria.Content.Phrase := PhraseEdit.Text;
  FindFile.Criteria.Content.Options := Options;
  // - Attributes
  with FindFile.Criteria.Attributes do
  begin
    Archive := GetAttributeStatus(ArchiveAttr);
    Readonly := GetAttributeStatus(ReadonlyAttr);
    Hidden := GetAttributeStatus(HiddenAttr);
    System := GetAttributeStatus(SystemAttr);
    Directory := GetAttributeStatus(DirectoryAttr);
    Compressed := GetAttributeStatus(CompressedAttr);
    Encrypted := GetAttributeStatus(EncryptedAttr);
    Offline := GetAttributeStatus(OfflineAttr);
    ReparsePoint := GetAttributeStatus(ReparsePointAttr);
    SparseFile := GetAttributeStatus(SparseFileAttr);
    Temporary := GetAttributeStatus(TemporaryAttr);
    Device := GetAttributeStatus(DeviceAttr);
    Normal := GetAttributeStatus(NormalAttr);
    Virtual := GetAttributeStatus(VirtualAttr);
    NotContentIndexed := GetAttributeStatus(NotContentIndexedAttr);
  end;
  // - Size ranges
  with FindFile.Criteria.Size do
  begin
    Min := SizeMin.Value;
    case SizeMinUnit.ItemIndex of
      1: Min := Min * 1024;
      2: Min := Min * 1024 * 1024;
      3: Min := Min * 1024 * 1024 * 1024;
    end;
    Max := SizeMax.Value;
    case SizeMaxUnit.ItemIndex of
      1: Max := Max * 1024;
      2: Max := Max * 1024 * 1024;
      3: Max := Max * 1024 * 1024 * 1024;
    end;
  end;
  // - TimeStamp ranges
  with FindFile.Criteria.TimeStamp do
  begin
    Clear;
    // Created on
    if CBD.Checked then
      CreatedBefore := CreatedBeforeDate.Date;
    if CBT.Checked then
      CreatedBefore := CreatedBefore + CreatedBeforeTime.Time;
    if CAD.Checked then
      CreatedAfter := CreatedAfterDate.Date;
    if CAT.Checked then
      CreatedAfter := CreatedAfter + CreatedAfterTime.Time;
    // Modified on
    if MBD.Checked then
      ModifiedBefore := ModifiedBeforeDate.Date;
    if MBT.Checked then
      ModifiedBefore := ModifiedBefore + ModifiedBeforeTime.Time;
    if MAD.Checked then
      ModifiedAfter := ModifiedAfterDate.Date;
    if MAT.Checked then
      ModifiedAfter := ModifiedAfter + ModifiedAfterTime.Time;
    // Accessed on
    if ABD.Checked then
      AccessedBefore := AccessedBeforeDate.Date;
    if ABT.Checked then
      AccessedBefore := AccessedBefore + AccessedBeforeTime.Time;
    if AAD.Checked then
      AccessedAfter := AccessedAfterDate.Date;
    if AAT.Checked then
      AccessedAfter := AccessedAfter + AccessedAfterTime.Time;
  end;
  PageControl.Enabled := False;

  // Begins search
  FindFile.Execute;
end;

procedure TMainForm.StopButtonClick(Sender: TObject);
begin
  FindFile.Abort;
  StatusBar.SimpleText := 'Cancelling search, please wait...';
end;

procedure TMainForm.FindFileSearchBegin(Sender: TObject);
begin
  Folders := 0;
  SortedColumn := -1;
  UpdateSortArrow;
  FoundCount := 0;
  SetRowCount(0);
  FindButton.Enabled := False;
  StopButton.Enabled := True;
  Threaded.Enabled := False;
  ProgressImagePanel.Visible := True;
  ProgressImageTimer.Enabled := True;
  StartTime := GetTickCount64;
end;

procedure TMainForm.FindFileSearchFinish(Sender: TObject);
var
  Status: String;
begin
  ShowPendingFiles;
  Status := Format('%d folder(s) searched and %d file(s) found - %.3f second(s)',
    [Folders, FoundCount, (GetTickCount64 - StartTime) / 1000]);
  if FindFile.Aborted then
    Status := 'Search cancelled - ' + Status;
  StatusBar.SimpleText := Status;
  ProgressImageTimer.Enabled := False;
  ProgressImagePanel.Visible := False;
  Threaded.Enabled := True;
  StopButton.Enabled := False;
  FindButton.Enabled := True;
  PageControl.Enabled := True;
end;

{ NOTE: in threaded mode the component calls the two handlers below in the main
  thread (see its SynchronizeEvents property): they can use the controls. }

procedure TMainForm.FindFileFolderChange(Sender: TObject; const Folder: String;
  var IgnoreFolder: TFolderIgnore);
begin
  Inc(Folders);
  StatusBar.SimpleText := Folder;
  if not FindFile.Threaded then
    Application.ProcessMessages;
end;

procedure TMainForm.FindFileFileMatch(Sender: TObject; const FileInfo: TFileDetails);
var
  F: PFoundFile;
begin
  if FoundCount = Length(Found) then
    SetLength(Found, FoundCount * 2 + 256);
  F := @Found[FoundCount];
  F^.Name := FileInfo.Name;
  F^.Location := FileInfo.Location;
  F^.IsFolder := (FileInfo.Attributes and FILE_ATTRIBUTE_DIRECTORY) <> 0;
  F^.Size := FileInfo.Size;
  F^.ModifiedTime := FileInfo.ModifiedTime;
  if F^.IsFolder then
    F^.SizeText := 'Folder'
  else
    F^.SizeText := FormatFileSize(FileInfo.Size);
  F^.ModifiedText := DateTimeToStr(FileInfo.ModifiedTime);
  F^.ImageIndex := GetIconIndex(FileInfo);
  Inc(FoundCount);
  if not FindFile.Threaded then
    Application.ProcessMessages;
end;

{ Shows in the list the files found since the last call. Called by the timer of the
  progress animation, and when the search is finished. }
procedure TMainForm.ShowPendingFiles;
var
  I: Integer;
begin
  if FoundFiles.Items.Count = FoundCount then
    Exit;
  if Length(Order) < Length(Found) then
    SetLength(Order, Length(Found));
  for I := FoundFiles.Items.Count to FoundCount - 1 do
    Order[I] := I;
  SetRowCount(FoundCount);
end;

{ Gives the list its number of rows. With Forget, the list first forgets the rows it had:
  after a sort, every row shows another file.

  The control shows or hides its scroll bars while it handles this change, which resizes
  it. The Location column is not adjusted at that moment (see FoundFilesResize) but once
  the change is done. The list is then asked to draw its rows again: the control is
  supposed to do it by itself, but on some computers the list stayed empty after a sort. }
procedure TMainForm.SetRowCount(NewCount: Integer; Forget: Boolean);
begin
  ChangingRowCount := True;
  try
    if Forget then
      FoundFiles.Items.Count := 0;
    FoundFiles.Items.Count := NewCount;
  finally
    ChangingRowCount := False;
  end;
  UpdateLocationColumn;
  if Forget then
    FoundFiles.Repaint       // at once: every row which is shown has changed
  else
    FoundFiles.Invalidate;
end;

procedure TMainForm.FoundFilesData(Sender: TObject; Item: TListItem);
var
  F: PFoundFile;
begin
  if (Item.Index < 0) or (Item.Index >= FoundCount) then
    Exit;
  F := @Found[Order[Item.Index]];
  Item.Caption := F^.Name;
  Item.SubItems.Clear;
  Item.SubItems.Add(F^.Location);
  Item.SubItems.Add(F^.SizeText);
  Item.SubItems.Add(F^.ModifiedText);
  Item.ImageIndex := F^.ImageIndex;
end;

procedure TMainForm.FoundFilesColumnClick(Sender: TObject; Column: TListColumn);
begin
  if not FindFile.Busy then
  begin
    if Column.Index <> SortedColumn then
    begin
      SortedColumn := Column.Index;
      Descending := False;
    end
    else
      Descending := not Descending;
    SortFoundFiles;
    UpdateSortArrow;
  end
  else
    MessageDlg('Cannot sort the list while a search is in progress.', mtWarning, [mbOK], 0);
end;

{ Sorts the rows of the list on the sorted column: the Size and Modified columns are
  compared on the real size and date of the files, the other ones on their text.
  Equal rows are always listed by name, then by location. }
procedure TMainForm.SortFoundFiles;
const
  SizeColumnIndex = 2;
  ModifiedColumnIndex = 3;
var
  NameKeys, LocationKeys: array of UnicodeString;
  Buffer: array of Integer;

  // Folders have no size: they come before the files
  function SizeKey(Index: Integer): Int64;
  begin
    if Found[Index].IsFolder then
      Result := -1
    else
      Result := Found[Index].Size;
  end;

  function Compare(A, B: Integer): Integer;
  begin
    Result := 0;
    case SortedColumn of
      1:
        Result := CompareKeys(LocationKeys[A], LocationKeys[B]);
      SizeColumnIndex:
        if SizeKey(A) < SizeKey(B) then Result := -1
        else if SizeKey(A) > SizeKey(B) then Result := 1;
      ModifiedColumnIndex:
        if Found[A].ModifiedTime < Found[B].ModifiedTime then Result := -1
        else if Found[A].ModifiedTime > Found[B].ModifiedTime then Result := 1;
    else
      Result := CompareKeys(NameKeys[A], NameKeys[B]);
    end;
    if Descending then
      Result := -Result;
    if Result = 0 then
      Result := CompareKeys(NameKeys[A], NameKeys[B]);
    if Result = 0 then
      Result := CompareKeys(LocationKeys[A], LocationKeys[B]);
  end;

  // Merge sort of Order[First..Last]
  procedure Sort(First, Last: Integer);
  var
    Middle, I, J, K: Integer;
  begin
    if First >= Last then
      Exit;
    Middle := (First + Last) div 2;
    Sort(First, Middle);
    Sort(Middle + 1, Last);
    if Compare(Order[Middle], Order[Middle + 1]) <= 0 then
      Exit;
    I := First;
    J := Middle + 1;
    K := First;
    while (I <= Middle) and (J <= Last) do
    begin
      if Compare(Order[I], Order[J]) <= 0 then
      begin
        Buffer[K] := Order[I];
        Inc(I);
      end
      else
      begin
        Buffer[K] := Order[J];
        Inc(J);
      end;
      Inc(K);
    end;
    while I <= Middle do
    begin
      Buffer[K] := Order[I];
      Inc(I);
      Inc(K);
    end;
    while J <= Last do
    begin
      Buffer[K] := Order[J];
      Inc(J);
      Inc(K);
    end;
    for K := First to Last do
      Order[K] := Buffer[K];
  end;

var
  I: Integer;
begin
  if FoundCount = 0 then
    Exit;
  NameKeys := nil;
  LocationKeys := nil;
  Buffer := nil;
  Screen.Cursor := crHourGlass;
  try
    SetLength(NameKeys, FoundCount);
    SetLength(LocationKeys, FoundCount);
    SetLength(Buffer, FoundCount);
    for I := 0 to FoundCount - 1 do
    begin
      NameKeys[I] := UpperKey(Found[I].Name);
      LocationKeys[I] := UpperKey(Found[I].Location);
    end;
    Sort(0, FoundCount - 1);
  finally
    Screen.Cursor := crDefault;
  end;
  // The list asks again for the text of its rows
  SetRowCount(FoundCount, True);
end;

{ Shows the sort arrow in the header of the sorted column, and removes it from the others }
procedure TMainForm.UpdateSortArrow;
var
  I: Integer;
begin
  for I := 0 to FoundFiles.Columns.Count - 1 do
    if I <> SortedColumn then
      FoundFiles.Columns[I].SortIndicator := siNone
    else if Descending then
      FoundFiles.Columns[I].SortIndicator := siDescending
    else
      FoundFiles.Columns[I].SortIndicator := siAscending;
end;

{ Returns the index of the system icon for the kind of the file (by extension, the
  file itself is not read), or -1 when there is none }
function TMainForm.GetIconIndex(const FileInfo: TFileDetails): Integer;
var
  IsFolder: Boolean;
  Key: String;
  KeyIndex, Dot, I: Integer;
  ShellInfo: TSHFileInfoW;
  SampleAttributes: DWORD;
  FileIcon: TIcon;
  Sample: UnicodeString;
begin
  IsFolder := (FileInfo.Attributes and FILE_ATTRIBUTE_DIRECTORY) <> 0;
  Key := FolderIconKey;
  if not IsFolder then
  begin
    Dot := 0;
    for I := Length(FileInfo.Name) downto 1 do
      if FileInfo.Name[I] = '.' then
      begin
        Dot := I;
        Break;
      end;
    if Dot > 0 then
      Key := AnsiString(UTF8Encode(UpperKey(Copy(FileInfo.Name, Dot, MaxInt))))
    else
      Key := '';
  end;
  if IconIndexes.Find(Key, KeyIndex) then
  begin
    Result := PtrInt(IconIndexes.Objects[KeyIndex]);
    Exit;
  end;
  // Beyond a reasonable number of different extensions, the generic icon is used
  if (IconIndexes.Count >= MaxFileIcons) and not IsFolder and (Key <> '') then
  begin
    Key := '';
    if IconIndexes.Find(Key, KeyIndex) then
    begin
      Result := PtrInt(IconIndexes.Objects[KeyIndex]);
      Exit;
    end;
  end;
  Result := -1;
  if IsFolder then
  begin
    Sample := 'folder';
    SampleAttributes := FILE_ATTRIBUTE_DIRECTORY;
  end
  else
  begin
    Sample := 'file' + UTF8Decode(Key);
    SampleAttributes := FILE_ATTRIBUTE_NORMAL;
  end;
  ShellInfo := Default(TSHFileInfoW);
  if (SHGetFileInfoW(PWideChar(Sample), SampleAttributes, ShellInfo, SizeOf(ShellInfo),
    SHGFI_ICON or SHGFI_SMALLICON or SHGFI_USEFILEATTRIBUTES) <> 0) and (ShellInfo.hIcon <> 0) then
  begin
    FileIcon := TIcon.Create;
    try
      FileIcon.Handle := ShellInfo.hIcon;     // the icon object now owns the handle
      Result := FileIcons.AddIcon(FileIcon);
    finally
      FileIcon.Free;
    end;
  end;
  IconIndexes.AddObject(Key, TObject(PtrInt(Result)));
end;

{ --- Browse button --- }

procedure TMainForm.BrowseButtonClick(Sender: TObject);
begin
  if FolderDialog.Execute then
    AddSearchLocation(FolderDialog.FileName);
end;

{ Returns a text without the given character at its end, however many times it is there }
function TrimTrailing(const S: String; Ch: Char): String;
var
  Count: Integer;
begin
  Count := Length(S);
  while (Count > 0) and (S[Count] = Ch) do
    Dec(Count);
  Result := Copy(S, 1, Count);
end;

{ Adds a folder to the locations to search, unless it is already one of them }
procedure TMainForm.AddSearchLocation(const Folder: String);
var
  Locations, Existing: String;
  ItemStart, ItemEnd: Integer;
  Known: Boolean;
begin
  Locations := Trim(LocationEdit.Text);
  Known := False;
  if Locations = '' then
    LocationEdit.Text := Folder
  else
  begin
    // The locations are separated with semicolons
    ItemStart := 1;
    while ItemStart <= Length(Locations) + 1 do
    begin
      ItemEnd := ItemStart;
      while (ItemEnd <= Length(Locations)) and (Locations[ItemEnd] <> ';') do
        Inc(ItemEnd);
      Existing := Trim(Copy(Locations, ItemStart, ItemEnd - ItemStart));
      if SameFileText(TrimTrailing(Existing, '\'), TrimTrailing(Folder, '\')) then
        Known := True;
      ItemStart := ItemEnd + 1;
    end;
    if not Known then
      LocationEdit.Text := TrimTrailing(Locations, ';') + ';' + Folder;
  end;
  if LocationEdit.CanFocus then
    LocationEdit.SetFocus;
  if not Known then
    LocationEdit.SelStart := UTF8Length(LocationEdit.Text);
end;

{ --- Export of the list --- }

function QuoteField(const Value, Separator: String): String;
begin
  if (Pos(Separator, Value) = 0) and (Pos('"', Value) = 0) and
     (Pos(#13, Value) = 0) and (Pos(#10, Value) = 0) then
    Result := Value
  else
    Result := '"' + StringReplace(Value, '"', '""', [rfReplaceAll]) + '"';
end;

{ Returns the list as text, one file per line, in the order shown. The size is in
  bytes (empty for a folder) and the date is written as yyyy-mm-dd hh:nn:ss. }
function TMainForm.BuildListText(const Separator: String): String;
var
  Builder: TStringBuilder;
  I: Integer;
  F: PFoundFile;
  SizeField, ModifiedField: String;
  Y, M, D, H, N, S, Z: Word;
begin
  Builder := TStringBuilder.Create;
  try
    Builder.Append('Name').Append(Separator).Append('Location').Append(Separator);
    Builder.Append('Size (bytes)').Append(Separator).Append('Modified').Append(#13#10);
    for I := 0 to FoundFiles.Items.Count - 1 do
    begin
      F := @Found[Order[I]];
      if F^.IsFolder then
        SizeField := ''
      else
        SizeField := IntToStr(F^.Size);
      DecodeDate(F^.ModifiedTime, Y, M, D);
      DecodeTime(F^.ModifiedTime, H, N, S, Z);
      ModifiedField := Format('%.4d-%.2d-%.2d %.2d:%.2d:%.2d', [Y, M, D, H, N, S]);
      Builder.Append(QuoteField(F^.Name, Separator)).Append(Separator);
      Builder.Append(QuoteField(F^.Location, Separator)).Append(Separator);
      Builder.Append(SizeField).Append(Separator).Append(ModifiedField).Append(#13#10);
    end;
    Result := Builder.ToString;
  finally
    Builder.Free;
  end;
end;

procedure TMainForm.ExportCsvItemClick(Sender: TObject);
const
  UTF8ByteOrderMark = #$EF#$BB#$BF;
var
  Stream: TFileStream;
  Content: String;
begin
  if (FoundFiles.Items.Count = 0) or FindFile.Busy then
    Exit;
  if not ExportDialog.Execute then
    Exit;
  try
    // The list separator of Windows is the one Excel expects (";" in French);
    // UTF-8 with a byte order mark keeps the accented characters in Excel
    Content := UTF8ByteOrderMark + BuildListText(DefaultFormatSettings.ListSeparator);
    Stream := TFileStream.Create(ExportDialog.FileName, fmCreate);
    try
      Stream.WriteBuffer(Content[1], Length(Content));
    finally
      Stream.Free;
    end;
    StatusBar.SimpleText := Format('%d file(s) exported to %s', [FoundFiles.Items.Count, ExportDialog.FileName]);
  except
    on E: EStreamError do
      Application.MessageBox(PChar('Cannot write the file:' + LineEnding + E.Message), 'Export',
        MB_OK or MB_ICONERROR);
  end;
end;

procedure TMainForm.CopyListItemClick(Sender: TObject);
begin
  if (FoundFiles.Items.Count = 0) or FindFile.Busy then
    Exit;
  try
    // Tab separated: can be pasted in a spreadsheet as it is
    Clipboard.AsText := BuildListText(#9);
    StatusBar.SimpleText := Format('%d file(s) copied to the clipboard', [FoundFiles.Items.Count]);
  except
    on E: Exception do
      Application.MessageBox(PChar('Cannot access the clipboard:' + LineEnding + E.Message), 'Copy',
        MB_OK or MB_ICONERROR);
  end;
end;

{ --- Popup menu of the list --- }

function TMainForm.SelectedFile(out FoundFile: TFoundFile): Boolean;
begin
  Result := (FoundFiles.ItemIndex >= 0) and (FoundFiles.ItemIndex < FoundFiles.Items.Count);
  if Result then
    FoundFile := Found[Order[FoundFiles.ItemIndex]];
end;

procedure TMainForm.FoundFilesDblClick(Sender: TObject);
begin
  OpenFileItemClick(nil);
end;

procedure TMainForm.OpenFileItemClick(Sender: TObject);
var
  FoundFile: TFoundFile;
  Info: TShellExecuteInfoW;
  Path, Folder: UnicodeString;
begin
  if not SelectedFile(FoundFile) then
    Exit;
  Path := UTF8Decode(FoundFile.Location + FoundFile.Name);
  Folder := UTF8Decode(FoundFile.Location);
  // When the file cannot be opened, the shell tells the user what is wrong
  Info := Default(TShellExecuteInfoW);
  Info.cbSize := SizeOf(Info);
  Info.Wnd := Handle;
  Info.lpVerb := 'open';
  Info.lpFile := PWideChar(Path);
  Info.lpDirectory := PWideChar(Folder);
  Info.nShow := SW_SHOWNORMAL;
  ShellExecuteExW(@Info);
end;

procedure TMainForm.OpenFileLocationItemClick(Sender: TObject);
var
  FoundFile: TFoundFile;
  Param: UnicodeString;
begin
  if not SelectedFile(FoundFile) then
    Exit;
  Param := UTF8Decode(Format('/n,/select,"%s%s"', [FoundFile.Location, FoundFile.Name]));
  ShellExecuteW(Handle, 'open', 'explorer.exe', PWideChar(Param), nil, SW_SHOWNORMAL);
end;

procedure TMainForm.FilesMenuPopup(Sender: TObject);
var
  CanExport: Boolean;
begin
  OpenFileItem.Enabled := FoundFiles.ItemIndex >= 0;
  OpenFileLocationItem.Enabled := FoundFiles.ItemIndex >= 0;
  CanExport := (FoundFiles.Items.Count > 0) and not FindFile.Busy;
  ExportCsvItem.Enabled := CanExport;
  CopyListItem.Enabled := CanExport;
end;

{ --- Progress animation --- }

procedure TMainForm.ProgressImageTimerTimer(Sender: TObject);
begin
  ShowPendingFiles;
  ProgressFrame := (ProgressFrame + 1) mod (ProgressFrames.Width div FrameSize);
  ProgressImage.Refresh;
end;

procedure TMainForm.ProgressImagePaint(Sender: TObject);
var
  X, Y: Integer;
begin
  X := (ProgressImage.Width - FrameSize) div 2;
  Y := (ProgressImage.Height - FrameSize) div 2;
  ProgressImage.Canvas.CopyRect(Bounds(X, Y, FrameSize, FrameSize), ProgressFrames.Canvas,
    Bounds(ProgressFrame * FrameSize, 0, FrameSize, FrameSize));
end;

{ --- Width of the Location column --- }

{ The list is resized with the window, and also by its own scroll bars, which the control
  shows and hides while it handles something else: a change of its number of rows, of its
  size... In the second case the Location column must not change at once. The control,
  interrupted in what it was doing, would keep a scroll bar it no longer needs, and on some
  computers the list stayed empty. The column is adjusted afterwards: by SetRowCount when
  the number of rows changes, otherwise as soon as the program has nothing else to do. }
procedure TMainForm.FoundFilesResize(Sender: TObject);
begin
  if (FoundFiles.Width <> ListWidth) or (FoundFiles.Height <> ListHeight) then
  begin
    // Resized with the window: the control itself has not been resized yet
    ListWidth := FoundFiles.Width;
    ListHeight := FoundFiles.Height;
    UpdateLocationColumn;
  end
  else if not (ChangingRowCount or UpdatingColumns or LocationColumnQueued) then
  begin
    LocationColumnQueued := True;
    Application.QueueAsyncCall(@UpdateLocationColumnLater, 0);
  end;
end;

procedure TMainForm.UpdateLocationColumnLater(Data: PtrInt);
begin
  LocationColumnQueued := False;
  UpdateLocationColumn;
end;

{ Gives the Location column the width which is left by the other columns
  (this column has AutoSize = True in the Delphi demo) }
procedure TMainForm.UpdateLocationColumn;
var
  Pass, NewWidth: Integer;
begin
  if UpdatingColumns or (FoundFiles.Columns.Count < 4) then
    Exit;
  UpdatingColumns := True;
  try
    // Changing the width of a column can show or hide the scroll bars of the list,
    // which changes the width of its client area: hence the passes
    for Pass := 1 to 3 do
    begin
      NewWidth := FoundFiles.ClientWidth - FoundFiles.Columns[0].Width -
        FoundFiles.Columns[2].Width - FoundFiles.Columns[3].Width;
      if (NewWidth <= 0) or (FoundFiles.Columns[1].Width = NewWidth) then
        Break;
      FoundFiles.Columns[1].Width := NewWidth;
    end;
  finally
    UpdatingColumns := False;
  end;
end;

end.
