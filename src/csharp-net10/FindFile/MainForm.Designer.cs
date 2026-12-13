namespace FindFileApp;

partial class MainForm
{
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    /// Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        this.components = new System.ComponentModel.Container();
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
        this.PageControl = new System.Windows.Forms.TabControl();
        this.TabSheet1 = new System.Windows.Forms.TabPage();
        this.Label1 = new System.Windows.Forms.Label();
        this.FileNameEdit = new System.Windows.Forms.TextBox();
        this.Label2 = new System.Windows.Forms.Label();
        this.LocationEdit = new System.Windows.Forms.TextBox();
        this.BrowseButton = new System.Windows.Forms.Button();
        this.Subfolders = new System.Windows.Forms.CheckBox();
        this.Label3 = new System.Windows.Forms.Label();
        this.PhraseEdit = new System.Windows.Forms.TextBox();
        this.Negate = new System.Windows.Forms.CheckBox();
        this.WholeWord = new System.Windows.Forms.CheckBox();
        this.CaseSensitive = new System.Windows.Forms.CheckBox();
        this.TabSheet3 = new System.Windows.Forms.TabPage();
        this.PageControl1 = new System.Windows.Forms.TabControl();
        this.TabSheet4 = new System.Windows.Forms.TabPage();
        this.CBD = new System.Windows.Forms.CheckBox();
        this.CreatedBeforeDate = new System.Windows.Forms.DateTimePicker();
        this.CBT = new System.Windows.Forms.CheckBox();
        this.CreatedBeforeTime = new System.Windows.Forms.DateTimePicker();
        this.CAD = new System.Windows.Forms.CheckBox();
        this.CreatedAfterDate = new System.Windows.Forms.DateTimePicker();
        this.CAT = new System.Windows.Forms.CheckBox();
        this.CreatedAfterTime = new System.Windows.Forms.DateTimePicker();
        this.TabSheet5 = new System.Windows.Forms.TabPage();
        this.MBD = new System.Windows.Forms.CheckBox();
        this.ModifiedBeforeDate = new System.Windows.Forms.DateTimePicker();
        this.MBT = new System.Windows.Forms.CheckBox();
        this.ModifiedBeforeTime = new System.Windows.Forms.DateTimePicker();
        this.MAD = new System.Windows.Forms.CheckBox();
        this.ModifiedAfterDate = new System.Windows.Forms.DateTimePicker();
        this.MAT = new System.Windows.Forms.CheckBox();
        this.ModifiedAfterTime = new System.Windows.Forms.DateTimePicker();
        this.TabSheet6 = new System.Windows.Forms.TabPage();
        this.ABD = new System.Windows.Forms.CheckBox();
        this.AccessedBeforeDate = new System.Windows.Forms.DateTimePicker();
        this.ABT = new System.Windows.Forms.CheckBox();
        this.AccessedBeforeTime = new System.Windows.Forms.DateTimePicker();
        this.AAD = new System.Windows.Forms.CheckBox();
        this.AccessedAfterDate = new System.Windows.Forms.DateTimePicker();
        this.AAT = new System.Windows.Forms.CheckBox();
        this.AccessedAfterTime = new System.Windows.Forms.DateTimePicker();
        this.TabSheet2 = new System.Windows.Forms.TabPage();
        this.FileSize = new System.Windows.Forms.GroupBox();
        this.Label11 = new System.Windows.Forms.Label();
        this.SizeMin = new System.Windows.Forms.NumericUpDown();
        this.SizeMinUnit = new System.Windows.Forms.ComboBox();
        this.Label10 = new System.Windows.Forms.Label();
        this.SizeMax = new System.Windows.Forms.NumericUpDown();
        this.SizeMaxUnit = new System.Windows.Forms.ComboBox();
        this.Attributes = new System.Windows.Forms.GroupBox();
        this.ArchiveAttr = new System.Windows.Forms.CheckBox();
        this.SystemAttr = new System.Windows.Forms.CheckBox();
        this.CompressedAttr = new System.Windows.Forms.CheckBox();
        this.ReparsePointAttr = new System.Windows.Forms.CheckBox();
        this.ReadonlyAttr = new System.Windows.Forms.CheckBox();
        this.HiddenAttr = new System.Windows.Forms.CheckBox();
        this.EncryptedAttr = new System.Windows.Forms.CheckBox();
        this.SparseFileAttr = new System.Windows.Forms.CheckBox();
        this.DirectoryAttr = new System.Windows.Forms.CheckBox();
        this.OfflineAttr = new System.Windows.Forms.CheckBox();
        this.TemporaryAttr = new System.Windows.Forms.CheckBox();
        this.DeviceAttr = new System.Windows.Forms.CheckBox();
        this.NormalAttr = new System.Windows.Forms.CheckBox();
        this.VirtualAttr = new System.Windows.Forms.CheckBox();
        this.NotContentIndexedAttr = new System.Windows.Forms.CheckBox();
        this.AttrLegend = new System.Windows.Forms.Label();
        this.TabSheet7 = new System.Windows.Forms.TabPage();
        this.Label4 = new System.Windows.Forms.Label();
        this.Filters = new System.Windows.Forms.TextBox();
        this.Label6 = new System.Windows.Forms.Label();
        this.Label5 = new System.Windows.Forms.Label();
        this.FindButton = new System.Windows.Forms.Button();
        this.StopButton = new System.Windows.Forms.Button();
        this.Threaded = new System.Windows.Forms.CheckBox();
        this.ProgressImagePanel = new System.Windows.Forms.Panel();
        this.ProgressImage = new System.Windows.Forms.PictureBox();
        this.FoundFiles = new System.Windows.Forms.ListView();
        this.NameColumn = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
        this.LocationColumn = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
        this.SizeColumn = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
        this.ModifiedColumn = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
        this.PopupMenu = new System.Windows.Forms.ContextMenuStrip(this.components);
        this.OpenFileItem = new System.Windows.Forms.ToolStripMenuItem();
        this.OpenFileLocationItem = new System.Windows.Forms.ToolStripMenuItem();
        this.PopupSeparator = new System.Windows.Forms.ToolStripSeparator();
        this.ExportCsvItem = new System.Windows.Forms.ToolStripMenuItem();
        this.CopyListItem = new System.Windows.Forms.ToolStripMenuItem();
        this.StatusBar = new FindFileApp.SimpleStatusBar();
        this.FindFile = new FindFileApp.FindFile(this.components);
        this.ProgressImageTimer = new System.Windows.Forms.Timer(this.components);
        this.ProgressImages = new System.Windows.Forms.ImageList(this.components);
        this.FileIcons = new System.Windows.Forms.ImageList(this.components);
        this.FolderDialog = new System.Windows.Forms.FolderBrowserDialog();
        this.ExportDialog = new System.Windows.Forms.SaveFileDialog();
        this.PageControl.SuspendLayout();
        this.TabSheet1.SuspendLayout();
        this.TabSheet3.SuspendLayout();
        this.PageControl1.SuspendLayout();
        this.TabSheet4.SuspendLayout();
        this.TabSheet5.SuspendLayout();
        this.TabSheet6.SuspendLayout();
        this.TabSheet2.SuspendLayout();
        this.FileSize.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.SizeMin)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.SizeMax)).BeginInit();
        this.Attributes.SuspendLayout();
        this.TabSheet7.SuspendLayout();
        this.ProgressImagePanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.ProgressImage)).BeginInit();
        this.PopupMenu.SuspendLayout();
        this.SuspendLayout();
        //
        // PageControl
        //
        this.PageControl.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
        this.PageControl.Controls.Add(this.TabSheet1);
        this.PageControl.Controls.Add(this.TabSheet3);
        this.PageControl.Controls.Add(this.TabSheet2);
        this.PageControl.Controls.Add(this.TabSheet7);
        this.PageControl.Location = new System.Drawing.Point(8, 8);
        this.PageControl.Multiline = true;
        this.PageControl.Name = "PageControl";
        this.PageControl.SelectedIndex = 0;
        this.PageControl.Size = new System.Drawing.Size(408, 217);
        this.PageControl.TabIndex = 2;
        this.PageControl.TabStop = false;
        //
        // TabSheet1
        //
        this.TabSheet1.Controls.Add(this.Label1);
        this.TabSheet1.Controls.Add(this.FileNameEdit);
        this.TabSheet1.Controls.Add(this.Label2);
        this.TabSheet1.Controls.Add(this.LocationEdit);
        this.TabSheet1.Controls.Add(this.BrowseButton);
        this.TabSheet1.Controls.Add(this.Subfolders);
        this.TabSheet1.Controls.Add(this.Label3);
        this.TabSheet1.Controls.Add(this.PhraseEdit);
        this.TabSheet1.Controls.Add(this.Negate);
        this.TabSheet1.Controls.Add(this.WholeWord);
        this.TabSheet1.Controls.Add(this.CaseSensitive);
        this.TabSheet1.Location = new System.Drawing.Point(4, 22);
        this.TabSheet1.Name = "TabSheet1";
        this.TabSheet1.Padding = new System.Windows.Forms.Padding(3);
        this.TabSheet1.Size = new System.Drawing.Size(400, 191);
        this.TabSheet1.TabIndex = 0;
        this.TabSheet1.Text = "Name && Location";
        this.TabSheet1.UseVisualStyleBackColor = true;
        //
        // Label1
        //
        this.Label1.AutoSize = true;
        this.Label1.Location = new System.Drawing.Point(10, 6);
        this.Label1.Name = "Label1";
        this.Label1.Size = new System.Drawing.Size(257, 13);
        this.Label1.TabIndex = 0;
        this.Label1.Text = "File &Name (Separate multiple names with semicolon):";
        //
        // FileNameEdit
        //
        this.FileNameEdit.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
        this.FileNameEdit.Location = new System.Drawing.Point(13, 22);
        this.FileNameEdit.Name = "FileNameEdit";
        this.FileNameEdit.Size = new System.Drawing.Size(373, 21);
        this.FileNameEdit.TabIndex = 1;
        this.FileNameEdit.Text = "*.txt";
        //
        // Label2
        //
        this.Label2.AutoSize = true;
        this.Label2.Location = new System.Drawing.Point(10, 63);
        this.Label2.Name = "Label2";
        this.Label2.Size = new System.Drawing.Size(270, 13);
        this.Label2.TabIndex = 2;
        this.Label2.Text = "&Location (Separate multiple directories with semicolon):";
        //
        // LocationEdit
        //
        this.LocationEdit.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
        this.LocationEdit.Location = new System.Drawing.Point(13, 79);
        this.LocationEdit.Name = "LocationEdit";
        this.LocationEdit.Size = new System.Drawing.Size(339, 21);
        this.LocationEdit.TabIndex = 3;
        this.LocationEdit.Text = "C:\\";
        //
        // BrowseButton
        //
        this.BrowseButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
        this.BrowseButton.Location = new System.Drawing.Point(356, 78);
        this.BrowseButton.Name = "BrowseButton";
        this.BrowseButton.Size = new System.Drawing.Size(30, 23);
        this.BrowseButton.TabIndex = 4;
        this.BrowseButton.Text = "...";
        this.BrowseButton.UseVisualStyleBackColor = true;
        this.BrowseButton.Click += new System.EventHandler(this.BrowseButton_Click);
        //
        // Subfolders
        //
        this.Subfolders.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
        this.Subfolders.AutoSize = true;
        this.Subfolders.Checked = true;
        this.Subfolders.CheckState = System.Windows.Forms.CheckState.Checked;
        this.Subfolders.Location = new System.Drawing.Point(270, 105);
        this.Subfolders.Name = "Subfolders";
        this.Subfolders.Size = new System.Drawing.Size(114, 17);
        this.Subfolders.TabIndex = 5;
        this.Subfolders.Text = "Include s&ubfolders";
        this.Subfolders.UseVisualStyleBackColor = true;
        //
        // Label3
        //
        this.Label3.AutoSize = true;
        this.Label3.Location = new System.Drawing.Point(10, 121);
        this.Label3.Name = "Label3";
        this.Label3.Size = new System.Drawing.Size(50, 13);
        this.Label3.TabIndex = 6;
        this.Label3.Text = "&Content:";
        //
        // PhraseEdit
        //
        this.PhraseEdit.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
        this.PhraseEdit.Location = new System.Drawing.Point(13, 137);
        this.PhraseEdit.Name = "PhraseEdit";
        this.PhraseEdit.Size = new System.Drawing.Size(373, 21);
        this.PhraseEdit.TabIndex = 7;
        //
        // Negate
        //
        this.Negate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
        this.Negate.AutoSize = true;
        this.Negate.Location = new System.Drawing.Point(116, 162);
        this.Negate.Name = "Negate";
        this.Negate.Size = new System.Drawing.Size(69, 17);
        this.Negate.TabIndex = 8;
        this.Negate.Text = "E&xcluded";
        this.Negate.UseVisualStyleBackColor = true;
        //
        // WholeWord
        //
        this.WholeWord.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
        this.WholeWord.AutoSize = true;
        this.WholeWord.Location = new System.Drawing.Point(195, 162);
        this.WholeWord.Name = "WholeWord";
        this.WholeWord.Size = new System.Drawing.Size(85, 17);
        this.WholeWord.TabIndex = 9;
        this.WholeWord.Text = "&Whole Word";
        this.WholeWord.UseVisualStyleBackColor = true;
        //
        // CaseSensitive
        //
        this.CaseSensitive.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
        this.CaseSensitive.AutoSize = true;
        this.CaseSensitive.Location = new System.Drawing.Point(288, 162);
        this.CaseSensitive.Name = "CaseSensitive";
        this.CaseSensitive.Size = new System.Drawing.Size(96, 17);
        this.CaseSensitive.TabIndex = 10;
        this.CaseSensitive.Text = "Case Sens&itive";
        this.CaseSensitive.UseVisualStyleBackColor = true;
        //
        // TabSheet3
        //
        this.TabSheet3.Controls.Add(this.PageControl1);
        this.TabSheet3.Location = new System.Drawing.Point(4, 22);
        this.TabSheet3.Name = "TabSheet3";
        this.TabSheet3.Padding = new System.Windows.Forms.Padding(3);
        this.TabSheet3.Size = new System.Drawing.Size(400, 191);
        this.TabSheet3.TabIndex = 1;
        this.TabSheet3.Text = "Date && Time";
        this.TabSheet3.UseVisualStyleBackColor = true;
        //
        // PageControl1
        //
        this.PageControl1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
        this.PageControl1.Controls.Add(this.TabSheet4);
        this.PageControl1.Controls.Add(this.TabSheet5);
        this.PageControl1.Controls.Add(this.TabSheet6);
        this.PageControl1.Location = new System.Drawing.Point(19, 15);
        this.PageControl1.Multiline = true;
        this.PageControl1.Name = "PageControl1";
        this.PageControl1.SelectedIndex = 0;
        this.PageControl1.Size = new System.Drawing.Size(358, 161);
        this.PageControl1.TabIndex = 0;
        //
        // TabSheet4
        //
        this.TabSheet4.Controls.Add(this.CBD);
        this.TabSheet4.Controls.Add(this.CreatedBeforeDate);
        this.TabSheet4.Controls.Add(this.CBT);
        this.TabSheet4.Controls.Add(this.CreatedBeforeTime);
        this.TabSheet4.Controls.Add(this.CAD);
        this.TabSheet4.Controls.Add(this.CreatedAfterDate);
        this.TabSheet4.Controls.Add(this.CAT);
        this.TabSheet4.Controls.Add(this.CreatedAfterTime);
        this.TabSheet4.Location = new System.Drawing.Point(4, 22);
        this.TabSheet4.Name = "TabSheet4";
        this.TabSheet4.Padding = new System.Windows.Forms.Padding(3);
        this.TabSheet4.Size = new System.Drawing.Size(350, 135);
        this.TabSheet4.TabIndex = 0;
        this.TabSheet4.Text = "Created";
        this.TabSheet4.UseVisualStyleBackColor = true;
        //
        // CBD
        //
        this.CBD.AutoSize = true;
        this.CBD.Location = new System.Drawing.Point(32, 20);
        this.CBD.Name = "CBD";
        this.CBD.Size = new System.Drawing.Size(88, 17);
        this.CBD.TabIndex = 0;
        this.CBD.Text = "&Before Date:";
        this.CBD.UseVisualStyleBackColor = true;
        this.CBD.CheckedChanged += new System.EventHandler(this.CBD_CheckedChanged);
        //
        // CreatedBeforeDate
        //
        this.CreatedBeforeDate.Enabled = false;
        this.CreatedBeforeDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
        this.CreatedBeforeDate.Location = new System.Drawing.Point(32, 37);
        this.CreatedBeforeDate.Name = "CreatedBeforeDate";
        this.CreatedBeforeDate.Size = new System.Drawing.Size(130, 21);
        this.CreatedBeforeDate.TabIndex = 1;
        //
        // CBT
        //
        this.CBT.AutoSize = true;
        this.CBT.Location = new System.Drawing.Point(177, 20);
        this.CBT.Name = "CBT";
        this.CBT.Size = new System.Drawing.Size(87, 17);
        this.CBT.TabIndex = 2;
        this.CBT.Text = "Before Ti&me:";
        this.CBT.UseVisualStyleBackColor = true;
        this.CBT.CheckedChanged += new System.EventHandler(this.CBT_CheckedChanged);
        //
        // CreatedBeforeTime
        //
        this.CreatedBeforeTime.Enabled = false;
        this.CreatedBeforeTime.Format = System.Windows.Forms.DateTimePickerFormat.Time;
        this.CreatedBeforeTime.Location = new System.Drawing.Point(177, 37);
        this.CreatedBeforeTime.Name = "CreatedBeforeTime";
        this.CreatedBeforeTime.ShowUpDown = true;
        this.CreatedBeforeTime.Size = new System.Drawing.Size(105, 21);
        this.CreatedBeforeTime.TabIndex = 3;
        //
        // CAD
        //
        this.CAD.AutoSize = true;
        this.CAD.Location = new System.Drawing.Point(32, 78);
        this.CAD.Name = "CAD";
        this.CAD.Size = new System.Drawing.Size(81, 17);
        this.CAD.TabIndex = 4;
        this.CAD.Text = "&After Date:";
        this.CAD.UseVisualStyleBackColor = true;
        this.CAD.CheckedChanged += new System.EventHandler(this.CAD_CheckedChanged);
        //
        // CreatedAfterDate
        //
        this.CreatedAfterDate.Enabled = false;
        this.CreatedAfterDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
        this.CreatedAfterDate.Location = new System.Drawing.Point(32, 95);
        this.CreatedAfterDate.Name = "CreatedAfterDate";
        this.CreatedAfterDate.Size = new System.Drawing.Size(130, 21);
        this.CreatedAfterDate.TabIndex = 5;
        //
        // CAT
        //
        this.CAT.AutoSize = true;
        this.CAT.Location = new System.Drawing.Point(177, 78);
        this.CAT.Name = "CAT";
        this.CAT.Size = new System.Drawing.Size(80, 17);
        this.CAT.TabIndex = 6;
        this.CAT.Text = "After Tim&e:";
        this.CAT.UseVisualStyleBackColor = true;
        this.CAT.CheckedChanged += new System.EventHandler(this.CAT_CheckedChanged);
        //
        // CreatedAfterTime
        //
        this.CreatedAfterTime.Enabled = false;
        this.CreatedAfterTime.Format = System.Windows.Forms.DateTimePickerFormat.Time;
        this.CreatedAfterTime.Location = new System.Drawing.Point(177, 95);
        this.CreatedAfterTime.Name = "CreatedAfterTime";
        this.CreatedAfterTime.ShowUpDown = true;
        this.CreatedAfterTime.Size = new System.Drawing.Size(105, 21);
        this.CreatedAfterTime.TabIndex = 7;
        //
        // TabSheet5
        //
        this.TabSheet5.Controls.Add(this.MBD);
        this.TabSheet5.Controls.Add(this.ModifiedBeforeDate);
        this.TabSheet5.Controls.Add(this.MBT);
        this.TabSheet5.Controls.Add(this.ModifiedBeforeTime);
        this.TabSheet5.Controls.Add(this.MAD);
        this.TabSheet5.Controls.Add(this.ModifiedAfterDate);
        this.TabSheet5.Controls.Add(this.MAT);
        this.TabSheet5.Controls.Add(this.ModifiedAfterTime);
        this.TabSheet5.Location = new System.Drawing.Point(4, 22);
        this.TabSheet5.Name = "TabSheet5";
        this.TabSheet5.Padding = new System.Windows.Forms.Padding(3);
        this.TabSheet5.Size = new System.Drawing.Size(350, 135);
        this.TabSheet5.TabIndex = 1;
        this.TabSheet5.Text = "Modified";
        this.TabSheet5.UseVisualStyleBackColor = true;
        //
        // MBD
        //
        this.MBD.AutoSize = true;
        this.MBD.Location = new System.Drawing.Point(32, 28);
        this.MBD.Name = "MBD";
        this.MBD.Size = new System.Drawing.Size(88, 17);
        this.MBD.TabIndex = 0;
        this.MBD.Text = "&Before Date:";
        this.MBD.UseVisualStyleBackColor = true;
        this.MBD.CheckedChanged += new System.EventHandler(this.MBD_CheckedChanged);
        //
        // ModifiedBeforeDate
        //
        this.ModifiedBeforeDate.Enabled = false;
        this.ModifiedBeforeDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
        this.ModifiedBeforeDate.Location = new System.Drawing.Point(32, 45);
        this.ModifiedBeforeDate.Name = "ModifiedBeforeDate";
        this.ModifiedBeforeDate.Size = new System.Drawing.Size(130, 21);
        this.ModifiedBeforeDate.TabIndex = 1;
        //
        // MBT
        //
        this.MBT.AutoSize = true;
        this.MBT.Location = new System.Drawing.Point(177, 28);
        this.MBT.Name = "MBT";
        this.MBT.Size = new System.Drawing.Size(87, 17);
        this.MBT.TabIndex = 2;
        this.MBT.Text = "Before Ti&me:";
        this.MBT.UseVisualStyleBackColor = true;
        this.MBT.CheckedChanged += new System.EventHandler(this.MBT_CheckedChanged);
        //
        // ModifiedBeforeTime
        //
        this.ModifiedBeforeTime.Enabled = false;
        this.ModifiedBeforeTime.Format = System.Windows.Forms.DateTimePickerFormat.Time;
        this.ModifiedBeforeTime.Location = new System.Drawing.Point(177, 45);
        this.ModifiedBeforeTime.Name = "ModifiedBeforeTime";
        this.ModifiedBeforeTime.ShowUpDown = true;
        this.ModifiedBeforeTime.Size = new System.Drawing.Size(105, 21);
        this.ModifiedBeforeTime.TabIndex = 3;
        //
        // MAD
        //
        this.MAD.AutoSize = true;
        this.MAD.Location = new System.Drawing.Point(32, 86);
        this.MAD.Name = "MAD";
        this.MAD.Size = new System.Drawing.Size(81, 17);
        this.MAD.TabIndex = 4;
        this.MAD.Text = "&After Date:";
        this.MAD.UseVisualStyleBackColor = true;
        this.MAD.CheckedChanged += new System.EventHandler(this.MAD_CheckedChanged);
        //
        // ModifiedAfterDate
        //
        this.ModifiedAfterDate.Enabled = false;
        this.ModifiedAfterDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
        this.ModifiedAfterDate.Location = new System.Drawing.Point(32, 103);
        this.ModifiedAfterDate.Name = "ModifiedAfterDate";
        this.ModifiedAfterDate.Size = new System.Drawing.Size(130, 21);
        this.ModifiedAfterDate.TabIndex = 5;
        //
        // MAT
        //
        this.MAT.AutoSize = true;
        this.MAT.Location = new System.Drawing.Point(177, 86);
        this.MAT.Name = "MAT";
        this.MAT.Size = new System.Drawing.Size(80, 17);
        this.MAT.TabIndex = 6;
        this.MAT.Text = "After Tim&e:";
        this.MAT.UseVisualStyleBackColor = true;
        this.MAT.CheckedChanged += new System.EventHandler(this.MAT_CheckedChanged);
        //
        // ModifiedAfterTime
        //
        this.ModifiedAfterTime.Enabled = false;
        this.ModifiedAfterTime.Format = System.Windows.Forms.DateTimePickerFormat.Time;
        this.ModifiedAfterTime.Location = new System.Drawing.Point(177, 103);
        this.ModifiedAfterTime.Name = "ModifiedAfterTime";
        this.ModifiedAfterTime.ShowUpDown = true;
        this.ModifiedAfterTime.Size = new System.Drawing.Size(105, 21);
        this.ModifiedAfterTime.TabIndex = 7;
        //
        // TabSheet6
        //
        this.TabSheet6.Controls.Add(this.ABD);
        this.TabSheet6.Controls.Add(this.AccessedBeforeDate);
        this.TabSheet6.Controls.Add(this.ABT);
        this.TabSheet6.Controls.Add(this.AccessedBeforeTime);
        this.TabSheet6.Controls.Add(this.AAD);
        this.TabSheet6.Controls.Add(this.AccessedAfterDate);
        this.TabSheet6.Controls.Add(this.AAT);
        this.TabSheet6.Controls.Add(this.AccessedAfterTime);
        this.TabSheet6.Location = new System.Drawing.Point(4, 22);
        this.TabSheet6.Name = "TabSheet6";
        this.TabSheet6.Padding = new System.Windows.Forms.Padding(3);
        this.TabSheet6.Size = new System.Drawing.Size(350, 135);
        this.TabSheet6.TabIndex = 2;
        this.TabSheet6.Text = "Accessed";
        this.TabSheet6.UseVisualStyleBackColor = true;
        //
        // ABD
        //
        this.ABD.AutoSize = true;
        this.ABD.Location = new System.Drawing.Point(32, 28);
        this.ABD.Name = "ABD";
        this.ABD.Size = new System.Drawing.Size(88, 17);
        this.ABD.TabIndex = 0;
        this.ABD.Text = "&Before Date:";
        this.ABD.UseVisualStyleBackColor = true;
        this.ABD.CheckedChanged += new System.EventHandler(this.ABD_CheckedChanged);
        //
        // AccessedBeforeDate
        //
        this.AccessedBeforeDate.Enabled = false;
        this.AccessedBeforeDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
        this.AccessedBeforeDate.Location = new System.Drawing.Point(32, 45);
        this.AccessedBeforeDate.Name = "AccessedBeforeDate";
        this.AccessedBeforeDate.Size = new System.Drawing.Size(130, 21);
        this.AccessedBeforeDate.TabIndex = 1;
        //
        // ABT
        //
        this.ABT.AutoSize = true;
        this.ABT.Location = new System.Drawing.Point(177, 28);
        this.ABT.Name = "ABT";
        this.ABT.Size = new System.Drawing.Size(87, 17);
        this.ABT.TabIndex = 2;
        this.ABT.Text = "Before Ti&me:";
        this.ABT.UseVisualStyleBackColor = true;
        this.ABT.CheckedChanged += new System.EventHandler(this.ABT_CheckedChanged);
        //
        // AccessedBeforeTime
        //
        this.AccessedBeforeTime.Enabled = false;
        this.AccessedBeforeTime.Format = System.Windows.Forms.DateTimePickerFormat.Time;
        this.AccessedBeforeTime.Location = new System.Drawing.Point(177, 45);
        this.AccessedBeforeTime.Name = "AccessedBeforeTime";
        this.AccessedBeforeTime.ShowUpDown = true;
        this.AccessedBeforeTime.Size = new System.Drawing.Size(105, 21);
        this.AccessedBeforeTime.TabIndex = 3;
        //
        // AAD
        //
        this.AAD.AutoSize = true;
        this.AAD.Location = new System.Drawing.Point(32, 86);
        this.AAD.Name = "AAD";
        this.AAD.Size = new System.Drawing.Size(81, 17);
        this.AAD.TabIndex = 4;
        this.AAD.Text = "&After Date:";
        this.AAD.UseVisualStyleBackColor = true;
        this.AAD.CheckedChanged += new System.EventHandler(this.AAD_CheckedChanged);
        //
        // AccessedAfterDate
        //
        this.AccessedAfterDate.Enabled = false;
        this.AccessedAfterDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
        this.AccessedAfterDate.Location = new System.Drawing.Point(32, 103);
        this.AccessedAfterDate.Name = "AccessedAfterDate";
        this.AccessedAfterDate.Size = new System.Drawing.Size(130, 21);
        this.AccessedAfterDate.TabIndex = 5;
        //
        // AAT
        //
        this.AAT.AutoSize = true;
        this.AAT.Location = new System.Drawing.Point(177, 86);
        this.AAT.Name = "AAT";
        this.AAT.Size = new System.Drawing.Size(80, 17);
        this.AAT.TabIndex = 6;
        this.AAT.Text = "After Tim&e:";
        this.AAT.UseVisualStyleBackColor = true;
        this.AAT.CheckedChanged += new System.EventHandler(this.AAT_CheckedChanged);
        //
        // AccessedAfterTime
        //
        this.AccessedAfterTime.Enabled = false;
        this.AccessedAfterTime.Format = System.Windows.Forms.DateTimePickerFormat.Time;
        this.AccessedAfterTime.Location = new System.Drawing.Point(177, 103);
        this.AccessedAfterTime.Name = "AccessedAfterTime";
        this.AccessedAfterTime.ShowUpDown = true;
        this.AccessedAfterTime.Size = new System.Drawing.Size(105, 21);
        this.AccessedAfterTime.TabIndex = 7;
        //
        // TabSheet2
        //
        this.TabSheet2.Controls.Add(this.FileSize);
        this.TabSheet2.Controls.Add(this.Attributes);
        this.TabSheet2.Controls.Add(this.AttrLegend);
        this.TabSheet2.Location = new System.Drawing.Point(4, 22);
        this.TabSheet2.Name = "TabSheet2";
        this.TabSheet2.Padding = new System.Windows.Forms.Padding(3);
        this.TabSheet2.Size = new System.Drawing.Size(400, 191);
        this.TabSheet2.TabIndex = 2;
        this.TabSheet2.Text = "Size && Attributes";
        this.TabSheet2.UseVisualStyleBackColor = true;
        //
        // FileSize
        //
        this.FileSize.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
        this.FileSize.Controls.Add(this.Label11);
        this.FileSize.Controls.Add(this.SizeMin);
        this.FileSize.Controls.Add(this.SizeMinUnit);
        this.FileSize.Controls.Add(this.Label10);
        this.FileSize.Controls.Add(this.SizeMax);
        this.FileSize.Controls.Add(this.SizeMaxUnit);
        this.FileSize.Location = new System.Drawing.Point(14, 4);
        this.FileSize.Name = "FileSize";
        this.FileSize.Size = new System.Drawing.Size(372, 58);
        this.FileSize.TabIndex = 0;
        this.FileSize.TabStop = false;
        this.FileSize.Text = "Size";
        //
        // Label11
        //
        this.Label11.AutoSize = true;
        this.Label11.Location = new System.Drawing.Point(8, 16);
        this.Label11.Name = "Label11";
        this.Label11.Size = new System.Drawing.Size(51, 13);
        this.Label11.TabIndex = 0;
        this.Label11.Text = "At L&east:";
        //
        // SizeMin
        //
        this.SizeMin.Location = new System.Drawing.Point(11, 29);
        this.SizeMin.Maximum = new decimal(new int[] {32767, 0, 0, 0});
        this.SizeMin.Name = "SizeMin";
        this.SizeMin.Size = new System.Drawing.Size(87, 21);
        this.SizeMin.TabIndex = 1;
        this.SizeMin.ThousandsSeparator = true;
        //
        // SizeMinUnit
        //
        this.SizeMinUnit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.SizeMinUnit.FormattingEnabled = true;
        this.SizeMinUnit.Items.AddRange(new object[] {"Bytes", "KB", "MB", "GB"});
        this.SizeMinUnit.Location = new System.Drawing.Point(101, 29);
        this.SizeMinUnit.Name = "SizeMinUnit";
        this.SizeMinUnit.Size = new System.Drawing.Size(49, 21);
        this.SizeMinUnit.TabIndex = 2;
        //
        // Label10
        //
        this.Label10.AutoSize = true;
        this.Label10.Location = new System.Drawing.Point(174, 16);
        this.Label10.Name = "Label10";
        this.Label10.Size = new System.Drawing.Size(48, 13);
        this.Label10.TabIndex = 3;
        this.Label10.Text = "At &Most:";
        //
        // SizeMax
        //
        this.SizeMax.Location = new System.Drawing.Point(176, 29);
        this.SizeMax.Maximum = new decimal(new int[] {32767, 0, 0, 0});
        this.SizeMax.Name = "SizeMax";
        this.SizeMax.Size = new System.Drawing.Size(87, 21);
        this.SizeMax.TabIndex = 4;
        this.SizeMax.ThousandsSeparator = true;
        //
        // SizeMaxUnit
        //
        this.SizeMaxUnit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.SizeMaxUnit.FormattingEnabled = true;
        this.SizeMaxUnit.Items.AddRange(new object[] {"Bytes", "KB", "MB", "GB"});
        this.SizeMaxUnit.Location = new System.Drawing.Point(269, 29);
        this.SizeMaxUnit.Name = "SizeMaxUnit";
        this.SizeMaxUnit.Size = new System.Drawing.Size(49, 21);
        this.SizeMaxUnit.TabIndex = 5;
        //
        // Attributes
        //
        this.Attributes.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
        this.Attributes.Controls.Add(this.ArchiveAttr);
        this.Attributes.Controls.Add(this.SystemAttr);
        this.Attributes.Controls.Add(this.CompressedAttr);
        this.Attributes.Controls.Add(this.ReparsePointAttr);
        this.Attributes.Controls.Add(this.ReadonlyAttr);
        this.Attributes.Controls.Add(this.HiddenAttr);
        this.Attributes.Controls.Add(this.EncryptedAttr);
        this.Attributes.Controls.Add(this.SparseFileAttr);
        this.Attributes.Controls.Add(this.DirectoryAttr);
        this.Attributes.Controls.Add(this.OfflineAttr);
        this.Attributes.Controls.Add(this.TemporaryAttr);
        this.Attributes.Controls.Add(this.DeviceAttr);
        this.Attributes.Controls.Add(this.NormalAttr);
        this.Attributes.Controls.Add(this.VirtualAttr);
        this.Attributes.Controls.Add(this.NotContentIndexedAttr);
        this.Attributes.Location = new System.Drawing.Point(14, 66);
        this.Attributes.Name = "Attributes";
        this.Attributes.Size = new System.Drawing.Size(372, 101);
        this.Attributes.TabIndex = 1;
        this.Attributes.TabStop = false;
        this.Attributes.Text = "Attributes";
        //
        // ArchiveAttr
        //
        this.ArchiveAttr.AutoSize = true;
        this.ArchiveAttr.Checked = true;
        this.ArchiveAttr.CheckState = System.Windows.Forms.CheckState.Indeterminate;
        this.ArchiveAttr.Location = new System.Drawing.Point(10, 19);
        this.ArchiveAttr.Name = "ArchiveAttr";
        this.ArchiveAttr.Size = new System.Drawing.Size(62, 17);
        this.ArchiveAttr.TabIndex = 0;
        this.ArchiveAttr.Text = "Archive";
        this.ArchiveAttr.ThreeState = true;
        this.ArchiveAttr.UseVisualStyleBackColor = true;
        //
        // SystemAttr
        //
        this.SystemAttr.AutoSize = true;
        this.SystemAttr.Location = new System.Drawing.Point(99, 19);
        this.SystemAttr.Name = "SystemAttr";
        this.SystemAttr.Size = new System.Drawing.Size(61, 17);
        this.SystemAttr.TabIndex = 1;
        this.SystemAttr.Text = "System";
        this.SystemAttr.ThreeState = true;
        this.SystemAttr.UseVisualStyleBackColor = true;
        //
        // CompressedAttr
        //
        this.CompressedAttr.AutoSize = true;
        this.CompressedAttr.Checked = true;
        this.CompressedAttr.CheckState = System.Windows.Forms.CheckState.Indeterminate;
        this.CompressedAttr.Location = new System.Drawing.Point(188, 19);
        this.CompressedAttr.Name = "CompressedAttr";
        this.CompressedAttr.Size = new System.Drawing.Size(85, 17);
        this.CompressedAttr.TabIndex = 2;
        this.CompressedAttr.Text = "Compressed";
        this.CompressedAttr.ThreeState = true;
        this.CompressedAttr.UseVisualStyleBackColor = true;
        //
        // ReparsePointAttr
        //
        this.ReparsePointAttr.AutoSize = true;
        this.ReparsePointAttr.Checked = true;
        this.ReparsePointAttr.CheckState = System.Windows.Forms.CheckState.Indeterminate;
        this.ReparsePointAttr.Location = new System.Drawing.Point(276, 19);
        this.ReparsePointAttr.Name = "ReparsePointAttr";
        this.ReparsePointAttr.Size = new System.Drawing.Size(93, 17);
        this.ReparsePointAttr.TabIndex = 3;
        this.ReparsePointAttr.Text = "Reparse Point";
        this.ReparsePointAttr.ThreeState = true;
        this.ReparsePointAttr.UseVisualStyleBackColor = true;
        //
        // ReadonlyAttr
        //
        this.ReadonlyAttr.AutoSize = true;
        this.ReadonlyAttr.Checked = true;
        this.ReadonlyAttr.CheckState = System.Windows.Forms.CheckState.Indeterminate;
        this.ReadonlyAttr.Location = new System.Drawing.Point(10, 39);
        this.ReadonlyAttr.Name = "ReadonlyAttr";
        this.ReadonlyAttr.Size = new System.Drawing.Size(71, 17);
        this.ReadonlyAttr.TabIndex = 4;
        this.ReadonlyAttr.Text = "Readonly";
        this.ReadonlyAttr.ThreeState = true;
        this.ReadonlyAttr.UseVisualStyleBackColor = true;
        //
        // HiddenAttr
        //
        this.HiddenAttr.AutoSize = true;
        this.HiddenAttr.Location = new System.Drawing.Point(99, 39);
        this.HiddenAttr.Name = "HiddenAttr";
        this.HiddenAttr.Size = new System.Drawing.Size(59, 17);
        this.HiddenAttr.TabIndex = 5;
        this.HiddenAttr.Text = "Hidden";
        this.HiddenAttr.ThreeState = true;
        this.HiddenAttr.UseVisualStyleBackColor = true;
        //
        // EncryptedAttr
        //
        this.EncryptedAttr.AutoSize = true;
        this.EncryptedAttr.Checked = true;
        this.EncryptedAttr.CheckState = System.Windows.Forms.CheckState.Indeterminate;
        this.EncryptedAttr.Location = new System.Drawing.Point(188, 39);
        this.EncryptedAttr.Name = "EncryptedAttr";
        this.EncryptedAttr.Size = new System.Drawing.Size(75, 17);
        this.EncryptedAttr.TabIndex = 6;
        this.EncryptedAttr.Text = "Encrypted";
        this.EncryptedAttr.ThreeState = true;
        this.EncryptedAttr.UseVisualStyleBackColor = true;
        //
        // SparseFileAttr
        //
        this.SparseFileAttr.AutoSize = true;
        this.SparseFileAttr.Checked = true;
        this.SparseFileAttr.CheckState = System.Windows.Forms.CheckState.Indeterminate;
        this.SparseFileAttr.Location = new System.Drawing.Point(276, 39);
        this.SparseFileAttr.Name = "SparseFileAttr";
        this.SparseFileAttr.Size = new System.Drawing.Size(78, 17);
        this.SparseFileAttr.TabIndex = 7;
        this.SparseFileAttr.Text = "Sparse File";
        this.SparseFileAttr.ThreeState = true;
        this.SparseFileAttr.UseVisualStyleBackColor = true;
        //
        // DirectoryAttr
        //
        this.DirectoryAttr.AutoSize = true;
        this.DirectoryAttr.Location = new System.Drawing.Point(10, 57);
        this.DirectoryAttr.Name = "DirectoryAttr";
        this.DirectoryAttr.Size = new System.Drawing.Size(70, 17);
        this.DirectoryAttr.TabIndex = 8;
        this.DirectoryAttr.Text = "Directory";
        this.DirectoryAttr.ThreeState = true;
        this.DirectoryAttr.UseVisualStyleBackColor = true;
        //
        // OfflineAttr
        //
        this.OfflineAttr.AutoSize = true;
        this.OfflineAttr.Checked = true;
        this.OfflineAttr.CheckState = System.Windows.Forms.CheckState.Indeterminate;
        this.OfflineAttr.Location = new System.Drawing.Point(99, 57);
        this.OfflineAttr.Name = "OfflineAttr";
        this.OfflineAttr.Size = new System.Drawing.Size(58, 17);
        this.OfflineAttr.TabIndex = 9;
        this.OfflineAttr.Text = "Offline";
        this.OfflineAttr.ThreeState = true;
        this.OfflineAttr.UseVisualStyleBackColor = true;
        //
        // TemporaryAttr
        //
        this.TemporaryAttr.AutoSize = true;
        this.TemporaryAttr.Checked = true;
        this.TemporaryAttr.CheckState = System.Windows.Forms.CheckState.Indeterminate;
        this.TemporaryAttr.Location = new System.Drawing.Point(188, 57);
        this.TemporaryAttr.Name = "TemporaryAttr";
        this.TemporaryAttr.Size = new System.Drawing.Size(78, 17);
        this.TemporaryAttr.TabIndex = 10;
        this.TemporaryAttr.Text = "Temporary";
        this.TemporaryAttr.ThreeState = true;
        this.TemporaryAttr.UseVisualStyleBackColor = true;
        //
        // DeviceAttr
        //
        this.DeviceAttr.AutoSize = true;
        this.DeviceAttr.Checked = true;
        this.DeviceAttr.CheckState = System.Windows.Forms.CheckState.Indeterminate;
        this.DeviceAttr.Location = new System.Drawing.Point(276, 57);
        this.DeviceAttr.Name = "DeviceAttr";
        this.DeviceAttr.Size = new System.Drawing.Size(58, 17);
        this.DeviceAttr.TabIndex = 11;
        this.DeviceAttr.Text = "Device";
        this.DeviceAttr.ThreeState = true;
        this.DeviceAttr.UseVisualStyleBackColor = true;
        //
        // NormalAttr
        //
        this.NormalAttr.AutoSize = true;
        this.NormalAttr.Checked = true;
        this.NormalAttr.CheckState = System.Windows.Forms.CheckState.Indeterminate;
        this.NormalAttr.Location = new System.Drawing.Point(10, 76);
        this.NormalAttr.Name = "NormalAttr";
        this.NormalAttr.Size = new System.Drawing.Size(59, 17);
        this.NormalAttr.TabIndex = 12;
        this.NormalAttr.Text = "Normal";
        this.NormalAttr.ThreeState = true;
        this.NormalAttr.UseVisualStyleBackColor = true;
        //
        // VirtualAttr
        //
        this.VirtualAttr.AutoSize = true;
        this.VirtualAttr.Checked = true;
        this.VirtualAttr.CheckState = System.Windows.Forms.CheckState.Indeterminate;
        this.VirtualAttr.Location = new System.Drawing.Point(99, 76);
        this.VirtualAttr.Name = "VirtualAttr";
        this.VirtualAttr.Size = new System.Drawing.Size(56, 17);
        this.VirtualAttr.TabIndex = 13;
        this.VirtualAttr.Text = "Virtual";
        this.VirtualAttr.ThreeState = true;
        this.VirtualAttr.UseVisualStyleBackColor = true;
        //
        // NotContentIndexedAttr
        //
        this.NotContentIndexedAttr.AutoSize = true;
        this.NotContentIndexedAttr.Checked = true;
        this.NotContentIndexedAttr.CheckState = System.Windows.Forms.CheckState.Indeterminate;
        this.NotContentIndexedAttr.Location = new System.Drawing.Point(188, 76);
        this.NotContentIndexedAttr.Name = "NotContentIndexedAttr";
        this.NotContentIndexedAttr.Size = new System.Drawing.Size(128, 17);
        this.NotContentIndexedAttr.TabIndex = 14;
        this.NotContentIndexedAttr.Text = "Not Content Indexed";
        this.NotContentIndexedAttr.ThreeState = true;
        this.NotContentIndexedAttr.UseVisualStyleBackColor = true;
        //
        // AttrLegend
        //
        this.AttrLegend.AutoSize = true;
        this.AttrLegend.ForeColor = System.Drawing.SystemColors.GrayText;
        this.AttrLegend.Location = new System.Drawing.Point(14, 171);
        this.AttrLegend.Name = "AttrLegend";
        this.AttrLegend.Size = new System.Drawing.Size(330, 13);
        this.AttrLegend.TabIndex = 2;
        this.AttrLegend.Text = "Checked = must be set,  unchecked = must not be set,  filled = ignored";
        this.AttrLegend.UseMnemonic = false;
        //
        // TabSheet7
        //
        this.TabSheet7.Controls.Add(this.Label4);
        this.TabSheet7.Controls.Add(this.Filters);
        this.TabSheet7.Controls.Add(this.Label6);
        this.TabSheet7.Controls.Add(this.Label5);
        this.TabSheet7.Location = new System.Drawing.Point(4, 22);
        this.TabSheet7.Name = "TabSheet7";
        this.TabSheet7.Padding = new System.Windows.Forms.Padding(3);
        this.TabSheet7.Size = new System.Drawing.Size(400, 191);
        this.TabSheet7.TabIndex = 3;
        this.TabSheet7.Text = "Filters";
        this.TabSheet7.UseVisualStyleBackColor = true;
        //
        // Label4
        //
        this.Label4.AutoSize = true;
        this.Label4.Location = new System.Drawing.Point(5, 8);
        this.Label4.Name = "Label4";
        this.Label4.Size = new System.Drawing.Size(196, 13);
        this.Label4.TabIndex = 0;
        this.Label4.Text = "&Enter each file mask on a separate line, for example:  *.tmp   *\\obj\\*";
        //
        // Filters
        //
        this.Filters.AcceptsReturn = true;
        this.Filters.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
        this.Filters.Location = new System.Drawing.Point(8, 24);
        this.Filters.Multiline = true;
        this.Filters.Name = "Filters";
        this.Filters.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
        this.Filters.Size = new System.Drawing.Size(384, 123);
        this.Filters.TabIndex = 1;
        this.Filters.WordWrap = false;
        //
        // Label6
        //
        this.Label6.AutoSize = true;
        this.Label6.Location = new System.Drawing.Point(5, 152);
        this.Label6.Name = "Label6";
        this.Label6.Size = new System.Drawing.Size(302, 13);
        this.Label6.TabIndex = 2;
        this.Label6.Text = "As default, all file masks will be considered as exclusion filter. ";
        this.Label6.UseMnemonic = false;
        //
        // Label5
        //
        this.Label5.AutoSize = true;
        this.Label5.Location = new System.Drawing.Point(5, 168);
        this.Label5.Name = "Label5";
        this.Label5.Size = new System.Drawing.Size(388, 13);
        this.Label5.TabIndex = 3;
        this.Label5.Text = "Insert a greater than sign (>) in front of a file mask to mark it as inclusion filter.";
        this.Label5.UseMnemonic = false;
        //
        // FindButton
        //
        this.FindButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
        this.FindButton.Location = new System.Drawing.Point(425, 28);
        this.FindButton.Name = "FindButton";
        this.FindButton.Size = new System.Drawing.Size(104, 25);
        this.FindButton.TabIndex = 0;
        this.FindButton.Text = "&Find";
        this.FindButton.UseVisualStyleBackColor = true;
        this.FindButton.Click += new System.EventHandler(this.FindButton_Click);
        //
        // StopButton
        //
        this.StopButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
        this.StopButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        this.StopButton.Enabled = false;
        this.StopButton.Location = new System.Drawing.Point(425, 59);
        this.StopButton.Name = "StopButton";
        this.StopButton.Size = new System.Drawing.Size(104, 25);
        this.StopButton.TabIndex = 1;
        this.StopButton.Text = "&Stop";
        this.StopButton.UseVisualStyleBackColor = true;
        this.StopButton.Click += new System.EventHandler(this.StopButton_Click);
        //
        // Threaded
        //
        this.Threaded.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
        this.Threaded.AutoSize = true;
        this.Threaded.Checked = true;
        this.Threaded.CheckState = System.Windows.Forms.CheckState.Checked;
        this.Threaded.Location = new System.Drawing.Point(425, 95);
        this.Threaded.Name = "Threaded";
        this.Threaded.Size = new System.Drawing.Size(108, 17);
        this.Threaded.TabIndex = 3;
        this.Threaded.Text = "&Threaded Search";
        this.Threaded.UseVisualStyleBackColor = true;
        //
        // ProgressImagePanel
        //
        this.ProgressImagePanel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
        this.ProgressImagePanel.BackColor = System.Drawing.Color.White;
        this.ProgressImagePanel.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
        this.ProgressImagePanel.Controls.Add(this.ProgressImage);
        this.ProgressImagePanel.Location = new System.Drawing.Point(425, 121);
        this.ProgressImagePanel.Name = "ProgressImagePanel";
        this.ProgressImagePanel.Size = new System.Drawing.Size(104, 104);
        this.ProgressImagePanel.TabIndex = 6;
        this.ProgressImagePanel.Visible = false;
        //
        // ProgressImage
        //
        this.ProgressImage.Dock = System.Windows.Forms.DockStyle.Fill;
        this.ProgressImage.Location = new System.Drawing.Point(0, 0);
        this.ProgressImage.Name = "ProgressImage";
        this.ProgressImage.Size = new System.Drawing.Size(100, 100);
        this.ProgressImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
        this.ProgressImage.TabIndex = 0;
        this.ProgressImage.TabStop = false;
        //
        // FoundFiles
        //
        this.FoundFiles.AllowColumnReorder = true;
        this.FoundFiles.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
        this.FoundFiles.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {this.NameColumn, this.LocationColumn, this.SizeColumn, this.ModifiedColumn});
        this.FoundFiles.ContextMenuStrip = this.PopupMenu;
        this.FoundFiles.FullRowSelect = true;
        this.FoundFiles.HideSelection = false;
        this.FoundFiles.Location = new System.Drawing.Point(8, 232);
        this.FoundFiles.MultiSelect = false;
        this.FoundFiles.Name = "FoundFiles";
        this.FoundFiles.Size = new System.Drawing.Size(524, 209);
        this.FoundFiles.SmallImageList = this.FileIcons;
        this.FoundFiles.TabIndex = 4;
        this.FoundFiles.UseCompatibleStateImageBehavior = false;
        this.FoundFiles.View = System.Windows.Forms.View.Details;
        this.FoundFiles.ClientSizeChanged += new System.EventHandler(this.FoundFiles_ClientSizeChanged);
        this.FoundFiles.ColumnClick += new System.Windows.Forms.ColumnClickEventHandler(this.FoundFiles_ColumnClick);
        this.FoundFiles.DoubleClick += new System.EventHandler(this.FoundFiles_DoubleClick);
        //
        // NameColumn
        //
        this.NameColumn.Text = "Name";
        this.NameColumn.Width = 130;
        //
        // LocationColumn
        //
        this.LocationColumn.Text = "Location";
        this.LocationColumn.Width = 200;
        //
        // SizeColumn
        //
        this.SizeColumn.Text = "Size";
        this.SizeColumn.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
        this.SizeColumn.Width = 70;
        //
        // ModifiedColumn
        //
        this.ModifiedColumn.Text = "Modified";
        this.ModifiedColumn.Width = 120;
        //
        // PopupMenu
        //
        this.PopupMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {this.OpenFileItem, this.OpenFileLocationItem, this.PopupSeparator, this.ExportCsvItem, this.CopyListItem});
        this.PopupMenu.Name = "PopupMenu";
        this.PopupMenu.Size = new System.Drawing.Size(197, 98);
        this.PopupMenu.Opening += new System.ComponentModel.CancelEventHandler(this.PopupMenu_Opening);
        //
        // OpenFileItem
        //
        this.OpenFileItem.Name = "OpenFileItem";
        this.OpenFileItem.Size = new System.Drawing.Size(196, 22);
        this.OpenFileItem.Text = "Open";
        this.OpenFileItem.Click += new System.EventHandler(this.OpenFileItem_Click);
        //
        // OpenFileLocationItem
        //
        this.OpenFileLocationItem.Name = "OpenFileLocationItem";
        this.OpenFileLocationItem.Size = new System.Drawing.Size(196, 22);
        this.OpenFileLocationItem.Text = "Open File Location";
        this.OpenFileLocationItem.Click += new System.EventHandler(this.OpenFileLocationItem_Click);
        //
        // PopupSeparator
        //
        this.PopupSeparator.Name = "PopupSeparator";
        this.PopupSeparator.Size = new System.Drawing.Size(193, 6);
        //
        // ExportCsvItem
        //
        this.ExportCsvItem.Name = "ExportCsvItem";
        this.ExportCsvItem.Size = new System.Drawing.Size(196, 22);
        this.ExportCsvItem.Text = "Export List to CSV...";
        this.ExportCsvItem.Click += new System.EventHandler(this.ExportCsvItem_Click);
        //
        // CopyListItem
        //
        this.CopyListItem.Name = "CopyListItem";
        this.CopyListItem.Size = new System.Drawing.Size(196, 22);
        this.CopyListItem.Text = "Copy List to Clipboard";
        this.CopyListItem.Click += new System.EventHandler(this.CopyListItem_Click);
        //
        // StatusBar
        //
        this.StatusBar.Location = new System.Drawing.Point(0, 443);
        this.StatusBar.Name = "StatusBar";
        this.StatusBar.Size = new System.Drawing.Size(538, 19);
        this.StatusBar.TabIndex = 7;
        //
        // FindFile
        //
        this.FindFile.SynchronizingObject = this;
        this.FindFile.FileMatch += new FindFileApp.FileMatchEventHandler(this.FindFile_FileMatch);
        this.FindFile.FolderChange += new FindFileApp.FolderChangeEventHandler(this.FindFile_FolderChange);
        this.FindFile.SearchBegin += new System.EventHandler(this.FindFile_SearchBegin);
        this.FindFile.SearchFinish += new System.EventHandler(this.FindFile_SearchFinish);
        //
        // ProgressImageTimer
        //
        this.ProgressImageTimer.Tick += new System.EventHandler(this.ProgressImageTimer_Tick);
        //
        // ProgressImages
        //
        this.ProgressImages.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("ProgressImages.ImageStream")));
        this.ProgressImages.TransparentColor = System.Drawing.Color.Transparent;
        this.ProgressImages.Images.SetKeyName(0, "Progress00.png");
        this.ProgressImages.Images.SetKeyName(1, "Progress01.png");
        this.ProgressImages.Images.SetKeyName(2, "Progress02.png");
        this.ProgressImages.Images.SetKeyName(3, "Progress03.png");
        this.ProgressImages.Images.SetKeyName(4, "Progress04.png");
        this.ProgressImages.Images.SetKeyName(5, "Progress05.png");
        this.ProgressImages.Images.SetKeyName(6, "Progress06.png");
        this.ProgressImages.Images.SetKeyName(7, "Progress07.png");
        this.ProgressImages.Images.SetKeyName(8, "Progress08.png");
        this.ProgressImages.Images.SetKeyName(9, "Progress09.png");
        this.ProgressImages.Images.SetKeyName(10, "Progress10.png");
        this.ProgressImages.Images.SetKeyName(11, "Progress11.png");
        //
        // FileIcons
        //
        this.FileIcons.ColorDepth = System.Windows.Forms.ColorDepth.Depth32Bit;
        this.FileIcons.ImageSize = new System.Drawing.Size(16, 16);
        this.FileIcons.TransparentColor = System.Drawing.Color.Transparent;
        //
        // FolderDialog
        //
        this.FolderDialog.Description = "Select a folder to add to the search locations.";
        this.FolderDialog.ShowNewFolderButton = false;
        //
        // ExportDialog
        //
        this.ExportDialog.DefaultExt = "csv";
        this.ExportDialog.Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*";
        this.ExportDialog.Title = "Export List to CSV";
        //
        // MainForm
        //
        this.AcceptButton = this.FindButton;
        this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.CancelButton = this.StopButton;
        this.ClientSize = new System.Drawing.Size(538, 462);
        this.Controls.Add(this.PageControl);
        this.Controls.Add(this.FindButton);
        this.Controls.Add(this.StopButton);
        this.Controls.Add(this.Threaded);
        this.Controls.Add(this.ProgressImagePanel);
        this.Controls.Add(this.FoundFiles);
        this.Controls.Add(this.StatusBar);
        this.DoubleBuffered = true;
        this.KeyPreview = true;
        this.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
        this.MinimumSize = new System.Drawing.Size(554, 400);
        this.Name = "MainForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "FindFile";
        this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
        this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.MainForm_KeyDown);
        this.Load += new System.EventHandler(this.MainForm_Load);
        this.PageControl.ResumeLayout(false);
        this.TabSheet1.ResumeLayout(false);
        this.TabSheet1.PerformLayout();
        this.TabSheet3.ResumeLayout(false);
        this.PageControl1.ResumeLayout(false);
        this.TabSheet4.ResumeLayout(false);
        this.TabSheet4.PerformLayout();
        this.TabSheet5.ResumeLayout(false);
        this.TabSheet5.PerformLayout();
        this.TabSheet6.ResumeLayout(false);
        this.TabSheet6.PerformLayout();
        this.TabSheet2.ResumeLayout(false);
        this.FileSize.ResumeLayout(false);
        this.FileSize.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.SizeMin)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.SizeMax)).EndInit();
        this.Attributes.ResumeLayout(false);
        this.Attributes.PerformLayout();
        this.TabSheet7.ResumeLayout(false);
        this.TabSheet7.PerformLayout();
        this.ProgressImagePanel.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.ProgressImage)).EndInit();
        this.PopupMenu.ResumeLayout(false);
        this.ResumeLayout(false);
        this.PerformLayout();

    }

    #endregion

    private System.Windows.Forms.TabControl PageControl;
    private System.Windows.Forms.TabPage TabSheet1;
    private System.Windows.Forms.Label Label1;
    private System.Windows.Forms.TextBox FileNameEdit;
    private System.Windows.Forms.Label Label2;
    private System.Windows.Forms.TextBox LocationEdit;
    private System.Windows.Forms.Button BrowseButton;
    private System.Windows.Forms.CheckBox Subfolders;
    private System.Windows.Forms.Label Label3;
    private System.Windows.Forms.TextBox PhraseEdit;
    private System.Windows.Forms.CheckBox Negate;
    private System.Windows.Forms.CheckBox WholeWord;
    private System.Windows.Forms.CheckBox CaseSensitive;
    private System.Windows.Forms.TabPage TabSheet3;
    private System.Windows.Forms.TabControl PageControl1;
    private System.Windows.Forms.TabPage TabSheet4;
    private System.Windows.Forms.CheckBox CBD;
    private System.Windows.Forms.DateTimePicker CreatedBeforeDate;
    private System.Windows.Forms.CheckBox CBT;
    private System.Windows.Forms.DateTimePicker CreatedBeforeTime;
    private System.Windows.Forms.CheckBox CAD;
    private System.Windows.Forms.DateTimePicker CreatedAfterDate;
    private System.Windows.Forms.CheckBox CAT;
    private System.Windows.Forms.DateTimePicker CreatedAfterTime;
    private System.Windows.Forms.TabPage TabSheet5;
    private System.Windows.Forms.CheckBox MBD;
    private System.Windows.Forms.DateTimePicker ModifiedBeforeDate;
    private System.Windows.Forms.CheckBox MBT;
    private System.Windows.Forms.DateTimePicker ModifiedBeforeTime;
    private System.Windows.Forms.CheckBox MAD;
    private System.Windows.Forms.DateTimePicker ModifiedAfterDate;
    private System.Windows.Forms.CheckBox MAT;
    private System.Windows.Forms.DateTimePicker ModifiedAfterTime;
    private System.Windows.Forms.TabPage TabSheet6;
    private System.Windows.Forms.CheckBox ABD;
    private System.Windows.Forms.DateTimePicker AccessedBeforeDate;
    private System.Windows.Forms.CheckBox ABT;
    private System.Windows.Forms.DateTimePicker AccessedBeforeTime;
    private System.Windows.Forms.CheckBox AAD;
    private System.Windows.Forms.DateTimePicker AccessedAfterDate;
    private System.Windows.Forms.CheckBox AAT;
    private System.Windows.Forms.DateTimePicker AccessedAfterTime;
    private System.Windows.Forms.TabPage TabSheet2;
    private System.Windows.Forms.GroupBox FileSize;
    private System.Windows.Forms.Label Label11;
    private System.Windows.Forms.NumericUpDown SizeMin;
    private System.Windows.Forms.ComboBox SizeMinUnit;
    private System.Windows.Forms.Label Label10;
    private System.Windows.Forms.NumericUpDown SizeMax;
    private System.Windows.Forms.ComboBox SizeMaxUnit;
    private System.Windows.Forms.GroupBox Attributes;
    private System.Windows.Forms.CheckBox ArchiveAttr;
    private System.Windows.Forms.CheckBox SystemAttr;
    private System.Windows.Forms.CheckBox CompressedAttr;
    private System.Windows.Forms.CheckBox ReparsePointAttr;
    private System.Windows.Forms.CheckBox ReadonlyAttr;
    private System.Windows.Forms.CheckBox HiddenAttr;
    private System.Windows.Forms.CheckBox EncryptedAttr;
    private System.Windows.Forms.CheckBox SparseFileAttr;
    private System.Windows.Forms.CheckBox DirectoryAttr;
    private System.Windows.Forms.CheckBox OfflineAttr;
    private System.Windows.Forms.CheckBox TemporaryAttr;
    private System.Windows.Forms.CheckBox DeviceAttr;
    private System.Windows.Forms.CheckBox NormalAttr;
    private System.Windows.Forms.CheckBox VirtualAttr;
    private System.Windows.Forms.CheckBox NotContentIndexedAttr;
    private System.Windows.Forms.Label AttrLegend;
    private System.Windows.Forms.TabPage TabSheet7;
    private System.Windows.Forms.Label Label4;
    private System.Windows.Forms.TextBox Filters;
    private System.Windows.Forms.Label Label6;
    private System.Windows.Forms.Label Label5;
    private System.Windows.Forms.Button FindButton;
    private System.Windows.Forms.Button StopButton;
    private System.Windows.Forms.CheckBox Threaded;
    private System.Windows.Forms.Panel ProgressImagePanel;
    private System.Windows.Forms.PictureBox ProgressImage;
    private System.Windows.Forms.ListView FoundFiles;
    private System.Windows.Forms.ColumnHeader NameColumn;
    private System.Windows.Forms.ColumnHeader LocationColumn;
    private System.Windows.Forms.ColumnHeader SizeColumn;
    private System.Windows.Forms.ColumnHeader ModifiedColumn;
    private System.Windows.Forms.ContextMenuStrip PopupMenu;
    private System.Windows.Forms.ToolStripMenuItem OpenFileItem;
    private System.Windows.Forms.ToolStripMenuItem OpenFileLocationItem;
    private System.Windows.Forms.ToolStripSeparator PopupSeparator;
    private System.Windows.Forms.ToolStripMenuItem ExportCsvItem;
    private System.Windows.Forms.ToolStripMenuItem CopyListItem;
    private FindFileApp.SimpleStatusBar StatusBar;
    private FindFileApp.FindFile FindFile;
    private System.Windows.Forms.Timer ProgressImageTimer;
    private System.Windows.Forms.ImageList ProgressImages;
    private System.Windows.Forms.ImageList FileIcons;
    private System.Windows.Forms.FolderBrowserDialog FolderDialog;
    private System.Windows.Forms.SaveFileDialog ExportDialog;
}
