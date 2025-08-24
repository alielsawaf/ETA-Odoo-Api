
namespace EInvoice.Forms.ShowInvoice
{
    partial class frmPostedInvoice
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.cbBranches = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.cbInvoiceType = new System.Windows.Forms.ComboBox();
            this.cbStatus = new System.Windows.Forms.ComboBox();
            this.cbOrderType = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.btnSearch = new Green.GreenButton();
            this.label2 = new System.Windows.Forms.Label();
            this.monthCalendar1 = new System.Windows.Forms.MonthCalendar();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.lbLine = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel3 = new System.Windows.Forms.ToolStripStatusLabel();
            this.lbTotal = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripLabel5 = new System.Windows.Forms.ToolStripLabel();
            this.lbTaxTotal = new System.Windows.Forms.ToolStripLabel();
            this.btnExportExcel = new ToolStripGreenButton();
            this.btnExportDetailsExcel = new ToolStripGreenButton();
            this.btnSend = new ToolStripGreenButton();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.Id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.InvoiceId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Status = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.UUID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SubmissionUUID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CustomerName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Date = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.InvoiceType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Total = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TotalTax = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CreationDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.btnLocalPrint = new System.Windows.Forms.ToolStripMenuItem();
            this.btnUpdate = new System.Windows.Forms.ToolStripMenuItem();
            this.btnLocalDelete = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.btnCreateCreditNote = new System.Windows.Forms.ToolStripMenuItem();
            this.btnCreateDebitNote = new System.Windows.Forms.ToolStripMenuItem();
            this.btnCheck = new System.Windows.Forms.ToolStripMenuItem();
            this.btnPrintAr = new System.Windows.Forms.ToolStripMenuItem();
            this.btnPrintEn = new System.Windows.Forms.ToolStripMenuItem();
            this.groupBox3.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.contextMenuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox3
            // 
            this.groupBox3.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox3.Controls.Add(this.cbBranches);
            this.groupBox3.Controls.Add(this.label5);
            this.groupBox3.Controls.Add(this.cbInvoiceType);
            this.groupBox3.Controls.Add(this.cbStatus);
            this.groupBox3.Controls.Add(this.cbOrderType);
            this.groupBox3.Controls.Add(this.label6);
            this.groupBox3.Controls.Add(this.label4);
            this.groupBox3.Controls.Add(this.label3);
            this.groupBox3.Controls.Add(this.btnSearch);
            this.groupBox3.Controls.Add(this.label2);
            this.groupBox3.Controls.Add(this.monthCalendar1);
            this.groupBox3.Controls.Add(this.txtSearch);
            this.groupBox3.Location = new System.Drawing.Point(904, 57);
            this.groupBox3.Margin = new System.Windows.Forms.Padding(5);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Padding = new System.Windows.Forms.Padding(5);
            this.groupBox3.Size = new System.Drawing.Size(269, 560);
            this.groupBox3.TabIndex = 23;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "البحث";
            // 
            // cbBranches
            // 
            this.cbBranches.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cbBranches.FormattingEnabled = true;
            this.cbBranches.Location = new System.Drawing.Point(17, 452);
            this.cbBranches.Margin = new System.Windows.Forms.Padding(6);
            this.cbBranches.Name = "cbBranches";
            this.cbBranches.Size = new System.Drawing.Size(227, 32);
            this.cbBranches.TabIndex = 35;
            // 
            // label5
            // 
            this.label5.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label5.AutoSize = true;
            this.label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(111)))), ((int)(((byte)(139)))));
            this.label5.Location = new System.Drawing.Point(215, 426);
            this.label5.Margin = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(41, 26);
            this.label5.TabIndex = 34;
            this.label5.Text = "الفرع";
            // 
            // cbInvoiceType
            // 
            this.cbInvoiceType.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cbInvoiceType.FormattingEnabled = true;
            this.cbInvoiceType.Location = new System.Drawing.Point(17, 394);
            this.cbInvoiceType.Name = "cbInvoiceType";
            this.cbInvoiceType.Size = new System.Drawing.Size(227, 32);
            this.cbInvoiceType.TabIndex = 33;
            // 
            // cbStatus
            // 
            this.cbStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cbStatus.FormattingEnabled = true;
            this.cbStatus.Location = new System.Drawing.Point(17, 336);
            this.cbStatus.Name = "cbStatus";
            this.cbStatus.Size = new System.Drawing.Size(227, 32);
            this.cbStatus.TabIndex = 33;
            // 
            // cbOrderType
            // 
            this.cbOrderType.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cbOrderType.FormattingEnabled = true;
            this.cbOrderType.Items.AddRange(new object[] {
            "مبيعات",
            "مشتريات"});
            this.cbOrderType.Location = new System.Drawing.Point(17, 278);
            this.cbOrderType.Name = "cbOrderType";
            this.cbOrderType.Size = new System.Drawing.Size(227, 32);
            this.cbOrderType.TabIndex = 33;
            // 
            // label6
            // 
            this.label6.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label6.AutoSize = true;
            this.label6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(111)))), ((int)(((byte)(139)))));
            this.label6.Location = new System.Drawing.Point(147, 367);
            this.label6.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(108, 26);
            this.label6.TabIndex = 32;
            this.label6.Text = "فواتير واشعارات";
            // 
            // label4
            // 
            this.label4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label4.AutoSize = true;
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(111)))), ((int)(((byte)(139)))));
            this.label4.Location = new System.Drawing.Point(211, 310);
            this.label4.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(45, 26);
            this.label4.TabIndex = 32;
            this.label4.Text = "الحالة";
            // 
            // label3
            // 
            this.label3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label3.AutoSize = true;
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(111)))), ((int)(((byte)(139)))));
            this.label3.Location = new System.Drawing.Point(171, 252);
            this.label3.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(84, 26);
            this.label3.TabIndex = 32;
            this.label3.Text = "نوع الفاتورة";
            // 
            // btnSearch
            // 
            this.btnSearch.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSearch.BackgorundColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnSearch.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnSearch.BorderColor = System.Drawing.Color.Transparent;
            this.btnSearch.BorderColorIsActive = System.Drawing.Color.Transparent;
            this.btnSearch.BorderWidth = 0;
            this.btnSearch.CharSet = "f002";
            this.btnSearch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.IconAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnSearch.IconColor = System.Drawing.Color.White;
            this.btnSearch.IconColorIsActive = System.Drawing.Color.White;
            this.btnSearch.IconIsShow = true;
            this.btnSearch.IconSize = 10F;
            this.btnSearch.IconStyle = FontAwesomeStyle.Solid;
            this.btnSearch.Location = new System.Drawing.Point(8, 511);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.PaddingIcon = new System.Windows.Forms.Padding(0, 2, 0, 0);
            this.btnSearch.PaddingText = new System.Windows.Forms.Padding(0);
            this.btnSearch.Radius = 200;
            this.btnSearch.Shape = BaseControls.GreenShape.Rectangl;
            this.btnSearch.Side = 8;
            this.btnSearch.Size = new System.Drawing.Size(253, 38);
            this.btnSearch.TabIndex = 31;
            this.btnSearch.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnSearch.TextColorIsActive = System.Drawing.Color.White;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(111)))), ((int)(((byte)(139)))));
            this.label2.Location = new System.Drawing.Point(212, 194);
            this.label2.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(44, 26);
            this.label2.TabIndex = 25;
            this.label2.Text = "البحث";
            // 
            // monthCalendar1
            // 
            this.monthCalendar1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.monthCalendar1.Location = new System.Drawing.Point(21, 30);
            this.monthCalendar1.MaxSelectionCount = 10000;
            this.monthCalendar1.Name = "monthCalendar1";
            this.monthCalendar1.TabIndex = 25;
            // 
            // txtSearch
            // 
            this.txtSearch.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSearch.Location = new System.Drawing.Point(17, 220);
            this.txtSearch.Margin = new System.Windows.Forms.Padding(6, 12, 6, 12);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(227, 32);
            this.txtSearch.TabIndex = 1;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            // 
            // groupBox2
            // 
            this.groupBox2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox2.Controls.Add(this.statusStrip1);
            this.groupBox2.Controls.Add(this.dataGridView1);
            this.groupBox2.Location = new System.Drawing.Point(9, 57);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(5);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(5);
            this.groupBox2.Size = new System.Drawing.Size(886, 560);
            this.groupBox2.TabIndex = 24;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "الفواتير";
            // 
            // statusStrip1
            // 
            this.statusStrip1.Font = new System.Drawing.Font("Cairo", 9F);
            this.statusStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabel1,
            this.lbLine,
            this.toolStripStatusLabel3,
            this.lbTotal,
            this.toolStripLabel5,
            this.lbTaxTotal,
            this.btnExportExcel,
            this.btnExportDetailsExcel,
            this.btnSend});
            this.statusStrip1.Location = new System.Drawing.Point(5, 513);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Padding = new System.Windows.Forms.Padding(1, 0, 22, 0);
            this.statusStrip1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.statusStrip1.Size = new System.Drawing.Size(876, 42);
            this.statusStrip1.TabIndex = 7;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // toolStripStatusLabel1
            // 
            this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            this.toolStripStatusLabel1.Size = new System.Drawing.Size(69, 37);
            this.toolStripStatusLabel1.Text = "عدد الفواتير";
            // 
            // lbLine
            // 
            this.lbLine.ForeColor = System.Drawing.Color.Red;
            this.lbLine.Name = "lbLine";
            this.lbLine.Size = new System.Drawing.Size(17, 37);
            this.lbLine.Text = "0";
            // 
            // toolStripStatusLabel3
            // 
            this.toolStripStatusLabel3.Name = "toolStripStatusLabel3";
            this.toolStripStatusLabel3.Size = new System.Drawing.Size(51, 37);
            this.toolStripStatusLabel3.Text = "الاجمالي";
            // 
            // lbTotal
            // 
            this.lbTotal.ForeColor = System.Drawing.Color.Red;
            this.lbTotal.Name = "lbTotal";
            this.lbTotal.Size = new System.Drawing.Size(17, 37);
            this.lbTotal.Text = "0";
            // 
            // toolStripLabel5
            // 
            this.toolStripLabel5.Name = "toolStripLabel5";
            this.toolStripLabel5.Size = new System.Drawing.Size(87, 40);
            this.toolStripLabel5.Text = "اجمالي الضريبة:";
            // 
            // lbTaxTotal
            // 
            this.lbTaxTotal.ForeColor = System.Drawing.Color.Red;
            this.lbTaxTotal.Name = "lbTaxTotal";
            this.lbTaxTotal.Size = new System.Drawing.Size(17, 40);
            this.lbTaxTotal.Text = "0";
            // 
            // btnExportExcel
            // 
            this.btnExportExcel.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.btnExportExcel.BackColor = System.Drawing.Color.Transparent;
            this.btnExportExcel.BackgorundColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnExportExcel.BackgroundColor = System.Drawing.Color.White;
            this.btnExportExcel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnExportExcel.BorderColorIsActive = System.Drawing.Color.White;
            this.btnExportExcel.BorderWidth = 2;
            this.btnExportExcel.CharSet = "f65b";
            this.btnExportExcel.IconAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnExportExcel.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnExportExcel.IconColorIsActive = System.Drawing.Color.White;
            this.btnExportExcel.IconIsShow = true;
            this.btnExportExcel.IconSize = 11F;
            this.btnExportExcel.IconStyle = FontAwesomeStyle.Solid;
            this.btnExportExcel.Name = "btnExportExcel";
            this.btnExportExcel.PaddingIcon = new System.Windows.Forms.Padding(0);
            this.btnExportExcel.PaddingText = new System.Windows.Forms.Padding(0);
            this.btnExportExcel.Radius = 10;
            this.btnExportExcel.Shape = BaseControls.GreenShape.Round;
            this.btnExportExcel.Side = 8;
            this.btnExportExcel.Size = new System.Drawing.Size(40, 40);
            this.btnExportExcel.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnExportExcel.TextColorIsActive = System.Drawing.Color.White;
            this.btnExportExcel.ToolTipText = "تصدير الفواتير";
            this.btnExportExcel.Click += new System.EventHandler(this.btnExportExcel_Click);
            // 
            // btnExportDetailsExcel
            // 
            this.btnExportDetailsExcel.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.btnExportDetailsExcel.BackColor = System.Drawing.Color.Transparent;
            this.btnExportDetailsExcel.BackgorundColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnExportDetailsExcel.BackgroundColor = System.Drawing.Color.White;
            this.btnExportDetailsExcel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnExportDetailsExcel.BorderColorIsActive = System.Drawing.Color.White;
            this.btnExportDetailsExcel.BorderWidth = 2;
            this.btnExportDetailsExcel.CharSet = "f65b";
            this.btnExportDetailsExcel.IconAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnExportDetailsExcel.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnExportDetailsExcel.IconColorIsActive = System.Drawing.Color.White;
            this.btnExportDetailsExcel.IconIsShow = true;
            this.btnExportDetailsExcel.IconSize = 11F;
            this.btnExportDetailsExcel.IconStyle = FontAwesomeStyle.Solid;
            this.btnExportDetailsExcel.Name = "btnExportExcel";
            this.btnExportDetailsExcel.PaddingIcon = new System.Windows.Forms.Padding(0);
            this.btnExportDetailsExcel.PaddingText = new System.Windows.Forms.Padding(0);
            this.btnExportDetailsExcel.Radius = 10;
            this.btnExportDetailsExcel.Shape = BaseControls.GreenShape.Round;
            this.btnExportDetailsExcel.Side = 8;
            this.btnExportDetailsExcel.Size = new System.Drawing.Size(40, 40);
            this.btnExportDetailsExcel.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnExportDetailsExcel.TextColorIsActive = System.Drawing.Color.White;
            this.btnExportDetailsExcel.ToolTipText = "تصدير تفاصيل الفواتير";
            this.btnExportDetailsExcel.Click += new System.EventHandler(this.btnExportDetailsExcel_Click);
            // 
            // btnSend
            // 
            this.btnSend.BackColor = System.Drawing.Color.Transparent;
            this.btnSend.BackgorundColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnSend.BackgroundColor = System.Drawing.Color.White;
            this.btnSend.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnSend.BorderColorIsActive = System.Drawing.Color.White;
            this.btnSend.BorderWidth = 2;
            this.btnSend.CharSet = "e20a";
            this.btnSend.IconAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnSend.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnSend.IconColorIsActive = System.Drawing.Color.White;
            this.btnSend.IconIsShow = true;
            this.btnSend.IconSize = 11F;
            this.btnSend.IconStyle = FontAwesomeStyle.Solid;
            this.btnSend.Name = "btnExportExcel";
            this.btnSend.PaddingIcon = new System.Windows.Forms.Padding(0);
            this.btnSend.PaddingText = new System.Windows.Forms.Padding(0);
            this.btnSend.Radius = 10;
            this.btnSend.Shape = BaseControls.GreenShape.Round;
            this.btnSend.Side = 8;
            this.btnSend.Size = new System.Drawing.Size(40, 40);
            this.btnSend.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnSend.TextColorIsActive = System.Drawing.Color.White;
            this.btnSend.ToolTipText = "ارسال الفواتير الي الضرائب";
            this.btnSend.Click += new System.EventHandler(this.btnSand_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.DisplayedCells;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridView1.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Changa", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle5.Padding = new System.Windows.Forms.Padding(0, 5, 0, 5);
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Id,
            this.InvoiceId,
            this.Status,
            this.UUID,
            this.SubmissionUUID,
            this.CustomerName,
            this.Date,
            this.InvoiceType,
            this.Total,
            this.TotalTax,
            this.CreationDate});
            this.dataGridView1.ContextMenuStrip = this.contextMenuStrip1;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Changa", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridView1.DefaultCellStyle = dataGridViewCellStyle6;
            this.dataGridView1.EnableHeadersVisualStyles = false;
            this.dataGridView1.Location = new System.Drawing.Point(13, 33);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(6, 12, 6, 12);
            this.dataGridView1.MultiSelect = false;
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle7.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Changa", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle7.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle7.Padding = new System.Windows.Forms.Padding(0, 5, 0, 5);
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView1.RowHeadersDefaultCellStyle = dataGridViewCellStyle7;
            this.dataGridView1.RowHeadersVisible = false;
            this.dataGridView1.RowHeadersWidth = 51;
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.dataGridView1.RowsDefaultCellStyle = dataGridViewCellStyle8;
            this.dataGridView1.RowTemplate.Height = 35;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(862, 473);
            this.dataGridView1.TabIndex = 5;
            this.dataGridView1.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellDoubleClick);
            this.dataGridView1.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.dataGridView1_DataBindingComplete);
            // 
            // Id
            // 
            this.Id.DataPropertyName = "Id";
            this.Id.HeaderText = "Id";
            this.Id.MinimumWidth = 6;
            this.Id.Name = "Id";
            this.Id.Visible = false;
            // 
            // InvoiceId
            // 
            this.InvoiceId.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.InvoiceId.DataPropertyName = "InvoiceId";
            this.InvoiceId.HeaderText = "رقم الفاتورة";
            this.InvoiceId.MinimumWidth = 6;
            this.InvoiceId.Name = "InvoiceId";
            this.InvoiceId.Width = 110;
            // 
            // Status
            // 
            this.Status.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.Status.DataPropertyName = "Status";
            this.Status.HeaderText = "الحالة";
            this.Status.MinimumWidth = 6;
            this.Status.Name = "Status";
            this.Status.Width = 70;
            // 
            // UUID
            // 
            this.UUID.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.UUID.DataPropertyName = "UUID";
            this.UUID.HeaderText = "UUID";
            this.UUID.MinimumWidth = 6;
            this.UUID.Name = "UUID";
            this.UUID.Width = 68;
            // 
            // SubmissionUUID
            // 
            this.SubmissionUUID.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.SubmissionUUID.DataPropertyName = "SubmissionUUID";
            this.SubmissionUUID.HeaderText = "SumisionId";
            this.SubmissionUUID.MinimumWidth = 6;
            this.SubmissionUUID.Name = "SubmissionUUID";
            this.SubmissionUUID.Width = 107;
            // 
            // CustomerName
            // 
            this.CustomerName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.CustomerName.HeaderText = "العميل";
            this.CustomerName.Name = "CustomerName";
            this.CustomerName.Width = 76;
            // 
            // Date
            // 
            this.Date.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.Date.DataPropertyName = "Date";
            this.Date.HeaderText = "التاريخ";
            this.Date.MinimumWidth = 6;
            this.Date.Name = "Date";
            this.Date.Width = 69;
            // 
            // InvoiceType
            // 
            this.InvoiceType.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.InvoiceType.DataPropertyName = "InvoiceType";
            this.InvoiceType.HeaderText = "النوع";
            this.InvoiceType.MinimumWidth = 6;
            this.InvoiceType.Name = "InvoiceType";
            this.InvoiceType.Visible = false;
            // 
            // Total
            // 
            this.Total.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.Total.DataPropertyName = "Total";
            this.Total.HeaderText = "الاجمالي";
            this.Total.MinimumWidth = 6;
            this.Total.Name = "Total";
            this.Total.Width = 87;
            // 
            // TotalTax
            // 
            this.TotalTax.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.TotalTax.DataPropertyName = "TotalTax";
            this.TotalTax.HeaderText = "اجمالي الضريبة";
            this.TotalTax.Name = "TotalTax";
            this.TotalTax.Width = 122;
            // 
            // CreationDate
            // 
            this.CreationDate.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.CreationDate.DataPropertyName = "CreationDate";
            this.CreationDate.HeaderText = "تاريخ الارسال";
            this.CreationDate.MinimumWidth = 6;
            this.CreationDate.Name = "CreationDate";
            this.CreationDate.Width = 108;
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Font = new System.Drawing.Font("Cairo", 10F, System.Drawing.FontStyle.Bold);
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btnLocalPrint,
            this.btnUpdate,
            this.btnLocalDelete,
            this.toolStripSeparator1,
            this.btnCreateCreditNote,
            this.btnCreateDebitNote,
            this.btnCheck,
            this.btnPrintAr,
            this.btnPrintEn});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.contextMenuStrip1.Size = new System.Drawing.Size(195, 250);
            // 
            // btnLocalPrint
            // 
            this.btnLocalPrint.Name = "btnLocalPrint";
            this.btnLocalPrint.Size = new System.Drawing.Size(194, 30);
            this.btnLocalPrint.Text = "طباعة داخلية";
            this.btnLocalPrint.Click += new System.EventHandler(this.btnLocalPrint_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(194, 30);
            this.btnUpdate.Text = "تعديل";
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btnLocalDelete
            // 
            this.btnLocalDelete.Name = "btnLocalDelete";
            this.btnLocalDelete.Size = new System.Drawing.Size(194, 30);
            this.btnLocalDelete.Text = "حذف";
            this.btnLocalDelete.Click += new System.EventHandler(this.btnLocalDelete_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(191, 6);
            // 
            // btnCreateCreditNote
            // 
            this.btnCreateCreditNote.Name = "btnCreateCreditNote";
            this.btnCreateCreditNote.Size = new System.Drawing.Size(194, 30);
            this.btnCreateCreditNote.Text = "انشاء اشعار خصم";
            this.btnCreateCreditNote.Click += new System.EventHandler(this.btnCreateCreditNote_Click);
            // 
            // btnCreateDebitNote
            // 
            this.btnCreateDebitNote.Name = "btnCreateDebitNote";
            this.btnCreateDebitNote.Size = new System.Drawing.Size(194, 30);
            this.btnCreateDebitNote.Text = "انشاء اشعار اضافة";
            this.btnCreateDebitNote.Click += new System.EventHandler(this.btnCreateDebitNote_Click);
            // 
            // btnCheck
            // 
            this.btnCheck.Name = "btnCheck";
            this.btnCheck.Size = new System.Drawing.Size(194, 30);
            this.btnCheck.Text = "فحص الحالة";
            this.btnCheck.Click += new System.EventHandler(this.btnCheck_Click);
            // 
            // btnPrintAr
            // 
            this.btnPrintAr.Name = "btnPrintAr";
            this.btnPrintAr.Size = new System.Drawing.Size(194, 30);
            this.btnPrintAr.Text = "طباعة عربي";
            this.btnPrintAr.Click += new System.EventHandler(this.btnPrintAr_Click);
            // 
            // btnPrintEn
            // 
            this.btnPrintEn.Name = "btnPrintEn";
            this.btnPrintEn.Size = new System.Drawing.Size(194, 30);
            this.btnPrintEn.Text = "طباعة انجليزي";
            this.btnPrintEn.Click += new System.EventHandler(this.btnPrintEn_Click);
            // 
            // frmPostedInvoice
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 24F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1187, 632);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox3);
            this.Name = "frmPostedInvoice";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.Text = "الفواتير المحفوظة داخليا";
            this.Load += new System.EventHandler(this.frmPostedInvoice_Load);
            this.Controls.SetChildIndex(this.groupBox3, 0);
            this.Controls.SetChildIndex(this.groupBox2, 0);
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.contextMenuStrip1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtSearch;
        private Green.GreenButton btnSearch;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;
        private System.Windows.Forms.ToolStripStatusLabel lbLine;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel3;
        private System.Windows.Forms.ToolStripStatusLabel lbTotal;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Id;
        private System.Windows.Forms.DataGridViewTextBoxColumn InvoiceId;
        private System.Windows.Forms.DataGridViewTextBoxColumn Status;
        private System.Windows.Forms.DataGridViewTextBoxColumn UUID;
        private System.Windows.Forms.DataGridViewTextBoxColumn SubmissionUUID;
        private System.Windows.Forms.DataGridViewTextBoxColumn CustomerName;
        private System.Windows.Forms.DataGridViewTextBoxColumn Date;
        private System.Windows.Forms.DataGridViewTextBoxColumn InvoiceType;
        private System.Windows.Forms.DataGridViewTextBoxColumn Total;
        private System.Windows.Forms.DataGridViewTextBoxColumn TotalTax;
        private System.Windows.Forms.DataGridViewTextBoxColumn CreationDate;
        private System.Windows.Forms.ToolStripMenuItem btnLocalPrint;
        private System.Windows.Forms.ToolStripMenuItem btnUpdate;
        private System.Windows.Forms.ToolStripMenuItem btnLocalDelete;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem btnCheck;
        private System.Windows.Forms.ToolStripLabel toolStripLabel5;
        private System.Windows.Forms.ToolStripLabel lbTaxTotal;
        private System.Windows.Forms.MonthCalendar monthCalendar1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cbOrderType;
        private System.Windows.Forms.ComboBox cbStatus;
        private System.Windows.Forms.Label label4;
        private ToolStripGreenButton btnExportExcel;
        private System.Windows.Forms.ToolStripMenuItem btnPrintAr;
        private System.Windows.Forms.ToolStripMenuItem btnPrintEn;
        private System.Windows.Forms.ComboBox cbBranches;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cbInvoiceType;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ToolStripMenuItem btnCreateCreditNote;
        private System.Windows.Forms.ToolStripMenuItem btnCreateDebitNote;
        private ToolStripGreenButton btnExportDetailsExcel;
        private ToolStripGreenButton btnSend;
    }
}