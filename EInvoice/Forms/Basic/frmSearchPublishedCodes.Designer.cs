namespace EInvoice.Forms.Basic
{
    partial class frmSearchPublishedCodes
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
            this.panel2 = new System.Windows.Forms.Panel();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.greenPanelHeader1 = new Green.GreenPanelHeader();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.parentCodeLookupValue = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.codeLookupValue = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.codeNameSecondaryLang = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.codeDescriptionSecondaryLang = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.parentLevelName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.codeTypeNamePrimaryLang = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.codeNamePrimaryLang = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.codeDescriptionPrimaryLang = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.btnSubmtCode = new System.Windows.Forms.ToolStripMenuItem();
            this.label2 = new System.Windows.Forms.Label();
            this.txtCount = new System.Windows.Forms.NumericUpDown();
            this.greenPanelHeader2 = new Green.GreenPanelHeader();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.txtName = new Green.GreenTextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.cbCode = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtDescrapation = new Green.GreenTextBox();
            this.txtGPCCode = new Green.GreenTextBox();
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
            this.contextMenuStrip1.SuspendLayout();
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
            this.panel2.Location = new System.Drawing.Point(4, 54);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(959, 398);
            this.panel2.TabIndex = 11;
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
            this.splitContainer1.Size = new System.Drawing.Size(959, 398);
            this.splitContainer1.SplitterDistance = 602;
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
            this.greenPanelHeader1.Size = new System.Drawing.Size(602, 398);
            this.greenPanelHeader1.StoredHeight = 398;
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
            this.parentCodeLookupValue,
            this.codeLookupValue,
            this.codeNameSecondaryLang,
            this.codeDescriptionSecondaryLang,
            this.parentLevelName,
            this.codeTypeNamePrimaryLang,
            this.codeNamePrimaryLang,
            this.codeDescriptionPrimaryLang});
            this.dataGridView1.ContextMenuStrip = this.contextMenuStrip1;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Changa", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(107)))), ((int)(((byte)(131)))));
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridView1.DefaultCellStyle = dataGridViewCellStyle2;
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView1.EnableHeadersVisualStyles = false;
            this.dataGridView1.Location = new System.Drawing.Point(0, 40);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(6, 12, 6, 12);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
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
            this.dataGridView1.Size = new System.Drawing.Size(602, 358);
            this.dataGridView1.TabIndex = 514;
            this.dataGridView1.MouseDown += new System.Windows.Forms.MouseEventHandler(this.dataGridView1_MouseDown);
            // 
            // parentCodeLookupValue
            // 
            this.parentCodeLookupValue.DataPropertyName = "parentCodeLookupValue";
            this.parentCodeLookupValue.HeaderText = "GPC";
            this.parentCodeLookupValue.Name = "parentCodeLookupValue";
            this.parentCodeLookupValue.ReadOnly = true;
            this.parentCodeLookupValue.Width = 60;
            // 
            // codeLookupValue
            // 
            this.codeLookupValue.DataPropertyName = "codeLookupValue";
            this.codeLookupValue.HeaderText = "GPC";
            this.codeLookupValue.Name = "codeLookupValue";
            this.codeLookupValue.ReadOnly = true;
            this.codeLookupValue.Width = 60;
            // 
            // codeNameSecondaryLang
            // 
            this.codeNameSecondaryLang.DataPropertyName = "codeNameSecondaryLang";
            this.codeNameSecondaryLang.HeaderText = "الاسم";
            this.codeNameSecondaryLang.Name = "codeNameSecondaryLang";
            this.codeNameSecondaryLang.ReadOnly = true;
            this.codeNameSecondaryLang.Width = 74;
            // 
            // codeDescriptionSecondaryLang
            // 
            this.codeDescriptionSecondaryLang.DataPropertyName = "codeDescriptionSecondaryLang";
            this.codeDescriptionSecondaryLang.HeaderText = "وصف";
            this.codeDescriptionSecondaryLang.Name = "codeDescriptionSecondaryLang";
            this.codeDescriptionSecondaryLang.ReadOnly = true;
            this.codeDescriptionSecondaryLang.Width = 72;
            // 
            // parentLevelName
            // 
            this.parentLevelName.DataPropertyName = "parentLevelName";
            this.parentLevelName.HeaderText = "الفئة";
            this.parentLevelName.Name = "parentLevelName";
            this.parentLevelName.ReadOnly = true;
            this.parentLevelName.Width = 69;
            // 
            // codeTypeNamePrimaryLang
            // 
            this.codeTypeNamePrimaryLang.DataPropertyName = "codeTypeNamePrimaryLang";
            this.codeTypeNamePrimaryLang.HeaderText = "النوع";
            this.codeTypeNamePrimaryLang.Name = "codeTypeNamePrimaryLang";
            this.codeTypeNamePrimaryLang.ReadOnly = true;
            this.codeTypeNamePrimaryLang.Width = 68;
            // 
            // codeNamePrimaryLang
            // 
            this.codeNamePrimaryLang.DataPropertyName = "codeNamePrimaryLang";
            this.codeNamePrimaryLang.HeaderText = "Name";
            this.codeNamePrimaryLang.Name = "codeNamePrimaryLang";
            this.codeNamePrimaryLang.ReadOnly = true;
            this.codeNamePrimaryLang.Width = 74;
            // 
            // codeDescriptionPrimaryLang
            // 
            this.codeDescriptionPrimaryLang.DataPropertyName = "codeDescriptionPrimaryLang";
            this.codeDescriptionPrimaryLang.HeaderText = "Description";
            this.codeDescriptionPrimaryLang.Name = "codeDescriptionPrimaryLang";
            this.codeDescriptionPrimaryLang.ReadOnly = true;
            this.codeDescriptionPrimaryLang.Width = 109;
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btnSubmtCode});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(146, 32);
            // 
            // btnSubmtCode
            // 
            this.btnSubmtCode.Font = new System.Drawing.Font("Cairo", 9F);
            this.btnSubmtCode.Name = "btnSubmtCode";
            this.btnSubmtCode.Size = new System.Drawing.Size(145, 28);
            this.btnSubmtCode.Text = "تكويد لنفسي";
            this.btnSubmtCode.Click += new System.EventHandler(this.btnSubmtCode_Click);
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
            this.greenPanelHeader2.Size = new System.Drawing.Size(353, 398);
            this.greenPanelHeader2.StoredHeight = 398;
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
            this.tableLayoutPanel1.Controls.Add(this.txtName, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.label4, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.label3, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.label5, 1, 2);
            this.tableLayoutPanel1.Controls.Add(this.cbCode, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.label6, 1, 3);
            this.tableLayoutPanel1.Controls.Add(this.txtDescrapation, 0, 3);
            this.tableLayoutPanel1.Controls.Add(this.txtGPCCode, 0, 2);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(3, 43);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 4;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(347, 167);
            this.tableLayoutPanel1.TabIndex = 515;
            // 
            // txtName
            // 
            this.txtName.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(246)))), ((int)(((byte)(242)))));
            this.txtName.BackgroundColorIsActive = System.Drawing.Color.White;
            this.txtName.BorderColor = System.Drawing.Color.Silver;
            this.txtName.BorderIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(37)))), ((int)(((byte)(65)))));
            this.txtName.BorderWidth = 1;
            this.txtName.CharSet = "f508";
            this.txtName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtName.Font = new System.Drawing.Font("Cairo", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.txtName.IconAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.txtName.IconColor = System.Drawing.Color.Silver;
            this.txtName.IconColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(37)))), ((int)(((byte)(65)))));
            this.txtName.IconIsShow = false;
            this.txtName.IconSize = 12F;
            this.txtName.IconStyle = FontAwesomeStyle.Solid;
            this.txtName.isDigital = false;
            this.txtName.LineColor = System.Drawing.Color.Transparent;
            this.txtName.LineColorIsActive = System.Drawing.Color.Transparent;
            this.txtName.Lines = new string[0];
            this.txtName.Location = new System.Drawing.Point(3, 3);
            this.txtName.Multiline = false;
            this.txtName.Name = "txtName";
            this.txtName.PaddingIcon = new System.Windows.Forms.Padding(10, 2, 13, 0);
            this.txtName.PaddingText = new System.Windows.Forms.Padding(15, 5, 20, 5);
            this.txtName.Radius = 10;
            this.txtName.ReadOnly = false;
            this.txtName.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtName.Shape = BaseControls.GreenShape.Rectangl;
            this.txtName.Side = 8;
            this.txtName.Size = new System.Drawing.Size(247, 35);
            this.txtName.TabIndex = 516;
            this.txtName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtName.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.txtName.TextStyle = TextStyle.Normal;
            this.txtName.UseSystemPasswordChar = false;
            this.txtName.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(166)))), ((int)(((byte)(166)))));
            this.txtName.WaterMarkText = "ادخل اسم الصنف المراد البحث عنه";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label4.Location = new System.Drawing.Point(256, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(88, 41);
            this.label4.TabIndex = 0;
            this.label4.Text = "الاسم";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label3.Location = new System.Drawing.Point(256, 41);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(88, 41);
            this.label3.TabIndex = 0;
            this.label3.Text = "النوع";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label5.Location = new System.Drawing.Point(256, 82);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(88, 41);
            this.label5.TabIndex = 0;
            this.label5.Text = "GPC Code";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cbCode
            // 
            this.cbCode.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cbCode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbCode.FormattingEnabled = true;
            this.cbCode.Items.AddRange(new object[] {
            "GS1",
            "EGS"});
            this.cbCode.Location = new System.Drawing.Point(3, 44);
            this.cbCode.Name = "cbCode";
            this.cbCode.Size = new System.Drawing.Size(247, 32);
            this.cbCode.TabIndex = 1;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label6.Location = new System.Drawing.Point(256, 123);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(88, 44);
            this.label6.TabIndex = 0;
            this.label6.Text = "وصف";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtDescrapation
            // 
            this.txtDescrapation.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(246)))), ((int)(((byte)(242)))));
            this.txtDescrapation.BackgroundColorIsActive = System.Drawing.Color.White;
            this.txtDescrapation.BorderColor = System.Drawing.Color.Silver;
            this.txtDescrapation.BorderIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(37)))), ((int)(((byte)(65)))));
            this.txtDescrapation.BorderWidth = 1;
            this.txtDescrapation.CharSet = "f508";
            this.txtDescrapation.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtDescrapation.Font = new System.Drawing.Font("Cairo", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.txtDescrapation.IconAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.txtDescrapation.IconColor = System.Drawing.Color.Silver;
            this.txtDescrapation.IconColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(37)))), ((int)(((byte)(65)))));
            this.txtDescrapation.IconIsShow = false;
            this.txtDescrapation.IconSize = 12F;
            this.txtDescrapation.IconStyle = FontAwesomeStyle.Solid;
            this.txtDescrapation.isDigital = false;
            this.txtDescrapation.LineColor = System.Drawing.Color.Transparent;
            this.txtDescrapation.LineColorIsActive = System.Drawing.Color.Transparent;
            this.txtDescrapation.Lines = new string[0];
            this.txtDescrapation.Location = new System.Drawing.Point(3, 126);
            this.txtDescrapation.Multiline = false;
            this.txtDescrapation.Name = "txtDescrapation";
            this.txtDescrapation.PaddingIcon = new System.Windows.Forms.Padding(10, 2, 13, 0);
            this.txtDescrapation.PaddingText = new System.Windows.Forms.Padding(15, 5, 20, 5);
            this.txtDescrapation.Radius = 10;
            this.txtDescrapation.ReadOnly = false;
            this.txtDescrapation.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtDescrapation.Shape = BaseControls.GreenShape.Rectangl;
            this.txtDescrapation.Side = 8;
            this.txtDescrapation.Size = new System.Drawing.Size(247, 35);
            this.txtDescrapation.TabIndex = 516;
            this.txtDescrapation.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtDescrapation.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.txtDescrapation.TextStyle = TextStyle.Normal;
            this.txtDescrapation.UseSystemPasswordChar = false;
            this.txtDescrapation.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(166)))), ((int)(((byte)(166)))));
            this.txtDescrapation.WaterMarkText = "ادخل وصف للصنف";
            // 
            // txtGPCCode
            // 
            this.txtGPCCode.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(246)))), ((int)(((byte)(242)))));
            this.txtGPCCode.BackgroundColorIsActive = System.Drawing.Color.White;
            this.txtGPCCode.BorderColor = System.Drawing.Color.Silver;
            this.txtGPCCode.BorderIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(37)))), ((int)(((byte)(65)))));
            this.txtGPCCode.BorderWidth = 1;
            this.txtGPCCode.CharSet = "f508";
            this.txtGPCCode.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtGPCCode.Font = new System.Drawing.Font("Cairo", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.txtGPCCode.IconAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.txtGPCCode.IconColor = System.Drawing.Color.Silver;
            this.txtGPCCode.IconColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(37)))), ((int)(((byte)(65)))));
            this.txtGPCCode.IconIsShow = false;
            this.txtGPCCode.IconSize = 12F;
            this.txtGPCCode.IconStyle = FontAwesomeStyle.Solid;
            this.txtGPCCode.isDigital = false;
            this.txtGPCCode.LineColor = System.Drawing.Color.Transparent;
            this.txtGPCCode.LineColorIsActive = System.Drawing.Color.Transparent;
            this.txtGPCCode.Lines = new string[0];
            this.txtGPCCode.Location = new System.Drawing.Point(3, 85);
            this.txtGPCCode.Multiline = false;
            this.txtGPCCode.Name = "txtGPCCode";
            this.txtGPCCode.PaddingIcon = new System.Windows.Forms.Padding(10, 2, 13, 0);
            this.txtGPCCode.PaddingText = new System.Windows.Forms.Padding(15, 5, 20, 5);
            this.txtGPCCode.Radius = 10;
            this.txtGPCCode.ReadOnly = false;
            this.txtGPCCode.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtGPCCode.Shape = BaseControls.GreenShape.Rectangl;
            this.txtGPCCode.Side = 8;
            this.txtGPCCode.Size = new System.Drawing.Size(247, 35);
            this.txtGPCCode.TabIndex = 516;
            this.txtGPCCode.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtGPCCode.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.txtGPCCode.TextStyle = TextStyle.Normal;
            this.txtGPCCode.UseSystemPasswordChar = false;
            this.txtGPCCode.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(166)))), ((int)(((byte)(166)))));
            this.txtGPCCode.WaterMarkText = "ادخل الكود العالمي المراد البحث عنه";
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
            this.statusStrip1.Location = new System.Drawing.Point(0, 452);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.statusStrip1.Size = new System.Drawing.Size(975, 31);
            this.statusStrip1.TabIndex = 511;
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
            // frmSearchPublishedCodes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 24F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(975, 483);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.panel2);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(107)))), ((int)(((byte)(131)))));
            this.Name = "frmSearchPublishedCodes";
            this.Text = "بحث عن الكود العالمي";
            this.Load += new System.EventHandler(this.frmSearchPublishedCodes_Load);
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
            this.contextMenuStrip1.ResumeLayout(false);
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
        private Green.GreenPanelHeader greenPanelHeader2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown txtCount;
        public Green.GreenButton btnExecute;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cbCode;
        private Green.GreenTextBox txtName;
        private System.Windows.Forms.Label label6;
        private Green.GreenTextBox txtDescrapation;
        private Green.GreenTextBox txtGPCCode;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;
        private System.Windows.Forms.ToolStripStatusLabel txtTotalCount;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel2;
        private System.Windows.Forms.ToolStripStatusLabel txtTotalPages;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem btnSubmtCode;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridViewTextBoxColumn parentCodeLookupValue;
        private System.Windows.Forms.DataGridViewTextBoxColumn codeLookupValue;
        private System.Windows.Forms.DataGridViewTextBoxColumn codeNameSecondaryLang;
        private System.Windows.Forms.DataGridViewTextBoxColumn codeDescriptionSecondaryLang;
        private System.Windows.Forms.DataGridViewTextBoxColumn parentLevelName;
        private System.Windows.Forms.DataGridViewTextBoxColumn codeTypeNamePrimaryLang;
        private System.Windows.Forms.DataGridViewTextBoxColumn codeNamePrimaryLang;
        private System.Windows.Forms.DataGridViewTextBoxColumn codeDescriptionPrimaryLang;
    }
}