
namespace EReceipt.Forms.ShowInvoice
{
    partial class frmRequestReceiptPackage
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
            this.DateFrom = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DateTo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SubmissionDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ExpireDate1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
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
            this.rbJson = new Green.GreenRadioButton();
            this.chBranches = new Green.GreenCheckBox();
            this.pDocumentTypeNames = new Green.GreenPanelHeader();
            this.chCredit = new Green.GreenCheckBox();
            this.chSale = new Green.GreenCheckBox();
            this.chStores = new Green.GreenCheckBox();
            this.pPosSerial = new Green.GreenPanelHeader();
            this.txtPosSerial = new Green.GreenTextBox();
            this.chPosSerial = new Green.GreenCheckBox();
            this.pBranch = new Green.GreenPanelHeader();
            this.txtBranch = new Green.GreenTextBox();
            this.chBranch = new Green.GreenCheckBox();
            this.pCustomer = new Green.GreenPanelHeader();
            this.txtCustomer = new Green.GreenTextBox();
            this.chCustomer = new Green.GreenCheckBox();
            this.pSubmissionUUID = new Green.GreenPanelHeader();
            this.txtSubmissionUUID = new Green.GreenTextBox();
            this.chSubmissionUUID = new Green.GreenCheckBox();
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
            this.pPosSerial.SuspendLayout();
            this.pBranch.SuspendLayout();
            this.pCustomer.SuspendLayout();
            this.pSubmissionUUID.SuspendLayout();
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
            this.DateFrom,
            this.DateTo,
            this.SubmissionDate,
            this.ExpireDate1,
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
            this.dataGridView1.Size = new System.Drawing.Size(778, 576);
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
            this.Download.MinimumWidth = 75;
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
            // DateFrom
            // 
            this.DateFrom.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.DateFrom.HeaderText = "Date From";
            this.DateFrom.Name = "DateFrom";
            this.DateFrom.ReadOnly = true;
            this.DateFrom.Width = 102;
            // 
            // DateTo
            // 
            this.DateTo.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.DateTo.HeaderText = "Date To";
            this.DateTo.Name = "DateTo";
            this.DateTo.ReadOnly = true;
            this.DateTo.Width = 84;
            // 
            // SubmissionDate
            // 
            this.SubmissionDate.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.SubmissionDate.HeaderText = "Submission Date";
            this.SubmissionDate.Name = "SubmissionDate";
            this.SubmissionDate.ReadOnly = true;
            this.SubmissionDate.Width = 144;
            // 
            // ExpireDate1
            // 
            this.ExpireDate1.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.ExpireDate1.HeaderText = "Expire Date";
            this.ExpireDate1.Name = "ExpireDate1";
            this.ExpireDate1.ReadOnly = true;
            this.ExpireDate1.Width = 110;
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
            this.greenPanelHeader1.Location = new System.Drawing.Point(820, 64);
            this.greenPanelHeader1.Name = "greenPanelHeader1";
            this.greenPanelHeader1.PaddingText = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.greenPanelHeader1.Radius = 10;
            this.greenPanelHeader1.Shape = BaseContaner.GreenShape.Rectangl;
            this.greenPanelHeader1.Side = 8;
            this.greenPanelHeader1.Size = new System.Drawing.Size(305, 637);
            this.greenPanelHeader1.StoredHeight = 637;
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
            this.flowLayoutPanel1.Controls.Add(this.pPosSerial);
            this.flowLayoutPanel1.Controls.Add(this.pBranch);
            this.flowLayoutPanel1.Controls.Add(this.pCustomer);
            this.flowLayoutPanel1.Controls.Add(this.pSubmissionUUID);
            this.flowLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowLayoutPanel1.Location = new System.Drawing.Point(1, 45);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Padding = new System.Windows.Forms.Padding(10);
            this.flowLayoutPanel1.Size = new System.Drawing.Size(303, 591);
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
            this.pFileFormat.StoredHeight = 95;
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
            this.rbCSV.Location = new System.Drawing.Point(17, 53);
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
            this.pDocumentTypeNames.StoredHeight = 88;
            this.pDocumentTypeNames.TabIndex = 506;
            this.pDocumentTypeNames.Text = "النوع";
            this.pDocumentTypeNames.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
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
            this.chCredit.Tag = "S";
            this.chCredit.Text = "مرتجع";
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
            this.chSale.Tag = "R";
            this.chSale.Text = "ايصال بيع";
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
            // pPosSerial
            // 
            this.pPosSerial.ArrowColor = System.Drawing.Color.White;
            this.pPosSerial.BackgroundColor = System.Drawing.Color.Transparent;
            this.pPosSerial.BorderColor = System.Drawing.SystemColors.ControlText;
            this.pPosSerial.BorderWidth = 1;
            this.pPosSerial.Controls.Add(this.txtPosSerial);
            this.pPosSerial.Controls.Add(this.chPosSerial);
            this.pPosSerial.CurrentHeight = 105;
            this.pPosSerial.Extendable = true;
            this.pPosSerial.HeaderBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.pPosSerial.HeaderForeColor = System.Drawing.Color.White;
            this.pPosSerial.HeaderHeight = 45;
            this.pPosSerial.IsOpen = false;
            this.pPosSerial.Location = new System.Drawing.Point(13, 217);
            this.pPosSerial.Name = "pPosSerial";
            this.pPosSerial.PaddingText = new System.Windows.Forms.Padding(0);
            this.pPosSerial.Radius = 10;
            this.pPosSerial.Shape = BaseContaner.GreenShape.Rectangl;
            this.pPosSerial.Side = 8;
            this.pPosSerial.Size = new System.Drawing.Size(248, 45);
            this.pPosSerial.StoredHeight = 94;
            this.pPosSerial.TabIndex = 508;
            this.pPosSerial.Text = "Pos Serial";
            this.pPosSerial.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtPosSerial
            // 
            this.txtPosSerial.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtPosSerial.BackgroundColor = System.Drawing.Color.Gainsboro;
            this.txtPosSerial.BackgroundColorIsActive = System.Drawing.Color.Empty;
            this.txtPosSerial.BorderColor = System.Drawing.Color.Gainsboro;
            this.txtPosSerial.BorderIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(80)))), ((int)(((byte)(111)))));
            this.txtPosSerial.BorderWidth = 2;
            this.txtPosSerial.CharSet = "f007";
            this.txtPosSerial.IconAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.txtPosSerial.IconColor = System.Drawing.Color.Gainsboro;
            this.txtPosSerial.IconColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(80)))), ((int)(((byte)(111)))));
            this.txtPosSerial.IconIsShow = false;
            this.txtPosSerial.IconSize = 12F;
            this.txtPosSerial.IconStyle = FontAwesomeStyle.Solid;
            this.txtPosSerial.isDigital = false;
            this.txtPosSerial.LineColor = System.Drawing.Color.Empty;
            this.txtPosSerial.LineColorIsActive = System.Drawing.Color.Empty;
            this.txtPosSerial.Lines = new string[0];
            this.txtPosSerial.Location = new System.Drawing.Point(12, 48);
            this.txtPosSerial.Multiline = false;
            this.txtPosSerial.Name = "txtPosSerial";
            this.txtPosSerial.PaddingIcon = new System.Windows.Forms.Padding(10, 2, 13, 0);
            this.txtPosSerial.PaddingText = new System.Windows.Forms.Padding(5);
            this.txtPosSerial.Radius = 10;
            this.txtPosSerial.ReadOnly = false;
            this.txtPosSerial.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtPosSerial.Shape = BaseControls.GreenShape.Rectangl;
            this.txtPosSerial.Side = 8;
            this.txtPosSerial.Size = new System.Drawing.Size(226, 39);
            this.txtPosSerial.TabIndex = 3;
            this.txtPosSerial.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtPosSerial.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.txtPosSerial.TextStyle = TextStyle.Normal;
            this.txtPosSerial.UseSystemPasswordChar = false;
            this.txtPosSerial.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(166)))), ((int)(((byte)(166)))));
            this.txtPosSerial.WaterMarkText = "PosSerial";
            // 
            // chPosSerial
            // 
            this.chPosSerial.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.chPosSerial.BackgroundColor = System.Drawing.Color.White;
            this.chPosSerial.BorderColor = System.Drawing.Color.White;
            this.chPosSerial.BorderWidth = 2;
            this.chPosSerial.CharSet = "f007";
            this.chPosSerial.Checked = false;
            this.chPosSerial.CheckedColor = System.Drawing.Color.White;
            this.chPosSerial.ForeColor = System.Drawing.Color.White;
            this.chPosSerial.IconAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.chPosSerial.IconColor = System.Drawing.SystemColors.ControlText;
            this.chPosSerial.IconSize = 15F;
            this.chPosSerial.IconStyle = FontAwesomeStyle.Solid;
            this.chPosSerial.Location = new System.Drawing.Point(157, 12);
            this.chPosSerial.Name = "chPosSerial";
            this.chPosSerial.PaddingIcon = new System.Windows.Forms.Padding(0, 3, 0, 0);
            this.chPosSerial.PaddingText = new System.Windows.Forms.Padding(0, 0, 15, 0);
            this.chPosSerial.Radius = 8;
            this.chPosSerial.Shape = BaseControls.GreenShape.Polygon;
            this.chPosSerial.Side = 8;
            this.chPosSerial.Size = new System.Drawing.Size(81, 25);
            this.chPosSerial.Style = Green.GreenCheckBox.MyEnum2.Defulat;
            this.chPosSerial.TabIndex = 0;
            this.chPosSerial.Tag = "Active";
            this.chPosSerial.Text = "تفعيل";
            this.chPosSerial.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            this.chPosSerial.UnCheckedColor = System.Drawing.Color.White;
            // 
            // pBranch
            // 
            this.pBranch.ArrowColor = System.Drawing.Color.White;
            this.pBranch.BackgroundColor = System.Drawing.Color.Transparent;
            this.pBranch.BorderColor = System.Drawing.SystemColors.ControlText;
            this.pBranch.BorderWidth = 1;
            this.pBranch.Controls.Add(this.txtBranch);
            this.pBranch.Controls.Add(this.chBranch);
            this.pBranch.CurrentHeight = 105;
            this.pBranch.Extendable = true;
            this.pBranch.HeaderBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.pBranch.HeaderForeColor = System.Drawing.Color.White;
            this.pBranch.HeaderHeight = 45;
            this.pBranch.IsOpen = false;
            this.pBranch.Location = new System.Drawing.Point(13, 268);
            this.pBranch.Name = "pBranch";
            this.pBranch.PaddingText = new System.Windows.Forms.Padding(0);
            this.pBranch.Radius = 10;
            this.pBranch.Shape = BaseContaner.GreenShape.Rectangl;
            this.pBranch.Side = 8;
            this.pBranch.Size = new System.Drawing.Size(248, 45);
            this.pBranch.StoredHeight = 94;
            this.pBranch.TabIndex = 509;
            this.pBranch.Text = "الفرع";
            this.pBranch.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtBranch
            // 
            this.txtBranch.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtBranch.BackgroundColor = System.Drawing.Color.Gainsboro;
            this.txtBranch.BackgroundColorIsActive = System.Drawing.Color.Empty;
            this.txtBranch.BorderColor = System.Drawing.Color.Gainsboro;
            this.txtBranch.BorderIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(80)))), ((int)(((byte)(111)))));
            this.txtBranch.BorderWidth = 2;
            this.txtBranch.CharSet = "f007";
            this.txtBranch.IconAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.txtBranch.IconColor = System.Drawing.Color.Gainsboro;
            this.txtBranch.IconColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(80)))), ((int)(((byte)(111)))));
            this.txtBranch.IconIsShow = false;
            this.txtBranch.IconSize = 12F;
            this.txtBranch.IconStyle = FontAwesomeStyle.Solid;
            this.txtBranch.isDigital = true;
            this.txtBranch.LineColor = System.Drawing.Color.Empty;
            this.txtBranch.LineColorIsActive = System.Drawing.Color.Empty;
            this.txtBranch.Lines = new string[0];
            this.txtBranch.Location = new System.Drawing.Point(12, 48);
            this.txtBranch.Multiline = false;
            this.txtBranch.Name = "txtBranch";
            this.txtBranch.PaddingIcon = new System.Windows.Forms.Padding(10, 2, 13, 0);
            this.txtBranch.PaddingText = new System.Windows.Forms.Padding(5);
            this.txtBranch.Radius = 10;
            this.txtBranch.ReadOnly = false;
            this.txtBranch.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtBranch.Shape = BaseControls.GreenShape.Rectangl;
            this.txtBranch.Side = 8;
            this.txtBranch.Size = new System.Drawing.Size(226, 39);
            this.txtBranch.TabIndex = 3;
            this.txtBranch.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtBranch.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.txtBranch.TextStyle = TextStyle.Normal;
            this.txtBranch.UseSystemPasswordChar = false;
            this.txtBranch.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(166)))), ((int)(((byte)(166)))));
            this.txtBranch.WaterMarkText = "اكتب رقم الفرع";
            // 
            // chBranch
            // 
            this.chBranch.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.chBranch.BackgroundColor = System.Drawing.Color.White;
            this.chBranch.BorderColor = System.Drawing.Color.White;
            this.chBranch.BorderWidth = 2;
            this.chBranch.CharSet = "f007";
            this.chBranch.Checked = false;
            this.chBranch.CheckedColor = System.Drawing.Color.White;
            this.chBranch.ForeColor = System.Drawing.Color.White;
            this.chBranch.IconAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.chBranch.IconColor = System.Drawing.SystemColors.ControlText;
            this.chBranch.IconSize = 15F;
            this.chBranch.IconStyle = FontAwesomeStyle.Solid;
            this.chBranch.Location = new System.Drawing.Point(157, 12);
            this.chBranch.Name = "chBranch";
            this.chBranch.PaddingIcon = new System.Windows.Forms.Padding(0, 3, 0, 0);
            this.chBranch.PaddingText = new System.Windows.Forms.Padding(0, 0, 15, 0);
            this.chBranch.Radius = 8;
            this.chBranch.Shape = BaseControls.GreenShape.Polygon;
            this.chBranch.Side = 8;
            this.chBranch.Size = new System.Drawing.Size(81, 25);
            this.chBranch.Style = Green.GreenCheckBox.MyEnum2.Defulat;
            this.chBranch.TabIndex = 0;
            this.chBranch.Tag = "Active";
            this.chBranch.Text = "تفعيل";
            this.chBranch.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            this.chBranch.UnCheckedColor = System.Drawing.Color.White;
            // 
            // pCustomer
            // 
            this.pCustomer.ArrowColor = System.Drawing.Color.White;
            this.pCustomer.BackgroundColor = System.Drawing.Color.Transparent;
            this.pCustomer.BorderColor = System.Drawing.SystemColors.ControlText;
            this.pCustomer.BorderWidth = 1;
            this.pCustomer.Controls.Add(this.txtCustomer);
            this.pCustomer.Controls.Add(this.chCustomer);
            this.pCustomer.CurrentHeight = 105;
            this.pCustomer.Extendable = true;
            this.pCustomer.HeaderBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.pCustomer.HeaderForeColor = System.Drawing.Color.White;
            this.pCustomer.HeaderHeight = 45;
            this.pCustomer.IsOpen = false;
            this.pCustomer.Location = new System.Drawing.Point(13, 319);
            this.pCustomer.Name = "pCustomer";
            this.pCustomer.PaddingText = new System.Windows.Forms.Padding(0);
            this.pCustomer.Radius = 10;
            this.pCustomer.Shape = BaseContaner.GreenShape.Rectangl;
            this.pCustomer.Side = 8;
            this.pCustomer.Size = new System.Drawing.Size(248, 45);
            this.pCustomer.StoredHeight = 94;
            this.pCustomer.TabIndex = 510;
            this.pCustomer.Text = "العميل";
            this.pCustomer.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtCustomer
            // 
            this.txtCustomer.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtCustomer.BackgroundColor = System.Drawing.Color.Gainsboro;
            this.txtCustomer.BackgroundColorIsActive = System.Drawing.Color.Empty;
            this.txtCustomer.BorderColor = System.Drawing.Color.Gainsboro;
            this.txtCustomer.BorderIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(80)))), ((int)(((byte)(111)))));
            this.txtCustomer.BorderWidth = 2;
            this.txtCustomer.CharSet = "f007";
            this.txtCustomer.IconAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.txtCustomer.IconColor = System.Drawing.Color.Gainsboro;
            this.txtCustomer.IconColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(80)))), ((int)(((byte)(111)))));
            this.txtCustomer.IconIsShow = false;
            this.txtCustomer.IconSize = 12F;
            this.txtCustomer.IconStyle = FontAwesomeStyle.Solid;
            this.txtCustomer.isDigital = true;
            this.txtCustomer.LineColor = System.Drawing.Color.Empty;
            this.txtCustomer.LineColorIsActive = System.Drawing.Color.Empty;
            this.txtCustomer.Lines = new string[0];
            this.txtCustomer.Location = new System.Drawing.Point(12, 48);
            this.txtCustomer.Multiline = false;
            this.txtCustomer.Name = "txtCustomer";
            this.txtCustomer.PaddingIcon = new System.Windows.Forms.Padding(10, 2, 13, 0);
            this.txtCustomer.PaddingText = new System.Windows.Forms.Padding(5);
            this.txtCustomer.Radius = 10;
            this.txtCustomer.ReadOnly = false;
            this.txtCustomer.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtCustomer.Shape = BaseControls.GreenShape.Rectangl;
            this.txtCustomer.Side = 8;
            this.txtCustomer.Size = new System.Drawing.Size(226, 39);
            this.txtCustomer.TabIndex = 3;
            this.txtCustomer.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtCustomer.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.txtCustomer.TextStyle = TextStyle.Normal;
            this.txtCustomer.UseSystemPasswordChar = false;
            this.txtCustomer.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(166)))), ((int)(((byte)(166)))));
            this.txtCustomer.WaterMarkText = "اكتب الرقم الضريبيي للعميل";
            // 
            // chCustomer
            // 
            this.chCustomer.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.chCustomer.BackgroundColor = System.Drawing.Color.White;
            this.chCustomer.BorderColor = System.Drawing.Color.White;
            this.chCustomer.BorderWidth = 2;
            this.chCustomer.CharSet = "f007";
            this.chCustomer.Checked = false;
            this.chCustomer.CheckedColor = System.Drawing.Color.White;
            this.chCustomer.ForeColor = System.Drawing.Color.White;
            this.chCustomer.IconAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.chCustomer.IconColor = System.Drawing.SystemColors.ControlText;
            this.chCustomer.IconSize = 15F;
            this.chCustomer.IconStyle = FontAwesomeStyle.Solid;
            this.chCustomer.Location = new System.Drawing.Point(157, 12);
            this.chCustomer.Name = "chCustomer";
            this.chCustomer.PaddingIcon = new System.Windows.Forms.Padding(0, 3, 0, 0);
            this.chCustomer.PaddingText = new System.Windows.Forms.Padding(0, 0, 15, 0);
            this.chCustomer.Radius = 8;
            this.chCustomer.Shape = BaseControls.GreenShape.Polygon;
            this.chCustomer.Side = 8;
            this.chCustomer.Size = new System.Drawing.Size(81, 25);
            this.chCustomer.Style = Green.GreenCheckBox.MyEnum2.Defulat;
            this.chCustomer.TabIndex = 0;
            this.chCustomer.Tag = "Active";
            this.chCustomer.Text = "تفعيل";
            this.chCustomer.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            this.chCustomer.UnCheckedColor = System.Drawing.Color.White;
            // 
            // pSubmissionUUID
            // 
            this.pSubmissionUUID.ArrowColor = System.Drawing.Color.White;
            this.pSubmissionUUID.BackgroundColor = System.Drawing.Color.Transparent;
            this.pSubmissionUUID.BorderColor = System.Drawing.SystemColors.ControlText;
            this.pSubmissionUUID.BorderWidth = 1;
            this.pSubmissionUUID.Controls.Add(this.txtSubmissionUUID);
            this.pSubmissionUUID.Controls.Add(this.chSubmissionUUID);
            this.pSubmissionUUID.CurrentHeight = 105;
            this.pSubmissionUUID.Extendable = true;
            this.pSubmissionUUID.HeaderBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.pSubmissionUUID.HeaderForeColor = System.Drawing.Color.White;
            this.pSubmissionUUID.HeaderHeight = 45;
            this.pSubmissionUUID.IsOpen = false;
            this.pSubmissionUUID.Location = new System.Drawing.Point(13, 370);
            this.pSubmissionUUID.Name = "pSubmissionUUID";
            this.pSubmissionUUID.PaddingText = new System.Windows.Forms.Padding(0);
            this.pSubmissionUUID.Radius = 10;
            this.pSubmissionUUID.Shape = BaseContaner.GreenShape.Rectangl;
            this.pSubmissionUUID.Side = 8;
            this.pSubmissionUUID.Size = new System.Drawing.Size(248, 45);
            this.pSubmissionUUID.StoredHeight = 94;
            this.pSubmissionUUID.TabIndex = 511;
            this.pSubmissionUUID.Text = "SubmissionUUID";
            this.pSubmissionUUID.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtSubmissionUUID
            // 
            this.txtSubmissionUUID.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSubmissionUUID.BackgroundColor = System.Drawing.Color.Gainsboro;
            this.txtSubmissionUUID.BackgroundColorIsActive = System.Drawing.Color.Empty;
            this.txtSubmissionUUID.BorderColor = System.Drawing.Color.Gainsboro;
            this.txtSubmissionUUID.BorderIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(80)))), ((int)(((byte)(111)))));
            this.txtSubmissionUUID.BorderWidth = 2;
            this.txtSubmissionUUID.CharSet = "f007";
            this.txtSubmissionUUID.IconAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.txtSubmissionUUID.IconColor = System.Drawing.Color.Gainsboro;
            this.txtSubmissionUUID.IconColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(80)))), ((int)(((byte)(111)))));
            this.txtSubmissionUUID.IconIsShow = false;
            this.txtSubmissionUUID.IconSize = 12F;
            this.txtSubmissionUUID.IconStyle = FontAwesomeStyle.Solid;
            this.txtSubmissionUUID.isDigital = true;
            this.txtSubmissionUUID.LineColor = System.Drawing.Color.Empty;
            this.txtSubmissionUUID.LineColorIsActive = System.Drawing.Color.Empty;
            this.txtSubmissionUUID.Lines = new string[0];
            this.txtSubmissionUUID.Location = new System.Drawing.Point(12, 48);
            this.txtSubmissionUUID.Multiline = false;
            this.txtSubmissionUUID.Name = "txtSubmissionUUID";
            this.txtSubmissionUUID.PaddingIcon = new System.Windows.Forms.Padding(10, 2, 13, 0);
            this.txtSubmissionUUID.PaddingText = new System.Windows.Forms.Padding(5);
            this.txtSubmissionUUID.Radius = 10;
            this.txtSubmissionUUID.ReadOnly = false;
            this.txtSubmissionUUID.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtSubmissionUUID.Shape = BaseControls.GreenShape.Rectangl;
            this.txtSubmissionUUID.Side = 8;
            this.txtSubmissionUUID.Size = new System.Drawing.Size(226, 39);
            this.txtSubmissionUUID.TabIndex = 3;
            this.txtSubmissionUUID.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtSubmissionUUID.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.txtSubmissionUUID.TextStyle = TextStyle.Normal;
            this.txtSubmissionUUID.UseSystemPasswordChar = false;
            this.txtSubmissionUUID.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(166)))), ((int)(((byte)(166)))));
            this.txtSubmissionUUID.WaterMarkText = "SubmissionUUID";
            // 
            // chSubmissionUUID
            // 
            this.chSubmissionUUID.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.chSubmissionUUID.BackgroundColor = System.Drawing.Color.White;
            this.chSubmissionUUID.BorderColor = System.Drawing.Color.White;
            this.chSubmissionUUID.BorderWidth = 2;
            this.chSubmissionUUID.CharSet = "f007";
            this.chSubmissionUUID.Checked = false;
            this.chSubmissionUUID.CheckedColor = System.Drawing.Color.White;
            this.chSubmissionUUID.ForeColor = System.Drawing.Color.White;
            this.chSubmissionUUID.IconAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.chSubmissionUUID.IconColor = System.Drawing.SystemColors.ControlText;
            this.chSubmissionUUID.IconSize = 15F;
            this.chSubmissionUUID.IconStyle = FontAwesomeStyle.Solid;
            this.chSubmissionUUID.Location = new System.Drawing.Point(157, 12);
            this.chSubmissionUUID.Name = "chSubmissionUUID";
            this.chSubmissionUUID.PaddingIcon = new System.Windows.Forms.Padding(0, 3, 0, 0);
            this.chSubmissionUUID.PaddingText = new System.Windows.Forms.Padding(0, 0, 15, 0);
            this.chSubmissionUUID.Radius = 8;
            this.chSubmissionUUID.Shape = BaseControls.GreenShape.Polygon;
            this.chSubmissionUUID.Side = 8;
            this.chSubmissionUUID.Size = new System.Drawing.Size(81, 25);
            this.chSubmissionUUID.Style = Green.GreenCheckBox.MyEnum2.Defulat;
            this.chSubmissionUUID.TabIndex = 0;
            this.chSubmissionUUID.Tag = "Active";
            this.chSubmissionUUID.Text = "تفعيل";
            this.chSubmissionUUID.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            this.chSubmissionUUID.UnCheckedColor = System.Drawing.Color.White;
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
            this.btnSatuts.Location = new System.Drawing.Point(15, 712);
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
            this.label3.Location = new System.Drawing.Point(38, 708);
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
            this.greenPanelHeader2.Size = new System.Drawing.Size(808, 636);
            this.greenPanelHeader2.StoredHeight = 636;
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
            this.statusStrip1.Location = new System.Drawing.Point(0, 704);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.statusStrip1.Size = new System.Drawing.Size(1137, 31);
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
            // frmRequestReceiptPackage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 24F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1137, 735);
            this.Controls.Add(this.btnSatuts);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.greenPanelHeader2);
            this.Controls.Add(this.greenPanelHeader1);
            this.Name = "frmRequestReceiptPackage";
            this.Text = "حزمة من الايصالات";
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
            this.pPosSerial.ResumeLayout(false);
            this.pBranch.ResumeLayout(false);
            this.pCustomer.ResumeLayout(false);
            this.pSubmissionUUID.ResumeLayout(false);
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
        private Green.GreenPanelHeader pPosSerial;
        private Green.GreenCheckBox chPosSerial;
        private Green.GreenCheckBox chSale;
        private Green.GreenRadioButton rbJson;
        private Green.GreenCheckBox chCredit;
        private Green.GreenPanelHeader pSize;
        private Green.GreenRadioButton rbFull;
        private Green.GreenRadioButton rbSummary;
        private Green.GreenCheckBox greenCheckBox1;
        public Green.GreenButton btnSatuts;
        private System.Windows.Forms.Label label3;
        private Green.GreenRadioButton rbCSV;
        private Green.GreenPanelHeader greenPanelHeader2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown txtCount;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;
        private System.Windows.Forms.ToolStripStatusLabel txtTotalCount;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel2;
        private System.Windows.Forms.ToolStripStatusLabel txtTotalPages;
        private Green.GreenTextBox txtPosSerial;
        private Green.GreenPanelHeader pBranch;
        private Green.GreenTextBox txtBranch;
        private Green.GreenCheckBox chBranch;
        private Green.GreenPanelHeader pCustomer;
        private Green.GreenTextBox txtCustomer;
        private Green.GreenCheckBox chCustomer;
        private Green.GreenPanelHeader pSubmissionUUID;
        private Green.GreenTextBox txtSubmissionUUID;
        private Green.GreenCheckBox chSubmissionUUID;
        private System.Windows.Forms.DataGridViewTextBoxColumn Status;
        private System.Windows.Forms.DataGridViewTextBoxColumn Download;
        private System.Windows.Forms.DataGridViewTextBoxColumn RequestId;
        private System.Windows.Forms.DataGridViewTextBoxColumn DateFrom;
        private System.Windows.Forms.DataGridViewTextBoxColumn DateTo;
        private System.Windows.Forms.DataGridViewTextBoxColumn SubmissionDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn ExpireDate1;
        private System.Windows.Forms.DataGridViewTextBoxColumn TypeOfDocument;
        private System.Windows.Forms.DataGridViewTextBoxColumn DocumentStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn Format;
        private System.Windows.Forms.DataGridViewTextBoxColumn Types;
    }
}