namespace Global.BaseForms
{
    partial class frmSummaryAfterSand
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
            this.panel2 = new System.Windows.Forms.Panel();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.splitContainer3 = new System.Windows.Forms.SplitContainer();
            this.label3 = new System.Windows.Forms.Label();
            this.splitContainer5 = new System.Windows.Forms.SplitContainer();
            this.dgvRejected = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.toolStrip3 = new System.Windows.Forms.ToolStrip();
            this.btnExportExceRejected = new ToolStripGreenButton();
            this.splitContainer2 = new System.Windows.Forms.SplitContainer();
            this.label2 = new System.Windows.Forms.Label();
            this.splitContainer4 = new System.Windows.Forms.SplitContainer();
            this.dgvAccept = new System.Windows.Forms.DataGridView();
            this.Status = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.InvoiceId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.UUID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PublicUrl = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.btnOpenUrl = new System.Windows.Forms.ToolStripMenuItem();
            this.btnCheckStauts = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStrip2 = new System.Windows.Forms.ToolStrip();
            this.btnGetSubmission = new ToolStripGreenButton();
            this.btnExportExcelAccept = new ToolStripGreenButton();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.toolStripLabel1 = new System.Windows.Forms.ToolStripLabel();
            this.lbAcceptCount = new System.Windows.Forms.ToolStripLabel();
            this.toolStripLabel2 = new System.Windows.Forms.ToolStripLabel();
            this.lbRejectCount = new System.Windows.Forms.ToolStripLabel();
            this.toolStripLabel3 = new System.Windows.Forms.ToolStripLabel();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer3)).BeginInit();
            this.splitContainer3.Panel1.SuspendLayout();
            this.splitContainer3.Panel2.SuspendLayout();
            this.splitContainer3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer5)).BeginInit();
            this.splitContainer5.Panel1.SuspendLayout();
            this.splitContainer5.Panel2.SuspendLayout();
            this.splitContainer5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRejected)).BeginInit();
            this.toolStrip3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).BeginInit();
            this.splitContainer2.Panel1.SuspendLayout();
            this.splitContainer2.Panel2.SuspendLayout();
            this.splitContainer2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer4)).BeginInit();
            this.splitContainer4.Panel1.SuspendLayout();
            this.splitContainer4.Panel2.SuspendLayout();
            this.splitContainer4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAccept)).BeginInit();
            this.contextMenuStrip1.SuspendLayout();
            this.toolStrip2.SuspendLayout();
            this.toolStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel2
            // 
            this.panel2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.splitContainer1);
            this.panel2.Location = new System.Drawing.Point(15, 47);
            this.panel2.Margin = new System.Windows.Forms.Padding(6);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1037, 541);
            this.panel2.TabIndex = 11;
            // 
            // splitContainer1
            // 
            this.splitContainer1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Margin = new System.Windows.Forms.Padding(1);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.splitContainer3);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.splitContainer2);
            this.splitContainer1.Size = new System.Drawing.Size(1035, 539);
            this.splitContainer1.SplitterDistance = 498;
            this.splitContainer1.SplitterWidth = 1;
            this.splitContainer1.TabIndex = 0;
            // 
            // splitContainer3
            // 
            this.splitContainer3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer3.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitContainer3.IsSplitterFixed = true;
            this.splitContainer3.Location = new System.Drawing.Point(0, 0);
            this.splitContainer3.Margin = new System.Windows.Forms.Padding(6);
            this.splitContainer3.Name = "splitContainer3";
            this.splitContainer3.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer3.Panel1
            // 
            this.splitContainer3.Panel1.Controls.Add(this.label3);
            // 
            // splitContainer3.Panel2
            // 
            this.splitContainer3.Panel2.Controls.Add(this.splitContainer5);
            this.splitContainer3.Size = new System.Drawing.Size(496, 537);
            this.splitContainer3.SplitterDistance = 25;
            this.splitContainer3.SplitterWidth = 8;
            this.splitContainer3.TabIndex = 0;
            // 
            // label3
            // 
            this.label3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label3.Location = new System.Drawing.Point(0, 0);
            this.label3.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(496, 25);
            this.label3.TabIndex = 0;
            this.label3.Text = "الفواتير المرفوضة";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // splitContainer5
            // 
            this.splitContainer5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer5.FixedPanel = System.Windows.Forms.FixedPanel.Panel2;
            this.splitContainer5.IsSplitterFixed = true;
            this.splitContainer5.Location = new System.Drawing.Point(0, 0);
            this.splitContainer5.Name = "splitContainer5";
            this.splitContainer5.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer5.Panel1
            // 
            this.splitContainer5.Panel1.Controls.Add(this.dgvRejected);
            // 
            // splitContainer5.Panel2
            // 
            this.splitContainer5.Panel2.Controls.Add(this.toolStrip3);
            this.splitContainer5.Size = new System.Drawing.Size(496, 504);
            this.splitContainer5.SplitterDistance = 451;
            this.splitContainer5.TabIndex = 0;
            // 
            // dgvRejected
            // 
            this.dgvRejected.AllowUserToAddRows = false;
            this.dgvRejected.AllowUserToDeleteRows = false;
            this.dgvRejected.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRejected.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRejected.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2});
            this.dgvRejected.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvRejected.Location = new System.Drawing.Point(0, 0);
            this.dgvRejected.Name = "dgvRejected";
            this.dgvRejected.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.dgvRejected.RowHeadersVisible = false;
            this.dgvRejected.RowHeadersWidth = 82;
            this.dgvRejected.Size = new System.Drawing.Size(496, 451);
            this.dgvRejected.TabIndex = 1;
            this.dgvRejected.DataSourceChanged += new System.EventHandler(this.dgvRejected_DataSourceChanged);
            // 
            // Column1
            // 
            this.Column1.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.Column1.DataPropertyName = "InvoiceId";
            this.Column1.HeaderText = "رقم الفاتورة";
            this.Column1.MinimumWidth = 120;
            this.Column1.Name = "Column1";
            this.Column1.Width = 120;
            // 
            // Column2
            // 
            this.Column2.DataPropertyName = "UUID";
            this.Column2.HeaderText = "الخطأ";
            this.Column2.Name = "Column2";
            // 
            // toolStrip3
            // 
            this.toolStrip3.Font = new System.Drawing.Font("Changa", 9F);
            this.toolStrip3.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.toolStrip3.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btnExportExceRejected});
            this.toolStrip3.Location = new System.Drawing.Point(0, 0);
            this.toolStrip3.Name = "toolStrip3";
            this.toolStrip3.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.toolStrip3.Size = new System.Drawing.Size(496, 43);
            this.toolStrip3.TabIndex = 1;
            this.toolStrip3.Text = "toolStrip3";
            // 
            // btnExportExceRejected
            // 
            this.btnExportExceRejected.BackColor = System.Drawing.Color.Transparent;
            this.btnExportExceRejected.BackgorundColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnExportExceRejected.BackgroundColor = System.Drawing.Color.White;
            this.btnExportExceRejected.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnExportExceRejected.BorderColorIsActive = System.Drawing.Color.Transparent;
            this.btnExportExceRejected.BorderWidth = 2;
            this.btnExportExceRejected.CharSet = "f65b";
            this.btnExportExceRejected.Font = new System.Drawing.Font("Changa", 9F, System.Drawing.FontStyle.Bold);
            this.btnExportExceRejected.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnExportExceRejected.IconAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnExportExceRejected.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnExportExceRejected.IconColorIsActive = System.Drawing.Color.White;
            this.btnExportExceRejected.IconIsShow = true;
            this.btnExportExceRejected.IconSize = 15F;
            this.btnExportExceRejected.IconStyle = FontAwesomeStyle.Solid;
            this.btnExportExceRejected.Name = "toolStripGreenButton1";
            this.btnExportExceRejected.PaddingIcon = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.btnExportExceRejected.PaddingText = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.btnExportExceRejected.Radius = 10;
            this.btnExportExceRejected.Shape = BaseControls.GreenShape.RoundedRectangl;
            this.btnExportExceRejected.Side = 8;
            this.btnExportExceRejected.Size = new System.Drawing.Size(150, 40);
            this.btnExportExceRejected.Text = "تصدير الي اكسيل";
            this.btnExportExceRejected.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            this.btnExportExceRejected.TextColorIsActive = System.Drawing.Color.White;
            this.btnExportExceRejected.Click += new System.EventHandler(this.btnExportExceRejected_Click);
            // 
            // splitContainer2
            // 
            this.splitContainer2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer2.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitContainer2.IsSplitterFixed = true;
            this.splitContainer2.Location = new System.Drawing.Point(0, 0);
            this.splitContainer2.Margin = new System.Windows.Forms.Padding(6);
            this.splitContainer2.Name = "splitContainer2";
            this.splitContainer2.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer2.Panel1
            // 
            this.splitContainer2.Panel1.Controls.Add(this.label2);
            // 
            // splitContainer2.Panel2
            // 
            this.splitContainer2.Panel2.Controls.Add(this.splitContainer4);
            this.splitContainer2.Size = new System.Drawing.Size(534, 537);
            this.splitContainer2.SplitterDistance = 27;
            this.splitContainer2.SplitterWidth = 8;
            this.splitContainer2.TabIndex = 0;
            // 
            // label2
            // 
            this.label2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label2.Location = new System.Drawing.Point(0, 0);
            this.label2.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(534, 27);
            this.label2.TabIndex = 0;
            this.label2.Text = "الفواتير المقبولة";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // splitContainer4
            // 
            this.splitContainer4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer4.FixedPanel = System.Windows.Forms.FixedPanel.Panel2;
            this.splitContainer4.IsSplitterFixed = true;
            this.splitContainer4.Location = new System.Drawing.Point(0, 0);
            this.splitContainer4.Name = "splitContainer4";
            this.splitContainer4.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer4.Panel1
            // 
            this.splitContainer4.Panel1.Controls.Add(this.dgvAccept);
            // 
            // splitContainer4.Panel2
            // 
            this.splitContainer4.Panel2.Controls.Add(this.toolStrip2);
            this.splitContainer4.Size = new System.Drawing.Size(534, 502);
            this.splitContainer4.SplitterDistance = 449;
            this.splitContainer4.TabIndex = 0;
            // 
            // dgvAccept
            // 
            this.dgvAccept.AllowUserToAddRows = false;
            this.dgvAccept.AllowUserToDeleteRows = false;
            this.dgvAccept.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAccept.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAccept.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Status,
            this.InvoiceId,
            this.UUID,
            this.PublicUrl});
            this.dgvAccept.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvAccept.Location = new System.Drawing.Point(0, 0);
            this.dgvAccept.Name = "dgvAccept";
            this.dgvAccept.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.dgvAccept.RowHeadersVisible = false;
            this.dgvAccept.RowHeadersWidth = 82;
            this.dgvAccept.RowTemplate.ContextMenuStrip = this.contextMenuStrip1;
            this.dgvAccept.RowTemplate.Height = 33;
            this.dgvAccept.Size = new System.Drawing.Size(534, 449);
            this.dgvAccept.TabIndex = 0;
            this.dgvAccept.DataSourceChanged += new System.EventHandler(this.dgvAccept_DataSourceChanged);
            // 
            // Status
            // 
            this.Status.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.Status.DataPropertyName = "Status";
            this.Status.HeaderText = "الحالة";
            this.Status.MinimumWidth = 90;
            this.Status.Name = "Status";
            this.Status.Width = 90;
            // 
            // InvoiceId
            // 
            this.InvoiceId.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.InvoiceId.DataPropertyName = "InvoiceId";
            this.InvoiceId.HeaderText = "رقم الفاتورة";
            this.InvoiceId.MinimumWidth = 125;
            this.InvoiceId.Name = "InvoiceId";
            this.InvoiceId.Width = 125;
            // 
            // UUID
            // 
            this.UUID.DataPropertyName = "UUID";
            this.UUID.HeaderText = "الرقم الالكتروني UUID";
            this.UUID.Name = "UUID";
            // 
            // PublicUrl
            // 
            this.PublicUrl.DataPropertyName = "PublicUrl";
            this.PublicUrl.HeaderText = "PublicUrl";
            this.PublicUrl.Name = "PublicUrl";
            this.PublicUrl.Visible = false;
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Font = new System.Drawing.Font("Changa", 9F);
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btnOpenUrl,
            this.btnCheckStauts});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.contextMenuStrip1.Size = new System.Drawing.Size(200, 56);
            // 
            // btnOpenUrl
            // 
            this.btnOpenUrl.Name = "btnOpenUrl";
            this.btnOpenUrl.Size = new System.Drawing.Size(199, 26);
            this.btnOpenUrl.Text = "فتح علي موقع الضرائب";
            // 
            // btnCheckStauts
            // 
            this.btnCheckStauts.Name = "btnCheckStauts";
            this.btnCheckStauts.Size = new System.Drawing.Size(199, 26);
            this.btnCheckStauts.Text = "فحص الحالة";
            // 
            // toolStrip2
            // 
            this.toolStrip2.Font = new System.Drawing.Font("Changa", 9F);
            this.toolStrip2.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.toolStrip2.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btnGetSubmission,
            this.btnExportExcelAccept});
            this.toolStrip2.Location = new System.Drawing.Point(0, 0);
            this.toolStrip2.Name = "toolStrip2";
            this.toolStrip2.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.toolStrip2.Size = new System.Drawing.Size(534, 43);
            this.toolStrip2.TabIndex = 0;
            this.toolStrip2.Text = "toolStrip2";
            // 
            // btnGetSubmission
            // 
            this.btnGetSubmission.BackColor = System.Drawing.Color.Transparent;
            this.btnGetSubmission.BackgorundColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnGetSubmission.BackgroundColor = System.Drawing.Color.White;
            this.btnGetSubmission.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnGetSubmission.BorderColorIsActive = System.Drawing.Color.Transparent;
            this.btnGetSubmission.BorderWidth = 2;
            this.btnGetSubmission.CharSet = "e1fb";
            this.btnGetSubmission.Font = new System.Drawing.Font("Changa", 9F, System.Drawing.FontStyle.Bold);
            this.btnGetSubmission.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnGetSubmission.IconAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnGetSubmission.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnGetSubmission.IconColorIsActive = System.Drawing.Color.White;
            this.btnGetSubmission.IconIsShow = true;
            this.btnGetSubmission.IconSize = 15F;
            this.btnGetSubmission.IconStyle = FontAwesomeStyle.Solid;
            this.btnGetSubmission.Name = "btnGetSubmission";
            this.btnGetSubmission.PaddingIcon = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.btnGetSubmission.PaddingText = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.btnGetSubmission.Radius = 10;
            this.btnGetSubmission.Shape = BaseControls.GreenShape.RoundedRectangl;
            this.btnGetSubmission.Side = 8;
            this.btnGetSubmission.Size = new System.Drawing.Size(150, 40);
            this.btnGetSubmission.Text = "تحديث الحالة";
            this.btnGetSubmission.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            this.btnGetSubmission.TextColorIsActive = System.Drawing.Color.White;
            // 
            // btnExportExcelAccept
            // 
            this.btnExportExcelAccept.BackColor = System.Drawing.Color.Transparent;
            this.btnExportExcelAccept.BackgorundColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnExportExcelAccept.BackgroundColor = System.Drawing.Color.White;
            this.btnExportExcelAccept.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnExportExcelAccept.BorderColorIsActive = System.Drawing.Color.Transparent;
            this.btnExportExcelAccept.BorderWidth = 2;
            this.btnExportExcelAccept.CharSet = "f65b";
            this.btnExportExcelAccept.Font = new System.Drawing.Font("Changa", 9F, System.Drawing.FontStyle.Bold);
            this.btnExportExcelAccept.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnExportExcelAccept.IconAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnExportExcelAccept.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnExportExcelAccept.IconColorIsActive = System.Drawing.Color.White;
            this.btnExportExcelAccept.IconIsShow = true;
            this.btnExportExcelAccept.IconSize = 15F;
            this.btnExportExcelAccept.IconStyle = FontAwesomeStyle.Solid;
            this.btnExportExcelAccept.Name = "toolStripGreenButton1";
            this.btnExportExcelAccept.PaddingIcon = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.btnExportExcelAccept.PaddingText = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.btnExportExcelAccept.Radius = 10;
            this.btnExportExcelAccept.Shape = BaseControls.GreenShape.RoundedRectangl;
            this.btnExportExcelAccept.Side = 8;
            this.btnExportExcelAccept.Size = new System.Drawing.Size(150, 40);
            this.btnExportExcelAccept.Text = "تصدير الي اكسيل";
            this.btnExportExcelAccept.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            this.btnExportExcelAccept.TextColorIsActive = System.Drawing.Color.White;
            this.btnExportExcelAccept.Click += new System.EventHandler(this.btnExportExcelAccept_Click);
            // 
            // toolStrip1
            // 
            this.toolStrip1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.toolStrip1.Font = new System.Drawing.Font("Changa", 9F);
            this.toolStrip1.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripLabel1,
            this.lbAcceptCount,
            this.toolStripLabel2,
            this.lbRejectCount,
            this.toolStripLabel3});
            this.toolStrip1.Location = new System.Drawing.Point(0, 594);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Padding = new System.Windows.Forms.Padding(0, 0, 4, 0);
            this.toolStrip1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.toolStrip1.Size = new System.Drawing.Size(1062, 29);
            this.toolStrip1.TabIndex = 12;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // toolStripLabel1
            // 
            this.toolStripLabel1.Name = "toolStripLabel1";
            this.toolStripLabel1.Size = new System.Drawing.Size(117, 26);
            this.toolStripLabel1.Text = "عدد الفواتير المقبولة";
            // 
            // lbAcceptCount
            // 
            this.lbAcceptCount.Font = new System.Drawing.Font("Changa", 10F, System.Drawing.FontStyle.Bold);
            this.lbAcceptCount.Name = "lbAcceptCount";
            this.lbAcceptCount.Size = new System.Drawing.Size(21, 26);
            this.lbAcceptCount.Text = "0";
            // 
            // toolStripLabel2
            // 
            this.toolStripLabel2.Name = "toolStripLabel2";
            this.toolStripLabel2.Size = new System.Drawing.Size(123, 26);
            this.toolStripLabel2.Text = "عدد الفواتير المرفوضة";
            // 
            // lbRejectCount
            // 
            this.lbRejectCount.Font = new System.Drawing.Font("Changa", 10F, System.Drawing.FontStyle.Bold);
            this.lbRejectCount.Name = "lbRejectCount";
            this.lbRejectCount.Size = new System.Drawing.Size(21, 26);
            this.lbRejectCount.Text = "0";
            // 
            // toolStripLabel3
            // 
            this.toolStripLabel3.ForeColor = System.Drawing.Color.Red;
            this.toolStripLabel3.Name = "toolStripLabel3";
            this.toolStripLabel3.Size = new System.Drawing.Size(359, 26);
            this.toolStripLabel3.Text = "ملاحظة: اضغط  كليك يمين لفتح الفاتورة علي البورتال او فحص حالهتا";
            // 
            // frmSummaryAfterSand
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1062, 623);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.panel2);
            this.Margin = new System.Windows.Forms.Padding(8, 12, 8, 12);
            this.Name = "frmSummaryAfterSand";
            this.Text = "تقرير الارسال";
            this.Load += new System.EventHandler(this.frmSummaryAfterSand_Load);
            this.Controls.SetChildIndex(this.panel2, 0);
            this.Controls.SetChildIndex(this.toolStrip1, 0);
            this.panel2.ResumeLayout(false);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.splitContainer3.Panel1.ResumeLayout(false);
            this.splitContainer3.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer3)).EndInit();
            this.splitContainer3.ResumeLayout(false);
            this.splitContainer5.Panel1.ResumeLayout(false);
            this.splitContainer5.Panel2.ResumeLayout(false);
            this.splitContainer5.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer5)).EndInit();
            this.splitContainer5.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRejected)).EndInit();
            this.toolStrip3.ResumeLayout(false);
            this.toolStrip3.PerformLayout();
            this.splitContainer2.Panel1.ResumeLayout(false);
            this.splitContainer2.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).EndInit();
            this.splitContainer2.ResumeLayout(false);
            this.splitContainer4.Panel1.ResumeLayout(false);
            this.splitContainer4.Panel2.ResumeLayout(false);
            this.splitContainer4.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer4)).EndInit();
            this.splitContainer4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAccept)).EndInit();
            this.contextMenuStrip1.ResumeLayout(false);
            this.toolStrip2.ResumeLayout(false);
            this.toolStrip2.PerformLayout();
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.SplitContainer splitContainer3;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.SplitContainer splitContainer2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripLabel toolStripLabel1;
        private System.Windows.Forms.ToolStripLabel lbAcceptCount;
        private System.Windows.Forms.ToolStripLabel toolStripLabel2;
        private System.Windows.Forms.ToolStripLabel lbRejectCount;
        public System.Windows.Forms.DataGridView dgvRejected;
        public System.Windows.Forms.DataGridView dgvAccept;
        private System.Windows.Forms.ToolStripLabel toolStripLabel3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Status;
        private System.Windows.Forms.DataGridViewTextBoxColumn InvoiceId;
        private System.Windows.Forms.DataGridViewTextBoxColumn UUID;
        private System.Windows.Forms.DataGridViewTextBoxColumn PublicUrl;
        private System.Windows.Forms.SplitContainer splitContainer5;
        private System.Windows.Forms.ToolStrip toolStrip3;
        public ToolStripGreenButton btnExportExceRejected;
        private System.Windows.Forms.SplitContainer splitContainer4;
        private System.Windows.Forms.ToolStrip toolStrip2;
        public ToolStripGreenButton btnGetSubmission;
        public ToolStripGreenButton btnExportExcelAccept;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        public System.Windows.Forms.ToolStripMenuItem btnOpenUrl;
        public System.Windows.Forms.ToolStripMenuItem btnCheckStauts;
    }
}