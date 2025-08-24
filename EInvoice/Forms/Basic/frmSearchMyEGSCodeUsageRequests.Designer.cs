namespace EInvoice.Forms.Basic
{
    partial class frmSearchMyEGSCodeUsageRequests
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
            this.panel2 = new System.Windows.Forms.Panel();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.greenPanelHeader1 = new Green.GreenPanelHeader();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.codeTypeName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.itemCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.codeNameSecondaryLang = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.status = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.activeFrom = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.activeTo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label2 = new System.Windows.Forms.Label();
            this.txtCount = new System.Windows.Forms.NumericUpDown();
            this.greenPanelHeader2 = new Green.GreenPanelHeader();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.cbOrderDirections = new System.Windows.Forms.ComboBox();
            this.txtCodeName = new Green.GreenTextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.cbStatus = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.txtItemCode = new Green.GreenTextBox();
            this.txtIsActive = new Green.GreenToggle();
            this.label7 = new System.Windows.Forms.Label();
            this.btnExecute = new Green.GreenButton();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.txtTotalCount = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel2 = new System.Windows.Forms.ToolStripStatusLabel();
            this.txtTotalPages = new System.Windows.Forms.ToolStripStatusLabel();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.greenPanelHeader1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtCount)).BeginInit();
            this.greenPanelHeader2.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel2
            // 
            this.panel2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel2.Controls.Add(this.splitContainer1);
            this.panel2.Location = new System.Drawing.Point(12, 58);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1098, 428);
            this.panel2.TabIndex = 12;
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.greenPanelHeader1);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.greenPanelHeader2);
            this.splitContainer1.Size = new System.Drawing.Size(1098, 428);
            this.splitContainer1.SplitterDistance = 689;
            this.splitContainer1.TabIndex = 0;
            // 
            // greenPanelHeader1
            // 
            this.greenPanelHeader1.ArrowColor = System.Drawing.Color.Black;
            this.greenPanelHeader1.BackgroundColor = System.Drawing.Color.White;
            this.greenPanelHeader1.BorderColor = System.Drawing.Color.Transparent;
            this.greenPanelHeader1.BorderWidth = 0;
            this.greenPanelHeader1.Controls.Add(this.dataGridView1);
            this.greenPanelHeader1.Controls.Add(this.label2);
            this.greenPanelHeader1.Controls.Add(this.txtCount);
            this.greenPanelHeader1.CurrentHeight = 0;
            this.greenPanelHeader1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.greenPanelHeader1.Extendable = false;
            this.greenPanelHeader1.Font = new System.Drawing.Font("Changa", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.greenPanelHeader1.HeaderBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(198)))), ((int)(((byte)(198)))));
            this.greenPanelHeader1.HeaderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(107)))), ((int)(((byte)(131)))));
            this.greenPanelHeader1.HeaderHeight = 40;
            this.greenPanelHeader1.IsOpen = true;
            this.greenPanelHeader1.Location = new System.Drawing.Point(0, 0);
            this.greenPanelHeader1.Name = "greenPanelHeader1";
            this.greenPanelHeader1.PaddingText = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this.greenPanelHeader1.Radius = 10;
            this.greenPanelHeader1.Shape = BaseContaner.GreenShape.Rectangl;
            this.greenPanelHeader1.Side = 8;
            this.greenPanelHeader1.Size = new System.Drawing.Size(689, 428);
            this.greenPanelHeader1.StoredHeight = 428;
            this.greenPanelHeader1.TabIndex = 1;
            this.greenPanelHeader1.Text = "الاصناف";
            this.greenPanelHeader1.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.DisplayedCells;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Changa", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.Padding = new System.Windows.Forms.Padding(0, 5, 0, 5);
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.codeTypeName,
            this.itemCode,
            this.codeNameSecondaryLang,
            this.status,
            this.activeFrom,
            this.activeTo});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Changa", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridView1.DefaultCellStyle = dataGridViewCellStyle2;
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView1.EnableHeadersVisualStyles = false;
            this.dataGridView1.Location = new System.Drawing.Point(0, 40);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(6, 12, 6, 12);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Changa", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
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
            this.dataGridView1.Size = new System.Drawing.Size(689, 388);
            this.dataGridView1.TabIndex = 514;
            // 
            // codeTypeName
            // 
            this.codeTypeName.DataPropertyName = "codeTypeName";
            this.codeTypeName.HeaderText = "Type";
            this.codeTypeName.Name = "codeTypeName";
            this.codeTypeName.Width = 67;
            // 
            // itemCode
            // 
            this.itemCode.DataPropertyName = "itemCode";
            this.itemCode.HeaderText = "Unique Number";
            this.itemCode.Name = "itemCode";
            this.itemCode.Width = 135;
            // 
            // codeNameSecondaryLang
            // 
            this.codeNameSecondaryLang.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.codeNameSecondaryLang.DataPropertyName = "codeNameSecondaryLang";
            this.codeNameSecondaryLang.HeaderText = "Name";
            this.codeNameSecondaryLang.MinimumWidth = 250;
            this.codeNameSecondaryLang.Name = "codeNameSecondaryLang";
            // 
            // status
            // 
            this.status.DataPropertyName = "status";
            this.status.HeaderText = "status";
            this.status.Name = "status";
            this.status.Width = 77;
            // 
            // activeFrom
            // 
            this.activeFrom.DataPropertyName = "activeFrom";
            this.activeFrom.HeaderText = "ActiveFrom";
            this.activeFrom.Name = "activeFrom";
            this.activeFrom.Width = 108;
            // 
            // activeTo
            // 
            this.activeTo.DataPropertyName = "activeTo";
            this.activeTo.HeaderText = "ActiveTo";
            this.activeTo.Name = "activeTo";
            this.activeTo.Width = 90;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(107)))), ((int)(((byte)(131)))));
            this.label2.Location = new System.Drawing.Point(106, 8);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(60, 26);
            this.label2.TabIndex = 513;
            this.label2.Text = "الصفحة";
            // 
            // txtCount
            // 
            this.txtCount.Location = new System.Drawing.Point(8, 3);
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
            // greenPanelHeader2
            // 
            this.greenPanelHeader2.ArrowColor = System.Drawing.Color.Black;
            this.greenPanelHeader2.BackgroundColor = System.Drawing.Color.White;
            this.greenPanelHeader2.BorderColor = System.Drawing.Color.Transparent;
            this.greenPanelHeader2.BorderWidth = 0;
            this.greenPanelHeader2.Controls.Add(this.tableLayoutPanel1);
            this.greenPanelHeader2.Controls.Add(this.btnExecute);
            this.greenPanelHeader2.CurrentHeight = 0;
            this.greenPanelHeader2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.greenPanelHeader2.Extendable = false;
            this.greenPanelHeader2.Font = new System.Drawing.Font("Changa", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.greenPanelHeader2.HeaderBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(198)))), ((int)(((byte)(198)))));
            this.greenPanelHeader2.HeaderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(107)))), ((int)(((byte)(131)))));
            this.greenPanelHeader2.HeaderHeight = 40;
            this.greenPanelHeader2.IsOpen = true;
            this.greenPanelHeader2.Location = new System.Drawing.Point(0, 0);
            this.greenPanelHeader2.Name = "greenPanelHeader2";
            this.greenPanelHeader2.PaddingText = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this.greenPanelHeader2.Radius = 10;
            this.greenPanelHeader2.Shape = BaseContaner.GreenShape.Rectangl;
            this.greenPanelHeader2.Side = 8;
            this.greenPanelHeader2.Size = new System.Drawing.Size(405, 428);
            this.greenPanelHeader2.StoredHeight = 428;
            this.greenPanelHeader2.TabIndex = 1;
            this.greenPanelHeader2.Text = "البحث";
            this.greenPanelHeader2.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 73.19884F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 26.80116F));
            this.tableLayoutPanel1.Controls.Add(this.cbOrderDirections, 0, 4);
            this.tableLayoutPanel1.Controls.Add(this.txtCodeName, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.label4, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.label3, 1, 2);
            this.tableLayoutPanel1.Controls.Add(this.cbStatus, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.label5, 1, 3);
            this.tableLayoutPanel1.Controls.Add(this.label6, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.txtItemCode, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.txtIsActive, 0, 3);
            this.tableLayoutPanel1.Controls.Add(this.label7, 1, 4);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(3, 43);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 5;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(399, 192);
            this.tableLayoutPanel1.TabIndex = 515;
            // 
            // cbOrderDirections
            // 
            this.cbOrderDirections.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cbOrderDirections.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbOrderDirections.FormattingEnabled = true;
            this.cbOrderDirections.Items.AddRange(new object[] {
            "Descending",
            "Ascending"});
            this.cbOrderDirections.Location = new System.Drawing.Point(3, 155);
            this.cbOrderDirections.Name = "cbOrderDirections";
            this.cbOrderDirections.Size = new System.Drawing.Size(286, 32);
            this.cbOrderDirections.TabIndex = 520;
            // 
            // txtCodeName
            // 
            this.txtCodeName.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(246)))), ((int)(((byte)(242)))));
            this.txtCodeName.BackgroundColorIsActive = System.Drawing.Color.White;
            this.txtCodeName.BorderColor = System.Drawing.Color.Silver;
            this.txtCodeName.BorderIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(37)))), ((int)(((byte)(65)))));
            this.txtCodeName.BorderWidth = 1;
            this.txtCodeName.CharSet = "f508";
            this.txtCodeName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtCodeName.Font = new System.Drawing.Font("Cairo", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.txtCodeName.IconAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.txtCodeName.IconColor = System.Drawing.Color.Silver;
            this.txtCodeName.IconColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(37)))), ((int)(((byte)(65)))));
            this.txtCodeName.IconIsShow = false;
            this.txtCodeName.IconSize = 12F;
            this.txtCodeName.IconStyle = FontAwesomeStyle.Solid;
            this.txtCodeName.isDigital = false;
            this.txtCodeName.LineColor = System.Drawing.Color.Transparent;
            this.txtCodeName.LineColorIsActive = System.Drawing.Color.Transparent;
            this.txtCodeName.Lines = new string[0];
            this.txtCodeName.Location = new System.Drawing.Point(3, 41);
            this.txtCodeName.Multiline = false;
            this.txtCodeName.Name = "txtCodeName";
            this.txtCodeName.PaddingIcon = new System.Windows.Forms.Padding(10, 2, 13, 0);
            this.txtCodeName.PaddingText = new System.Windows.Forms.Padding(15, 5, 20, 5);
            this.txtCodeName.Radius = 10;
            this.txtCodeName.ReadOnly = false;
            this.txtCodeName.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtCodeName.Shape = BaseControls.GreenShape.Rectangl;
            this.txtCodeName.Side = 8;
            this.txtCodeName.Size = new System.Drawing.Size(286, 35);
            this.txtCodeName.TabIndex = 516;
            this.txtCodeName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtCodeName.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.txtCodeName.TextStyle = TextStyle.Normal;
            this.txtCodeName.UseSystemPasswordChar = false;
            this.txtCodeName.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(166)))), ((int)(((byte)(166)))));
            this.txtCodeName.WaterMarkText = "اسم الصنف";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label4.Location = new System.Drawing.Point(295, 38);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(101, 38);
            this.label4.TabIndex = 0;
            this.label4.Text = "الاسم";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label3.Location = new System.Drawing.Point(295, 76);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(101, 38);
            this.label3.TabIndex = 0;
            this.label3.Text = "الحالة";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cbStatus
            // 
            this.cbStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbStatus.FormattingEnabled = true;
            this.cbStatus.Items.AddRange(new object[] {
            "Submitted",
            "Approved",
            "Rejected"});
            this.cbStatus.Location = new System.Drawing.Point(3, 79);
            this.cbStatus.Name = "cbStatus";
            this.cbStatus.Size = new System.Drawing.Size(286, 32);
            this.cbStatus.TabIndex = 1;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label5.Location = new System.Drawing.Point(295, 114);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(101, 38);
            this.label5.TabIndex = 517;
            this.label5.Text = "نشط";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label6.Location = new System.Drawing.Point(295, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(101, 38);
            this.label6.TabIndex = 517;
            this.label6.Text = "الاسم";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtItemCode
            // 
            this.txtItemCode.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(246)))), ((int)(((byte)(242)))));
            this.txtItemCode.BackgroundColorIsActive = System.Drawing.Color.White;
            this.txtItemCode.BorderColor = System.Drawing.Color.Silver;
            this.txtItemCode.BorderIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(37)))), ((int)(((byte)(65)))));
            this.txtItemCode.BorderWidth = 1;
            this.txtItemCode.CharSet = "f508";
            this.txtItemCode.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtItemCode.Font = new System.Drawing.Font("Cairo", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.txtItemCode.IconAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.txtItemCode.IconColor = System.Drawing.Color.Silver;
            this.txtItemCode.IconColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(37)))), ((int)(((byte)(65)))));
            this.txtItemCode.IconIsShow = false;
            this.txtItemCode.IconSize = 12F;
            this.txtItemCode.IconStyle = FontAwesomeStyle.Solid;
            this.txtItemCode.isDigital = false;
            this.txtItemCode.LineColor = System.Drawing.Color.Transparent;
            this.txtItemCode.LineColorIsActive = System.Drawing.Color.Transparent;
            this.txtItemCode.Lines = new string[0];
            this.txtItemCode.Location = new System.Drawing.Point(3, 3);
            this.txtItemCode.Multiline = false;
            this.txtItemCode.Name = "txtItemCode";
            this.txtItemCode.PaddingIcon = new System.Windows.Forms.Padding(10, 2, 13, 0);
            this.txtItemCode.PaddingText = new System.Windows.Forms.Padding(15, 5, 20, 5);
            this.txtItemCode.Radius = 10;
            this.txtItemCode.ReadOnly = false;
            this.txtItemCode.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtItemCode.Shape = BaseControls.GreenShape.Rectangl;
            this.txtItemCode.Side = 8;
            this.txtItemCode.Size = new System.Drawing.Size(286, 35);
            this.txtItemCode.TabIndex = 518;
            this.txtItemCode.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtItemCode.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.txtItemCode.TextStyle = TextStyle.Normal;
            this.txtItemCode.UseSystemPasswordChar = false;
            this.txtItemCode.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(166)))), ((int)(((byte)(166)))));
            this.txtItemCode.WaterMarkText = "كود الصنف";
            // 
            // txtIsActive
            // 
            this.txtIsActive.BackgroundColor = System.Drawing.SystemColors.ControlText;
            this.txtIsActive.BorderColor = System.Drawing.SystemColors.ControlText;
            this.txtIsActive.BorderWidth = 2;
            this.txtIsActive.CharSet = "f007";
            this.txtIsActive.Checked = true;
            this.txtIsActive.CheckedColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.txtIsActive.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtIsActive.IconAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.txtIsActive.IconColor = System.Drawing.SystemColors.ControlText;
            this.txtIsActive.IconSize = 20F;
            this.txtIsActive.IconStyle = FontAwesomeStyle.Solid;
            this.txtIsActive.Location = new System.Drawing.Point(3, 117);
            this.txtIsActive.Name = "txtIsActive";
            this.txtIsActive.PaddingIcon = new System.Windows.Forms.Padding(0, 3, 0, 0);
            this.txtIsActive.PaddingText = new System.Windows.Forms.Padding(0);
            this.txtIsActive.Radius = 12;
            this.txtIsActive.Shape = BaseControls.GreenShape.Polygon;
            this.txtIsActive.Side = 8;
            this.txtIsActive.Size = new System.Drawing.Size(286, 32);
            this.txtIsActive.Style = Green.GreenCheckBox.MyEnum2.RoundedRectangle;
            this.txtIsActive.TabIndex = 519;
            this.txtIsActive.Text = "ON";
            this.txtIsActive.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.txtIsActive.TextUnChecked = "OFF";
            this.txtIsActive.UnCheckedColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label7.Location = new System.Drawing.Point(295, 152);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(101, 40);
            this.label7.TabIndex = 517;
            this.label7.Text = "الترتيب";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnExecute
            // 
            this.btnExecute.BackgorundColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(107)))), ((int)(((byte)(131)))));
            this.btnExecute.BackgroundColor = System.Drawing.Color.Empty;
            this.btnExecute.BorderColor = System.Drawing.Color.Transparent;
            this.btnExecute.BorderColorIsActive = System.Drawing.Color.Transparent;
            this.btnExecute.BorderWidth = 0;
            this.btnExecute.CharSet = "f2f1";
            this.btnExecute.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExecute.ForeColor = System.Drawing.Color.Transparent;
            this.btnExecute.IconAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnExecute.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(107)))), ((int)(((byte)(131)))));
            this.btnExecute.IconColorIsActive = System.Drawing.Color.White;
            this.btnExecute.IconIsShow = true;
            this.btnExecute.IconSize = 15F;
            this.btnExecute.IconStyle = FontAwesomeStyle.Light;
            this.btnExecute.Location = new System.Drawing.Point(3, 3);
            this.btnExecute.Name = "btnExecute";
            this.btnExecute.PaddingIcon = new System.Windows.Forms.Padding(0, 2, 0, 0);
            this.btnExecute.PaddingText = new System.Windows.Forms.Padding(0);
            this.btnExecute.Radius = 10;
            this.btnExecute.Shape = BaseControls.GreenShape.RoundedRectangl;
            this.btnExecute.Side = 8;
            this.btnExecute.Size = new System.Drawing.Size(40, 33);
            this.btnExecute.TabIndex = 514;
            this.btnExecute.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnExecute.TextColorIsActive = System.Drawing.Color.Transparent;
            this.btnExecute.Click += new System.EventHandler(this.btnExecute_Click);
            // 
            // statusStrip1
            // 
            this.statusStrip1.Font = new System.Drawing.Font("Cairo", 10F, System.Drawing.FontStyle.Bold);
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabel1,
            this.txtTotalCount,
            this.toolStripStatusLabel2,
            this.txtTotalPages});
            this.statusStrip1.Location = new System.Drawing.Point(0, 504);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.statusStrip1.Size = new System.Drawing.Size(1131, 31);
            this.statusStrip1.TabIndex = 512;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // toolStripStatusLabel1
            // 
            this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            this.toolStripStatusLabel1.Size = new System.Drawing.Size(87, 26);
            this.toolStripStatusLabel1.Text = "عدد الاصناف";
            // 
            // txtTotalCount
            // 
            this.txtTotalCount.Name = "txtTotalCount";
            this.txtTotalCount.Size = new System.Drawing.Size(20, 26);
            this.txtTotalCount.Text = "0";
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
            // frmSearchMyEGSCodeUsageRequests
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 24F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1131, 535);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.panel2);
            this.Name = "frmSearchMyEGSCodeUsageRequests";
            this.Text = "بحث عن الاصناف التي تم تكوديها";
            this.Load += new System.EventHandler(this.frmSearchMyEGSCodeUsageRequests_Load);
            this.Controls.SetChildIndex(this.panel2, 0);
            this.Controls.SetChildIndex(this.statusStrip1, 0);
            this.panel2.ResumeLayout(false);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.greenPanelHeader1.ResumeLayout(false);
            this.greenPanelHeader1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtCount)).EndInit();
            this.greenPanelHeader2.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private Green.GreenPanelHeader greenPanelHeader1;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown txtCount;
        private Green.GreenPanelHeader greenPanelHeader2;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private Green.GreenTextBox txtCodeName;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cbStatus;
        public Green.GreenButton btnExecute;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private Green.GreenTextBox txtItemCode;
        private System.Windows.Forms.ComboBox cbOrderDirections;
        private Green.GreenToggle txtIsActive;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;
        private System.Windows.Forms.ToolStripStatusLabel txtTotalCount;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel2;
        private System.Windows.Forms.ToolStripStatusLabel txtTotalPages;
        private System.Windows.Forms.DataGridViewTextBoxColumn codeTypeName;
        private System.Windows.Forms.DataGridViewTextBoxColumn itemCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn codeNameSecondaryLang;
        private System.Windows.Forms.DataGridViewTextBoxColumn status;
        private System.Windows.Forms.DataGridViewTextBoxColumn activeFrom;
        private System.Windows.Forms.DataGridViewTextBoxColumn activeTo;
    }
}