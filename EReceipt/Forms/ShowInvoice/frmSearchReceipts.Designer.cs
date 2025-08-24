
namespace EReceipt.Forms.ShowInvoice
{
    partial class frmSearchReceipts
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
            this.greenCheckBox1 = new Green.GreenCheckBox();
            this.txtdate = new System.Windows.Forms.MonthCalendar();
            this.txtFreeText = new Green.GreenTextBox();
            this.txtRecevierId = new Green.GreenTextBox();
            this.txtRecevierName = new Green.GreenTextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.cbDocumentTypeCode = new System.Windows.Forms.ComboBox();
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
            this.btnExportExcel = new ToolStripGreenButton();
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
            this.greenPanelHeader2.HeaderHeight = 60;
            this.greenPanelHeader2.IsOpen = true;
            this.greenPanelHeader2.Location = new System.Drawing.Point(0, 0);
            this.greenPanelHeader2.Name = "greenPanelHeader2";
            this.greenPanelHeader2.PaddingText = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.greenPanelHeader2.Radius = 10;
            this.greenPanelHeader2.Shape = BaseContaner.GreenShape.Rectangl;
            this.greenPanelHeader2.Side = 8;
            this.greenPanelHeader2.Size = new System.Drawing.Size(745, 617);
            this.greenPanelHeader2.StoredHeight = 617;
            this.greenPanelHeader2.TabIndex = 507;
            this.greenPanelHeader2.Text = "البيانات";
            this.greenPanelHeader2.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(133, 14);
            this.label2.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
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
            this.dataGridView1.Location = new System.Drawing.Point(13, 77);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(12, 25, 12, 25);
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
            this.dataGridView1.Size = new System.Drawing.Size(719, 525);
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
            this.txtCount.Location = new System.Drawing.Point(12, 12);
            this.txtCount.Margin = new System.Windows.Forms.Padding(12);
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
            this.txtCount.Size = new System.Drawing.Size(103, 32);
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
            this.panel2.Location = new System.Drawing.Point(8, 57);
            this.panel2.Margin = new System.Windows.Forms.Padding(6);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1127, 617);
            this.panel2.TabIndex = 509;
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Margin = new System.Windows.Forms.Padding(6);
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
            this.splitContainer1.Size = new System.Drawing.Size(1127, 617);
            this.splitContainer1.SplitterDistance = 374;
            this.splitContainer1.SplitterWidth = 8;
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
            this.greenPanelHeader1.HeaderHeight = 60;
            this.greenPanelHeader1.IsOpen = true;
            this.greenPanelHeader1.Location = new System.Drawing.Point(0, 0);
            this.greenPanelHeader1.Name = "greenPanelHeader1";
            this.greenPanelHeader1.PaddingText = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.greenPanelHeader1.Radius = 10;
            this.greenPanelHeader1.Shape = BaseContaner.GreenShape.Rectangl;
            this.greenPanelHeader1.Side = 8;
            this.greenPanelHeader1.Size = new System.Drawing.Size(374, 617);
            this.greenPanelHeader1.StoredHeight = 617;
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
            this.greenButton1.Location = new System.Drawing.Point(7, 12);
            this.greenButton1.Name = "greenButton1";
            this.greenButton1.PaddingIcon = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.greenButton1.PaddingText = new System.Windows.Forms.Padding(0);
            this.greenButton1.Radius = 10;
            this.greenButton1.Shape = BaseControls.GreenShape.RoundedRectangl;
            this.greenButton1.Side = 8;
            this.greenButton1.Size = new System.Drawing.Size(60, 39);
            this.greenButton1.TabIndex = 512;
            this.greenButton1.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.greenButton1.TextColorIsActive = System.Drawing.Color.Transparent;
            this.greenButton1.Click += new System.EventHandler(this.greenButton1_Click_1);
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.AutoScroll = true;
            this.flowLayoutPanel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.flowLayoutPanel1.Controls.Add(this.greenCheckBox1);
            this.flowLayoutPanel1.Controls.Add(this.txtdate);
            this.flowLayoutPanel1.Controls.Add(this.txtFreeText);
            this.flowLayoutPanel1.Controls.Add(this.txtRecevierId);
            this.flowLayoutPanel1.Controls.Add(this.txtRecevierName);
            this.flowLayoutPanel1.Controls.Add(this.label4);
            this.flowLayoutPanel1.Controls.Add(this.cbDocumentTypeCode);
            this.flowLayoutPanel1.Controls.Add(this.label6);
            this.flowLayoutPanel1.Controls.Add(this.cbDirection);
            this.flowLayoutPanel1.Controls.Add(this.label7);
            this.flowLayoutPanel1.Controls.Add(this.cbSortBy);
            this.flowLayoutPanel1.Controls.Add(this.label9);
            this.flowLayoutPanel1.Controls.Add(this.cbSortDir);
            this.flowLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowLayoutPanel1.Location = new System.Drawing.Point(1, 60);
            this.flowLayoutPanel1.Margin = new System.Windows.Forms.Padding(6);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Padding = new System.Windows.Forms.Padding(10);
            this.flowLayoutPanel1.Size = new System.Drawing.Size(372, 556);
            this.flowLayoutPanel1.TabIndex = 509;
            // 
            // greenCheckBox1
            // 
            this.greenCheckBox1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.greenCheckBox1.BackgroundColor = System.Drawing.SystemColors.ControlText;
            this.greenCheckBox1.BorderColor = System.Drawing.SystemColors.ControlText;
            this.greenCheckBox1.BorderWidth = 2;
            this.greenCheckBox1.CharSet = "f007";
            this.greenCheckBox1.Checked = false;
            this.greenCheckBox1.CheckedColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.greenCheckBox1.Font = new System.Drawing.Font("Changa", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.greenCheckBox1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.greenCheckBox1.IconAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.greenCheckBox1.IconColor = System.Drawing.SystemColors.ControlText;
            this.greenCheckBox1.IconSize = 20F;
            this.greenCheckBox1.IconStyle = FontAwesomeStyle.Solid;
            this.greenCheckBox1.Location = new System.Drawing.Point(-4, 13);
            this.greenCheckBox1.Name = "greenCheckBox1";
            this.greenCheckBox1.PaddingIcon = new System.Windows.Forms.Padding(0, 3, 0, 0);
            this.greenCheckBox1.PaddingText = new System.Windows.Forms.Padding(0);
            this.greenCheckBox1.Radius = 12;
            this.greenCheckBox1.Shape = BaseControls.GreenShape.Polygon;
            this.greenCheckBox1.Side = 8;
            this.greenCheckBox1.Size = new System.Drawing.Size(351, 33);
            this.greenCheckBox1.Style = Green.GreenCheckBox.MyEnum2.RoundedRectangle;
            this.greenCheckBox1.TabIndex = 514;
            this.greenCheckBox1.Text = "البحث بالتاريخ";
            this.greenCheckBox1.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.greenCheckBox1.UnCheckedColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.greenCheckBox1.CheckedChanged += new Green.GreenCheckBox.MyDelegate(this.greenCheckBox1_CheckedChanged);
            // 
            // txtdate
            // 
            this.txtdate.Location = new System.Drawing.Point(113, 59);
            this.txtdate.Margin = new System.Windows.Forms.Padding(10);
            this.txtdate.Name = "txtdate";
            this.txtdate.TabIndex = 513;
            this.txtdate.Visible = false;
            // 
            // txtFreeText
            // 
            this.txtFreeText.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtFreeText.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(240)))));
            this.txtFreeText.BackgroundColorIsActive = System.Drawing.Color.Empty;
            this.txtFreeText.BorderColor = System.Drawing.Color.Gainsboro;
            this.txtFreeText.BorderIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.txtFreeText.BorderWidth = 2;
            this.txtFreeText.CharSet = "f007";
            this.txtFreeText.IconAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.txtFreeText.IconColor = System.Drawing.Color.Gainsboro;
            this.txtFreeText.IconColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.txtFreeText.IconIsShow = false;
            this.txtFreeText.IconSize = 12F;
            this.txtFreeText.IconStyle = FontAwesomeStyle.Solid;
            this.txtFreeText.isDigital = false;
            this.txtFreeText.LineColor = System.Drawing.Color.Empty;
            this.txtFreeText.LineColorIsActive = System.Drawing.Color.Empty;
            this.txtFreeText.Lines = new string[0];
            this.txtFreeText.Location = new System.Drawing.Point(9, 234);
            this.txtFreeText.Multiline = false;
            this.txtFreeText.Name = "txtFreeText";
            this.txtFreeText.PaddingIcon = new System.Windows.Forms.Padding(10, 2, 13, 0);
            this.txtFreeText.PaddingText = new System.Windows.Forms.Padding(5);
            this.txtFreeText.Radius = 10;
            this.txtFreeText.ReadOnly = false;
            this.txtFreeText.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtFreeText.Shape = BaseControls.GreenShape.Rectangl;
            this.txtFreeText.Side = 8;
            this.txtFreeText.Size = new System.Drawing.Size(338, 39);
            this.txtFreeText.TabIndex = 1;
            this.txtFreeText.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtFreeText.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.txtFreeText.TextStyle = TextStyle.Normal;
            this.txtFreeText.UseSystemPasswordChar = false;
            this.txtFreeText.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(166)))), ((int)(((byte)(166)))));
            this.txtFreeText.WaterMarkText = "Internal/Submission ID, Receiver ID/Name, Issuer ID/Name";
            // 
            // txtRecevierId
            // 
            this.txtRecevierId.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtRecevierId.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(240)))));
            this.txtRecevierId.BackgroundColorIsActive = System.Drawing.Color.Empty;
            this.txtRecevierId.BorderColor = System.Drawing.Color.Gainsboro;
            this.txtRecevierId.BorderIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.txtRecevierId.BorderWidth = 2;
            this.txtRecevierId.CharSet = "f007";
            this.txtRecevierId.IconAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.txtRecevierId.IconColor = System.Drawing.Color.Gainsboro;
            this.txtRecevierId.IconColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.txtRecevierId.IconIsShow = false;
            this.txtRecevierId.IconSize = 12F;
            this.txtRecevierId.IconStyle = FontAwesomeStyle.Solid;
            this.txtRecevierId.isDigital = false;
            this.txtRecevierId.LineColor = System.Drawing.Color.Empty;
            this.txtRecevierId.LineColorIsActive = System.Drawing.Color.Empty;
            this.txtRecevierId.Lines = new string[0];
            this.txtRecevierId.Location = new System.Drawing.Point(9, 279);
            this.txtRecevierId.Multiline = false;
            this.txtRecevierId.Name = "txtRecevierId";
            this.txtRecevierId.PaddingIcon = new System.Windows.Forms.Padding(10, 2, 13, 0);
            this.txtRecevierId.PaddingText = new System.Windows.Forms.Padding(5);
            this.txtRecevierId.Radius = 10;
            this.txtRecevierId.ReadOnly = false;
            this.txtRecevierId.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtRecevierId.Shape = BaseControls.GreenShape.Rectangl;
            this.txtRecevierId.Side = 8;
            this.txtRecevierId.Size = new System.Drawing.Size(338, 39);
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
            this.txtRecevierName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtRecevierName.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(240)))));
            this.txtRecevierName.BackgroundColorIsActive = System.Drawing.Color.Empty;
            this.txtRecevierName.BorderColor = System.Drawing.Color.Gainsboro;
            this.txtRecevierName.BorderIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.txtRecevierName.BorderWidth = 2;
            this.txtRecevierName.CharSet = "f007";
            this.txtRecevierName.IconAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.txtRecevierName.IconColor = System.Drawing.Color.Gainsboro;
            this.txtRecevierName.IconColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.txtRecevierName.IconIsShow = false;
            this.txtRecevierName.IconSize = 12F;
            this.txtRecevierName.IconStyle = FontAwesomeStyle.Solid;
            this.txtRecevierName.isDigital = false;
            this.txtRecevierName.LineColor = System.Drawing.Color.Empty;
            this.txtRecevierName.LineColorIsActive = System.Drawing.Color.Empty;
            this.txtRecevierName.Lines = new string[0];
            this.txtRecevierName.Location = new System.Drawing.Point(9, 324);
            this.txtRecevierName.Multiline = false;
            this.txtRecevierName.Name = "txtRecevierName";
            this.txtRecevierName.PaddingIcon = new System.Windows.Forms.Padding(10, 2, 13, 0);
            this.txtRecevierName.PaddingText = new System.Windows.Forms.Padding(5);
            this.txtRecevierName.Radius = 10;
            this.txtRecevierName.ReadOnly = false;
            this.txtRecevierName.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtRecevierName.Shape = BaseControls.GreenShape.Rectangl;
            this.txtRecevierName.Side = 8;
            this.txtRecevierName.Size = new System.Drawing.Size(338, 39);
            this.txtRecevierName.TabIndex = 2;
            this.txtRecevierName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtRecevierName.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.txtRecevierName.TextStyle = TextStyle.Normal;
            this.txtRecevierName.UseSystemPasswordChar = false;
            this.txtRecevierName.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(166)))), ((int)(((byte)(166)))));
            this.txtRecevierName.WaterMarkText = "اسم العميل";
            // 
            // label4
            // 
            this.label4.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label4.BackColor = System.Drawing.Color.Gainsboro;
            this.label4.Location = new System.Drawing.Point(247, 366);
            this.label4.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label4.Name = "label4";
            this.label4.Padding = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.label4.Size = new System.Drawing.Size(97, 34);
            this.label4.TabIndex = 512;
            this.label4.Text = "النوع";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cbDocumentTypeCode
            // 
            this.cbDocumentTypeCode.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cbDocumentTypeCode.FormattingEnabled = true;
            this.cbDocumentTypeCode.Location = new System.Drawing.Point(9, 372);
            this.cbDocumentTypeCode.Margin = new System.Windows.Forms.Padding(6);
            this.cbDocumentTypeCode.Name = "cbDocumentTypeCode";
            this.cbDocumentTypeCode.Size = new System.Drawing.Size(226, 32);
            this.cbDocumentTypeCode.TabIndex = 1;
            // 
            // label6
            // 
            this.label6.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label6.BackColor = System.Drawing.Color.Gainsboro;
            this.label6.Location = new System.Drawing.Point(247, 410);
            this.label6.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label6.Name = "label6";
            this.label6.Padding = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.label6.Size = new System.Drawing.Size(97, 34);
            this.label6.TabIndex = 512;
            this.label6.Text = "الايصالات";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cbDirection
            // 
            this.cbDirection.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cbDirection.FormattingEnabled = true;
            this.cbDirection.Items.AddRange(new object[] {
            "received",
            "submitted"});
            this.cbDirection.Location = new System.Drawing.Point(9, 416);
            this.cbDirection.Margin = new System.Windows.Forms.Padding(6);
            this.cbDirection.Name = "cbDirection";
            this.cbDirection.Size = new System.Drawing.Size(226, 32);
            this.cbDirection.TabIndex = 1;
            // 
            // label7
            // 
            this.label7.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label7.BackColor = System.Drawing.Color.Gainsboro;
            this.label7.Location = new System.Drawing.Point(247, 454);
            this.label7.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label7.Name = "label7";
            this.label7.Padding = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.label7.Size = new System.Drawing.Size(97, 34);
            this.label7.TabIndex = 512;
            this.label7.Text = "ترتيب بواسطة";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cbSortBy
            // 
            this.cbSortBy.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cbSortBy.FormattingEnabled = true;
            this.cbSortBy.Items.AddRange(new object[] {
            "None",
            "DateTimeIssued",
            "DateTimeReceived"});
            this.cbSortBy.Location = new System.Drawing.Point(9, 460);
            this.cbSortBy.Margin = new System.Windows.Forms.Padding(6);
            this.cbSortBy.Name = "cbSortBy";
            this.cbSortBy.Size = new System.Drawing.Size(226, 32);
            this.cbSortBy.TabIndex = 4;
            // 
            // label9
            // 
            this.label9.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label9.BackColor = System.Drawing.Color.Gainsboro;
            this.label9.Location = new System.Drawing.Point(247, 498);
            this.label9.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label9.Name = "label9";
            this.label9.Padding = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.label9.Size = new System.Drawing.Size(97, 34);
            this.label9.TabIndex = 512;
            this.label9.Text = "اتجاه الترتيب";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cbSortDir
            // 
            this.cbSortDir.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cbSortDir.FormattingEnabled = true;
            this.cbSortDir.Items.AddRange(new object[] {
            "None",
            "Asc",
            "Desc"});
            this.cbSortDir.Location = new System.Drawing.Point(9, 504);
            this.cbSortDir.Margin = new System.Windows.Forms.Padding(6);
            this.cbSortDir.Name = "cbSortDir";
            this.cbSortDir.Size = new System.Drawing.Size(226, 32);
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
            this.btnAsyncLoaclDB,
            this.btnExportExcel});
            this.statusStrip1.Location = new System.Drawing.Point(0, 693);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Padding = new System.Windows.Forms.Padding(28, 0, 2, 0);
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
            // btnExportExcel
            // 
            this.btnExportExcel.BackColor = System.Drawing.Color.Transparent;
            this.btnExportExcel.BackgorundColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnExportExcel.BackgroundColor = System.Drawing.Color.White;
            this.btnExportExcel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnExportExcel.BorderColorIsActive = System.Drawing.Color.White;
            this.btnExportExcel.BorderWidth = 2;
            this.btnExportExcel.CharSet = "f2f1";
            this.btnExportExcel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnExportExcel.IconAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnExportExcel.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnExportExcel.IconColorIsActive = System.Drawing.Color.White;
            this.btnExportExcel.IconIsShow = true;
            this.btnExportExcel.IconSize = 12F;
            this.btnExportExcel.IconStyle = FontAwesomeStyle.Solid;
            this.btnExportExcel.Name = "btnAsyncLoaclDB";
            this.btnExportExcel.PaddingIcon = new System.Windows.Forms.Padding(10, 2, 0, 0);
            this.btnExportExcel.PaddingText = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this.btnExportExcel.Radius = 10;
            this.btnExportExcel.Shape = BaseControls.GreenShape.RoundedRectangl;
            this.btnExportExcel.Side = 8;
            this.btnExportExcel.Size = new System.Drawing.Size(240, 40);
            this.btnExportExcel.Text = "تصدير الي اكسيل";
            this.btnExportExcel.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            this.btnExportExcel.TextColorIsActive = System.Drawing.Color.White;
            this.btnExportExcel.Click += new System.EventHandler(this.btnExportExcel_Click);
            // 
            // frmSearchReceipts
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 24F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1137, 735);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.panel2);
            this.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.Name = "frmSearchReceipts";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.Text = "البحث عن الايصالات من موقع الضرائب";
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
        private Green.GreenTextBox txtFreeText;
        private Green.GreenTextBox txtRecevierId;
        private Green.GreenTextBox txtRecevierName;
        private System.Windows.Forms.ComboBox cbDocumentTypeCode;
        private System.Windows.Forms.ComboBox cbDirection;
        public Green.GreenButton greenButton1;
        private System.Windows.Forms.ComboBox cbSortDir;
        private System.Windows.Forms.ComboBox cbSortBy;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem btnOpen;
        private System.Windows.Forms.ToolStripMenuItem btnCheck;
        private System.Windows.Forms.ToolStripMenuItem btnPrint;
        private System.Windows.Forms.ToolStripMenuItem btnUpdateStatus;
        private System.Windows.Forms.MonthCalendar txtdate;
        private Green.GreenCheckBox greenCheckBox1;
        private ToolStripGreenButton btnExportExcel;
    }
}