namespace Global.BaseForms
{
    partial class frmBaseAdd<T>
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.splitContainer2 = new System.Windows.Forms.SplitContainer();
            this.toolStrip2 = new System.Windows.Forms.ToolStrip();
            this.toolStripLabel2 = new System.Windows.Forms.ToolStripLabel();
            this.btnDelete = new ToolStripGreenButton();
            this.btnUpdate = new ToolStripGreenButton();
            this.txtSearch = new System.Windows.Forms.ToolStripTextBox();
            this.btnSearch = new ToolStripGreenButton();
            this.toolStrip3 = new System.Windows.Forms.ToolStrip();
            this.toolStripLabel4 = new System.Windows.Forms.ToolStripLabel();
            this.txtCount = new System.Windows.Forms.ToolStripLabel();
            this.btnImportFromTaxAuthority = new ToolStripGreenButton();
            this.btnExport = new ToolStripGreenButton();
            this.btnImport = new ToolStripGreenButton();
            this.dgv = new System.Windows.Forms.DataGridView();
            this.splitContainer3 = new System.Windows.Forms.SplitContainer();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.toolStripLabel1 = new System.Windows.Forms.ToolStripLabel();
            this.btnNew = new ToolStripGreenButton();
            this.btnSave = new ToolStripGreenButton();
            this.toolStripGreenToggleCustom1 = new ToolStripGreenToggleCustom();
            this.splitContainer4 = new System.Windows.Forms.SplitContainer();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).BeginInit();
            this.splitContainer2.Panel1.SuspendLayout();
            this.splitContainer2.Panel2.SuspendLayout();
            this.splitContainer2.SuspendLayout();
            this.toolStrip2.SuspendLayout();
            this.toolStrip3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer3)).BeginInit();
            this.splitContainer3.Panel1.SuspendLayout();
            this.splitContainer3.SuspendLayout();
            this.toolStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer4)).BeginInit();
            this.splitContainer4.Panel1.SuspendLayout();
            this.splitContainer4.Panel2.SuspendLayout();
            this.splitContainer4.SuspendLayout();
            this.SuspendLayout();
            // 
            // splitContainer1
            // 
            this.splitContainer1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.splitContainer1.Location = new System.Drawing.Point(9, 41);
            this.splitContainer1.Margin = new System.Windows.Forms.Padding(0);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.splitContainer2);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.splitContainer3);
            this.splitContainer1.Size = new System.Drawing.Size(867, 350);
            this.splitContainer1.SplitterDistance = 466;
            this.splitContainer1.TabIndex = 11;
            // 
            // splitContainer2
            // 
            this.splitContainer2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer2.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitContainer2.IsSplitterFixed = true;
            this.splitContainer2.Location = new System.Drawing.Point(0, 0);
            this.splitContainer2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.splitContainer2.Name = "splitContainer2";
            this.splitContainer2.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer2.Panel1
            // 
            this.splitContainer2.Panel1.Controls.Add(this.toolStrip2);
            // 
            // splitContainer2.Panel2
            // 
            this.splitContainer2.Panel2.Controls.Add(this.splitContainer4);
            this.splitContainer2.Size = new System.Drawing.Size(466, 350);
            this.splitContainer2.SplitterDistance = 41;
            this.splitContainer2.SplitterWidth = 2;
            this.splitContainer2.TabIndex = 0;
            // 
            // toolStrip2
            // 
            this.toolStrip2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(246)))), ((int)(((byte)(242)))));
            this.toolStrip2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.toolStrip2.Font = new System.Drawing.Font("Cairo", 9F);
            this.toolStrip2.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.toolStrip2.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripLabel2,
            this.btnDelete,
            this.btnUpdate,
            this.txtSearch,
            this.btnSearch});
            this.toolStrip2.Location = new System.Drawing.Point(0, 0);
            this.toolStrip2.Name = "toolStrip2";
            this.toolStrip2.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.toolStrip2.Size = new System.Drawing.Size(466, 41);
            this.toolStrip2.TabIndex = 2;
            this.toolStrip2.Text = "toolStrip2";
            // 
            // toolStripLabel2
            // 
            this.toolStripLabel2.Name = "toolStripLabel2";
            this.toolStripLabel2.Size = new System.Drawing.Size(38, 38);
            this.toolStripLabel2.Text = "البحث";
            // 
            // btnDelete
            // 
            this.btnDelete.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.btnDelete.BackColor = System.Drawing.Color.Transparent;
            this.btnDelete.BackgorundColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnDelete.BackgroundColor = System.Drawing.Color.White;
            this.btnDelete.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnDelete.BorderColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnDelete.BorderWidth = 2;
            this.btnDelete.CharSet = "f2ed";
            this.btnDelete.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnDelete.IconAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnDelete.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnDelete.IconColorIsActive = System.Drawing.Color.White;
            this.btnDelete.IconIsShow = true;
            this.btnDelete.IconSize = 12F;
            this.btnDelete.IconStyle = FontAwesomeStyle.SharpSolid;
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.PaddingIcon = new System.Windows.Forms.Padding(0, 1, 0, 0);
            this.btnDelete.PaddingText = new System.Windows.Forms.Padding(0);
            this.btnDelete.Radius = 10;
            this.btnDelete.Shape = BaseControls.GreenShape.RoundedRectangl;
            this.btnDelete.Side = 8;
            this.btnDelete.Size = new System.Drawing.Size(40, 38);
            this.btnDelete.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnDelete.TextColorIsActive = System.Drawing.Color.White;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.btnUpdate.BackColor = System.Drawing.Color.Transparent;
            this.btnUpdate.BackgorundColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnUpdate.BackgroundColor = System.Drawing.Color.White;
            this.btnUpdate.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnUpdate.BorderColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnUpdate.BorderWidth = 2;
            this.btnUpdate.CharSet = "f044";
            this.btnUpdate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnUpdate.IconAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnUpdate.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnUpdate.IconColorIsActive = System.Drawing.Color.White;
            this.btnUpdate.IconIsShow = true;
            this.btnUpdate.IconSize = 12F;
            this.btnUpdate.IconStyle = FontAwesomeStyle.SharpSolid;
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.PaddingIcon = new System.Windows.Forms.Padding(0, 1, 0, 0);
            this.btnUpdate.PaddingText = new System.Windows.Forms.Padding(0);
            this.btnUpdate.Radius = 10;
            this.btnUpdate.Shape = BaseControls.GreenShape.RoundedRectangl;
            this.btnUpdate.Side = 8;
            this.btnUpdate.Size = new System.Drawing.Size(40, 38);
            this.btnUpdate.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnUpdate.TextColorIsActive = System.Drawing.Color.White;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // txtSearch
            // 
            this.txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSearch.Font = new System.Drawing.Font("Cairo", 9F);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(180, 41);
            this.txtSearch.TextBoxTextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // btnSearch
            // 
            this.btnSearch.BackColor = System.Drawing.Color.Transparent;
            this.btnSearch.BackgorundColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnSearch.BackgroundColor = System.Drawing.Color.White;
            this.btnSearch.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnSearch.BorderColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnSearch.BorderWidth = 2;
            this.btnSearch.CharSet = "f002";
            this.btnSearch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnSearch.IconAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnSearch.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnSearch.IconColorIsActive = System.Drawing.Color.White;
            this.btnSearch.IconIsShow = true;
            this.btnSearch.IconSize = 12F;
            this.btnSearch.IconStyle = FontAwesomeStyle.SharpSolid;
            this.btnSearch.Name = "btnUpdate";
            this.btnSearch.PaddingIcon = new System.Windows.Forms.Padding(0, 1, 0, 0);
            this.btnSearch.PaddingText = new System.Windows.Forms.Padding(0);
            this.btnSearch.Radius = 10;
            this.btnSearch.Shape = BaseControls.GreenShape.RoundedRectangl;
            this.btnSearch.Side = 8;
            this.btnSearch.Size = new System.Drawing.Size(40, 38);
            this.btnSearch.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnSearch.TextColorIsActive = System.Drawing.Color.White;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // toolStrip3
            // 
            this.toolStrip3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(246)))), ((int)(((byte)(242)))));
            this.toolStrip3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.toolStrip3.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.toolStrip3.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripLabel4,
            this.txtCount,
            this.btnImportFromTaxAuthority,
            this.btnExport,
            this.btnImport});
            this.toolStrip3.Location = new System.Drawing.Point(0, 0);
            this.toolStrip3.Name = "toolStrip3";
            this.toolStrip3.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.toolStrip3.Size = new System.Drawing.Size(466, 37);
            this.toolStrip3.TabIndex = 1;
            this.toolStrip3.Text = "toolStrip3";
            // 
            // toolStripLabel4
            // 
            this.toolStripLabel4.Font = new System.Drawing.Font("Changa", 9F);
            this.toolStripLabel4.Name = "toolStripLabel4";
            this.toolStripLabel4.Size = new System.Drawing.Size(40, 34);
            this.toolStripLabel4.Text = "العدد:";
            // 
            // txtCount
            // 
            this.txtCount.Font = new System.Drawing.Font("Changa", 10F);
            this.txtCount.Name = "txtCount";
            this.txtCount.Size = new System.Drawing.Size(21, 34);
            this.txtCount.Text = "0";
            // 
            // btnImportFromTaxAuthority
            // 
            this.btnImportFromTaxAuthority.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.btnImportFromTaxAuthority.BackColor = System.Drawing.Color.Transparent;
            this.btnImportFromTaxAuthority.BackgorundColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnImportFromTaxAuthority.BackgroundColor = System.Drawing.Color.White;
            this.btnImportFromTaxAuthority.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnImportFromTaxAuthority.BorderColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnImportFromTaxAuthority.BorderWidth = 2;
            this.btnImportFromTaxAuthority.CharSet = "f0ee";
            this.btnImportFromTaxAuthority.Font = new System.Drawing.Font("Cairo", 9F, System.Drawing.FontStyle.Bold);
            this.btnImportFromTaxAuthority.ForeColor = System.Drawing.Color.White;
            this.btnImportFromTaxAuthority.IconAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnImportFromTaxAuthority.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnImportFromTaxAuthority.IconColorIsActive = System.Drawing.Color.White;
            this.btnImportFromTaxAuthority.IconIsShow = true;
            this.btnImportFromTaxAuthority.IconSize = 10F;
            this.btnImportFromTaxAuthority.IconStyle = FontAwesomeStyle.SharpSolid;
            this.btnImportFromTaxAuthority.Name = "btnNew";
            this.btnImportFromTaxAuthority.PaddingIcon = new System.Windows.Forms.Padding(0);
            this.btnImportFromTaxAuthority.PaddingText = new System.Windows.Forms.Padding(0);
            this.btnImportFromTaxAuthority.Radius = 10;
            this.btnImportFromTaxAuthority.Shape = BaseControls.GreenShape.RoundedRectangl;
            this.btnImportFromTaxAuthority.Side = 8;
            this.btnImportFromTaxAuthority.Size = new System.Drawing.Size(35, 34);
            this.btnImportFromTaxAuthority.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnImportFromTaxAuthority.TextColorIsActive = System.Drawing.Color.White;
            this.btnImportFromTaxAuthority.ToolTipText = "تحميل من الضرائب";
            this.btnImportFromTaxAuthority.Click += new System.EventHandler(this.btnImportFromTaxAuthority_Click);
            // 
            // btnExport
            // 
            this.btnExport.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.btnExport.BackColor = System.Drawing.Color.Transparent;
            this.btnExport.BackgorundColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnExport.BackgroundColor = System.Drawing.Color.White;
            this.btnExport.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnExport.BorderColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnExport.BorderWidth = 2;
            this.btnExport.CharSet = "f56e";
            this.btnExport.Font = new System.Drawing.Font("Cairo", 9F, System.Drawing.FontStyle.Bold);
            this.btnExport.ForeColor = System.Drawing.Color.White;
            this.btnExport.IconAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnExport.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnExport.IconColorIsActive = System.Drawing.Color.White;
            this.btnExport.IconIsShow = true;
            this.btnExport.IconSize = 10F;
            this.btnExport.IconStyle = FontAwesomeStyle.SharpSolid;
            this.btnExport.Name = "btnNew";
            this.btnExport.PaddingIcon = new System.Windows.Forms.Padding(0);
            this.btnExport.PaddingText = new System.Windows.Forms.Padding(0);
            this.btnExport.Radius = 10;
            this.btnExport.Shape = BaseControls.GreenShape.RoundedRectangl;
            this.btnExport.Side = 8;
            this.btnExport.Size = new System.Drawing.Size(35, 34);
            this.btnExport.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnExport.TextColorIsActive = System.Drawing.Color.White;
            this.btnExport.ToolTipText = "تصدير";
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            // 
            // btnImport
            // 
            this.btnImport.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.btnImport.BackColor = System.Drawing.Color.Transparent;
            this.btnImport.BackgorundColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnImport.BackgroundColor = System.Drawing.Color.White;
            this.btnImport.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnImport.BorderColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnImport.BorderWidth = 2;
            this.btnImport.CharSet = "f56f";
            this.btnImport.Font = new System.Drawing.Font("Cairo", 9F, System.Drawing.FontStyle.Bold);
            this.btnImport.ForeColor = System.Drawing.Color.White;
            this.btnImport.IconAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnImport.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnImport.IconColorIsActive = System.Drawing.Color.White;
            this.btnImport.IconIsShow = true;
            this.btnImport.IconSize = 10F;
            this.btnImport.IconStyle = FontAwesomeStyle.SharpSolid;
            this.btnImport.Name = "btnNew";
            this.btnImport.PaddingIcon = new System.Windows.Forms.Padding(0);
            this.btnImport.PaddingText = new System.Windows.Forms.Padding(0);
            this.btnImport.Radius = 10;
            this.btnImport.Shape = BaseControls.GreenShape.RoundedRectangl;
            this.btnImport.Side = 8;
            this.btnImport.Size = new System.Drawing.Size(35, 34);
            this.btnImport.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnImport.TextColorIsActive = System.Drawing.Color.White;
            this.btnImport.ToolTipText = "استيراد";
            this.btnImport.Click += new System.EventHandler(this.btnImport_Click);
            // 
            // dgv
            // 
            this.dgv.AllowUserToAddRows = false;
            this.dgv.AllowUserToDeleteRows = false;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.White;
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(178)))), ((int)(((byte)(212)))));
            this.dgv.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle6;
            this.dgv.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv.BackgroundColor = System.Drawing.Color.White;
            this.dgv.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgv.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgv.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(178)))), ((int)(((byte)(212)))));
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Changa", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle7.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle7.Padding = new System.Windows.Forms.Padding(10, 5, 0, 5);
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(178)))), ((int)(((byte)(212)))));
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
            this.dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle8.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Changa", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle8.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.Color.Black;
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv.DefaultCellStyle = dataGridViewCellStyle8;
            this.dgv.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgv.EnableHeadersVisualStyles = false;
            this.dgv.GridColor = System.Drawing.Color.Silver;
            this.dgv.Location = new System.Drawing.Point(0, 0);
            this.dgv.Margin = new System.Windows.Forms.Padding(3, 1, 3, 1);
            this.dgv.Name = "dgv";
            this.dgv.ReadOnly = true;
            this.dgv.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.dgv.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle9.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Changa", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle9.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle9.SelectionBackColor = System.Drawing.Color.Black;
            dataGridViewCellStyle9.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv.RowHeadersDefaultCellStyle = dataGridViewCellStyle9;
            this.dgv.RowHeadersVisible = false;
            dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle10.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            dataGridViewCellStyle10.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle10.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            dataGridViewCellStyle10.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(178)))), ((int)(((byte)(212)))));
            this.dgv.RowsDefaultCellStyle = dataGridViewCellStyle10;
            this.dgv.RowTemplate.Height = 35;
            this.dgv.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv.Size = new System.Drawing.Size(466, 266);
            this.dgv.TabIndex = 0;
            this.dgv.DataSourceChanged += new System.EventHandler(this.dgv_DataSourceChanged);
            this.dgv.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_CellDoubleClick);
            // 
            // splitContainer3
            // 
            this.splitContainer3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer3.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitContainer3.IsSplitterFixed = true;
            this.splitContainer3.Location = new System.Drawing.Point(0, 0);
            this.splitContainer3.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.splitContainer3.Name = "splitContainer3";
            this.splitContainer3.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer3.Panel1
            // 
            this.splitContainer3.Panel1.Controls.Add(this.toolStrip1);
            this.splitContainer3.Size = new System.Drawing.Size(397, 350);
            this.splitContainer3.SplitterDistance = 38;
            this.splitContainer3.SplitterWidth = 2;
            this.splitContainer3.TabIndex = 0;
            // 
            // toolStrip1
            // 
            this.toolStrip1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(246)))), ((int)(((byte)(242)))));
            this.toolStrip1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.toolStrip1.Font = new System.Drawing.Font("Cairo", 9F);
            this.toolStrip1.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripLabel1,
            this.btnNew,
            this.btnSave,
            this.toolStripGreenToggleCustom1});
            this.toolStrip1.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.HorizontalStackWithOverflow;
            this.toolStrip1.Location = new System.Drawing.Point(0, 0);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.toolStrip1.Size = new System.Drawing.Size(397, 38);
            this.toolStrip1.TabIndex = 19;
            // 
            // toolStripLabel1
            // 
            this.toolStripLabel1.Name = "toolStripLabel1";
            this.toolStripLabel1.Size = new System.Drawing.Size(0, 35);
            // 
            // btnNew
            // 
            this.btnNew.BackColor = System.Drawing.Color.Transparent;
            this.btnNew.BackgorundColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnNew.BackgroundColor = System.Drawing.Color.White;
            this.btnNew.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnNew.BorderColorIsActive = System.Drawing.Color.White;
            this.btnNew.BorderWidth = 2;
            this.btnNew.CharSet = "f15c";
            this.btnNew.Font = new System.Drawing.Font("Cairo", 9F, System.Drawing.FontStyle.Bold);
            this.btnNew.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnNew.IconAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNew.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnNew.IconColorIsActive = System.Drawing.Color.White;
            this.btnNew.IconIsShow = true;
            this.btnNew.IconSize = 10F;
            this.btnNew.IconStyle = FontAwesomeStyle.Solid;
            this.btnNew.Name = "btnNew";
            this.btnNew.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.btnNew.PaddingIcon = new System.Windows.Forms.Padding(10, 1, 10, 0);
            this.btnNew.PaddingText = new System.Windows.Forms.Padding(0);
            this.btnNew.Radius = 10;
            this.btnNew.Shape = BaseControls.GreenShape.RoundedRectangl;
            this.btnNew.Side = 8;
            this.btnNew.Size = new System.Drawing.Size(114, 35);
            this.btnNew.Text = "جديد";
            this.btnNew.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnNew.TextColorIsActive = System.Drawing.Color.White;
            this.btnNew.Click += new System.EventHandler(this.btnNew_Click);
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.Transparent;
            this.btnSave.BackgorundColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnSave.BackgroundColor = System.Drawing.Color.White;
            this.btnSave.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnSave.BorderColorIsActive = System.Drawing.Color.White;
            this.btnSave.BorderWidth = 2;
            this.btnSave.CharSet = "f0c7";
            this.btnSave.Font = new System.Drawing.Font("Cairo", 9F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnSave.IconAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSave.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnSave.IconColorIsActive = System.Drawing.Color.White;
            this.btnSave.IconIsShow = true;
            this.btnSave.IconSize = 10F;
            this.btnSave.IconStyle = FontAwesomeStyle.Solid;
            this.btnSave.Name = "btnSave";
            this.btnSave.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.btnSave.PaddingIcon = new System.Windows.Forms.Padding(10, 1, 10, 0);
            this.btnSave.PaddingText = new System.Windows.Forms.Padding(0);
            this.btnSave.Radius = 10;
            this.btnSave.Shape = BaseControls.GreenShape.RoundedRectangl;
            this.btnSave.Side = 8;
            this.btnSave.Size = new System.Drawing.Size(114, 35);
            this.btnSave.Text = "حفظ";
            this.btnSave.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnSave.TextColorIsActive = System.Drawing.Color.White;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // toolStripGreenToggleCustom1
            // 
            this.toolStripGreenToggleCustom1.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.toolStripGreenToggleCustom1.BackColor = System.Drawing.Color.Transparent;
            this.toolStripGreenToggleCustom1.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.toolStripGreenToggleCustom1.BorderColor = System.Drawing.Color.Transparent;
            this.toolStripGreenToggleCustom1.BorderWidth = 0;
            this.toolStripGreenToggleCustom1.CharSetChecked = "f31e";
            this.toolStripGreenToggleCustom1.CharSetUnChecked = "f78c";
            this.toolStripGreenToggleCustom1.Checked = false;
            this.toolStripGreenToggleCustom1.CheckedColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.toolStripGreenToggleCustom1.IconAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.toolStripGreenToggleCustom1.IconSize = 15F;
            this.toolStripGreenToggleCustom1.IconStyle = FontAwesomeStyle.Thin;
            this.toolStripGreenToggleCustom1.Margin = new System.Windows.Forms.Padding(2, 1, 0, 2);
            this.toolStripGreenToggleCustom1.Name = "toolStripGreenToggleCustom1";
            this.toolStripGreenToggleCustom1.PaddingIcon = new System.Windows.Forms.Padding(0, 2, 0, 0);
            this.toolStripGreenToggleCustom1.PaddingText = new System.Windows.Forms.Padding(0);
            this.toolStripGreenToggleCustom1.Radius = 17;
            this.toolStripGreenToggleCustom1.Shape = BaseControls.GreenShape.Polygon;
            this.toolStripGreenToggleCustom1.Side = 8;
            this.toolStripGreenToggleCustom1.Size = new System.Drawing.Size(35, 35);
            this.toolStripGreenToggleCustom1.Style = Green.GreenCheckBox.MyEnum2.RoundedRectangle;
            this.toolStripGreenToggleCustom1.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.toolStripGreenToggleCustom1.TextUnChecked = "";
            this.toolStripGreenToggleCustom1.UnCheckedColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.toolStripGreenToggleCustom1.Click += new System.EventHandler(this.toolStripGreenToggleCustom1_Click);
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
            this.splitContainer4.Panel1.Controls.Add(this.dgv);
            // 
            // splitContainer4.Panel2
            // 
            this.splitContainer4.Panel2.Controls.Add(this.toolStrip3);
            this.splitContainer4.Size = new System.Drawing.Size(466, 307);
            this.splitContainer4.SplitterDistance = 266;
            this.splitContainer4.TabIndex = 0;
            // 
            // frmBaseAdd
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 24F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(885, 400);
            this.Controls.Add(this.splitContainer1);
            this.Name = "frmBaseAdd";
            this.Text = "frmBaseAdd";
            this.Load += new System.EventHandler(this.FrmBaseForm_Load);
            this.Controls.SetChildIndex(this.splitContainer1, 0);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.splitContainer2.Panel1.ResumeLayout(false);
            this.splitContainer2.Panel1.PerformLayout();
            this.splitContainer2.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).EndInit();
            this.splitContainer2.ResumeLayout(false);
            this.toolStrip2.ResumeLayout(false);
            this.toolStrip2.PerformLayout();
            this.toolStrip3.ResumeLayout(false);
            this.toolStrip3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            this.splitContainer3.Panel1.ResumeLayout(false);
            this.splitContainer3.Panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer3)).EndInit();
            this.splitContainer3.ResumeLayout(false);
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.splitContainer4.Panel1.ResumeLayout(false);
            this.splitContainer4.Panel2.ResumeLayout(false);
            this.splitContainer4.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer4)).EndInit();
            this.splitContainer4.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        public System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.SplitContainer splitContainer2;
        private System.Windows.Forms.ToolStrip toolStrip2;
        private System.Windows.Forms.ToolStripLabel toolStripLabel2;
        private ToolStripGreenButton btnDelete;
        private ToolStripGreenButton btnUpdate;
        public System.Windows.Forms.ToolStripTextBox txtSearch;
        public System.Windows.Forms.DataGridView dgv;
        public System.Windows.Forms.SplitContainer splitContainer3;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripLabel toolStripLabel1;
        private ToolStripGreenButton btnNew;
        private ToolStripGreenButton btnSave;
        private ToolStripGreenToggleCustom toolStripGreenToggleCustom1;
        private ToolStripGreenButton btnSearch;
        private ToolStripGreenButton btnExport;
        private ToolStripGreenButton btnImport;
        private System.Windows.Forms.ToolStrip toolStrip3;
        private ToolStripGreenButton btnImportFromTaxAuthority;
        private System.Windows.Forms.ToolStripLabel toolStripLabel4;
        private System.Windows.Forms.ToolStripLabel txtCount;
        private System.Windows.Forms.SplitContainer splitContainer4;
    }
}