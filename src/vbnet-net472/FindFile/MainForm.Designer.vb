<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class MainForm
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(MainForm))
        Me.PageControl = New System.Windows.Forms.TabControl()
        Me.TabSheet1 = New System.Windows.Forms.TabPage()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.FileNameEdit = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.LocationEdit = New System.Windows.Forms.TextBox()
        Me.BrowseButton = New System.Windows.Forms.Button()
        Me.Subfolders = New System.Windows.Forms.CheckBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.PhraseEdit = New System.Windows.Forms.TextBox()
        Me.Negate = New System.Windows.Forms.CheckBox()
        Me.WholeWord = New System.Windows.Forms.CheckBox()
        Me.CaseSensitive = New System.Windows.Forms.CheckBox()
        Me.TabSheet3 = New System.Windows.Forms.TabPage()
        Me.PageControl1 = New System.Windows.Forms.TabControl()
        Me.TabSheet4 = New System.Windows.Forms.TabPage()
        Me.CBD = New System.Windows.Forms.CheckBox()
        Me.CreatedBeforeDate = New System.Windows.Forms.DateTimePicker()
        Me.CBT = New System.Windows.Forms.CheckBox()
        Me.CreatedBeforeTime = New System.Windows.Forms.DateTimePicker()
        Me.CAD = New System.Windows.Forms.CheckBox()
        Me.CreatedAfterDate = New System.Windows.Forms.DateTimePicker()
        Me.CAT = New System.Windows.Forms.CheckBox()
        Me.CreatedAfterTime = New System.Windows.Forms.DateTimePicker()
        Me.TabSheet5 = New System.Windows.Forms.TabPage()
        Me.MBD = New System.Windows.Forms.CheckBox()
        Me.ModifiedBeforeDate = New System.Windows.Forms.DateTimePicker()
        Me.MBT = New System.Windows.Forms.CheckBox()
        Me.ModifiedBeforeTime = New System.Windows.Forms.DateTimePicker()
        Me.MAD = New System.Windows.Forms.CheckBox()
        Me.ModifiedAfterDate = New System.Windows.Forms.DateTimePicker()
        Me.MAT = New System.Windows.Forms.CheckBox()
        Me.ModifiedAfterTime = New System.Windows.Forms.DateTimePicker()
        Me.TabSheet6 = New System.Windows.Forms.TabPage()
        Me.ABD = New System.Windows.Forms.CheckBox()
        Me.AccessedBeforeDate = New System.Windows.Forms.DateTimePicker()
        Me.ABT = New System.Windows.Forms.CheckBox()
        Me.AccessedBeforeTime = New System.Windows.Forms.DateTimePicker()
        Me.AAD = New System.Windows.Forms.CheckBox()
        Me.AccessedAfterDate = New System.Windows.Forms.DateTimePicker()
        Me.AAT = New System.Windows.Forms.CheckBox()
        Me.AccessedAfterTime = New System.Windows.Forms.DateTimePicker()
        Me.TabSheet2 = New System.Windows.Forms.TabPage()
        Me.FileSize = New System.Windows.Forms.GroupBox()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.SizeMin = New System.Windows.Forms.NumericUpDown()
        Me.SizeMinUnit = New System.Windows.Forms.ComboBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.SizeMax = New System.Windows.Forms.NumericUpDown()
        Me.SizeMaxUnit = New System.Windows.Forms.ComboBox()
        Me.Attributes = New System.Windows.Forms.GroupBox()
        Me.ArchiveAttr = New System.Windows.Forms.CheckBox()
        Me.SystemAttr = New System.Windows.Forms.CheckBox()
        Me.CompressedAttr = New System.Windows.Forms.CheckBox()
        Me.ReparsePointAttr = New System.Windows.Forms.CheckBox()
        Me.ReadonlyAttr = New System.Windows.Forms.CheckBox()
        Me.HiddenAttr = New System.Windows.Forms.CheckBox()
        Me.EncryptedAttr = New System.Windows.Forms.CheckBox()
        Me.SparseFileAttr = New System.Windows.Forms.CheckBox()
        Me.DirectoryAttr = New System.Windows.Forms.CheckBox()
        Me.OfflineAttr = New System.Windows.Forms.CheckBox()
        Me.TemporaryAttr = New System.Windows.Forms.CheckBox()
        Me.DeviceAttr = New System.Windows.Forms.CheckBox()
        Me.NormalAttr = New System.Windows.Forms.CheckBox()
        Me.VirtualAttr = New System.Windows.Forms.CheckBox()
        Me.NotContentIndexedAttr = New System.Windows.Forms.CheckBox()
        Me.AttrLegend = New System.Windows.Forms.Label()
        Me.TabSheet7 = New System.Windows.Forms.TabPage()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Filters = New System.Windows.Forms.TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.FindButton = New System.Windows.Forms.Button()
        Me.StopButton = New System.Windows.Forms.Button()
        Me.Threaded = New System.Windows.Forms.CheckBox()
        Me.ProgressImagePanel = New System.Windows.Forms.Panel()
        Me.ProgressImage = New System.Windows.Forms.PictureBox()
        Me.FoundFiles = New System.Windows.Forms.ListView()
        Me.NameColumn = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.LocationColumn = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.SizeColumn = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.ModifiedColumn = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.PopupMenu = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.OpenFileItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.OpenFileLocationItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.PopupSeparator = New System.Windows.Forms.ToolStripSeparator()
        Me.ExportCsvItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.CopyListItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.StatusBar = New System.Windows.Forms.StatusBar()
        Me.FindFile = New FindFileApp.FindFile(Me.components)
        Me.ProgressImageTimer = New System.Windows.Forms.Timer(Me.components)
        Me.ProgressImages = New System.Windows.Forms.ImageList(Me.components)
        Me.FileIcons = New System.Windows.Forms.ImageList(Me.components)
        Me.FolderDialog = New System.Windows.Forms.FolderBrowserDialog()
        Me.ExportDialog = New System.Windows.Forms.SaveFileDialog()
        Me.PageControl.SuspendLayout()
        Me.TabSheet1.SuspendLayout()
        Me.TabSheet3.SuspendLayout()
        Me.PageControl1.SuspendLayout()
        Me.TabSheet4.SuspendLayout()
        Me.TabSheet5.SuspendLayout()
        Me.TabSheet6.SuspendLayout()
        Me.TabSheet2.SuspendLayout()
        Me.FileSize.SuspendLayout()
        CType(Me.SizeMin, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SizeMax, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Attributes.SuspendLayout()
        Me.TabSheet7.SuspendLayout()
        Me.ProgressImagePanel.SuspendLayout()
        CType(Me.ProgressImage, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PopupMenu.SuspendLayout()
        Me.SuspendLayout()
        '
        'PageControl
        '
        Me.PageControl.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.PageControl.Controls.Add(Me.TabSheet1)
        Me.PageControl.Controls.Add(Me.TabSheet3)
        Me.PageControl.Controls.Add(Me.TabSheet2)
        Me.PageControl.Controls.Add(Me.TabSheet7)
        Me.PageControl.Location = New System.Drawing.Point(8, 8)
        Me.PageControl.Multiline = True
        Me.PageControl.Name = "PageControl"
        Me.PageControl.SelectedIndex = 0
        Me.PageControl.Size = New System.Drawing.Size(408, 217)
        Me.PageControl.TabIndex = 2
        Me.PageControl.TabStop = False
        '
        'TabSheet1
        '
        Me.TabSheet1.Controls.Add(Me.Label1)
        Me.TabSheet1.Controls.Add(Me.FileNameEdit)
        Me.TabSheet1.Controls.Add(Me.Label2)
        Me.TabSheet1.Controls.Add(Me.LocationEdit)
        Me.TabSheet1.Controls.Add(Me.BrowseButton)
        Me.TabSheet1.Controls.Add(Me.Subfolders)
        Me.TabSheet1.Controls.Add(Me.Label3)
        Me.TabSheet1.Controls.Add(Me.PhraseEdit)
        Me.TabSheet1.Controls.Add(Me.Negate)
        Me.TabSheet1.Controls.Add(Me.WholeWord)
        Me.TabSheet1.Controls.Add(Me.CaseSensitive)
        Me.TabSheet1.Location = New System.Drawing.Point(4, 22)
        Me.TabSheet1.Name = "TabSheet1"
        Me.TabSheet1.Padding = New System.Windows.Forms.Padding(3)
        Me.TabSheet1.Size = New System.Drawing.Size(400, 191)
        Me.TabSheet1.TabIndex = 0
        Me.TabSheet1.Text = "Name && Location"
        Me.TabSheet1.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(10, 6)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(257, 13)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "File &Name (Separate multiple names with semicolon):"
        '
        'FileNameEdit
        '
        Me.FileNameEdit.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.FileNameEdit.Location = New System.Drawing.Point(13, 22)
        Me.FileNameEdit.Name = "FileNameEdit"
        Me.FileNameEdit.Size = New System.Drawing.Size(373, 21)
        Me.FileNameEdit.TabIndex = 1
        Me.FileNameEdit.Text = "*.txt"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(10, 63)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(270, 13)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "&Location (Separate multiple directories with semicolon):"
        '
        'LocationEdit
        '
        Me.LocationEdit.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.LocationEdit.Location = New System.Drawing.Point(13, 79)
        Me.LocationEdit.Name = "LocationEdit"
        Me.LocationEdit.Size = New System.Drawing.Size(339, 21)
        Me.LocationEdit.TabIndex = 3
        Me.LocationEdit.Text = "C:\"
        '
        'BrowseButton
        '
        Me.BrowseButton.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BrowseButton.Location = New System.Drawing.Point(356, 78)
        Me.BrowseButton.Name = "BrowseButton"
        Me.BrowseButton.Size = New System.Drawing.Size(30, 23)
        Me.BrowseButton.TabIndex = 4
        Me.BrowseButton.Text = "..."
        Me.BrowseButton.UseVisualStyleBackColor = True
        '
        'Subfolders
        '
        Me.Subfolders.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Subfolders.AutoSize = True
        Me.Subfolders.Checked = True
        Me.Subfolders.CheckState = System.Windows.Forms.CheckState.Checked
        Me.Subfolders.Location = New System.Drawing.Point(270, 105)
        Me.Subfolders.Name = "Subfolders"
        Me.Subfolders.Size = New System.Drawing.Size(114, 17)
        Me.Subfolders.TabIndex = 5
        Me.Subfolders.Text = "Include s&ubfolders"
        Me.Subfolders.UseVisualStyleBackColor = True
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(10, 121)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(50, 13)
        Me.Label3.TabIndex = 6
        Me.Label3.Text = "&Content:"
        '
        'PhraseEdit
        '
        Me.PhraseEdit.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.PhraseEdit.Location = New System.Drawing.Point(13, 137)
        Me.PhraseEdit.Name = "PhraseEdit"
        Me.PhraseEdit.Size = New System.Drawing.Size(373, 21)
        Me.PhraseEdit.TabIndex = 7
        '
        'Negate
        '
        Me.Negate.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Negate.AutoSize = True
        Me.Negate.Location = New System.Drawing.Point(116, 162)
        Me.Negate.Name = "Negate"
        Me.Negate.Size = New System.Drawing.Size(69, 17)
        Me.Negate.TabIndex = 8
        Me.Negate.Text = "E&xcluded"
        Me.Negate.UseVisualStyleBackColor = True
        '
        'WholeWord
        '
        Me.WholeWord.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.WholeWord.AutoSize = True
        Me.WholeWord.Location = New System.Drawing.Point(195, 162)
        Me.WholeWord.Name = "WholeWord"
        Me.WholeWord.Size = New System.Drawing.Size(85, 17)
        Me.WholeWord.TabIndex = 9
        Me.WholeWord.Text = "&Whole Word"
        Me.WholeWord.UseVisualStyleBackColor = True
        '
        'CaseSensitive
        '
        Me.CaseSensitive.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CaseSensitive.AutoSize = True
        Me.CaseSensitive.Location = New System.Drawing.Point(288, 162)
        Me.CaseSensitive.Name = "CaseSensitive"
        Me.CaseSensitive.Size = New System.Drawing.Size(96, 17)
        Me.CaseSensitive.TabIndex = 10
        Me.CaseSensitive.Text = "Case Sens&itive"
        Me.CaseSensitive.UseVisualStyleBackColor = True
        '
        'TabSheet3
        '
        Me.TabSheet3.Controls.Add(Me.PageControl1)
        Me.TabSheet3.Location = New System.Drawing.Point(4, 22)
        Me.TabSheet3.Name = "TabSheet3"
        Me.TabSheet3.Padding = New System.Windows.Forms.Padding(3)
        Me.TabSheet3.Size = New System.Drawing.Size(400, 191)
        Me.TabSheet3.TabIndex = 1
        Me.TabSheet3.Text = "Date && Time"
        Me.TabSheet3.UseVisualStyleBackColor = True
        '
        'PageControl1
        '
        Me.PageControl1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.PageControl1.Controls.Add(Me.TabSheet4)
        Me.PageControl1.Controls.Add(Me.TabSheet5)
        Me.PageControl1.Controls.Add(Me.TabSheet6)
        Me.PageControl1.Location = New System.Drawing.Point(19, 15)
        Me.PageControl1.Multiline = True
        Me.PageControl1.Name = "PageControl1"
        Me.PageControl1.SelectedIndex = 0
        Me.PageControl1.Size = New System.Drawing.Size(358, 161)
        Me.PageControl1.TabIndex = 0
        '
        'TabSheet4
        '
        Me.TabSheet4.Controls.Add(Me.CBD)
        Me.TabSheet4.Controls.Add(Me.CreatedBeforeDate)
        Me.TabSheet4.Controls.Add(Me.CBT)
        Me.TabSheet4.Controls.Add(Me.CreatedBeforeTime)
        Me.TabSheet4.Controls.Add(Me.CAD)
        Me.TabSheet4.Controls.Add(Me.CreatedAfterDate)
        Me.TabSheet4.Controls.Add(Me.CAT)
        Me.TabSheet4.Controls.Add(Me.CreatedAfterTime)
        Me.TabSheet4.Location = New System.Drawing.Point(4, 22)
        Me.TabSheet4.Name = "TabSheet4"
        Me.TabSheet4.Padding = New System.Windows.Forms.Padding(3)
        Me.TabSheet4.Size = New System.Drawing.Size(350, 135)
        Me.TabSheet4.TabIndex = 0
        Me.TabSheet4.Text = "Created"
        Me.TabSheet4.UseVisualStyleBackColor = True
        '
        'CBD
        '
        Me.CBD.AutoSize = True
        Me.CBD.Location = New System.Drawing.Point(32, 20)
        Me.CBD.Name = "CBD"
        Me.CBD.Size = New System.Drawing.Size(88, 17)
        Me.CBD.TabIndex = 0
        Me.CBD.Text = "&Before Date:"
        Me.CBD.UseVisualStyleBackColor = True
        '
        'CreatedBeforeDate
        '
        Me.CreatedBeforeDate.Enabled = False
        Me.CreatedBeforeDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.CreatedBeforeDate.Location = New System.Drawing.Point(32, 37)
        Me.CreatedBeforeDate.Name = "CreatedBeforeDate"
        Me.CreatedBeforeDate.Size = New System.Drawing.Size(130, 21)
        Me.CreatedBeforeDate.TabIndex = 1
        '
        'CBT
        '
        Me.CBT.AutoSize = True
        Me.CBT.Location = New System.Drawing.Point(177, 20)
        Me.CBT.Name = "CBT"
        Me.CBT.Size = New System.Drawing.Size(87, 17)
        Me.CBT.TabIndex = 2
        Me.CBT.Text = "Before Ti&me:"
        Me.CBT.UseVisualStyleBackColor = True
        '
        'CreatedBeforeTime
        '
        Me.CreatedBeforeTime.Enabled = False
        Me.CreatedBeforeTime.Format = System.Windows.Forms.DateTimePickerFormat.Time
        Me.CreatedBeforeTime.Location = New System.Drawing.Point(177, 37)
        Me.CreatedBeforeTime.Name = "CreatedBeforeTime"
        Me.CreatedBeforeTime.ShowUpDown = True
        Me.CreatedBeforeTime.Size = New System.Drawing.Size(105, 21)
        Me.CreatedBeforeTime.TabIndex = 3
        '
        'CAD
        '
        Me.CAD.AutoSize = True
        Me.CAD.Location = New System.Drawing.Point(32, 78)
        Me.CAD.Name = "CAD"
        Me.CAD.Size = New System.Drawing.Size(81, 17)
        Me.CAD.TabIndex = 4
        Me.CAD.Text = "&After Date:"
        Me.CAD.UseVisualStyleBackColor = True
        '
        'CreatedAfterDate
        '
        Me.CreatedAfterDate.Enabled = False
        Me.CreatedAfterDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.CreatedAfterDate.Location = New System.Drawing.Point(32, 95)
        Me.CreatedAfterDate.Name = "CreatedAfterDate"
        Me.CreatedAfterDate.Size = New System.Drawing.Size(130, 21)
        Me.CreatedAfterDate.TabIndex = 5
        '
        'CAT
        '
        Me.CAT.AutoSize = True
        Me.CAT.Location = New System.Drawing.Point(177, 78)
        Me.CAT.Name = "CAT"
        Me.CAT.Size = New System.Drawing.Size(80, 17)
        Me.CAT.TabIndex = 6
        Me.CAT.Text = "After Tim&e:"
        Me.CAT.UseVisualStyleBackColor = True
        '
        'CreatedAfterTime
        '
        Me.CreatedAfterTime.Enabled = False
        Me.CreatedAfterTime.Format = System.Windows.Forms.DateTimePickerFormat.Time
        Me.CreatedAfterTime.Location = New System.Drawing.Point(177, 95)
        Me.CreatedAfterTime.Name = "CreatedAfterTime"
        Me.CreatedAfterTime.ShowUpDown = True
        Me.CreatedAfterTime.Size = New System.Drawing.Size(105, 21)
        Me.CreatedAfterTime.TabIndex = 7
        '
        'TabSheet5
        '
        Me.TabSheet5.Controls.Add(Me.MBD)
        Me.TabSheet5.Controls.Add(Me.ModifiedBeforeDate)
        Me.TabSheet5.Controls.Add(Me.MBT)
        Me.TabSheet5.Controls.Add(Me.ModifiedBeforeTime)
        Me.TabSheet5.Controls.Add(Me.MAD)
        Me.TabSheet5.Controls.Add(Me.ModifiedAfterDate)
        Me.TabSheet5.Controls.Add(Me.MAT)
        Me.TabSheet5.Controls.Add(Me.ModifiedAfterTime)
        Me.TabSheet5.Location = New System.Drawing.Point(4, 22)
        Me.TabSheet5.Name = "TabSheet5"
        Me.TabSheet5.Padding = New System.Windows.Forms.Padding(3)
        Me.TabSheet5.Size = New System.Drawing.Size(350, 135)
        Me.TabSheet5.TabIndex = 1
        Me.TabSheet5.Text = "Modified"
        Me.TabSheet5.UseVisualStyleBackColor = True
        '
        'MBD
        '
        Me.MBD.AutoSize = True
        Me.MBD.Location = New System.Drawing.Point(32, 28)
        Me.MBD.Name = "MBD"
        Me.MBD.Size = New System.Drawing.Size(88, 17)
        Me.MBD.TabIndex = 0
        Me.MBD.Text = "&Before Date:"
        Me.MBD.UseVisualStyleBackColor = True
        '
        'ModifiedBeforeDate
        '
        Me.ModifiedBeforeDate.Enabled = False
        Me.ModifiedBeforeDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.ModifiedBeforeDate.Location = New System.Drawing.Point(32, 45)
        Me.ModifiedBeforeDate.Name = "ModifiedBeforeDate"
        Me.ModifiedBeforeDate.Size = New System.Drawing.Size(130, 21)
        Me.ModifiedBeforeDate.TabIndex = 1
        '
        'MBT
        '
        Me.MBT.AutoSize = True
        Me.MBT.Location = New System.Drawing.Point(177, 28)
        Me.MBT.Name = "MBT"
        Me.MBT.Size = New System.Drawing.Size(87, 17)
        Me.MBT.TabIndex = 2
        Me.MBT.Text = "Before Ti&me:"
        Me.MBT.UseVisualStyleBackColor = True
        '
        'ModifiedBeforeTime
        '
        Me.ModifiedBeforeTime.Enabled = False
        Me.ModifiedBeforeTime.Format = System.Windows.Forms.DateTimePickerFormat.Time
        Me.ModifiedBeforeTime.Location = New System.Drawing.Point(177, 45)
        Me.ModifiedBeforeTime.Name = "ModifiedBeforeTime"
        Me.ModifiedBeforeTime.ShowUpDown = True
        Me.ModifiedBeforeTime.Size = New System.Drawing.Size(105, 21)
        Me.ModifiedBeforeTime.TabIndex = 3
        '
        'MAD
        '
        Me.MAD.AutoSize = True
        Me.MAD.Location = New System.Drawing.Point(32, 86)
        Me.MAD.Name = "MAD"
        Me.MAD.Size = New System.Drawing.Size(81, 17)
        Me.MAD.TabIndex = 4
        Me.MAD.Text = "&After Date:"
        Me.MAD.UseVisualStyleBackColor = True
        '
        'ModifiedAfterDate
        '
        Me.ModifiedAfterDate.Enabled = False
        Me.ModifiedAfterDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.ModifiedAfterDate.Location = New System.Drawing.Point(32, 103)
        Me.ModifiedAfterDate.Name = "ModifiedAfterDate"
        Me.ModifiedAfterDate.Size = New System.Drawing.Size(130, 21)
        Me.ModifiedAfterDate.TabIndex = 5
        '
        'MAT
        '
        Me.MAT.AutoSize = True
        Me.MAT.Location = New System.Drawing.Point(177, 86)
        Me.MAT.Name = "MAT"
        Me.MAT.Size = New System.Drawing.Size(80, 17)
        Me.MAT.TabIndex = 6
        Me.MAT.Text = "After Tim&e:"
        Me.MAT.UseVisualStyleBackColor = True
        '
        'ModifiedAfterTime
        '
        Me.ModifiedAfterTime.Enabled = False
        Me.ModifiedAfterTime.Format = System.Windows.Forms.DateTimePickerFormat.Time
        Me.ModifiedAfterTime.Location = New System.Drawing.Point(177, 103)
        Me.ModifiedAfterTime.Name = "ModifiedAfterTime"
        Me.ModifiedAfterTime.ShowUpDown = True
        Me.ModifiedAfterTime.Size = New System.Drawing.Size(105, 21)
        Me.ModifiedAfterTime.TabIndex = 7
        '
        'TabSheet6
        '
        Me.TabSheet6.Controls.Add(Me.ABD)
        Me.TabSheet6.Controls.Add(Me.AccessedBeforeDate)
        Me.TabSheet6.Controls.Add(Me.ABT)
        Me.TabSheet6.Controls.Add(Me.AccessedBeforeTime)
        Me.TabSheet6.Controls.Add(Me.AAD)
        Me.TabSheet6.Controls.Add(Me.AccessedAfterDate)
        Me.TabSheet6.Controls.Add(Me.AAT)
        Me.TabSheet6.Controls.Add(Me.AccessedAfterTime)
        Me.TabSheet6.Location = New System.Drawing.Point(4, 22)
        Me.TabSheet6.Name = "TabSheet6"
        Me.TabSheet6.Padding = New System.Windows.Forms.Padding(3)
        Me.TabSheet6.Size = New System.Drawing.Size(350, 135)
        Me.TabSheet6.TabIndex = 2
        Me.TabSheet6.Text = "Accessed"
        Me.TabSheet6.UseVisualStyleBackColor = True
        '
        'ABD
        '
        Me.ABD.AutoSize = True
        Me.ABD.Location = New System.Drawing.Point(32, 28)
        Me.ABD.Name = "ABD"
        Me.ABD.Size = New System.Drawing.Size(88, 17)
        Me.ABD.TabIndex = 0
        Me.ABD.Text = "&Before Date:"
        Me.ABD.UseVisualStyleBackColor = True
        '
        'AccessedBeforeDate
        '
        Me.AccessedBeforeDate.Enabled = False
        Me.AccessedBeforeDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.AccessedBeforeDate.Location = New System.Drawing.Point(32, 45)
        Me.AccessedBeforeDate.Name = "AccessedBeforeDate"
        Me.AccessedBeforeDate.Size = New System.Drawing.Size(130, 21)
        Me.AccessedBeforeDate.TabIndex = 1
        '
        'ABT
        '
        Me.ABT.AutoSize = True
        Me.ABT.Location = New System.Drawing.Point(177, 28)
        Me.ABT.Name = "ABT"
        Me.ABT.Size = New System.Drawing.Size(87, 17)
        Me.ABT.TabIndex = 2
        Me.ABT.Text = "Before Ti&me:"
        Me.ABT.UseVisualStyleBackColor = True
        '
        'AccessedBeforeTime
        '
        Me.AccessedBeforeTime.Enabled = False
        Me.AccessedBeforeTime.Format = System.Windows.Forms.DateTimePickerFormat.Time
        Me.AccessedBeforeTime.Location = New System.Drawing.Point(177, 45)
        Me.AccessedBeforeTime.Name = "AccessedBeforeTime"
        Me.AccessedBeforeTime.ShowUpDown = True
        Me.AccessedBeforeTime.Size = New System.Drawing.Size(105, 21)
        Me.AccessedBeforeTime.TabIndex = 3
        '
        'AAD
        '
        Me.AAD.AutoSize = True
        Me.AAD.Location = New System.Drawing.Point(32, 86)
        Me.AAD.Name = "AAD"
        Me.AAD.Size = New System.Drawing.Size(81, 17)
        Me.AAD.TabIndex = 4
        Me.AAD.Text = "&After Date:"
        Me.AAD.UseVisualStyleBackColor = True
        '
        'AccessedAfterDate
        '
        Me.AccessedAfterDate.Enabled = False
        Me.AccessedAfterDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.AccessedAfterDate.Location = New System.Drawing.Point(32, 103)
        Me.AccessedAfterDate.Name = "AccessedAfterDate"
        Me.AccessedAfterDate.Size = New System.Drawing.Size(130, 21)
        Me.AccessedAfterDate.TabIndex = 5
        '
        'AAT
        '
        Me.AAT.AutoSize = True
        Me.AAT.Location = New System.Drawing.Point(177, 86)
        Me.AAT.Name = "AAT"
        Me.AAT.Size = New System.Drawing.Size(80, 17)
        Me.AAT.TabIndex = 6
        Me.AAT.Text = "After Tim&e:"
        Me.AAT.UseVisualStyleBackColor = True
        '
        'AccessedAfterTime
        '
        Me.AccessedAfterTime.Enabled = False
        Me.AccessedAfterTime.Format = System.Windows.Forms.DateTimePickerFormat.Time
        Me.AccessedAfterTime.Location = New System.Drawing.Point(177, 103)
        Me.AccessedAfterTime.Name = "AccessedAfterTime"
        Me.AccessedAfterTime.ShowUpDown = True
        Me.AccessedAfterTime.Size = New System.Drawing.Size(105, 21)
        Me.AccessedAfterTime.TabIndex = 7
        '
        'TabSheet2
        '
        Me.TabSheet2.Controls.Add(Me.FileSize)
        Me.TabSheet2.Controls.Add(Me.Attributes)
        Me.TabSheet2.Controls.Add(Me.AttrLegend)
        Me.TabSheet2.Location = New System.Drawing.Point(4, 22)
        Me.TabSheet2.Name = "TabSheet2"
        Me.TabSheet2.Padding = New System.Windows.Forms.Padding(3)
        Me.TabSheet2.Size = New System.Drawing.Size(400, 191)
        Me.TabSheet2.TabIndex = 2
        Me.TabSheet2.Text = "Size && Attributes"
        Me.TabSheet2.UseVisualStyleBackColor = True
        '
        'FileSize
        '
        Me.FileSize.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.FileSize.Controls.Add(Me.Label11)
        Me.FileSize.Controls.Add(Me.SizeMin)
        Me.FileSize.Controls.Add(Me.SizeMinUnit)
        Me.FileSize.Controls.Add(Me.Label10)
        Me.FileSize.Controls.Add(Me.SizeMax)
        Me.FileSize.Controls.Add(Me.SizeMaxUnit)
        Me.FileSize.Location = New System.Drawing.Point(14, 4)
        Me.FileSize.Name = "FileSize"
        Me.FileSize.Size = New System.Drawing.Size(372, 58)
        Me.FileSize.TabIndex = 0
        Me.FileSize.TabStop = False
        Me.FileSize.Text = "Size"
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Location = New System.Drawing.Point(8, 16)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(51, 13)
        Me.Label11.TabIndex = 0
        Me.Label11.Text = "At L&east:"
        '
        'SizeMin
        '
        Me.SizeMin.Location = New System.Drawing.Point(11, 29)
        Me.SizeMin.Maximum = New Decimal(New Integer() {32767, 0, 0, 0})
        Me.SizeMin.Name = "SizeMin"
        Me.SizeMin.Size = New System.Drawing.Size(87, 21)
        Me.SizeMin.TabIndex = 1
        Me.SizeMin.ThousandsSeparator = True
        '
        'SizeMinUnit
        '
        Me.SizeMinUnit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.SizeMinUnit.FormattingEnabled = True
        Me.SizeMinUnit.Items.AddRange(New Object() {"Bytes", "KB", "MB", "GB"})
        Me.SizeMinUnit.Location = New System.Drawing.Point(101, 29)
        Me.SizeMinUnit.Name = "SizeMinUnit"
        Me.SizeMinUnit.Size = New System.Drawing.Size(49, 21)
        Me.SizeMinUnit.TabIndex = 2
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Location = New System.Drawing.Point(174, 16)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(48, 13)
        Me.Label10.TabIndex = 3
        Me.Label10.Text = "At &Most:"
        '
        'SizeMax
        '
        Me.SizeMax.Location = New System.Drawing.Point(176, 29)
        Me.SizeMax.Maximum = New Decimal(New Integer() {32767, 0, 0, 0})
        Me.SizeMax.Name = "SizeMax"
        Me.SizeMax.Size = New System.Drawing.Size(87, 21)
        Me.SizeMax.TabIndex = 4
        Me.SizeMax.ThousandsSeparator = True
        '
        'SizeMaxUnit
        '
        Me.SizeMaxUnit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.SizeMaxUnit.FormattingEnabled = True
        Me.SizeMaxUnit.Items.AddRange(New Object() {"Bytes", "KB", "MB", "GB"})
        Me.SizeMaxUnit.Location = New System.Drawing.Point(269, 29)
        Me.SizeMaxUnit.Name = "SizeMaxUnit"
        Me.SizeMaxUnit.Size = New System.Drawing.Size(49, 21)
        Me.SizeMaxUnit.TabIndex = 5
        '
        'Attributes
        '
        Me.Attributes.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Attributes.Controls.Add(Me.ArchiveAttr)
        Me.Attributes.Controls.Add(Me.SystemAttr)
        Me.Attributes.Controls.Add(Me.CompressedAttr)
        Me.Attributes.Controls.Add(Me.ReparsePointAttr)
        Me.Attributes.Controls.Add(Me.ReadonlyAttr)
        Me.Attributes.Controls.Add(Me.HiddenAttr)
        Me.Attributes.Controls.Add(Me.EncryptedAttr)
        Me.Attributes.Controls.Add(Me.SparseFileAttr)
        Me.Attributes.Controls.Add(Me.DirectoryAttr)
        Me.Attributes.Controls.Add(Me.OfflineAttr)
        Me.Attributes.Controls.Add(Me.TemporaryAttr)
        Me.Attributes.Controls.Add(Me.DeviceAttr)
        Me.Attributes.Controls.Add(Me.NormalAttr)
        Me.Attributes.Controls.Add(Me.VirtualAttr)
        Me.Attributes.Controls.Add(Me.NotContentIndexedAttr)
        Me.Attributes.Location = New System.Drawing.Point(14, 66)
        Me.Attributes.Name = "Attributes"
        Me.Attributes.Size = New System.Drawing.Size(372, 101)
        Me.Attributes.TabIndex = 1
        Me.Attributes.TabStop = False
        Me.Attributes.Text = "Attributes"
        '
        'ArchiveAttr
        '
        Me.ArchiveAttr.AutoSize = True
        Me.ArchiveAttr.Checked = True
        Me.ArchiveAttr.CheckState = System.Windows.Forms.CheckState.Indeterminate
        Me.ArchiveAttr.Location = New System.Drawing.Point(10, 19)
        Me.ArchiveAttr.Name = "ArchiveAttr"
        Me.ArchiveAttr.Size = New System.Drawing.Size(62, 17)
        Me.ArchiveAttr.TabIndex = 0
        Me.ArchiveAttr.Text = "Archive"
        Me.ArchiveAttr.ThreeState = True
        Me.ArchiveAttr.UseVisualStyleBackColor = True
        '
        'SystemAttr
        '
        Me.SystemAttr.AutoSize = True
        Me.SystemAttr.Location = New System.Drawing.Point(99, 19)
        Me.SystemAttr.Name = "SystemAttr"
        Me.SystemAttr.Size = New System.Drawing.Size(61, 17)
        Me.SystemAttr.TabIndex = 1
        Me.SystemAttr.Text = "System"
        Me.SystemAttr.ThreeState = True
        Me.SystemAttr.UseVisualStyleBackColor = True
        '
        'CompressedAttr
        '
        Me.CompressedAttr.AutoSize = True
        Me.CompressedAttr.Checked = True
        Me.CompressedAttr.CheckState = System.Windows.Forms.CheckState.Indeterminate
        Me.CompressedAttr.Location = New System.Drawing.Point(188, 19)
        Me.CompressedAttr.Name = "CompressedAttr"
        Me.CompressedAttr.Size = New System.Drawing.Size(85, 17)
        Me.CompressedAttr.TabIndex = 2
        Me.CompressedAttr.Text = "Compressed"
        Me.CompressedAttr.ThreeState = True
        Me.CompressedAttr.UseVisualStyleBackColor = True
        '
        'ReparsePointAttr
        '
        Me.ReparsePointAttr.AutoSize = True
        Me.ReparsePointAttr.Checked = True
        Me.ReparsePointAttr.CheckState = System.Windows.Forms.CheckState.Indeterminate
        Me.ReparsePointAttr.Location = New System.Drawing.Point(276, 19)
        Me.ReparsePointAttr.Name = "ReparsePointAttr"
        Me.ReparsePointAttr.Size = New System.Drawing.Size(93, 17)
        Me.ReparsePointAttr.TabIndex = 3
        Me.ReparsePointAttr.Text = "Reparse Point"
        Me.ReparsePointAttr.ThreeState = True
        Me.ReparsePointAttr.UseVisualStyleBackColor = True
        '
        'ReadonlyAttr
        '
        Me.ReadonlyAttr.AutoSize = True
        Me.ReadonlyAttr.Checked = True
        Me.ReadonlyAttr.CheckState = System.Windows.Forms.CheckState.Indeterminate
        Me.ReadonlyAttr.Location = New System.Drawing.Point(10, 39)
        Me.ReadonlyAttr.Name = "ReadonlyAttr"
        Me.ReadonlyAttr.Size = New System.Drawing.Size(71, 17)
        Me.ReadonlyAttr.TabIndex = 4
        Me.ReadonlyAttr.Text = "Readonly"
        Me.ReadonlyAttr.ThreeState = True
        Me.ReadonlyAttr.UseVisualStyleBackColor = True
        '
        'HiddenAttr
        '
        Me.HiddenAttr.AutoSize = True
        Me.HiddenAttr.Location = New System.Drawing.Point(99, 39)
        Me.HiddenAttr.Name = "HiddenAttr"
        Me.HiddenAttr.Size = New System.Drawing.Size(59, 17)
        Me.HiddenAttr.TabIndex = 5
        Me.HiddenAttr.Text = "Hidden"
        Me.HiddenAttr.ThreeState = True
        Me.HiddenAttr.UseVisualStyleBackColor = True
        '
        'EncryptedAttr
        '
        Me.EncryptedAttr.AutoSize = True
        Me.EncryptedAttr.Checked = True
        Me.EncryptedAttr.CheckState = System.Windows.Forms.CheckState.Indeterminate
        Me.EncryptedAttr.Location = New System.Drawing.Point(188, 39)
        Me.EncryptedAttr.Name = "EncryptedAttr"
        Me.EncryptedAttr.Size = New System.Drawing.Size(75, 17)
        Me.EncryptedAttr.TabIndex = 6
        Me.EncryptedAttr.Text = "Encrypted"
        Me.EncryptedAttr.ThreeState = True
        Me.EncryptedAttr.UseVisualStyleBackColor = True
        '
        'SparseFileAttr
        '
        Me.SparseFileAttr.AutoSize = True
        Me.SparseFileAttr.Checked = True
        Me.SparseFileAttr.CheckState = System.Windows.Forms.CheckState.Indeterminate
        Me.SparseFileAttr.Location = New System.Drawing.Point(276, 39)
        Me.SparseFileAttr.Name = "SparseFileAttr"
        Me.SparseFileAttr.Size = New System.Drawing.Size(78, 17)
        Me.SparseFileAttr.TabIndex = 7
        Me.SparseFileAttr.Text = "Sparse File"
        Me.SparseFileAttr.ThreeState = True
        Me.SparseFileAttr.UseVisualStyleBackColor = True
        '
        'DirectoryAttr
        '
        Me.DirectoryAttr.AutoSize = True
        Me.DirectoryAttr.Location = New System.Drawing.Point(10, 57)
        Me.DirectoryAttr.Name = "DirectoryAttr"
        Me.DirectoryAttr.Size = New System.Drawing.Size(70, 17)
        Me.DirectoryAttr.TabIndex = 8
        Me.DirectoryAttr.Text = "Directory"
        Me.DirectoryAttr.ThreeState = True
        Me.DirectoryAttr.UseVisualStyleBackColor = True
        '
        'OfflineAttr
        '
        Me.OfflineAttr.AutoSize = True
        Me.OfflineAttr.Checked = True
        Me.OfflineAttr.CheckState = System.Windows.Forms.CheckState.Indeterminate
        Me.OfflineAttr.Location = New System.Drawing.Point(99, 57)
        Me.OfflineAttr.Name = "OfflineAttr"
        Me.OfflineAttr.Size = New System.Drawing.Size(58, 17)
        Me.OfflineAttr.TabIndex = 9
        Me.OfflineAttr.Text = "Offline"
        Me.OfflineAttr.ThreeState = True
        Me.OfflineAttr.UseVisualStyleBackColor = True
        '
        'TemporaryAttr
        '
        Me.TemporaryAttr.AutoSize = True
        Me.TemporaryAttr.Checked = True
        Me.TemporaryAttr.CheckState = System.Windows.Forms.CheckState.Indeterminate
        Me.TemporaryAttr.Location = New System.Drawing.Point(188, 57)
        Me.TemporaryAttr.Name = "TemporaryAttr"
        Me.TemporaryAttr.Size = New System.Drawing.Size(78, 17)
        Me.TemporaryAttr.TabIndex = 10
        Me.TemporaryAttr.Text = "Temporary"
        Me.TemporaryAttr.ThreeState = True
        Me.TemporaryAttr.UseVisualStyleBackColor = True
        '
        'DeviceAttr
        '
        Me.DeviceAttr.AutoSize = True
        Me.DeviceAttr.Checked = True
        Me.DeviceAttr.CheckState = System.Windows.Forms.CheckState.Indeterminate
        Me.DeviceAttr.Location = New System.Drawing.Point(276, 57)
        Me.DeviceAttr.Name = "DeviceAttr"
        Me.DeviceAttr.Size = New System.Drawing.Size(58, 17)
        Me.DeviceAttr.TabIndex = 11
        Me.DeviceAttr.Text = "Device"
        Me.DeviceAttr.ThreeState = True
        Me.DeviceAttr.UseVisualStyleBackColor = True
        '
        'NormalAttr
        '
        Me.NormalAttr.AutoSize = True
        Me.NormalAttr.Checked = True
        Me.NormalAttr.CheckState = System.Windows.Forms.CheckState.Indeterminate
        Me.NormalAttr.Location = New System.Drawing.Point(10, 76)
        Me.NormalAttr.Name = "NormalAttr"
        Me.NormalAttr.Size = New System.Drawing.Size(59, 17)
        Me.NormalAttr.TabIndex = 12
        Me.NormalAttr.Text = "Normal"
        Me.NormalAttr.ThreeState = True
        Me.NormalAttr.UseVisualStyleBackColor = True
        '
        'VirtualAttr
        '
        Me.VirtualAttr.AutoSize = True
        Me.VirtualAttr.Checked = True
        Me.VirtualAttr.CheckState = System.Windows.Forms.CheckState.Indeterminate
        Me.VirtualAttr.Location = New System.Drawing.Point(99, 76)
        Me.VirtualAttr.Name = "VirtualAttr"
        Me.VirtualAttr.Size = New System.Drawing.Size(56, 17)
        Me.VirtualAttr.TabIndex = 13
        Me.VirtualAttr.Text = "Virtual"
        Me.VirtualAttr.ThreeState = True
        Me.VirtualAttr.UseVisualStyleBackColor = True
        '
        'NotContentIndexedAttr
        '
        Me.NotContentIndexedAttr.AutoSize = True
        Me.NotContentIndexedAttr.Checked = True
        Me.NotContentIndexedAttr.CheckState = System.Windows.Forms.CheckState.Indeterminate
        Me.NotContentIndexedAttr.Location = New System.Drawing.Point(188, 76)
        Me.NotContentIndexedAttr.Name = "NotContentIndexedAttr"
        Me.NotContentIndexedAttr.Size = New System.Drawing.Size(128, 17)
        Me.NotContentIndexedAttr.TabIndex = 14
        Me.NotContentIndexedAttr.Text = "Not Content Indexed"
        Me.NotContentIndexedAttr.ThreeState = True
        Me.NotContentIndexedAttr.UseVisualStyleBackColor = True
        '
        'AttrLegend
        '
        Me.AttrLegend.AutoSize = True
        Me.AttrLegend.ForeColor = System.Drawing.SystemColors.GrayText
        Me.AttrLegend.Location = New System.Drawing.Point(14, 171)
        Me.AttrLegend.Name = "AttrLegend"
        Me.AttrLegend.Size = New System.Drawing.Size(330, 13)
        Me.AttrLegend.TabIndex = 2
        Me.AttrLegend.Text = "Checked = must be set,  unchecked = must not be set,  filled = ignored"
        Me.AttrLegend.UseMnemonic = False
        '
        'TabSheet7
        '
        Me.TabSheet7.Controls.Add(Me.Label4)
        Me.TabSheet7.Controls.Add(Me.Filters)
        Me.TabSheet7.Controls.Add(Me.Label6)
        Me.TabSheet7.Controls.Add(Me.Label5)
        Me.TabSheet7.Location = New System.Drawing.Point(4, 22)
        Me.TabSheet7.Name = "TabSheet7"
        Me.TabSheet7.Padding = New System.Windows.Forms.Padding(3)
        Me.TabSheet7.Size = New System.Drawing.Size(400, 191)
        Me.TabSheet7.TabIndex = 3
        Me.TabSheet7.Text = "Filters"
        Me.TabSheet7.UseVisualStyleBackColor = True
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(5, 8)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(196, 13)
        Me.Label4.TabIndex = 0
        Me.Label4.Text = "&Enter each file mask on a separate line, for example:  *.tmp   *\obj\*"
        '
        'Filters
        '
        Me.Filters.AcceptsReturn = True
        Me.Filters.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Filters.Location = New System.Drawing.Point(8, 24)
        Me.Filters.Multiline = True
        Me.Filters.Name = "Filters"
        Me.Filters.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.Filters.Size = New System.Drawing.Size(384, 123)
        Me.Filters.TabIndex = 1
        Me.Filters.WordWrap = False
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(5, 152)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(302, 13)
        Me.Label6.TabIndex = 2
        Me.Label6.Text = "As default, all file masks will be considered as exclusion filter. "
        Me.Label6.UseMnemonic = False
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(5, 168)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(388, 13)
        Me.Label5.TabIndex = 3
        Me.Label5.Text = "Insert a greater than sign (>) in front of a file mask to mark it as inclusion fi" &
    "lter."
        Me.Label5.UseMnemonic = False
        '
        'FindButton
        '
        Me.FindButton.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.FindButton.Location = New System.Drawing.Point(425, 28)
        Me.FindButton.Name = "FindButton"
        Me.FindButton.Size = New System.Drawing.Size(104, 25)
        Me.FindButton.TabIndex = 0
        Me.FindButton.Text = "&Find"
        Me.FindButton.UseVisualStyleBackColor = True
        '
        'StopButton
        '
        Me.StopButton.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.StopButton.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.StopButton.Enabled = False
        Me.StopButton.Location = New System.Drawing.Point(425, 59)
        Me.StopButton.Name = "StopButton"
        Me.StopButton.Size = New System.Drawing.Size(104, 25)
        Me.StopButton.TabIndex = 1
        Me.StopButton.Text = "&Stop"
        Me.StopButton.UseVisualStyleBackColor = True
        '
        'Threaded
        '
        Me.Threaded.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Threaded.AutoSize = True
        Me.Threaded.Checked = True
        Me.Threaded.CheckState = System.Windows.Forms.CheckState.Checked
        Me.Threaded.Location = New System.Drawing.Point(425, 95)
        Me.Threaded.Name = "Threaded"
        Me.Threaded.Size = New System.Drawing.Size(108, 17)
        Me.Threaded.TabIndex = 3
        Me.Threaded.Text = "&Threaded Search"
        Me.Threaded.UseVisualStyleBackColor = True
        '
        'ProgressImagePanel
        '
        Me.ProgressImagePanel.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ProgressImagePanel.BackColor = System.Drawing.Color.White
        Me.ProgressImagePanel.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.ProgressImagePanel.Controls.Add(Me.ProgressImage)
        Me.ProgressImagePanel.Location = New System.Drawing.Point(425, 121)
        Me.ProgressImagePanel.Name = "ProgressImagePanel"
        Me.ProgressImagePanel.Size = New System.Drawing.Size(104, 104)
        Me.ProgressImagePanel.TabIndex = 6
        Me.ProgressImagePanel.Visible = False
        '
        'ProgressImage
        '
        Me.ProgressImage.Dock = System.Windows.Forms.DockStyle.Fill
        Me.ProgressImage.Location = New System.Drawing.Point(0, 0)
        Me.ProgressImage.Name = "ProgressImage"
        Me.ProgressImage.Size = New System.Drawing.Size(100, 100)
        Me.ProgressImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage
        Me.ProgressImage.TabIndex = 0
        Me.ProgressImage.TabStop = False
        '
        'FoundFiles
        '
        Me.FoundFiles.AllowColumnReorder = True
        Me.FoundFiles.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.FoundFiles.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.NameColumn, Me.LocationColumn, Me.SizeColumn, Me.ModifiedColumn})
        Me.FoundFiles.ContextMenuStrip = Me.PopupMenu
        Me.FoundFiles.FullRowSelect = True
        Me.FoundFiles.HideSelection = False
        Me.FoundFiles.Location = New System.Drawing.Point(8, 232)
        Me.FoundFiles.MultiSelect = False
        Me.FoundFiles.Name = "FoundFiles"
        Me.FoundFiles.Size = New System.Drawing.Size(524, 209)
        Me.FoundFiles.SmallImageList = Me.FileIcons
        Me.FoundFiles.TabIndex = 4
        Me.FoundFiles.UseCompatibleStateImageBehavior = False
        Me.FoundFiles.View = System.Windows.Forms.View.Details
        '
        'NameColumn
        '
        Me.NameColumn.Text = "Name"
        Me.NameColumn.Width = 130
        '
        'LocationColumn
        '
        Me.LocationColumn.Text = "Location"
        Me.LocationColumn.Width = 200
        '
        'SizeColumn
        '
        Me.SizeColumn.Text = "Size"
        Me.SizeColumn.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.SizeColumn.Width = 70
        '
        'ModifiedColumn
        '
        Me.ModifiedColumn.Text = "Modified"
        Me.ModifiedColumn.Width = 120
        '
        'PopupMenu
        '
        Me.PopupMenu.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.OpenFileItem, Me.OpenFileLocationItem, Me.PopupSeparator, Me.ExportCsvItem, Me.CopyListItem})
        Me.PopupMenu.Name = "PopupMenu"
        Me.PopupMenu.Size = New System.Drawing.Size(197, 98)
        '
        'OpenFileItem
        '
        Me.OpenFileItem.Name = "OpenFileItem"
        Me.OpenFileItem.Size = New System.Drawing.Size(196, 22)
        Me.OpenFileItem.Text = "Open"
        '
        'OpenFileLocationItem
        '
        Me.OpenFileLocationItem.Name = "OpenFileLocationItem"
        Me.OpenFileLocationItem.Size = New System.Drawing.Size(196, 22)
        Me.OpenFileLocationItem.Text = "Open File Location"
        '
        'PopupSeparator
        '
        Me.PopupSeparator.Name = "PopupSeparator"
        Me.PopupSeparator.Size = New System.Drawing.Size(193, 6)
        '
        'ExportCsvItem
        '
        Me.ExportCsvItem.Name = "ExportCsvItem"
        Me.ExportCsvItem.Size = New System.Drawing.Size(196, 22)
        Me.ExportCsvItem.Text = "Export List to CSV..."
        '
        'CopyListItem
        '
        Me.CopyListItem.Name = "CopyListItem"
        Me.CopyListItem.Size = New System.Drawing.Size(196, 22)
        Me.CopyListItem.Text = "Copy List to Clipboard"
        '
        'StatusBar
        '
        Me.StatusBar.Location = New System.Drawing.Point(0, 443)
        Me.StatusBar.Name = "StatusBar"
        Me.StatusBar.Size = New System.Drawing.Size(538, 19)
        Me.StatusBar.TabIndex = 7
        '
        'FindFile
        '
        Me.FindFile.SynchronizingObject = Me
        '
        'ProgressImageTimer
        '
        '
        'ProgressImages
        '
        Me.ProgressImages.ImageStream = CType(resources.GetObject("ProgressImages.ImageStream"), System.Windows.Forms.ImageListStreamer)
        Me.ProgressImages.TransparentColor = System.Drawing.Color.Transparent
        Me.ProgressImages.Images.SetKeyName(0, "Progress00.png")
        Me.ProgressImages.Images.SetKeyName(1, "Progress01.png")
        Me.ProgressImages.Images.SetKeyName(2, "Progress02.png")
        Me.ProgressImages.Images.SetKeyName(3, "Progress03.png")
        Me.ProgressImages.Images.SetKeyName(4, "Progress04.png")
        Me.ProgressImages.Images.SetKeyName(5, "Progress05.png")
        Me.ProgressImages.Images.SetKeyName(6, "Progress06.png")
        Me.ProgressImages.Images.SetKeyName(7, "Progress07.png")
        Me.ProgressImages.Images.SetKeyName(8, "Progress08.png")
        Me.ProgressImages.Images.SetKeyName(9, "Progress09.png")
        Me.ProgressImages.Images.SetKeyName(10, "Progress10.png")
        Me.ProgressImages.Images.SetKeyName(11, "Progress11.png")
        '
        'FileIcons
        '
        Me.FileIcons.ColorDepth = System.Windows.Forms.ColorDepth.Depth32Bit
        Me.FileIcons.ImageSize = New System.Drawing.Size(16, 16)
        Me.FileIcons.TransparentColor = System.Drawing.Color.Transparent
        '
        'FolderDialog
        '
        Me.FolderDialog.Description = "Select a folder to add to the search locations."
        Me.FolderDialog.ShowNewFolderButton = False
        '
        'ExportDialog
        '
        Me.ExportDialog.DefaultExt = "csv"
        Me.ExportDialog.Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*"
        Me.ExportDialog.Title = "Export List to CSV"
        '
        'MainForm
        '
        Me.AcceptButton = Me.FindButton
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.StopButton
        Me.ClientSize = New System.Drawing.Size(538, 462)
        Me.Controls.Add(Me.PageControl)
        Me.Controls.Add(Me.FindButton)
        Me.Controls.Add(Me.StopButton)
        Me.Controls.Add(Me.Threaded)
        Me.Controls.Add(Me.ProgressImagePanel)
        Me.Controls.Add(Me.FoundFiles)
        Me.Controls.Add(Me.StatusBar)
        Me.DoubleBuffered = True
        Me.KeyPreview = True
        Me.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.MinimumSize = New System.Drawing.Size(554, 400)
        Me.Name = "MainForm"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "FindFile"
        Me.PageControl.ResumeLayout(False)
        Me.TabSheet1.ResumeLayout(False)
        Me.TabSheet1.PerformLayout()
        Me.TabSheet3.ResumeLayout(False)
        Me.PageControl1.ResumeLayout(False)
        Me.TabSheet4.ResumeLayout(False)
        Me.TabSheet4.PerformLayout()
        Me.TabSheet5.ResumeLayout(False)
        Me.TabSheet5.PerformLayout()
        Me.TabSheet6.ResumeLayout(False)
        Me.TabSheet6.PerformLayout()
        Me.TabSheet2.ResumeLayout(False)
        Me.FileSize.ResumeLayout(False)
        Me.FileSize.PerformLayout()
        CType(Me.SizeMin, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SizeMax, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Attributes.ResumeLayout(False)
        Me.Attributes.PerformLayout()
        Me.TabSheet7.ResumeLayout(False)
        Me.TabSheet7.PerformLayout()
        Me.ProgressImagePanel.ResumeLayout(False)
        CType(Me.ProgressImage, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PopupMenu.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents PageControl As System.Windows.Forms.TabControl
    Friend WithEvents TabSheet1 As System.Windows.Forms.TabPage
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents FileNameEdit As System.Windows.Forms.TextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents LocationEdit As System.Windows.Forms.TextBox
    Friend WithEvents BrowseButton As System.Windows.Forms.Button
    Friend WithEvents Subfolders As System.Windows.Forms.CheckBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents PhraseEdit As System.Windows.Forms.TextBox
    Friend WithEvents Negate As System.Windows.Forms.CheckBox
    Friend WithEvents WholeWord As System.Windows.Forms.CheckBox
    Friend WithEvents CaseSensitive As System.Windows.Forms.CheckBox
    Friend WithEvents TabSheet3 As System.Windows.Forms.TabPage
    Friend WithEvents PageControl1 As System.Windows.Forms.TabControl
    Friend WithEvents TabSheet4 As System.Windows.Forms.TabPage
    Friend WithEvents CBD As System.Windows.Forms.CheckBox
    Friend WithEvents CreatedBeforeDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents CBT As System.Windows.Forms.CheckBox
    Friend WithEvents CreatedBeforeTime As System.Windows.Forms.DateTimePicker
    Friend WithEvents CAD As System.Windows.Forms.CheckBox
    Friend WithEvents CreatedAfterDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents CAT As System.Windows.Forms.CheckBox
    Friend WithEvents CreatedAfterTime As System.Windows.Forms.DateTimePicker
    Friend WithEvents TabSheet5 As System.Windows.Forms.TabPage
    Friend WithEvents MBD As System.Windows.Forms.CheckBox
    Friend WithEvents ModifiedBeforeDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents MBT As System.Windows.Forms.CheckBox
    Friend WithEvents ModifiedBeforeTime As System.Windows.Forms.DateTimePicker
    Friend WithEvents MAD As System.Windows.Forms.CheckBox
    Friend WithEvents ModifiedAfterDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents MAT As System.Windows.Forms.CheckBox
    Friend WithEvents ModifiedAfterTime As System.Windows.Forms.DateTimePicker
    Friend WithEvents TabSheet6 As System.Windows.Forms.TabPage
    Friend WithEvents ABD As System.Windows.Forms.CheckBox
    Friend WithEvents AccessedBeforeDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents ABT As System.Windows.Forms.CheckBox
    Friend WithEvents AccessedBeforeTime As System.Windows.Forms.DateTimePicker
    Friend WithEvents AAD As System.Windows.Forms.CheckBox
    Friend WithEvents AccessedAfterDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents AAT As System.Windows.Forms.CheckBox
    Friend WithEvents AccessedAfterTime As System.Windows.Forms.DateTimePicker
    Friend WithEvents TabSheet2 As System.Windows.Forms.TabPage
    Friend WithEvents FileSize As System.Windows.Forms.GroupBox
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents SizeMin As System.Windows.Forms.NumericUpDown
    Friend WithEvents SizeMinUnit As System.Windows.Forms.ComboBox
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents SizeMax As System.Windows.Forms.NumericUpDown
    Friend WithEvents SizeMaxUnit As System.Windows.Forms.ComboBox
    Friend WithEvents Attributes As System.Windows.Forms.GroupBox
    Friend WithEvents ArchiveAttr As System.Windows.Forms.CheckBox
    Friend WithEvents SystemAttr As System.Windows.Forms.CheckBox
    Friend WithEvents CompressedAttr As System.Windows.Forms.CheckBox
    Friend WithEvents ReparsePointAttr As System.Windows.Forms.CheckBox
    Friend WithEvents ReadonlyAttr As System.Windows.Forms.CheckBox
    Friend WithEvents HiddenAttr As System.Windows.Forms.CheckBox
    Friend WithEvents EncryptedAttr As System.Windows.Forms.CheckBox
    Friend WithEvents SparseFileAttr As System.Windows.Forms.CheckBox
    Friend WithEvents DirectoryAttr As System.Windows.Forms.CheckBox
    Friend WithEvents OfflineAttr As System.Windows.Forms.CheckBox
    Friend WithEvents TemporaryAttr As System.Windows.Forms.CheckBox
    Friend WithEvents DeviceAttr As System.Windows.Forms.CheckBox
    Friend WithEvents NormalAttr As System.Windows.Forms.CheckBox
    Friend WithEvents VirtualAttr As System.Windows.Forms.CheckBox
    Friend WithEvents NotContentIndexedAttr As System.Windows.Forms.CheckBox
    Friend WithEvents AttrLegend As System.Windows.Forms.Label
    Friend WithEvents TabSheet7 As System.Windows.Forms.TabPage
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Filters As System.Windows.Forms.TextBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents FindButton As System.Windows.Forms.Button
    Friend WithEvents StopButton As System.Windows.Forms.Button
    Friend WithEvents Threaded As System.Windows.Forms.CheckBox
    Friend WithEvents ProgressImagePanel As System.Windows.Forms.Panel
    Friend WithEvents ProgressImage As System.Windows.Forms.PictureBox
    Friend WithEvents FoundFiles As System.Windows.Forms.ListView
    Friend WithEvents NameColumn As System.Windows.Forms.ColumnHeader
    Friend WithEvents LocationColumn As System.Windows.Forms.ColumnHeader
    Friend WithEvents SizeColumn As System.Windows.Forms.ColumnHeader
    Friend WithEvents ModifiedColumn As System.Windows.Forms.ColumnHeader
    Friend WithEvents PopupMenu As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents OpenFileItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents OpenFileLocationItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents PopupSeparator As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents ExportCsvItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents CopyListItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents StatusBar As System.Windows.Forms.StatusBar
    Friend WithEvents FindFile As FindFileApp.FindFile
    Friend WithEvents ProgressImageTimer As System.Windows.Forms.Timer
    Friend WithEvents ProgressImages As System.Windows.Forms.ImageList
    Friend WithEvents FileIcons As System.Windows.Forms.ImageList
    Friend WithEvents FolderDialog As System.Windows.Forms.FolderBrowserDialog
    Friend WithEvents ExportDialog As System.Windows.Forms.SaveFileDialog
End Class
