
namespace E_Invoice_System.Forms
{
    partial class frmRequestDocumentPackage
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.Status = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Download = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.RequestId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Date = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TypeOfDocument = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DocumentStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Format = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Types = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.greenPanelHeader1 = new Green.GreenPanelHeader();
            this.btnShow = new Green.GreenButton();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.pDate = new Green.GreenPanelHeader();
            this.monthCalendar2 = new System.Windows.Forms.MonthCalendar();
            this.chDate = new Green.GreenCheckBox();
            this.pSize = new Green.GreenPanelHeader();
            this.rbFull = new Green.GreenRadioButton();
            this.rbSummary = new Green.GreenRadioButton();
            this.greenCheckBox1 = new Green.GreenCheckBox();
            this.pFileFormat = new Green.GreenPanelHeader();
            this.rbCSV = new Green.GreenRadioButton();
            this.rbXml = new Green.GreenRadioButton();
            this.rbJson = new Green.GreenRadioButton();
            this.chBranches = new Green.GreenCheckBox();
            this.pDocumentTypeNames = new Green.GreenPanelHeader();
            this.chDebit = new Green.GreenCheckBox();
            this.chCredit = new Green.GreenCheckBox();
            this.chSale = new Green.GreenCheckBox();
            this.chStores = new Green.GreenCheckBox();
            this.pStatuses = new Green.GreenPanelHeader();
            this.chCategories = new Green.GreenCheckBox();
            this.chRejected = new Green.GreenCheckBox();
            this.chCancelled = new Green.GreenCheckBox();
            this.chInvalid = new Green.GreenCheckBox();
            this.chValid = new Green.GreenCheckBox();
            this.btnSatuts = new Green.GreenButton();
            this.label3 = new System.Windows.Forms.Label();
            this.greenPanelHeader2 = new Green.GreenPanelHeader();
            this.label2 = new System.Windows.Forms.Label();
            this.txtCount = new System.Windows.Forms.NumericUpDown();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.txtTotalCount = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel2 = new System.Windows.Forms.ToolStripStatusLabel();
            this.txtTotalPages = new System.Windows.Forms.ToolStripStatusLabel();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.greenPanelHeader1.SuspendLayout();
            this.flowLayoutPanel1.SuspendLayout();
            this.pDate.SuspendLayout();
            this.pSize.SuspendLayout();
            this.pFileFormat.SuspendLayout();
            this.pDocumentTypeNames.SuspendLayout();
            this.pStatuses.SuspendLayout();
            this.greenPanelHeader2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtCount)).BeginInit();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Changa", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.Padding = new System.Windows.Forms.Padding(0, 5, 0, 5);
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Status,
            this.Download,
            this.RequestId,
            this.Date,
            this.TypeOfDocument,
            this.DocumentStatus,
            this.Format,
            this.Types});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Changa", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridView1.DefaultCellStyle = dataGridViewCellStyle2;
            this.dataGridView1.EnableHeadersVisualStyles = false;
            this.dataGridView1.Location = new System.Drawing.Point(15, 48);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(6, 12, 6, 12);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Changa", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.Padding = new System.Windows.Forms.Padding(0, 5, 0, 5);
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView1.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dataGridView1.RowHeadersVisible = false;
            this.dataGridView1.RowHeadersWidth = 51;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.dataGridView1.RowsDefaultCellStyle = dataGridViewCellStyle4;
            this.dataGridView1.RowTemplate.Height = 35;
            this.dataGridView1.Size = new System.Drawing.Size(828, 448);
            this.dataGridView1.TabIndex = 10;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            this.dataGridView1.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellDoubleClick);
            this.dataGridView1.CellMouseMove += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dataGridView1_CellMouseMove);
            // 
            // Status
            // 
            this.Status.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.Status.HeaderText = "Status";
            this.Status.Name = "Status";
            this.Status.ReadOnly = true;
            this.Status.Width = 77;
            // 
            // Download
            // 
            this.Download.HeaderText = "تحميل";
            this.Download.MinimumWidth = 150;
            this.Download.Name = "Download";
            this.Download.ReadOnly = true;
            // 
            // RequestId
            // 
            this.RequestId.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.RequestId.HeaderText = "RequestId";
            this.RequestId.Name = "RequestId";
            this.RequestId.ReadOnly = true;
            this.RequestId.Width = 101;
            // 
            // Date
            // 
            this.Date.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.Date.HeaderText = "Date";
            this.Date.Name = "Date";
            this.Date.ReadOnly = true;
            this.Date.Width = 67;
            // 
            // TypeOfDocument
            // 
            this.TypeOfDocument.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.TypeOfDocument.HeaderText = "Type Of Document";
            this.TypeOfDocument.Name = "TypeOfDocument";
            this.TypeOfDocument.ReadOnly = true;
            this.TypeOfDocument.Width = 151;
            // 
            // DocumentStatus
            // 
            this.DocumentStatus.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.DocumentStatus.HeaderText = "Document Status";
            this.DocumentStatus.Name = "DocumentStatus";
            this.DocumentStatus.ReadOnly = true;
            this.DocumentStatus.Width = 145;
            // 
            // Format
            // 
            this.Format.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.Format.HeaderText = "Format";
            this.Format.Name = "Format";
            this.Format.ReadOnly = true;
            this.Format.Width = 81;
            // 
            // Types
            // 
            this.Types.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.Types.HeaderText = "الحجم";
            this.Types.Name = "Types";
            this.Types.ReadOnly = true;
            this.Types.Width = 70;
            // 
            // greenPanelHeader1
            // 
            this.greenPanelHeader1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.greenPanelHeader1.ArrowColor = System.Drawing.Color.Black;
            this.greenPanelHeader1.BackgroundColor = System.Drawing.Color.Transparent;
            this.greenPanelHeader1.BorderColor = System.Drawing.SystemColors.ControlText;
            this.greenPanelHeader1.BorderWidth = 1;
            this.greenPanelHeader1.Controls.Add(this.btnShow);
            this.greenPanelHeader1.Controls.Add(this.flowLayoutPanel1);
            this.greenPanelHeader1.CurrentHeight = 0;
            this.greenPanelHeader1.Extendable = false;
            this.greenPanelHeader1.HeaderBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.greenPanelHeader1.HeaderForeColor = System.Drawing.Color.White;
            this.greenPanelHeader1.HeaderHeight = 45;
            this.greenPanelHeader1.IsOpen = true;
            this.greenPanelHeader1.Location = new System.Drawing.Point(870, 64);
            this.greenPanelHeader1.Name = "greenPanelHeader1";
            this.greenPanelHeader1.PaddingText = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.greenPanelHeader1.Radius = 10;
            this.greenPanelHeader1.Shape = BaseContaner.GreenShape.Rectangl;
            this.greenPanelHeader1.Side = 8;
            this.greenPanelHeader1.Size = new System.Drawing.Size(305, 508);
            this.greenPanelHeader1.StoredHeight = 508;
            this.greenPanelHeader1.TabIndex = 503;
            this.greenPanelHeader1.Text = "التصفية";
            this.greenPanelHeader1.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // btnShow
            // 
            this.btnShow.BackgorundColorIsActive = System.Drawing.Color.Transparent;
            this.btnShow.BackgroundColor = System.Drawing.Color.Empty;
            this.btnShow.BorderColor = System.Drawing.Color.Transparent;
            this.btnShow.BorderColorIsActive = System.Drawing.Color.Transparent;
            this.btnShow.BorderWidth = 0;
            this.btnShow.CharSet = "f067";
            this.btnShow.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnShow.ForeColor = System.Drawing.Color.Transparent;
            this.btnShow.IconAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnShow.IconColor = System.Drawing.Color.SpringGreen;
            this.btnShow.IconColorIsActive = System.Drawing.Color.White;
            this.btnShow.IconIsShow = true;
            this.btnShow.IconSize = 20F;
            this.btnShow.IconStyle = FontAwesomeStyle.Light;
            this.btnShow.Location = new System.Drawing.Point(3, 6);
            this.btnShow.Name = "btnShow";
            this.btnShow.PaddingIcon = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.btnShow.PaddingText = new System.Windows.Forms.Padding(0);
            this.btnShow.Radius = 10;
            this.btnShow.Shape = BaseControls.GreenShape.RoundedRectangl;
            this.btnShow.Side = 8;
            this.btnShow.Size = new System.Drawing.Size(40, 33);
            this.btnShow.TabIndex = 509;
            this.btnShow.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnShow.TextColorIsActive = System.Drawing.Color.Transparent;
            this.btnShow.Click += new System.EventHandler(this.btnShow_Click);
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.AutoScroll = true;
            this.flowLayoutPanel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.flowLayoutPanel1.Controls.Add(this.pDate);
            this.flowLayoutPanel1.Controls.Add(this.pSize);
            this.flowLayoutPanel1.Controls.Add(this.pFileFormat);
            this.flowLayoutPanel1.Controls.Add(this.pDocumentTypeNames);
            this.flowLayoutPanel1.Controls.Add(this.pStatuses);
            this.flowLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowLayoutPanel1.Location = new System.Drawing.Point(1, 45);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Padding = new System.Windows.Forms.Padding(10);
            this.flowLayoutPanel1.Size = new System.Drawing.Size(303, 462);
            this.flowLayoutPanel1.TabIndex = 509;
            // 
            // pDate
            // 
            this.pDate.ArrowColor = System.Drawing.Color.White;
            this.pDate.BackgroundColor = System.Drawing.Color.Transparent;
            this.pDate.BorderColor = System.Drawing.SystemColors.ControlText;
            this.pDate.BorderWidth = 1;
            this.pDate.Controls.Add(this.monthCalendar2);
            this.pDate.Controls.Add(this.chDate);
            this.pDate.CurrentHeight = 222;
            this.pDate.Extendable = true;
            this.pDate.HeaderBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.pDate.HeaderForeColor = System.Drawing.Color.White;
            this.pDate.HeaderHeight = 45;
            this.pDate.IsOpen = false;
            this.pDate.Location = new System.Drawing.Point(13, 13);
            this.pDate.Name = "pDate";
            this.pDate.PaddingText = new System.Windows.Forms.Padding(0);
            this.pDate.Radius = 10;
            this.pDate.Shape = BaseContaner.GreenShape.Rectangl;
            this.pDate.Side = 8;
            this.pDate.Size = new System.Drawing.Size(248, 45);
            this.pDate.StoredHeight = 230;
            this.pDate.TabIndex = 502;
            this.pDate.Text = "الفترة";
            this.pDate.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // monthCalendar2
            // 
            this.monthCalendar2.Location = new System.Drawing.Point(12, 54);
            this.monthCalendar2.MaxSelectionCount = 80000;
            this.monthCalendar2.Name = "monthCalendar2";
            this.monthCalendar2.TabIndex = 1;
            // 
            // chDate
            // 
            this.chDate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.chDate.BackgroundColor = System.Drawing.Color.Black;
            this.chDate.BorderColor = System.Drawing.Color.White;
            this.chDate.BorderWidth = 2;
            this.chDate.CharSet = "f007";
            this.chDate.Checked = true;
            this.chDate.CheckedColor = System.Drawing.Color.White;
            this.chDate.Enabled = false;
            this.chDate.ForeColor = System.Drawing.Color.White;
            this.chDate.IconAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.chDate.IconColor = System.Drawing.SystemColors.ControlText;
            this.chDate.IconSize = 15F;
            this.chDate.IconStyle = FontAwesomeStyle.Solid;
            this.chDate.Location = new System.Drawing.Point(157, 11);
            this.chDate.Name = "chDate";
            this.chDate.PaddingIcon = new System.Windows.Forms.Padding(0, 3, 0, 0);
            this.chDate.PaddingText = new System.Windows.Forms.Padding(0, 0, 15, 0);
            this.chDate.Radius = 8;
            this.chDate.Shape = BaseControls.GreenShape.Polygon;
            this.chDate.Side = 8;
            this.chDate.Size = new System.Drawing.Size(81, 25);
            this.chDate.Style = Green.GreenCheckBox.MyEnum2.Defulat;
            this.chDate.TabIndex = 0;
            this.chDate.Tag = "Active";
            this.chDate.Text = "تفعيل";
            this.chDate.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            this.chDate.UnCheckedColor = System.Drawing.Color.White;
            // 
            // pSize
            // 
            this.pSize.ArrowColor = System.Drawing.Color.White;
            this.pSize.BackgroundColor = System.Drawing.Color.Transparent;
            this.pSize.BorderColor = System.Drawing.SystemColors.ControlText;
            this.pSize.BorderWidth = 1;
            this.pSize.Controls.Add(this.rbFull);
            this.pSize.Controls.Add(this.rbSummary);
            this.pSize.Controls.Add(this.greenCheckBox1);
            this.pSize.CurrentHeight = 106;
            this.pSize.Extendable = true;
            this.pSize.HeaderBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.pSize.HeaderForeColor = System.Drawing.Color.White;
            this.pSize.HeaderHeight = 45;
            this.pSize.IsOpen = false;
            this.pSize.Location = new System.Drawing.Point(13, 64);
            this.pSize.Name = "pSize";
            this.pSize.PaddingText = new System.Windows.Forms.Padding(0);
            this.pSize.Radius = 10;
            this.pSize.Shape = BaseContaner.GreenShape.Rectangl;
            this.pSize.Side = 8;
            this.pSize.Size = new System.Drawing.Size(248, 45);
            this.pSize.StoredHeight = 94;
            this.pSize.TabIndex = 509;
            this.pSize.Text = "حجم الملف";
            this.pSize.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // rbFull
            // 
            this.rbFull.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(101)))), ((int)(((byte)(130)))));
            this.rbFull.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(101)))), ((int)(((byte)(130)))));
            this.rbFull.BorderWidth = 2;
            this.rbFull.CharSet = "f007";
            this.rbFull.Checked = false;
            this.rbFull.CheckedColor = System.Drawing.SystemColors.ControlText;
            this.rbFull.Font = new System.Drawing.Font("Cairo", 10F, System.Drawing.FontStyle.Bold);
            this.rbFull.IconAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.rbFull.IconColor = System.Drawing.SystemColors.ControlText;
            this.rbFull.IconSize = 12F;
            this.rbFull.IconStyle = FontAwesomeStyle.Solid;
            this.rbFull.Location = new System.Drawing.Point(17, 53);
            this.rbFull.Name = "rbFull";
            this.rbFull.PaddingIcon = new System.Windows.Forms.Padding(0, 3, 0, 0);
            this.rbFull.PaddingText = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.rbFull.Radius = 12;
            this.rbFull.Shape = BaseControls.GreenShape.Polygon;
            this.rbFull.Side = 8;
            this.rbFull.Size = new System.Drawing.Size(69, 33);
            this.rbFull.Style = Green.GreenCheckBox.MyEnum2.Circal;
            this.rbFull.TabIndex = 1;
            this.rbFull.Tag = "Full";
            this.rbFull.Text = "شامل";
            this.rbFull.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            this.rbFull.UnCheckedColor = System.Drawing.SystemColors.ControlText;
            this.rbFull.CheckedChanged += new Green.GreenCheckBox.MyDelegate(this.rbFull_CheckedChanged);
            // 
            // rbSummary
            // 
            this.rbSummary.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(101)))), ((int)(((byte)(130)))));
            this.rbSummary.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(101)))), ((int)(((byte)(130)))));
            this.rbSummary.BorderWidth = 2;
            this.rbSummary.CharSet = "f007";
            this.rbSummary.Checked = true;
            this.rbSummary.CheckedColor = System.Drawing.SystemColors.ControlText;
            this.rbSummary.Font = new System.Drawing.Font("Cairo", 10F, System.Drawing.FontStyle.Bold);
            this.rbSummary.IconAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.rbSummary.IconColor = System.Drawing.SystemColors.ControlText;
            this.rbSummary.IconSize = 12F;
            this.rbSummary.IconStyle = FontAwesomeStyle.Solid;
            this.rbSummary.Location = new System.Drawing.Point(170, 53);
            this.rbSummary.Name = "rbSummary";
            this.rbSummary.PaddingIcon = new System.Windows.Forms.Padding(0, 3, 0, 0);
            this.rbSummary.PaddingText = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.rbSummary.Radius = 12;
            this.rbSummary.Shape = BaseControls.GreenShape.Polygon;
            this.rbSummary.Side = 8;
            this.rbSummary.Size = new System.Drawing.Size(69, 33);
            this.rbSummary.Style = Green.GreenCheckBox.MyEnum2.Circal;
            this.rbSummary.TabIndex = 1;
            this.rbSummary.Tag = "Summary";
            this.rbSummary.Text = "ملخص";
            this.rbSummary.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            this.rbSummary.UnCheckedColor = System.Drawing.SystemColors.ControlText;
            this.rbSummary.CheckedChanged += new Green.GreenCheckBox.MyDelegate(this.rbSummary_CheckedChanged);
            // 
            // greenCheckBox1
            // 
            this.greenCheckBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.greenCheckBox1.BackgroundColor = System.Drawing.Color.White;
            this.greenCheckBox1.BorderColor = System.Drawing.Color.White;
            this.greenCheckBox1.BorderWidth = 2;
            this.greenCheckBox1.CharSet = "f007";
            this.greenCheckBox1.Checked = true;
            this.greenCheckBox1.CheckedColor = System.Drawing.Color.White;
            this.greenCheckBox1.ForeColor = System.Drawing.Color.White;
            this.greenCheckBox1.IconAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.greenCheckBox1.IconColor = System.Drawing.SystemColors.ControlText;
            this.greenCheckBox1.IconSize = 15F;
            this.greenCheckBox1.IconStyle = FontAwesomeStyle.Solid;
            this.greenCheckBox1.Location = new System.Drawing.Point(157, 11);
            this.greenCheckBox1.Name = "greenCheckBox1";
            this.greenCheckBox1.PaddingIcon = new System.Windows.Forms.Padding(0, 3, 0, 0);
            this.greenCheckBox1.PaddingText = new System.Windows.Forms.Padding(0, 0, 15, 0);
            this.greenCheckBox1.Radius = 8;
            this.greenCheckBox1.Shape = BaseControls.GreenShape.Polygon;
            this.greenCheckBox1.Side = 8;
            this.greenCheckBox1.Size = new System.Drawing.Size(81, 25);
            this.greenCheckBox1.Style = Green.GreenCheckBox.MyEnum2.Defulat;
            this.greenCheckBox1.TabIndex = 0;
            this.greenCheckBox1.Tag = "Active";
            this.greenCheckBox1.Text = "تفعيل";
            this.greenCheckBox1.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            this.greenCheckBox1.UnCheckedColor = System.Drawing.Color.White;
            // 
            // pFileFormat
            // 
            this.pFileFormat.ArrowColor = System.Drawing.Color.White;
            this.pFileFormat.BackgroundColor = System.Drawing.Color.Transparent;
            this.pFileFormat.BorderColor = System.Drawing.SystemColors.ControlText;
            this.pFileFormat.BorderWidth = 1;
            this.pFileFormat.Controls.Add(this.rbCSV);
            this.pFileFormat.Controls.Add(this.rbXml);
            this.pFileFormat.Controls.Add(this.rbJson);
            this.pFileFormat.Controls.Add(this.chBranches);
            this.pFileFormat.CurrentHeight = 106;
            this.pFileFormat.Extendable = true;
            this.pFileFormat.HeaderBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.pFileFormat.HeaderForeColor = System.Drawing.Color.White;
            this.pFileFormat.HeaderHeight = 45;
            this.pFileFormat.IsOpen = false;
            this.pFileFormat.Location = new System.Drawing.Point(13, 115);
            this.pFileFormat.Name = "pFileFormat";
            this.pFileFormat.PaddingText = new System.Windows.Forms.Padding(0);
            this.pFileFormat.Radius = 10;
            this.pFileFormat.Shape = BaseContaner.GreenShape.Rectangl;
            this.pFileFormat.Side = 8;
            this.pFileFormat.Size = new System.Drawing.Size(248, 45);
            this.pFileFormat.StoredHeight = 120;
            this.pFileFormat.TabIndex = 505;
            this.pFileFormat.Text = "صيغة الملف";
            this.pFileFormat.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.pFileFormat.Visible = false;
            // 
            // rbCSV
            // 
            this.rbCSV.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(101)))), ((int)(((byte)(130)))));
            this.rbCSV.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(101)))), ((int)(((byte)(130)))));
            this.rbCSV.BorderWidth = 2;
            this.rbCSV.CharSet = "f007";
            this.rbCSV.Checked = false;
            this.rbCSV.CheckedColor = System.Drawing.SystemColors.ControlText;
            this.rbCSV.Font = new System.Drawing.Font("Cairo", 10F, System.Drawing.FontStyle.Bold);
            this.rbCSV.IconAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.rbCSV.IconColor = System.Drawing.SystemColors.ControlText;
            this.rbCSV.IconSize = 12F;
            this.rbCSV.IconStyle = FontAwesomeStyle.Solid;
            this.rbCSV.Location = new System.Drawing.Point(169, 84);
            this.rbCSV.Name = "rbCSV";
            this.rbCSV.PaddingIcon = new System.Windows.Forms.Padding(0, 3, 0, 0);
            this.rbCSV.PaddingText = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.rbCSV.Radius = 12;
            this.rbCSV.Shape = BaseControls.GreenShape.Polygon;
            this.rbCSV.Side = 8;
            this.rbCSV.Size = new System.Drawing.Size(69, 33);
            this.rbCSV.Style = Green.GreenCheckBox.MyEnum2.Circal;
            this.rbCSV.TabIndex = 2;
            this.rbCSV.Tag = "CSV";
            this.rbCSV.Text = "CSV";
            this.rbCSV.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            this.rbCSV.UnCheckedColor = System.Drawing.SystemColors.ControlText;
            // 
            // rbXml
            // 
            this.rbXml.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(101)))), ((int)(((byte)(130)))));
            this.rbXml.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(101)))), ((int)(((byte)(130)))));
            this.rbXml.BorderWidth = 2;
            this.rbXml.CharSet = "f007";
            this.rbXml.Checked = false;
            this.rbXml.CheckedColor = System.Drawing.SystemColors.ControlText;
            this.rbXml.Font = new System.Drawing.Font("Cairo", 10F, System.Drawing.FontStyle.Bold);
            this.rbXml.IconAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.rbXml.IconColor = System.Drawing.SystemColors.ControlText;
            this.rbXml.IconSize = 12F;
            this.rbXml.IconStyle = FontAwesomeStyle.Solid;
            this.rbXml.Location = new System.Drawing.Point(17, 53);
            this.rbXml.Name = "rbXml";
            this.rbXml.PaddingIcon = new System.Windows.Forms.Padding(0, 3, 0, 0);
            this.rbXml.PaddingText = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.rbXml.Radius = 12;
            this.rbXml.Shape = BaseControls.GreenShape.Polygon;
            this.rbXml.Side = 8;
            this.rbXml.Size = new System.Drawing.Size(69, 33);
            this.rbXml.Style = Green.GreenCheckBox.MyEnum2.Circal;
            this.rbXml.TabIndex = 1;
            this.rbXml.Text = "XML";
            this.rbXml.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            this.rbXml.UnCheckedColor = System.Drawing.SystemColors.ControlText;
            // 
            // rbJson
            // 
            this.rbJson.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(101)))), ((int)(((byte)(130)))));
            this.rbJson.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(101)))), ((int)(((byte)(130)))));
            this.rbJson.BorderWidth = 2;
            this.rbJson.CharSet = "f007";
            this.rbJson.Checked = true;
            this.rbJson.CheckedColor = System.Drawing.SystemColors.ControlText;
            this.rbJson.Font = new System.Drawing.Font("Cairo", 10F, System.Drawing.FontStyle.Bold);
            this.rbJson.IconAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.rbJson.IconColor = System.Drawing.SystemColors.ControlText;
            this.rbJson.IconSize = 12F;
            this.rbJson.IconStyle = FontAwesomeStyle.Solid;
            this.rbJson.Location = new System.Drawing.Point(170, 53);
            this.rbJson.Name = "rbJson";
            this.rbJson.PaddingIcon = new System.Windows.Forms.Padding(0, 3, 0, 0);
            this.rbJson.PaddingText = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.rbJson.Radius = 12;
            this.rbJson.Shape = BaseControls.GreenShape.Polygon;
            this.rbJson.Side = 8;
            this.rbJson.Size = new System.Drawing.Size(69, 33);
            this.rbJson.Style = Green.GreenCheckBox.MyEnum2.Circal;
            this.rbJson.TabIndex = 1;
            this.rbJson.Text = "JSON";
            this.rbJson.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            this.rbJson.UnCheckedColor = System.Drawing.SystemColors.ControlText;
            // 
            // chBranches
            // 
            this.chBranches.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.chBranches.BackgroundColor = System.Drawing.Color.White;
            this.chBranches.BorderColor = System.Drawing.Color.White;
            this.chBranches.BorderWidth = 2;
            this.chBranches.CharSet = "f007";
            this.chBranches.Checked = true;
            this.chBranches.CheckedColor = System.Drawing.Color.White;
            this.chBranches.ForeColor = System.Drawing.Color.White;
            this.chBranches.IconAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.chBranches.IconColor = System.Drawing.SystemColors.ControlText;
            this.chBranches.IconSize = 15F;
            this.chBranches.IconStyle = FontAwesomeStyle.Solid;
            this.chBranches.Location = new System.Drawing.Point(157, 11);
            this.chBranches.Name = "chBranches";
            this.chBranches.PaddingIcon = new System.Windows.Forms.Padding(0, 3, 0, 0);
            this.chBranches.PaddingText = new System.Windows.Forms.Padding(0, 0, 15, 0);
            this.chBranches.Radius = 8;
            this.chBranches.Shape = BaseControls.GreenShape.Polygon;
            this.chBranches.Side = 8;
            this.chBranches.Size = new System.Drawing.Size(81, 25);
            this.chBranches.Style = Green.GreenCheckBox.MyEnum2.Defulat;
            this.chBranches.TabIndex = 0;
            this.chBranches.Tag = "Active";
            this.chBranches.Text = "تفعيل";
            this.chBranches.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            this.chBranches.UnCheckedColor = System.Drawing.Color.White;
            // 
            // pDocumentTypeNames
            // 
            this.pDocumentTypeNames.ArrowColor = System.Drawing.Color.White;
            this.pDocumentTypeNames.BackgroundColor = System.Drawing.Color.Transparent;
            this.pDocumentTypeNames.BorderColor = System.Drawing.SystemColors.ControlText;
            this.pDocumentTypeNames.BorderWidth = 1;
            this.pDocumentTypeNames.Controls.Add(this.chDebit);
            this.pDocumentTypeNames.Controls.Add(this.chCredit);
            this.pDocumentTypeNames.Controls.Add(this.chSale);
            this.pDocumentTypeNames.Controls.Add(this.chStores);
            this.pDocumentTypeNames.CurrentHeight = 98;
            this.pDocumentTypeNames.Extendable = true;
            this.pDocumentTypeNames.HeaderBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.pDocumentTypeNames.HeaderForeColor = System.Drawing.Color.White;
            this.pDocumentTypeNames.HeaderHeight = 45;
            this.pDocumentTypeNames.IsOpen = false;
            this.pDocumentTypeNames.Location = new System.Drawing.Point(13, 166);
            this.pDocumentTypeNames.Name = "pDocumentTypeNames";
            this.pDocumentTypeNames.PaddingText = new System.Windows.Forms.Padding(0);
            this.pDocumentTypeNames.Radius = 10;
            this.pDocumentTypeNames.Shape = BaseContaner.GreenShape.Rectangl;
            this.pDocumentTypeNames.Side = 8;
            this.pDocumentTypeNames.Size = new System.Drawing.Size(248, 45);
            this.pDocumentTypeNames.StoredHeight = 125;
            this.pDocumentTypeNames.TabIndex = 506;
            this.pDocumentTypeNames.Text = "نوع الفاتورة";
            this.pDocumentTypeNames.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // chDebit
            // 
            this.chDebit.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(101)))), ((int)(((byte)(130)))));
            this.chDebit.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(101)))), ((int)(((byte)(130)))));
            this.chDebit.BorderWidth = 2;
            this.chDebit.CharSet = "f007";
            this.chDebit.Checked = true;
            this.chDebit.CheckedColor = System.Drawing.SystemColors.ControlText;
            this.chDebit.Font = new System.Drawing.Font("Cairo", 10F, System.Drawing.FontStyle.Bold);
            this.chDebit.IconAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.chDebit.IconColor = System.Drawing.SystemColors.ControlText;
            this.chDebit.IconSize = 12F;
            this.chDebit.IconStyle = FontAwesomeStyle.Solid;
            this.chDebit.Location = new System.Drawing.Point(139, 85);
            this.chDebit.Name = "chDebit";
            this.chDebit.PaddingIcon = new System.Windows.Forms.Padding(0, 3, 0, 0);
            this.chDebit.PaddingText = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.chDebit.Radius = 10;
            this.chDebit.Shape = BaseControls.GreenShape.Polygon;
            this.chDebit.Side = 8;
            this.chDebit.Size = new System.Drawing.Size(99, 28);
            this.chDebit.Style = Green.GreenCheckBox.MyEnum2.Defulat;
            this.chDebit.TabIndex = 1;
            this.chDebit.Tag = "D";
            this.chDebit.Text = "اشعار اضافة";
            this.chDebit.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            this.chDebit.UnCheckedColor = System.Drawing.SystemColors.ControlText;
            // 
            // chCredit
            // 
            this.chCredit.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(101)))), ((int)(((byte)(130)))));
            this.chCredit.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(101)))), ((int)(((byte)(130)))));
            this.chCredit.BorderWidth = 2;
            this.chCredit.CharSet = "f007";
            this.chCredit.Checked = true;
            this.chCredit.CheckedColor = System.Drawing.SystemColors.ControlText;
            this.chCredit.Font = new System.Drawing.Font("Cairo", 10F, System.Drawing.FontStyle.Bold);
            this.chCredit.IconAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.chCredit.IconColor = System.Drawing.SystemColors.ControlText;
            this.chCredit.IconSize = 12F;
            this.chCredit.IconStyle = FontAwesomeStyle.Solid;
            this.chCredit.Location = new System.Drawing.Point(12, 48);
            this.chCredit.Name = "chCredit";
            this.chCredit.PaddingIcon = new System.Windows.Forms.Padding(0, 3, 0, 0);
            this.chCredit.PaddingText = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.chCredit.Radius = 10;
            this.chCredit.Shape = BaseControls.GreenShape.Polygon;
            this.chCredit.Side = 8;
            this.chCredit.Size = new System.Drawing.Size(99, 28);
            this.chCredit.Style = Green.GreenCheckBox.MyEnum2.Defulat;
            this.chCredit.TabIndex = 1;
            this.chCredit.Tag = "C";
            this.chCredit.Text = "اشعار خصم";
            this.chCredit.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            this.chCredit.UnCheckedColor = System.Drawing.SystemColors.ControlText;
            // 
            // chSale
            // 
            this.chSale.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(101)))), ((int)(((byte)(130)))));
            this.chSale.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(101)))), ((int)(((byte)(130)))));
            this.chSale.BorderWidth = 2;
            this.chSale.CharSet = "f007";
            this.chSale.Checked = true;
            this.chSale.CheckedColor = System.Drawing.SystemColors.ControlText;
            this.chSale.Font = new System.Drawing.Font("Cairo", 10F, System.Drawing.FontStyle.Bold);
            this.chSale.IconAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.chSale.IconColor = System.Drawing.SystemColors.ControlText;
            this.chSale.IconSize = 12F;
            this.chSale.IconStyle = FontAwesomeStyle.Solid;
            this.chSale.Location = new System.Drawing.Point(139, 48);
            this.chSale.Name = "chSale";
            this.chSale.PaddingIcon = new System.Windows.Forms.Padding(0, 3, 0, 0);
            this.chSale.PaddingText = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.chSale.Radius = 10;
            this.chSale.Shape = BaseControls.GreenShape.Polygon;
            this.chSale.Side = 8;
            this.chSale.Size = new System.Drawing.Size(99, 28);
            this.chSale.Style = Green.GreenCheckBox.MyEnum2.Defulat;
            this.chSale.TabIndex = 1;
            this.chSale.Tag = "I";
            this.chSale.Text = "فاتورة بيع";
            this.chSale.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            this.chSale.UnCheckedColor = System.Drawing.SystemColors.ControlText;
            // 
            // chStores
            // 
            this.chStores.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.chStores.BackgroundColor = System.Drawing.Color.White;
            this.chStores.BorderColor = System.Drawing.Color.White;
            this.chStores.BorderWidth = 2;
            this.chStores.CharSet = "f007";
            this.chStores.Checked = true;
            this.chStores.CheckedColor = System.Drawing.Color.White;
            this.chStores.ForeColor = System.Drawing.Color.White;
            this.chStores.IconAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.chStores.IconColor = System.Drawing.SystemColors.ControlText;
            this.chStores.IconSize = 15F;
            this.chStores.IconStyle = FontAwesomeStyle.Solid;
            this.chStores.Location = new System.Drawing.Point(157, 10);
            this.chStores.Name = "chStores";
            this.chStores.PaddingIcon = new System.Windows.Forms.Padding(0, 3, 0, 0);
            this.chStores.PaddingText = new System.Windows.Forms.Padding(0, 0, 15, 0);
            this.chStores.Radius = 8;
            this.chStores.Shape = BaseControls.GreenShape.Polygon;
            this.chStores.Side = 8;
            this.chStores.Size = new System.Drawing.Size(81, 25);
            this.chStores.Style = Green.GreenCheckBox.MyEnum2.Defulat;
            this.chStores.TabIndex = 0;
            this.chStores.Tag = "Active";
            this.chStores.Text = "تفعيل";
            this.chStores.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            this.chStores.UnCheckedColor = System.Drawing.Color.White;
            // 
            // pStatuses
            // 
            this.pStatuses.ArrowColor = System.Drawing.Color.White;
            this.pStatuses.BackgroundColor = System.Drawing.Color.Transparent;
            this.pStatuses.BorderColor = System.Drawing.SystemColors.ControlText;
            this.pStatuses.BorderWidth = 1;
            this.pStatuses.Controls.Add(this.chCategories);
            this.pStatuses.Controls.Add(this.chRejected);
            this.pStatuses.Controls.Add(this.chCancelled);
            this.pStatuses.Controls.Add(this.chInvalid);
            this.pStatuses.Controls.Add(this.chValid);
            this.pStatuses.CurrentHeight = 105;
            this.pStatuses.Extendable = true;
            this.pStatuses.HeaderBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.pStatuses.HeaderForeColor = System.Drawing.Color.White;
            this.pStatuses.HeaderHeight = 45;
            this.pStatuses.IsOpen = false;
            this.pStatuses.Location = new System.Drawing.Point(13, 217);
            this.pStatuses.Name = "pStatuses";
            this.pStatuses.PaddingText = new System.Windows.Forms.Padding(0);
            this.pStatuses.Radius = 10;
            this.pStatuses.Shape = BaseContaner.GreenShape.Rectangl;
            this.pStatuses.Side = 8;
            this.pStatuses.Size = new System.Drawing.Size(248, 45);
            this.pStatuses.StoredHeight = 121;
            this.pStatuses.TabIndex = 508;
            this.pStatuses.Text = "حالة الفاتورة";
            this.pStatuses.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // chCategories
            // 
            this.chCategories.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.chCategories.BackgroundColor = System.Drawing.Color.White;
            this.chCategories.BorderColor = System.Drawing.Color.White;
            this.chCategories.BorderWidth = 2;
            this.chCategories.CharSet = "f007";
            this.chCategories.Checked = true;
            this.chCategories.CheckedColor = System.Drawing.Color.White;
            this.chCategories.ForeColor = System.Drawing.Color.White;
            this.chCategories.IconAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.chCategories.IconColor = System.Drawing.SystemColors.ControlText;
            this.chCategories.IconSize = 15F;
            this.chCategories.IconStyle = FontAwesomeStyle.Solid;
            this.chCategories.Location = new System.Drawing.Point(157, 12);
            this.chCategories.Name = "chCategories";
            this.chCategories.PaddingIcon = new System.Windows.Forms.Padding(0, 3, 0, 0);
            this.chCategories.PaddingText = new System.Windows.Forms.Padding(0, 0, 15, 0);
            this.chCategories.Radius = 8;
            this.chCategories.Shape = BaseControls.GreenShape.Polygon;
            this.chCategories.Side = 8;
            this.chCategories.Size = new System.Drawing.Size(81, 25);
            this.chCategories.Style = Green.GreenCheckBox.MyEnum2.Defulat;
            this.chCategories.TabIndex = 0;
            this.chCategories.Tag = "Active";
            this.chCategories.Text = "تفعيل";
            this.chCategories.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            this.chCategories.UnCheckedColor = System.Drawing.Color.White;
            // 
            // chRejected
            // 
            this.chRejected.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(101)))), ((int)(((byte)(130)))));
            this.chRejected.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(101)))), ((int)(((byte)(130)))));
            this.chRejected.BorderWidth = 2;
            this.chRejected.CharSet = "f007";
            this.chRejected.Checked = true;
            this.chRejected.CheckedColor = System.Drawing.SystemColors.ControlText;
            this.chRejected.Font = new System.Drawing.Font("Cairo", 10F, System.Drawing.FontStyle.Bold);
            this.chRejected.IconAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.chRejected.IconColor = System.Drawing.SystemColors.ControlText;
            this.chRejected.IconSize = 12F;
            this.chRejected.IconStyle = FontAwesomeStyle.Solid;
            this.chRejected.Location = new System.Drawing.Point(12, 82);
            this.chRejected.Name = "chRejected";
            this.chRejected.PaddingIcon = new System.Windows.Forms.Padding(0, 3, 0, 0);
            this.chRejected.PaddingText = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.chRejected.Radius = 10;
            this.chRejected.Shape = BaseControls.GreenShape.Polygon;
            this.chRejected.Side = 8;
            this.chRejected.Size = new System.Drawing.Size(99, 28);
            this.chRejected.Style = Green.GreenCheckBox.MyEnum2.Defulat;
            this.chRejected.TabIndex = 1;
            this.chRejected.Tag = "Rejected";
            this.chRejected.Text = "مرفوضة";
            this.chRejected.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            this.chRejected.UnCheckedColor = System.Drawing.SystemColors.ControlText;
            // 
            // chCancelled
            // 
            this.chCancelled.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(101)))), ((int)(((byte)(130)))));
            this.chCancelled.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(101)))), ((int)(((byte)(130)))));
            this.chCancelled.BorderWidth = 2;
            this.chCancelled.CharSet = "f007";
            this.chCancelled.Checked = true;
            this.chCancelled.CheckedColor = System.Drawing.SystemColors.ControlText;
            this.chCancelled.Font = new System.Drawing.Font("Cairo", 10F, System.Drawing.FontStyle.Bold);
            this.chCancelled.IconAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.chCancelled.IconColor = System.Drawing.SystemColors.ControlText;
            this.chCancelled.IconSize = 12F;
            this.chCancelled.IconStyle = FontAwesomeStyle.Solid;
            this.chCancelled.Location = new System.Drawing.Point(139, 82);
            this.chCancelled.Name = "chCancelled";
            this.chCancelled.PaddingIcon = new System.Windows.Forms.Padding(0, 3, 0, 0);
            this.chCancelled.PaddingText = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.chCancelled.Radius = 10;
            this.chCancelled.Shape = BaseControls.GreenShape.Polygon;
            this.chCancelled.Side = 8;
            this.chCancelled.Size = new System.Drawing.Size(99, 28);
            this.chCancelled.Style = Green.GreenCheckBox.MyEnum2.Defulat;
            this.chCancelled.TabIndex = 1;
            this.chCancelled.Tag = "Cancelled";
            this.chCancelled.Text = "ملغية";
            this.chCancelled.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            this.chCancelled.UnCheckedColor = System.Drawing.SystemColors.ControlText;
            // 
            // chInvalid
            // 
            this.chInvalid.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(101)))), ((int)(((byte)(130)))));
            this.chInvalid.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(101)))), ((int)(((byte)(130)))));
            this.chInvalid.BorderWidth = 2;
            this.chInvalid.CharSet = "f007";
            this.chInvalid.Checked = true;
            this.chInvalid.CheckedColor = System.Drawing.SystemColors.ControlText;
            this.chInvalid.Font = new System.Drawing.Font("Cairo", 10F, System.Drawing.FontStyle.Bold);
            this.chInvalid.IconAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.chInvalid.IconColor = System.Drawing.SystemColors.ControlText;
            this.chInvalid.IconSize = 12F;
            this.chInvalid.IconStyle = FontAwesomeStyle.Solid;
            this.chInvalid.Location = new System.Drawing.Point(12, 48);
            this.chInvalid.Name = "chInvalid";
            this.chInvalid.PaddingIcon = new System.Windows.Forms.Padding(0, 3, 0, 0);
            this.chInvalid.PaddingText = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.chInvalid.Radius = 10;
            this.chInvalid.Shape = BaseControls.GreenShape.Polygon;
            this.chInvalid.Side = 8;
            this.chInvalid.Size = new System.Drawing.Size(99, 28);
            this.chInvalid.Style = Green.GreenCheckBox.MyEnum2.Defulat;
            this.chInvalid.TabIndex = 1;
            this.chInvalid.Tag = "Invalid";
            this.chInvalid.Text = "غير صحيحة";
            this.chInvalid.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            this.chInvalid.UnCheckedColor = System.Drawing.SystemColors.ControlText;
            // 
            // chValid
            // 
            this.chValid.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(101)))), ((int)(((byte)(130)))));
            this.chValid.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(101)))), ((int)(((byte)(130)))));
            this.chValid.BorderWidth = 2;
            this.chValid.CharSet = "f007";
            this.chValid.Checked = true;
            this.chValid.CheckedColor = System.Drawing.SystemColors.ControlText;
            this.chValid.Font = new System.Drawing.Font("Cairo", 10F, System.Drawing.FontStyle.Bold);
            this.chValid.IconAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.chValid.IconColor = System.Drawing.SystemColors.ControlText;
            this.chValid.IconSize = 12F;
            this.chValid.IconStyle = FontAwesomeStyle.Solid;
            this.chValid.Location = new System.Drawing.Point(140, 48);
            this.chValid.Name = "chValid";
            this.chValid.PaddingIcon = new System.Windows.Forms.Padding(0, 3, 0, 0);
            this.chValid.PaddingText = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.chValid.Radius = 10;
            this.chValid.Shape = BaseControls.GreenShape.Polygon;
            this.chValid.Side = 8;
            this.chValid.Size = new System.Drawing.Size(99, 28);
            this.chValid.Style = Green.GreenCheckBox.MyEnum2.Defulat;
            this.chValid.TabIndex = 1;
            this.chValid.Tag = "Valid";
            this.chValid.Text = "صحيحة";
            this.chValid.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            this.chValid.UnCheckedColor = System.Drawing.SystemColors.ControlText;
            // 
            // btnSatuts
            // 
            this.btnSatuts.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnSatuts.BackgorundColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(172)))), ((int)(((byte)(89)))));
            this.btnSatuts.BackgroundColor = System.Drawing.Color.Red;
            this.btnSatuts.BorderColor = System.Drawing.Color.Transparent;
            this.btnSatuts.BorderColorIsActive = System.Drawing.Color.Transparent;
            this.btnSatuts.BorderWidth = 0;
            this.btnSatuts.CharSet = "f002";
            this.btnSatuts.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSatuts.Enabled = false;
            this.btnSatuts.ForeColor = System.Drawing.Color.White;
            this.btnSatuts.IconAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnSatuts.IconColor = System.Drawing.Color.White;
            this.btnSatuts.IconColorIsActive = System.Drawing.Color.White;
            this.btnSatuts.IconIsShow = false;
            this.btnSatuts.IconSize = 10F;
            this.btnSatuts.IconStyle = FontAwesomeStyle.Solid;
            this.btnSatuts.Location = new System.Drawing.Point(15, 609);
            this.btnSatuts.Name = "btnSatuts";
            this.btnSatuts.PaddingIcon = new System.Windows.Forms.Padding(0, 2, 0, 0);
            this.btnSatuts.PaddingText = new System.Windows.Forms.Padding(0);
            this.btnSatuts.Radius = 200;
            this.btnSatuts.Shape = BaseControls.GreenShape.Round;
            this.btnSatuts.Side = 8;
            this.btnSatuts.Size = new System.Drawing.Size(15, 15);
            this.btnSatuts.TabIndex = 505;
            this.btnSatuts.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnSatuts.TextColorIsActive = System.Drawing.Color.White;
            // 
            // label3
            // 
            this.label3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(38, 605);
            this.label3.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(45, 26);
            this.label3.TabIndex = 504;
            this.label3.Text = "الحالة";
            // 
            // greenPanelHeader2
            // 
            this.greenPanelHeader2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.greenPanelHeader2.ArrowColor = System.Drawing.Color.Black;
            this.greenPanelHeader2.BackgroundColor = System.Drawing.Color.Transparent;
            this.greenPanelHeader2.BorderColor = System.Drawing.SystemColors.ControlText;
            this.greenPanelHeader2.BorderWidth = 1;
            this.greenPanelHeader2.Controls.Add(this.label2);
            this.greenPanelHeader2.Controls.Add(this.txtCount);
            this.greenPanelHeader2.Controls.Add(this.dataGridView1);
            this.greenPanelHeader2.CurrentHeight = 0;
            this.greenPanelHeader2.Extendable = false;
            this.greenPanelHeader2.HeaderBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.greenPanelHeader2.HeaderForeColor = System.Drawing.Color.White;
            this.greenPanelHeader2.HeaderHeight = 45;
            this.greenPanelHeader2.IsOpen = true;
            this.greenPanelHeader2.Location = new System.Drawing.Point(6, 64);
            this.greenPanelHeader2.Name = "greenPanelHeader2";
            this.greenPanelHeader2.PaddingText = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.greenPanelHeader2.Radius = 10;
            this.greenPanelHeader2.Shape = BaseContaner.GreenShape.Rectangl;
            this.greenPanelHeader2.Side = 8;
            this.greenPanelHeader2.Size = new System.Drawing.Size(858, 508);
            this.greenPanelHeader2.StoredHeight = 508;
            this.greenPanelHeader2.TabIndex = 506;
            this.greenPanelHeader2.Text = "البيانات";
            this.greenPanelHeader2.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(107, 8);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(57, 26);
            this.label2.TabIndex = 513;
            this.label2.Text = "الصفحة";
            // 
            // txtCount
            // 
            this.txtCount.Location = new System.Drawing.Point(9, 6);
            this.txtCount.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.txtCount.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.txtCount.Name = "txtCount";
            this.txtCount.Size = new System.Drawing.Size(92, 32);
            this.txtCount.TabIndex = 512;
            this.txtCount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtCount.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.txtCount.ValueChanged += new System.EventHandler(this.txtCount_ValueChanged);
            // 
            // statusStrip1
            // 
            this.statusStrip1.Font = new System.Drawing.Font("Cairo", 10F, System.Drawing.FontStyle.Bold);
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabel1,
            this.txtTotalCount,
            this.toolStripStatusLabel2,
            this.txtTotalPages});
            this.statusStrip1.Location = new System.Drawing.Point(0, 601);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.statusStrip1.Size = new System.Drawing.Size(1187, 31);
            this.statusStrip1.TabIndex = 511;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // toolStripStatusLabel1
            // 
            this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            this.toolStripStatusLabel1.Size = new System.Drawing.Size(87, 26);
            this.toolStripStatusLabel1.Text = "عدد الملفات";
            // 
            // txtTotalCount
            // 
            this.txtTotalCount.Name = "txtTotalCount";
            this.txtTotalCount.Size = new System.Drawing.Size(28, 26);
            this.txtTotalCount.Text = "00";
            // 
            // toolStripStatusLabel2
            // 
            this.toolStripStatusLabel2.Name = "toolStripStatusLabel2";
            this.toolStripStatusLabel2.Size = new System.Drawing.Size(93, 26);
            this.toolStripStatusLabel2.Text = "عدد الصفحات";
            // 
            // txtTotalPages
            // 
            this.txtTotalPages.Name = "txtTotalPages";
            this.txtTotalPages.Size = new System.Drawing.Size(20, 26);
            this.txtTotalPages.Text = "0";
            // 
            // frmRequestDocumentPackage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1187, 632);
            this.Controls.Add(this.btnSatuts);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.greenPanelHeader2);
            this.Controls.Add(this.greenPanelHeader1);
            this.Name = "frmRequestDocumentPackage";
            this.Text = "حزمة من الفواتير";
            this.Load += new System.EventHandler(this.frmRequestDocumentPackage_Load);
            this.Shown += new System.EventHandler(this.frmRequestDocumentPackage_Shown);
            this.Controls.SetChildIndex(this.greenPanelHeader1, 0);
            this.Controls.SetChildIndex(this.greenPanelHeader2, 0);
            this.Controls.SetChildIndex(this.statusStrip1, 0);
            this.Controls.SetChildIndex(this.label3, 0);
            this.Controls.SetChildIndex(this.btnSatuts, 0);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.greenPanelHeader1.ResumeLayout(false);
            this.flowLayoutPanel1.ResumeLayout(false);
            this.pDate.ResumeLayout(false);
            this.pSize.ResumeLayout(false);
            this.pFileFormat.ResumeLayout(false);
            this.pDocumentTypeNames.ResumeLayout(false);
            this.pStatuses.ResumeLayout(false);
            this.greenPanelHeader2.ResumeLayout(false);
            this.greenPanelHeader2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtCount)).EndInit();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private Green.GreenPanelHeader greenPanelHeader1;
        public Green.GreenButton btnShow;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private Green.GreenPanelHeader pDate;
        private System.Windows.Forms.MonthCalendar monthCalendar2;
        private Green.GreenCheckBox chDate;
        private Green.GreenPanelHeader pFileFormat;
        private Green.GreenCheckBox chBranches;
        private Green.GreenPanelHeader pDocumentTypeNames;
        private Green.GreenCheckBox chStores;
        private Green.GreenPanelHeader pStatuses;
        private Green.GreenCheckBox chCategories;
        private Green.GreenCheckBox chSale;
        private Green.GreenRadioButton rbXml;
        private Green.GreenRadioButton rbJson;
        private Green.GreenCheckBox chDebit;
        private Green.GreenCheckBox chCredit;
        private Green.GreenCheckBox chRejected;
        private Green.GreenCheckBox chCancelled;
        private Green.GreenCheckBox chInvalid;
        private Green.GreenCheckBox chValid;
        private Green.GreenPanelHeader pSize;
        private Green.GreenRadioButton rbFull;
        private Green.GreenRadioButton rbSummary;
        private Green.GreenCheckBox greenCheckBox1;
        public Green.GreenButton btnSatuts;
        private System.Windows.Forms.Label label3;
        private Green.GreenRadioButton rbCSV;
        private Green.GreenPanelHeader greenPanelHeader2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Status;
        private System.Windows.Forms.DataGridViewTextBoxColumn Download;
        private System.Windows.Forms.DataGridViewTextBoxColumn RequestId;
        private System.Windows.Forms.DataGridViewTextBoxColumn Date;
        private System.Windows.Forms.DataGridViewTextBoxColumn TypeOfDocument;
        private System.Windows.Forms.DataGridViewTextBoxColumn DocumentStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn Format;
        private System.Windows.Forms.DataGridViewTextBoxColumn Types;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown txtCount;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;
        private System.Windows.Forms.ToolStripStatusLabel txtTotalCount;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel2;
        private System.Windows.Forms.ToolStripStatusLabel txtTotalPages;
    }
}