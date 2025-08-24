
namespace EReceipt.Forms.ShowInvoice
{
    partial class frmGetRecentReceipts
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.greenPanelHeader2 = new Green.GreenPanelHeader();
            this.label2 = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.btnOpen = new System.Windows.Forms.ToolStripMenuItem();
            this.btnCheck = new System.Windows.Forms.ToolStripMenuItem();
            this.btnPrint = new System.Windows.Forms.ToolStripMenuItem();
            this.btnUpdateStatus = new System.Windows.Forms.ToolStripMenuItem();
            this.txtCount = new System.Windows.Forms.NumericUpDown();
            this.panel2 = new System.Windows.Forms.Panel();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.greenPanelHeader1 = new Green.GreenPanelHeader();
            this.greenButton1 = new Green.GreenButton();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.txtReceiptNumber = new Green.GreenTextBox();
            this.txtUUId = new Green.GreenTextBox();
            this.txtSubmissionUUID = new Green.GreenTextBox();
            this.txtRecevierId = new Green.GreenTextBox();
            this.txtRecevierName = new Green.GreenTextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.cbStatus = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.cbDocumentTypeCode = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.cbPaymentMethod = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.cbDirection = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.cbSortBy = new System.Windows.Forms.ComboBox();
            this.label9 = new System.Windows.Forms.Label();
            this.cbSortDir = new System.Windows.Forms.ComboBox();
            this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.txtTotalCount = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel2 = new System.Windows.Forms.ToolStripStatusLabel();
            this.txtTotalPages = new System.Windows.Forms.ToolStripStatusLabel();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.btnAsyncLoaclDB = new ToolStripGreenButton();
            this.greenPanelHeader2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.contextMenuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtCount)).BeginInit();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.greenPanelHeader1.SuspendLayout();
            this.flowLayoutPanel1.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // greenPanelHeader2
            // 
            this.greenPanelHeader2.ArrowColor = System.Drawing.Color.Black;
            this.greenPanelHeader2.BackgroundColor = System.Drawing.Color.Transparent;
            this.greenPanelHeader2.BorderColor = System.Drawing.SystemColors.ControlText;
            this.greenPanelHeader2.BorderWidth = 1;
            this.greenPanelHeader2.Controls.Add(this.label2);
            this.greenPanelHeader2.Controls.Add(this.dataGridView1);
            this.greenPanelHeader2.Controls.Add(this.txtCount);
            this.greenPanelHeader2.CurrentHeight = 0;
            this.greenPanelHeader2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.greenPanelHeader2.Extendable = false;
            this.greenPanelHeader2.HeaderBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.greenPanelHeader2.HeaderForeColor = System.Drawing.Color.White;
            this.greenPanelHeader2.HeaderHeight = 45;
            this.greenPanelHeader2.IsOpen = true;
            this.greenPanelHeader2.Location = new System.Drawing.Point(0, 0);
            this.greenPanelHeader2.Name = "greenPanelHeader2";
            this.greenPanelHeader2.PaddingText = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.greenPanelHeader2.Radius = 10;
            this.greenPanelHeader2.Shape = BaseContaner.GreenShape.Rectangl;
            this.greenPanelHeader2.Side = 8;
            this.greenPanelHeader2.Size = new System.Drawing.Size(750, 578);
            this.greenPanelHeader2.StoredHeight = 578;
            this.greenPanelHeader2.TabIndex = 507;
            this.greenPanelHeader2.Text = "البيانات";
            this.greenPanelHeader2.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(104, 12);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(57, 26);
            this.label2.TabIndex = 511;
            this.label2.Text = "الصفحة";
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.DisplayedCells;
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
            this.dataGridView1.ContextMenuStrip = this.contextMenuStrip1;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Changa", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridView1.DefaultCellStyle = dataGridViewCellStyle2;
            this.dataGridView1.EnableHeadersVisualStyles = false;
            this.dataGridView1.Location = new System.Drawing.Point(6, 48);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(6, 12, 6, 12);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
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
            this.dataGridView1.Size = new System.Drawing.Size(738, 529);
            this.dataGridView1.TabIndex = 10;
            this.dataGridView1.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellDoubleClick);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Font = new System.Drawing.Font("Changa", 10F);
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btnOpen,
            this.btnCheck,
            this.btnPrint,
            this.btnUpdateStatus});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.contextMenuStrip1.Size = new System.Drawing.Size(178, 124);
            // 
            // btnOpen
            // 
            this.btnOpen.Name = "btnOpen";
            this.btnOpen.Size = new System.Drawing.Size(177, 30);
            this.btnOpen.Text = "رابط فتح الايصال";
            this.btnOpen.Click += new System.EventHandler(this.btnOpen_Click);
            // 
            // btnCheck
            // 
            this.btnCheck.Name = "btnCheck";
            this.btnCheck.Size = new System.Drawing.Size(177, 30);
            this.btnCheck.Text = "فحص الحالة";
            this.btnCheck.Click += new System.EventHandler(this.btnCheck_Click);
            // 
            // btnPrint
            // 
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(177, 30);
            this.btnPrint.Text = "طباعة الايصال";
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // btnUpdateStatus
            // 
            this.btnUpdateStatus.Name = "btnUpdateStatus";
            this.btnUpdateStatus.Size = new System.Drawing.Size(177, 30);
            this.btnUpdateStatus.Text = "تحديث الحالة";
            this.btnUpdateStatus.Click += new System.EventHandler(this.btnUpdateStatus_Click);
            // 
            // txtCount
            // 
            this.txtCount.Location = new System.Drawing.Point(6, 7);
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
            this.txtCount.TabIndex = 510;
            this.txtCount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtCount.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.txtCount.ValueChanged += new System.EventHandler(this.txtCount_ValueChanged);
            // 
            // panel2
            // 
            this.panel2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel2.Controls.Add(this.splitContainer1);
            this.panel2.Location = new System.Drawing.Point(4, 67);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1121, 578);
            this.panel2.TabIndex = 509;
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitContainer1.IsSplitterFixed = true;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.greenPanelHeader1);
            this.splitContainer1.Panel1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.greenPanelHeader2);
            this.splitContainer1.Panel2.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.splitContainer1.Size = new System.Drawing.Size(1121, 578);
            this.splitContainer1.SplitterDistance = 367;
            this.splitContainer1.TabIndex = 509;
            // 
            // greenPanelHeader1
            // 
            this.greenPanelHeader1.ArrowColor = System.Drawing.Color.Black;
            this.greenPanelHeader1.BackgroundColor = System.Drawing.Color.Transparent;
            this.greenPanelHeader1.BorderColor = System.Drawing.SystemColors.ControlText;
            this.greenPanelHeader1.BorderWidth = 1;
            this.greenPanelHeader1.Controls.Add(this.greenButton1);
            this.greenPanelHeader1.Controls.Add(this.flowLayoutPanel1);
            this.greenPanelHeader1.CurrentHeight = 0;
            this.greenPanelHeader1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.greenPanelHeader1.Extendable = false;
            this.greenPanelHeader1.HeaderBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.greenPanelHeader1.HeaderForeColor = System.Drawing.Color.White;
            this.greenPanelHeader1.HeaderHeight = 45;
            this.greenPanelHeader1.IsOpen = true;
            this.greenPanelHeader1.Location = new System.Drawing.Point(0, 0);
            this.greenPanelHeader1.Name = "greenPanelHeader1";
            this.greenPanelHeader1.PaddingText = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.greenPanelHeader1.Radius = 10;
            this.greenPanelHeader1.Shape = BaseContaner.GreenShape.Rectangl;
            this.greenPanelHeader1.Side = 8;
            this.greenPanelHeader1.Size = new System.Drawing.Size(367, 578);
            this.greenPanelHeader1.StoredHeight = 578;
            this.greenPanelHeader1.TabIndex = 508;
            this.greenPanelHeader1.Text = "التصفية";
            this.greenPanelHeader1.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // greenButton1
            // 
            this.greenButton1.BackgorundColorIsActive = System.Drawing.Color.Transparent;
            this.greenButton1.BackgroundColor = System.Drawing.Color.Empty;
            this.greenButton1.BorderColor = System.Drawing.Color.Transparent;
            this.greenButton1.BorderColorIsActive = System.Drawing.Color.Transparent;
            this.greenButton1.BorderWidth = 0;
            this.greenButton1.CharSet = "f2f1";
            this.greenButton1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.greenButton1.ForeColor = System.Drawing.Color.Transparent;
            this.greenButton1.IconAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.greenButton1.IconColor = System.Drawing.Color.SpringGreen;
            this.greenButton1.IconColorIsActive = System.Drawing.Color.White;
            this.greenButton1.IconIsShow = true;
            this.greenButton1.IconSize = 15F;
            this.greenButton1.IconStyle = FontAwesomeStyle.Light;
            this.greenButton1.Location = new System.Drawing.Point(4, 5);
            this.greenButton1.Name = "greenButton1";
            this.greenButton1.PaddingIcon = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.greenButton1.PaddingText = new System.Windows.Forms.Padding(0);
            this.greenButton1.Radius = 10;
            this.greenButton1.Shape = BaseControls.GreenShape.RoundedRectangl;
            this.greenButton1.Side = 8;
            this.greenButton1.Size = new System.Drawing.Size(40, 33);
            this.greenButton1.TabIndex = 512;
            this.greenButton1.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.greenButton1.TextColorIsActive = System.Drawing.Color.Transparent;
            this.greenButton1.Click += new System.EventHandler(this.greenButton1_Click_1);
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.AutoScroll = true;
            this.flowLayoutPanel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.flowLayoutPanel1.Controls.Add(this.txtReceiptNumber);
            this.flowLayoutPanel1.Controls.Add(this.txtUUId);
            this.flowLayoutPanel1.Controls.Add(this.txtSubmissionUUID);
            this.flowLayoutPanel1.Controls.Add(this.txtRecevierId);
            this.flowLayoutPanel1.Controls.Add(this.txtRecevierName);
            this.flowLayoutPanel1.Controls.Add(this.label3);
            this.flowLayoutPanel1.Controls.Add(this.cbStatus);
            this.flowLayoutPanel1.Controls.Add(this.label4);
            this.flowLayoutPanel1.Controls.Add(this.cbDocumentTypeCode);
            this.flowLayoutPanel1.Controls.Add(this.label5);
            this.flowLayoutPanel1.Controls.Add(this.cbPaymentMethod);
            this.flowLayoutPanel1.Controls.Add(this.label6);
            this.flowLayoutPanel1.Controls.Add(this.cbDirection);
            this.flowLayoutPanel1.Controls.Add(this.label7);
            this.flowLayoutPanel1.Controls.Add(this.cbSortBy);
            this.flowLayoutPanel1.Controls.Add(this.label9);
            this.flowLayoutPanel1.Controls.Add(this.cbSortDir);
            this.flowLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowLayoutPanel1.Location = new System.Drawing.Point(1, 45);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Padding = new System.Windows.Forms.Padding(5);
            this.flowLayoutPanel1.Size = new System.Drawing.Size(365, 532);
            this.flowLayoutPanel1.TabIndex = 509;
            // 
            // txtReceiptNumber
            // 
            this.txtReceiptNumber.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtReceiptNumber.BackgroundColor = System.Drawing.Color.Gainsboro;
            this.txtReceiptNumber.BackgroundColorIsActive = System.Drawing.Color.Empty;
            this.txtReceiptNumber.BorderColor = System.Drawing.Color.Gainsboro;
            this.txtReceiptNumber.BorderIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(80)))), ((int)(((byte)(111)))));
            this.txtReceiptNumber.BorderWidth = 2;
            this.txtReceiptNumber.CharSet = "f007";
            this.txtReceiptNumber.IconAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.txtReceiptNumber.IconColor = System.Drawing.Color.Gainsboro;
            this.txtReceiptNumber.IconColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(80)))), ((int)(((byte)(111)))));
            this.txtReceiptNumber.IconIsShow = false;
            this.txtReceiptNumber.IconSize = 12F;
            this.txtReceiptNumber.IconStyle = FontAwesomeStyle.Solid;
            this.txtReceiptNumber.isDigital = false;
            this.txtReceiptNumber.LineColor = System.Drawing.Color.Empty;
            this.txtReceiptNumber.LineColorIsActive = System.Drawing.Color.Empty;
            this.txtReceiptNumber.Lines = new string[0];
            this.txtReceiptNumber.Location = new System.Drawing.Point(34, 8);
            this.txtReceiptNumber.Multiline = false;
            this.txtReceiptNumber.Name = "txtReceiptNumber";
            this.txtReceiptNumber.PaddingIcon = new System.Windows.Forms.Padding(10, 2, 13, 0);
            this.txtReceiptNumber.PaddingText = new System.Windows.Forms.Padding(5);
            this.txtReceiptNumber.Radius = 10;
            this.txtReceiptNumber.ReadOnly = false;
            this.txtReceiptNumber.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtReceiptNumber.Shape = BaseControls.GreenShape.Rectangl;
            this.txtReceiptNumber.Side = 8;
            this.txtReceiptNumber.Size = new System.Drawing.Size(316, 39);
            this.txtReceiptNumber.TabIndex = 3;
            this.txtReceiptNumber.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtReceiptNumber.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.txtReceiptNumber.TextStyle = TextStyle.Normal;
            this.txtReceiptNumber.UseSystemPasswordChar = false;
            this.txtReceiptNumber.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(166)))), ((int)(((byte)(166)))));
            this.txtReceiptNumber.WaterMarkText = "ReceiptNumber";
            // 
            // txtUUId
            // 
            this.txtUUId.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtUUId.BackgroundColor = System.Drawing.Color.Gainsboro;
            this.txtUUId.BackgroundColorIsActive = System.Drawing.Color.Empty;
            this.txtUUId.BorderColor = System.Drawing.Color.Gainsboro;
            this.txtUUId.BorderIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(80)))), ((int)(((byte)(111)))));
            this.txtUUId.BorderWidth = 2;
            this.txtUUId.CharSet = "f007";
            this.txtUUId.IconAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.txtUUId.IconColor = System.Drawing.Color.Gainsboro;
            this.txtUUId.IconColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(80)))), ((int)(((byte)(111)))));
            this.txtUUId.IconIsShow = false;
            this.txtUUId.IconSize = 12F;
            this.txtUUId.IconStyle = FontAwesomeStyle.Solid;
            this.txtUUId.isDigital = false;
            this.txtUUId.LineColor = System.Drawing.Color.Empty;
            this.txtUUId.LineColorIsActive = System.Drawing.Color.Empty;
            this.txtUUId.Lines = new string[0];
            this.txtUUId.Location = new System.Drawing.Point(34, 53);
            this.txtUUId.Multiline = false;
            this.txtUUId.Name = "txtUUId";
            this.txtUUId.PaddingIcon = new System.Windows.Forms.Padding(10, 2, 13, 0);
            this.txtUUId.PaddingText = new System.Windows.Forms.Padding(5);
            this.txtUUId.Radius = 10;
            this.txtUUId.ReadOnly = false;
            this.txtUUId.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtUUId.Shape = BaseControls.GreenShape.Rectangl;
            this.txtUUId.Side = 8;
            this.txtUUId.Size = new System.Drawing.Size(316, 39);
            this.txtUUId.TabIndex = 1;
            this.txtUUId.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtUUId.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.txtUUId.TextStyle = TextStyle.Normal;
            this.txtUUId.UseSystemPasswordChar = false;
            this.txtUUId.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(166)))), ((int)(((byte)(166)))));
            this.txtUUId.WaterMarkText = "UUID";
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
            this.txtSubmissionUUID.isDigital = false;
            this.txtSubmissionUUID.LineColor = System.Drawing.Color.Empty;
            this.txtSubmissionUUID.LineColorIsActive = System.Drawing.Color.Empty;
            this.txtSubmissionUUID.Lines = new string[0];
            this.txtSubmissionUUID.Location = new System.Drawing.Point(34, 98);
            this.txtSubmissionUUID.Multiline = false;
            this.txtSubmissionUUID.Name = "txtSubmissionUUID";
            this.txtSubmissionUUID.PaddingIcon = new System.Windows.Forms.Padding(10, 2, 13, 0);
            this.txtSubmissionUUID.PaddingText = new System.Windows.Forms.Padding(5);
            this.txtSubmissionUUID.Radius = 10;
            this.txtSubmissionUUID.ReadOnly = false;
            this.txtSubmissionUUID.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtSubmissionUUID.Shape = BaseControls.GreenShape.Rectangl;
            this.txtSubmissionUUID.Side = 8;
            this.txtSubmissionUUID.Size = new System.Drawing.Size(316, 39);
            this.txtSubmissionUUID.TabIndex = 2;
            this.txtSubmissionUUID.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtSubmissionUUID.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.txtSubmissionUUID.TextStyle = TextStyle.Normal;
            this.txtSubmissionUUID.UseSystemPasswordChar = false;
            this.txtSubmissionUUID.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(166)))), ((int)(((byte)(166)))));
            this.txtSubmissionUUID.WaterMarkText = "SubmissionUUID";
            // 
            // txtRecevierId
            // 
            this.txtRecevierId.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtRecevierId.BackgroundColor = System.Drawing.Color.Gainsboro;
            this.txtRecevierId.BackgroundColorIsActive = System.Drawing.Color.Empty;
            this.txtRecevierId.BorderColor = System.Drawing.Color.Gainsboro;
            this.txtRecevierId.BorderIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(80)))), ((int)(((byte)(111)))));
            this.txtRecevierId.BorderWidth = 2;
            this.txtRecevierId.CharSet = "f007";
            this.txtRecevierId.IconAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.txtRecevierId.IconColor = System.Drawing.Color.Gainsboro;
            this.txtRecevierId.IconColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(80)))), ((int)(((byte)(111)))));
            this.txtRecevierId.IconIsShow = false;
            this.txtRecevierId.IconSize = 12F;
            this.txtRecevierId.IconStyle = FontAwesomeStyle.Solid;
            this.txtRecevierId.isDigital = false;
            this.txtRecevierId.LineColor = System.Drawing.Color.Empty;
            this.txtRecevierId.LineColorIsActive = System.Drawing.Color.Empty;
            this.txtRecevierId.Lines = new string[0];
            this.txtRecevierId.Location = new System.Drawing.Point(34, 143);
            this.txtRecevierId.Multiline = false;
            this.txtRecevierId.Name = "txtRecevierId";
            this.txtRecevierId.PaddingIcon = new System.Windows.Forms.Padding(10, 2, 13, 0);
            this.txtRecevierId.PaddingText = new System.Windows.Forms.Padding(5);
            this.txtRecevierId.Radius = 10;
            this.txtRecevierId.ReadOnly = false;
            this.txtRecevierId.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtRecevierId.Shape = BaseControls.GreenShape.Rectangl;
            this.txtRecevierId.Side = 8;
            this.txtRecevierId.Size = new System.Drawing.Size(316, 39);
            this.txtRecevierId.TabIndex = 2;
            this.txtRecevierId.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtRecevierId.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.txtRecevierId.TextStyle = TextStyle.Normal;
            this.txtRecevierId.UseSystemPasswordChar = false;
            this.txtRecevierId.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(166)))), ((int)(((byte)(166)))));
            this.txtRecevierId.WaterMarkText = "الرقم الضريبي للعميل";
            // 
            // txtRecevierName
            // 
            this.txtRecevierName.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtRecevierName.BackgroundColor = System.Drawing.Color.Gainsboro;
            this.txtRecevierName.BackgroundColorIsActive = System.Drawing.Color.Empty;
            this.txtRecevierName.BorderColor = System.Drawing.Color.Gainsboro;
            this.txtRecevierName.BorderIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(80)))), ((int)(((byte)(111)))));
            this.txtRecevierName.BorderWidth = 2;
            this.txtRecevierName.CharSet = "f007";
            this.txtRecevierName.IconAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.txtRecevierName.IconColor = System.Drawing.Color.Gainsboro;
            this.txtRecevierName.IconColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(80)))), ((int)(((byte)(111)))));
            this.txtRecevierName.IconIsShow = false;
            this.txtRecevierName.IconSize = 12F;
            this.txtRecevierName.IconStyle = FontAwesomeStyle.Solid;
            this.txtRecevierName.isDigital = false;
            this.txtRecevierName.LineColor = System.Drawing.Color.Empty;
            this.txtRecevierName.LineColorIsActive = System.Drawing.Color.Empty;
            this.txtRecevierName.Lines = new string[0];
            this.txtRecevierName.Location = new System.Drawing.Point(34, 188);
            this.txtRecevierName.Multiline = false;
            this.txtRecevierName.Name = "txtRecevierName";
            this.txtRecevierName.PaddingIcon = new System.Windows.Forms.Padding(10, 2, 13, 0);
            this.txtRecevierName.PaddingText = new System.Windows.Forms.Padding(5);
            this.txtRecevierName.Radius = 10;
            this.txtRecevierName.ReadOnly = false;
            this.txtRecevierName.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtRecevierName.Shape = BaseControls.GreenShape.Rectangl;
            this.txtRecevierName.Side = 8;
            this.txtRecevierName.Size = new System.Drawing.Size(316, 39);
            this.txtRecevierName.TabIndex = 2;
            this.txtRecevierName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtRecevierName.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.txtRecevierName.TextStyle = TextStyle.Normal;
            this.txtRecevierName.UseSystemPasswordChar = false;
            this.txtRecevierName.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(166)))), ((int)(((byte)(166)))));
            this.txtRecevierName.WaterMarkText = "اسم العميل";
            // 
            // label3
            // 
            this.label3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label3.BackColor = System.Drawing.Color.Gainsboro;
            this.label3.Location = new System.Drawing.Point(253, 230);
            this.label3.Name = "label3";
            this.label3.Padding = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.label3.Size = new System.Drawing.Size(97, 35);
            this.label3.TabIndex = 512;
            this.label3.Text = "الحالة";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cbStatus
            // 
            this.cbStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cbStatus.FormattingEnabled = true;
            this.cbStatus.Items.AddRange(new object[] {
            "valid",
            "invalid",
            "inprogress"});
            this.cbStatus.Location = new System.Drawing.Point(34, 233);
            this.cbStatus.Name = "cbStatus";
            this.cbStatus.Size = new System.Drawing.Size(213, 32);
            this.cbStatus.TabIndex = 1;
            // 
            // label4
            // 
            this.label4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label4.BackColor = System.Drawing.Color.Gainsboro;
            this.label4.Location = new System.Drawing.Point(253, 268);
            this.label4.Name = "label4";
            this.label4.Padding = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.label4.Size = new System.Drawing.Size(97, 35);
            this.label4.TabIndex = 512;
            this.label4.Text = "النوع";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cbDocumentTypeCode
            // 
            this.cbDocumentTypeCode.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cbDocumentTypeCode.FormattingEnabled = true;
            this.cbDocumentTypeCode.Location = new System.Drawing.Point(34, 271);
            this.cbDocumentTypeCode.Name = "cbDocumentTypeCode";
            this.cbDocumentTypeCode.Size = new System.Drawing.Size(213, 32);
            this.cbDocumentTypeCode.TabIndex = 1;
            // 
            // label5
            // 
            this.label5.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label5.BackColor = System.Drawing.Color.Gainsboro;
            this.label5.Location = new System.Drawing.Point(253, 306);
            this.label5.Name = "label5";
            this.label5.Padding = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.label5.Size = new System.Drawing.Size(97, 35);
            this.label5.TabIndex = 512;
            this.label5.Text = "ط.الدفع";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cbPaymentMethod
            // 
            this.cbPaymentMethod.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cbPaymentMethod.FormattingEnabled = true;
            this.cbPaymentMethod.Location = new System.Drawing.Point(33, 309);
            this.cbPaymentMethod.Name = "cbPaymentMethod";
            this.cbPaymentMethod.Size = new System.Drawing.Size(214, 32);
            this.cbPaymentMethod.TabIndex = 1;
            // 
            // label6
            // 
            this.label6.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label6.BackColor = System.Drawing.Color.Gainsboro;
            this.label6.Location = new System.Drawing.Point(253, 344);
            this.label6.Name = "label6";
            this.label6.Padding = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.label6.Size = new System.Drawing.Size(97, 35);
            this.label6.TabIndex = 512;
            this.label6.Text = "الايصالات";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cbDirection
            // 
            this.cbDirection.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cbDirection.FormattingEnabled = true;
            this.cbDirection.Items.AddRange(new object[] {
            "received",
            "submitted"});
            this.cbDirection.Location = new System.Drawing.Point(33, 347);
            this.cbDirection.Name = "cbDirection";
            this.cbDirection.Size = new System.Drawing.Size(214, 32);
            this.cbDirection.TabIndex = 1;
            // 
            // label7
            // 
            this.label7.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label7.BackColor = System.Drawing.Color.Gainsboro;
            this.label7.Location = new System.Drawing.Point(253, 382);
            this.label7.Name = "label7";
            this.label7.Padding = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.label7.Size = new System.Drawing.Size(97, 35);
            this.label7.TabIndex = 512;
            this.label7.Text = "ترتيب بواسطة";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cbSortBy
            // 
            this.cbSortBy.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cbSortBy.FormattingEnabled = true;
            this.cbSortBy.Items.AddRange(new object[] {
            "None",
            "DateTimeIssued",
            "DateTimeReceived"});
            this.cbSortBy.Location = new System.Drawing.Point(33, 385);
            this.cbSortBy.Name = "cbSortBy";
            this.cbSortBy.Size = new System.Drawing.Size(214, 32);
            this.cbSortBy.TabIndex = 4;
            // 
            // label9
            // 
            this.label9.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label9.BackColor = System.Drawing.Color.Gainsboro;
            this.label9.Location = new System.Drawing.Point(253, 420);
            this.label9.Name = "label9";
            this.label9.Padding = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.label9.Size = new System.Drawing.Size(97, 35);
            this.label9.TabIndex = 512;
            this.label9.Text = "اتجاه الترتيب";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cbSortDir
            // 
            this.cbSortDir.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cbSortDir.FormattingEnabled = true;
            this.cbSortDir.Items.AddRange(new object[] {
            "None",
            "Asc",
            "Desc"});
            this.cbSortDir.Location = new System.Drawing.Point(34, 423);
            this.cbSortDir.Name = "cbSortDir";
            this.cbSortDir.Size = new System.Drawing.Size(213, 32);
            this.cbSortDir.TabIndex = 5;
            // 
            // toolStripStatusLabel1
            // 
            this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            this.toolStripStatusLabel1.Size = new System.Drawing.Size(140, 37);
            this.toolStripStatusLabel1.Text = "عدد الفوايتر المرسلة";
            // 
            // txtTotalCount
            // 
            this.txtTotalCount.Name = "txtTotalCount";
            this.txtTotalCount.Size = new System.Drawing.Size(20, 37);
            this.txtTotalCount.Text = "0";
            // 
            // toolStripStatusLabel2
            // 
            this.toolStripStatusLabel2.Name = "toolStripStatusLabel2";
            this.toolStripStatusLabel2.Size = new System.Drawing.Size(93, 37);
            this.toolStripStatusLabel2.Text = "عدد الصفحات";
            // 
            // txtTotalPages
            // 
            this.txtTotalPages.Name = "txtTotalPages";
            this.txtTotalPages.Size = new System.Drawing.Size(20, 37);
            this.txtTotalPages.Text = "0";
            // 
            // statusStrip1
            // 
            this.statusStrip1.Font = new System.Drawing.Font("Cairo", 10F, System.Drawing.FontStyle.Bold);
            this.statusStrip1.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabel1,
            this.txtTotalCount,
            this.toolStripStatusLabel2,
            this.txtTotalPages,
            this.btnAsyncLoaclDB});
            this.statusStrip1.Location = new System.Drawing.Point(0, 693);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(1137, 42);
            this.statusStrip1.TabIndex = 510;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // btnAsyncLoaclDB
            // 
            this.btnAsyncLoaclDB.BackColor = System.Drawing.Color.Transparent;
            this.btnAsyncLoaclDB.BackgorundColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnAsyncLoaclDB.BackgroundColor = System.Drawing.Color.White;
            this.btnAsyncLoaclDB.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnAsyncLoaclDB.BorderColorIsActive = System.Drawing.Color.White;
            this.btnAsyncLoaclDB.BorderWidth = 2;
            this.btnAsyncLoaclDB.CharSet = "f2f1";
            this.btnAsyncLoaclDB.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnAsyncLoaclDB.IconAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAsyncLoaclDB.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnAsyncLoaclDB.IconColorIsActive = System.Drawing.Color.White;
            this.btnAsyncLoaclDB.IconIsShow = true;
            this.btnAsyncLoaclDB.IconSize = 12F;
            this.btnAsyncLoaclDB.IconStyle = FontAwesomeStyle.Solid;
            this.btnAsyncLoaclDB.Name = "btnAsyncLoaclDB";
            this.btnAsyncLoaclDB.PaddingIcon = new System.Windows.Forms.Padding(10, 2, 0, 0);
            this.btnAsyncLoaclDB.PaddingText = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this.btnAsyncLoaclDB.Radius = 10;
            this.btnAsyncLoaclDB.Shape = BaseControls.GreenShape.RoundedRectangl;
            this.btnAsyncLoaclDB.Side = 8;
            this.btnAsyncLoaclDB.Size = new System.Drawing.Size(240, 40);
            this.btnAsyncLoaclDB.Text = "تزامن مع قاعدة البيانات الداخلية";
            this.btnAsyncLoaclDB.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            this.btnAsyncLoaclDB.TextColorIsActive = System.Drawing.Color.White;
            this.btnAsyncLoaclDB.Click += new System.EventHandler(this.btnAsyncLoaclDB_Click);
            // 
            // frmGetRecentReceipts
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 24F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1137, 735);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.panel2);
            this.Name = "frmGetRecentReceipts";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.Text = "الايصالات التي اضيفت مؤخرا";
            this.Load += new System.EventHandler(this.frmGetRecentDocuments_Load);
            this.Controls.SetChildIndex(this.panel2, 0);
            this.Controls.SetChildIndex(this.statusStrip1, 0);
            this.greenPanelHeader2.ResumeLayout(false);
            this.greenPanelHeader2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.contextMenuStrip1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.txtCount)).EndInit();
            this.panel2.ResumeLayout(false);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.greenPanelHeader1.ResumeLayout(false);
            this.flowLayoutPanel1.ResumeLayout(false);
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Green.GreenPanelHeader greenPanelHeader2;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.NumericUpDown txtCount;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;
        private System.Windows.Forms.ToolStripStatusLabel txtTotalCount;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel2;
        private System.Windows.Forms.ToolStripStatusLabel txtTotalPages;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private ToolStripGreenButton btnAsyncLoaclDB;
        private Green.GreenPanelHeader greenPanelHeader1;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private Green.GreenTextBox txtReceiptNumber;
        private Green.GreenTextBox txtUUId;
        private Green.GreenTextBox txtSubmissionUUID;
        private Green.GreenTextBox txtRecevierId;
        private Green.GreenTextBox txtRecevierName;
        private System.Windows.Forms.ComboBox cbStatus;
        private System.Windows.Forms.ComboBox cbDocumentTypeCode;
        private System.Windows.Forms.ComboBox cbPaymentMethod;
        private System.Windows.Forms.ComboBox cbDirection;
        public Green.GreenButton greenButton1;
        private System.Windows.Forms.ComboBox cbSortDir;
        private System.Windows.Forms.ComboBox cbSortBy;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem btnOpen;
        private System.Windows.Forms.ToolStripMenuItem btnCheck;
        private System.Windows.Forms.ToolStripMenuItem btnPrint;
        private System.Windows.Forms.ToolStripMenuItem btnUpdateStatus;
    }
}