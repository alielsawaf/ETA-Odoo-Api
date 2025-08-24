namespace Global.BaseForms
{
    partial class frmBaseSand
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
            this.panel2 = new System.Windows.Forms.Panel();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.greenTabList1 = new Green.GreenTabList();
            this.tabListPage1 = new Green.TabListPage();
            this.dgvProducts = new System.Windows.Forms.DataGridView();
            this.tabListPage2 = new Green.TabListPage();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.txtPurchaseOrderReference = new Green.GreenTextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.txtPurchaseOrderDescription = new Green.GreenTextBox();
            this.txtSalesOrderReference = new Green.GreenTextBox();
            this.txtSalesOrderDescription = new Green.GreenTextBox();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.toolStripLabel1 = new System.Windows.Forms.ToolStripLabel();
            this.lbCustomerName = new System.Windows.Forms.ToolStripLabel();
            this.toolStripLabel2 = new System.Windows.Forms.ToolStripLabel();
            this.lbNetAmount = new System.Windows.Forms.ToolStripLabel();
            this.toolStripLabel3 = new System.Windows.Forms.ToolStripLabel();
            this.lbTotal = new System.Windows.Forms.ToolStripLabel();
            this.toolStripLabel5 = new System.Windows.Forms.ToolStripLabel();
            this.lbTaxTotal = new System.Windows.Forms.ToolStripLabel();
            this.toolStripLabel7 = new System.Windows.Forms.ToolStripLabel();
            this.lbCurrency = new System.Windows.Forms.ToolStripLabel();
            this.splitContainer3 = new System.Windows.Forms.SplitContainer();
            this.splitContainer4 = new System.Windows.Forms.SplitContainer();
            this.txtSearch = new Green.GreenTextBox();
            this.chListInvoices = new System.Windows.Forms.CheckedListBox();
            this.lbSelectedCount = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.chSelectAll = new System.Windows.Forms.CheckBox();
            this.toolStrip2 = new System.Windows.Forms.ToolStrip();
            this.btnSand = new ToolStripGreenButton();
            this.btnDelete = new ToolStripGreenButton();
            this.btnExecute = new Green.GreenButton();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.greenTabList1.SuspendLayout();
            this.tabListPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).BeginInit();
            this.tabListPage2.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.toolStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer3)).BeginInit();
            this.splitContainer3.Panel1.SuspendLayout();
            this.splitContainer3.Panel2.SuspendLayout();
            this.splitContainer3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer4)).BeginInit();
            this.splitContainer4.Panel2.SuspendLayout();
            this.splitContainer4.SuspendLayout();
            this.toolStrip2.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel2
            // 
            this.panel2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel2.Controls.Add(this.splitContainer1);
            this.panel2.Location = new System.Drawing.Point(5, 51);
            this.panel2.Margin = new System.Windows.Forms.Padding(2);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1021, 412);
            this.panel2.TabIndex = 11;
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Margin = new System.Windows.Forms.Padding(2);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.greenTabList1);
            this.splitContainer1.Panel1.Controls.Add(this.toolStrip1);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.splitContainer3);
            this.splitContainer1.Size = new System.Drawing.Size(1021, 412);
            this.splitContainer1.SplitterDistance = 704;
            this.splitContainer1.SplitterWidth = 3;
            this.splitContainer1.TabIndex = 0;
            // 
            // greenTabList1
            // 
            this.greenTabList1.BackColorHeader = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(246)))), ((int)(((byte)(242)))));
            this.greenTabList1.BorderColorIsActive = System.Drawing.Color.White;
            this.greenTabList1.Controls.Add(this.tabListPage1);
            this.greenTabList1.Controls.Add(this.tabListPage2);
            this.greenTabList1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.greenTabList1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(107)))), ((int)(((byte)(131)))));
            this.greenTabList1.HeaderSize = new System.Drawing.Size(120, 35);
            this.greenTabList1.IconAlign = System.Drawing.ContentAlignment.TopCenter;
            this.greenTabList1.IconColor = System.Drawing.Color.White;
            this.greenTabList1.IconColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(194)))), ((int)(((byte)(133)))));
            this.greenTabList1.Location = new System.Drawing.Point(0, 0);
            this.greenTabList1.Margin = new System.Windows.Forms.Padding(2);
            this.greenTabList1.Name = "greenTabList1";
            this.greenTabList1.PaddingIcon = new System.Windows.Forms.Padding(0, 5, 0, 0);
            this.greenTabList1.Paddingtext = new System.Windows.Forms.Padding(0);
            this.greenTabList1.PageSelectdColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.greenTabList1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.greenTabList1.ShowIcons = false;
            this.greenTabList1.Size = new System.Drawing.Size(704, 383);
            this.greenTabList1.TabIndex = 0;
            this.greenTabList1.TabStyel = Green.GreenTabList.MyEnumTabStyel.Horizontal;
            this.greenTabList1.TapFillWidth = false;
            this.greenTabList1.TextAlignment = System.Drawing.ContentAlignment.BottomCenter;
            this.greenTabList1.TextColorIsActive = System.Drawing.Color.White;
            // 
            // tabListPage1
            // 
            this.tabListPage1.CharSet = "f007";
            this.tabListPage1.Controls.Add(this.dgvProducts);
            this.tabListPage1.IconSize = 15F;
            this.tabListPage1.IconStyle = FontAwesomeStyle.Solid;
            this.tabListPage1.Margin = new System.Windows.Forms.Padding(2);
            this.tabListPage1.Name = "tabListPage1";
            this.tabListPage1.Size = new System.Drawing.Size(702, 347);
            this.tabListPage1.TabIndex = 0;
            this.tabListPage1.TabVisible = true;
            this.tabListPage1.Text = "تفاصيل الفاتورة";
            // 
            // dgvProducts
            // 
            this.dgvProducts.AllowUserToAddRows = false;
            this.dgvProducts.AllowUserToDeleteRows = false;
            this.dgvProducts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvProducts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvProducts.Location = new System.Drawing.Point(0, 0);
            this.dgvProducts.Margin = new System.Windows.Forms.Padding(2);
            this.dgvProducts.Name = "dgvProducts";
            this.dgvProducts.RowHeadersWidth = 51;
            this.dgvProducts.Size = new System.Drawing.Size(702, 347);
            this.dgvProducts.TabIndex = 2;
            // 
            // tabListPage2
            // 
            this.tabListPage2.AutoScroll = true;
            this.tabListPage2.CharSet = "f007";
            this.tabListPage2.Controls.Add(this.tableLayoutPanel2);
            this.tabListPage2.IconSize = 15F;
            this.tabListPage2.IconStyle = FontAwesomeStyle.Solid;
            this.tabListPage2.Margin = new System.Windows.Forms.Padding(2);
            this.tabListPage2.Name = "tabListPage2";
            this.tabListPage2.Size = new System.Drawing.Size(702, 347);
            this.tabListPage2.TabIndex = 1;
            this.tabListPage2.TabVisible = true;
            this.tabListPage2.Text = "بيانات اخري";
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanel2.ColumnCount = 2;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 37.92415F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 62.07585F));
            this.tableLayoutPanel2.Controls.Add(this.txtPurchaseOrderReference, 1, 0);
            this.tableLayoutPanel2.Controls.Add(this.label5, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.label6, 0, 1);
            this.tableLayoutPanel2.Controls.Add(this.label7, 0, 2);
            this.tableLayoutPanel2.Controls.Add(this.label8, 0, 3);
            this.tableLayoutPanel2.Controls.Add(this.txtPurchaseOrderDescription, 1, 1);
            this.tableLayoutPanel2.Controls.Add(this.txtSalesOrderReference, 1, 2);
            this.tableLayoutPanel2.Controls.Add(this.txtSalesOrderDescription, 1, 3);
            this.tableLayoutPanel2.Location = new System.Drawing.Point(145, 124);
            this.tableLayoutPanel2.Margin = new System.Windows.Forms.Padding(2);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 4;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(367, 131);
            this.tableLayoutPanel2.TabIndex = 0;
            // 
            // txtPurchaseOrderReference
            // 
            this.txtPurchaseOrderReference.BackgroundColor = System.Drawing.Color.Gainsboro;
            this.txtPurchaseOrderReference.BackgroundColorIsActive = System.Drawing.Color.White;
            this.txtPurchaseOrderReference.BorderColor = System.Drawing.Color.Silver;
            this.txtPurchaseOrderReference.BorderIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(37)))), ((int)(((byte)(65)))));
            this.txtPurchaseOrderReference.BorderWidth = 1;
            this.txtPurchaseOrderReference.CharSet = "e0df";
            this.txtPurchaseOrderReference.Font = new System.Drawing.Font("Cairo", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.txtPurchaseOrderReference.IconAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.txtPurchaseOrderReference.IconColor = System.Drawing.Color.Silver;
            this.txtPurchaseOrderReference.IconColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(37)))), ((int)(((byte)(65)))));
            this.txtPurchaseOrderReference.IconIsShow = false;
            this.txtPurchaseOrderReference.IconSize = 12F;
            this.txtPurchaseOrderReference.IconStyle = FontAwesomeStyle.Solid;
            this.txtPurchaseOrderReference.isDigital = false;
            this.txtPurchaseOrderReference.LineColor = System.Drawing.Color.Transparent;
            this.txtPurchaseOrderReference.LineColorIsActive = System.Drawing.Color.Transparent;
            this.txtPurchaseOrderReference.Lines = new string[0];
            this.txtPurchaseOrderReference.Location = new System.Drawing.Point(3, 3);
            this.txtPurchaseOrderReference.Multiline = false;
            this.txtPurchaseOrderReference.Name = "txtPurchaseOrderReference";
            this.txtPurchaseOrderReference.PaddingIcon = new System.Windows.Forms.Padding(10, 2, 13, 0);
            this.txtPurchaseOrderReference.PaddingText = new System.Windows.Forms.Padding(10, 5, 10, 5);
            this.txtPurchaseOrderReference.Radius = 10;
            this.txtPurchaseOrderReference.ReadOnly = false;
            this.txtPurchaseOrderReference.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtPurchaseOrderReference.Shape = BaseControls.GreenShape.Rectangl;
            this.txtPurchaseOrderReference.Side = 8;
            this.txtPurchaseOrderReference.Size = new System.Drawing.Size(222, 35);
            this.txtPurchaseOrderReference.TabIndex = 9;
            this.txtPurchaseOrderReference.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtPurchaseOrderReference.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.txtPurchaseOrderReference.TextStyle = TextStyle.Normal;
            this.txtPurchaseOrderReference.UseSystemPasswordChar = false;
            this.txtPurchaseOrderReference.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(166)))), ((int)(((byte)(166)))));
            this.txtPurchaseOrderReference.WaterMarkText = "PurchaseOrderReference";
            this.txtPurchaseOrderReference.TextChanged += new System.EventHandler(this.txtSalesOrderDescription_TextChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label5.Location = new System.Drawing.Point(230, 0);
            this.label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(135, 32);
            this.label5.TabIndex = 0;
            this.label5.Text = "PurchaseOrderReference";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label6.Location = new System.Drawing.Point(230, 32);
            this.label6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(135, 32);
            this.label6.TabIndex = 0;
            this.label6.Text = "PurchaseOrderDescription";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label7.Location = new System.Drawing.Point(230, 64);
            this.label7.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(135, 32);
            this.label7.TabIndex = 0;
            this.label7.Text = "SalesOrderReference";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label8.Location = new System.Drawing.Point(230, 96);
            this.label8.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(135, 35);
            this.label8.TabIndex = 0;
            this.label8.Text = "SalesOrderDescription";
            // 
            // txtPurchaseOrderDescription
            // 
            this.txtPurchaseOrderDescription.BackgroundColor = System.Drawing.Color.Gainsboro;
            this.txtPurchaseOrderDescription.BackgroundColorIsActive = System.Drawing.Color.White;
            this.txtPurchaseOrderDescription.BorderColor = System.Drawing.Color.Silver;
            this.txtPurchaseOrderDescription.BorderIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(37)))), ((int)(((byte)(65)))));
            this.txtPurchaseOrderDescription.BorderWidth = 1;
            this.txtPurchaseOrderDescription.CharSet = "e0df";
            this.txtPurchaseOrderDescription.Font = new System.Drawing.Font("Cairo", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.txtPurchaseOrderDescription.IconAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.txtPurchaseOrderDescription.IconColor = System.Drawing.Color.Silver;
            this.txtPurchaseOrderDescription.IconColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(37)))), ((int)(((byte)(65)))));
            this.txtPurchaseOrderDescription.IconIsShow = false;
            this.txtPurchaseOrderDescription.IconSize = 12F;
            this.txtPurchaseOrderDescription.IconStyle = FontAwesomeStyle.Solid;
            this.txtPurchaseOrderDescription.isDigital = false;
            this.txtPurchaseOrderDescription.LineColor = System.Drawing.Color.Transparent;
            this.txtPurchaseOrderDescription.LineColorIsActive = System.Drawing.Color.Transparent;
            this.txtPurchaseOrderDescription.Lines = new string[0];
            this.txtPurchaseOrderDescription.Location = new System.Drawing.Point(3, 35);
            this.txtPurchaseOrderDescription.Multiline = false;
            this.txtPurchaseOrderDescription.Name = "txtPurchaseOrderDescription";
            this.txtPurchaseOrderDescription.PaddingIcon = new System.Windows.Forms.Padding(10, 2, 13, 0);
            this.txtPurchaseOrderDescription.PaddingText = new System.Windows.Forms.Padding(10, 5, 10, 5);
            this.txtPurchaseOrderDescription.Radius = 10;
            this.txtPurchaseOrderDescription.ReadOnly = false;
            this.txtPurchaseOrderDescription.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtPurchaseOrderDescription.Shape = BaseControls.GreenShape.Rectangl;
            this.txtPurchaseOrderDescription.Side = 8;
            this.txtPurchaseOrderDescription.Size = new System.Drawing.Size(222, 35);
            this.txtPurchaseOrderDescription.TabIndex = 9;
            this.txtPurchaseOrderDescription.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtPurchaseOrderDescription.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.txtPurchaseOrderDescription.TextStyle = TextStyle.Normal;
            this.txtPurchaseOrderDescription.UseSystemPasswordChar = false;
            this.txtPurchaseOrderDescription.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(166)))), ((int)(((byte)(166)))));
            this.txtPurchaseOrderDescription.WaterMarkText = "PurchaseOrderDescription";
            this.txtPurchaseOrderDescription.TextChanged += new System.EventHandler(this.txtSalesOrderDescription_TextChanged);
            // 
            // txtSalesOrderReference
            // 
            this.txtSalesOrderReference.BackgroundColor = System.Drawing.Color.Gainsboro;
            this.txtSalesOrderReference.BackgroundColorIsActive = System.Drawing.Color.White;
            this.txtSalesOrderReference.BorderColor = System.Drawing.Color.Silver;
            this.txtSalesOrderReference.BorderIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(37)))), ((int)(((byte)(65)))));
            this.txtSalesOrderReference.BorderWidth = 1;
            this.txtSalesOrderReference.CharSet = "e0df";
            this.txtSalesOrderReference.Font = new System.Drawing.Font("Cairo", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.txtSalesOrderReference.IconAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.txtSalesOrderReference.IconColor = System.Drawing.Color.Silver;
            this.txtSalesOrderReference.IconColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(37)))), ((int)(((byte)(65)))));
            this.txtSalesOrderReference.IconIsShow = false;
            this.txtSalesOrderReference.IconSize = 12F;
            this.txtSalesOrderReference.IconStyle = FontAwesomeStyle.Solid;
            this.txtSalesOrderReference.isDigital = false;
            this.txtSalesOrderReference.LineColor = System.Drawing.Color.Transparent;
            this.txtSalesOrderReference.LineColorIsActive = System.Drawing.Color.Transparent;
            this.txtSalesOrderReference.Lines = new string[0];
            this.txtSalesOrderReference.Location = new System.Drawing.Point(3, 67);
            this.txtSalesOrderReference.Multiline = false;
            this.txtSalesOrderReference.Name = "txtSalesOrderReference";
            this.txtSalesOrderReference.PaddingIcon = new System.Windows.Forms.Padding(10, 2, 13, 0);
            this.txtSalesOrderReference.PaddingText = new System.Windows.Forms.Padding(10, 5, 10, 5);
            this.txtSalesOrderReference.Radius = 10;
            this.txtSalesOrderReference.ReadOnly = false;
            this.txtSalesOrderReference.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtSalesOrderReference.Shape = BaseControls.GreenShape.Rectangl;
            this.txtSalesOrderReference.Side = 8;
            this.txtSalesOrderReference.Size = new System.Drawing.Size(222, 35);
            this.txtSalesOrderReference.TabIndex = 9;
            this.txtSalesOrderReference.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtSalesOrderReference.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.txtSalesOrderReference.TextStyle = TextStyle.Normal;
            this.txtSalesOrderReference.UseSystemPasswordChar = false;
            this.txtSalesOrderReference.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(166)))), ((int)(((byte)(166)))));
            this.txtSalesOrderReference.WaterMarkText = "SalesOrderReference";
            this.txtSalesOrderReference.TextChanged += new System.EventHandler(this.txtSalesOrderDescription_TextChanged);
            // 
            // txtSalesOrderDescription
            // 
            this.txtSalesOrderDescription.BackgroundColor = System.Drawing.Color.Gainsboro;
            this.txtSalesOrderDescription.BackgroundColorIsActive = System.Drawing.Color.White;
            this.txtSalesOrderDescription.BorderColor = System.Drawing.Color.Silver;
            this.txtSalesOrderDescription.BorderIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(37)))), ((int)(((byte)(65)))));
            this.txtSalesOrderDescription.BorderWidth = 1;
            this.txtSalesOrderDescription.CharSet = "e0df";
            this.txtSalesOrderDescription.Font = new System.Drawing.Font("Cairo", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.txtSalesOrderDescription.IconAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.txtSalesOrderDescription.IconColor = System.Drawing.Color.Silver;
            this.txtSalesOrderDescription.IconColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(37)))), ((int)(((byte)(65)))));
            this.txtSalesOrderDescription.IconIsShow = false;
            this.txtSalesOrderDescription.IconSize = 12F;
            this.txtSalesOrderDescription.IconStyle = FontAwesomeStyle.Solid;
            this.txtSalesOrderDescription.isDigital = false;
            this.txtSalesOrderDescription.LineColor = System.Drawing.Color.Transparent;
            this.txtSalesOrderDescription.LineColorIsActive = System.Drawing.Color.Transparent;
            this.txtSalesOrderDescription.Lines = new string[0];
            this.txtSalesOrderDescription.Location = new System.Drawing.Point(3, 99);
            this.txtSalesOrderDescription.Multiline = false;
            this.txtSalesOrderDescription.Name = "txtSalesOrderDescription";
            this.txtSalesOrderDescription.PaddingIcon = new System.Windows.Forms.Padding(10, 2, 13, 0);
            this.txtSalesOrderDescription.PaddingText = new System.Windows.Forms.Padding(10, 5, 10, 5);
            this.txtSalesOrderDescription.Radius = 10;
            this.txtSalesOrderDescription.ReadOnly = false;
            this.txtSalesOrderDescription.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtSalesOrderDescription.Shape = BaseControls.GreenShape.Rectangl;
            this.txtSalesOrderDescription.Side = 8;
            this.txtSalesOrderDescription.Size = new System.Drawing.Size(222, 35);
            this.txtSalesOrderDescription.TabIndex = 9;
            this.txtSalesOrderDescription.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtSalesOrderDescription.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.txtSalesOrderDescription.TextStyle = TextStyle.Normal;
            this.txtSalesOrderDescription.UseSystemPasswordChar = false;
            this.txtSalesOrderDescription.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(166)))), ((int)(((byte)(166)))));
            this.txtSalesOrderDescription.WaterMarkText = "SalesOrderDescription";
            this.txtSalesOrderDescription.TextChanged += new System.EventHandler(this.txtSalesOrderDescription_TextChanged);
            // 
            // toolStrip1
            // 
            this.toolStrip1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.toolStrip1.Font = new System.Drawing.Font("Changa", 9F);
            this.toolStrip1.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.toolStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripLabel1,
            this.lbCustomerName,
            this.toolStripLabel2,
            this.lbNetAmount,
            this.toolStripLabel3,
            this.lbTotal,
            this.toolStripLabel5,
            this.lbTaxTotal,
            this.toolStripLabel7,
            this.lbCurrency});
            this.toolStrip1.Location = new System.Drawing.Point(0, 383);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.toolStrip1.Size = new System.Drawing.Size(704, 29);
            this.toolStrip1.TabIndex = 0;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // toolStripLabel1
            // 
            this.toolStripLabel1.Name = "toolStripLabel1";
            this.toolStripLabel1.Size = new System.Drawing.Size(48, 26);
            this.toolStripLabel1.Text = "العميل:";
            // 
            // lbCustomerName
            // 
            this.lbCustomerName.Font = new System.Drawing.Font("Changa", 10F, System.Drawing.FontStyle.Bold);
            this.lbCustomerName.ForeColor = System.Drawing.Color.Red;
            this.lbCustomerName.Name = "lbCustomerName";
            this.lbCustomerName.Size = new System.Drawing.Size(20, 26);
            this.lbCustomerName.Text = "..";
            // 
            // toolStripLabel2
            // 
            this.toolStripLabel2.Name = "toolStripLabel2";
            this.toolStripLabel2.Size = new System.Drawing.Size(51, 26);
            this.toolStripLabel2.Text = "الصافي:";
            // 
            // lbNetAmount
            // 
            this.lbNetAmount.Font = new System.Drawing.Font("Changa", 10F, System.Drawing.FontStyle.Bold);
            this.lbNetAmount.ForeColor = System.Drawing.Color.Red;
            this.lbNetAmount.Name = "lbNetAmount";
            this.lbNetAmount.Size = new System.Drawing.Size(20, 26);
            this.lbNetAmount.Text = "..";
            // 
            // toolStripLabel3
            // 
            this.toolStripLabel3.Name = "toolStripLabel3";
            this.toolStripLabel3.Size = new System.Drawing.Size(92, 26);
            this.toolStripLabel3.Text = "احمالي الفاتورة:";
            // 
            // lbTotal
            // 
            this.lbTotal.Font = new System.Drawing.Font("Changa", 10F, System.Drawing.FontStyle.Bold);
            this.lbTotal.ForeColor = System.Drawing.Color.Red;
            this.lbTotal.Name = "lbTotal";
            this.lbTotal.Size = new System.Drawing.Size(20, 26);
            this.lbTotal.Text = "..";
            // 
            // toolStripLabel5
            // 
            this.toolStripLabel5.Name = "toolStripLabel5";
            this.toolStripLabel5.Size = new System.Drawing.Size(87, 26);
            this.toolStripLabel5.Text = "اجمالي الضريبة:";
            // 
            // lbTaxTotal
            // 
            this.lbTaxTotal.Font = new System.Drawing.Font("Changa", 10F, System.Drawing.FontStyle.Bold);
            this.lbTaxTotal.ForeColor = System.Drawing.Color.Red;
            this.lbTaxTotal.Name = "lbTaxTotal";
            this.lbTaxTotal.Size = new System.Drawing.Size(20, 26);
            this.lbTaxTotal.Text = "..";
            // 
            // toolStripLabel7
            // 
            this.toolStripLabel7.Name = "toolStripLabel7";
            this.toolStripLabel7.Size = new System.Drawing.Size(47, 26);
            this.toolStripLabel7.Text = "العملة:";
            // 
            // lbCurrency
            // 
            this.lbCurrency.Font = new System.Drawing.Font("Changa", 10F, System.Drawing.FontStyle.Bold);
            this.lbCurrency.ForeColor = System.Drawing.Color.Red;
            this.lbCurrency.Name = "lbCurrency";
            this.lbCurrency.Size = new System.Drawing.Size(20, 26);
            this.lbCurrency.Text = "..";
            // 
            // splitContainer3
            // 
            this.splitContainer3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer3.Location = new System.Drawing.Point(0, 0);
            this.splitContainer3.Margin = new System.Windows.Forms.Padding(2);
            this.splitContainer3.Name = "splitContainer3";
            this.splitContainer3.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer3.Panel1
            // 
            this.splitContainer3.Panel1.Controls.Add(this.splitContainer4);
            // 
            // splitContainer3.Panel2
            // 
            this.splitContainer3.Panel2.Controls.Add(this.chListInvoices);
            this.splitContainer3.Panel2.Controls.Add(this.lbSelectedCount);
            this.splitContainer3.Panel2.Controls.Add(this.label2);
            this.splitContainer3.Panel2.Controls.Add(this.chSelectAll);
            this.splitContainer3.Size = new System.Drawing.Size(314, 412);
            this.splitContainer3.SplitterDistance = 118;
            this.splitContainer3.SplitterWidth = 3;
            this.splitContainer3.TabIndex = 0;
            // 
            // splitContainer4
            // 
            this.splitContainer4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer4.FixedPanel = System.Windows.Forms.FixedPanel.Panel2;
            this.splitContainer4.IsSplitterFixed = true;
            this.splitContainer4.Location = new System.Drawing.Point(0, 0);
            this.splitContainer4.Margin = new System.Windows.Forms.Padding(2);
            this.splitContainer4.Name = "splitContainer4";
            this.splitContainer4.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer4.Panel2
            // 
            this.splitContainer4.Panel2.Controls.Add(this.txtSearch);
            this.splitContainer4.Size = new System.Drawing.Size(314, 118);
            this.splitContainer4.SplitterDistance = 83;
            this.splitContainer4.SplitterWidth = 3;
            this.splitContainer4.TabIndex = 0;
            // 
            // txtSearch
            // 
            this.txtSearch.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(246)))), ((int)(((byte)(242)))));
            this.txtSearch.BackgroundColorIsActive = System.Drawing.Color.White;
            this.txtSearch.BorderColor = System.Drawing.Color.Silver;
            this.txtSearch.BorderIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(37)))), ((int)(((byte)(65)))));
            this.txtSearch.BorderWidth = 1;
            this.txtSearch.CharSet = "f002";
            this.txtSearch.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtSearch.Font = new System.Drawing.Font("Cairo", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.txtSearch.IconAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.txtSearch.IconColor = System.Drawing.Color.Silver;
            this.txtSearch.IconColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(37)))), ((int)(((byte)(65)))));
            this.txtSearch.IconIsShow = true;
            this.txtSearch.IconSize = 12F;
            this.txtSearch.IconStyle = FontAwesomeStyle.Solid;
            this.txtSearch.isDigital = false;
            this.txtSearch.LineColor = System.Drawing.Color.Transparent;
            this.txtSearch.LineColorIsActive = System.Drawing.Color.Transparent;
            this.txtSearch.Lines = new string[0];
            this.txtSearch.Location = new System.Drawing.Point(0, 0);
            this.txtSearch.Multiline = false;
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.PaddingIcon = new System.Windows.Forms.Padding(10, 2, 13, 0);
            this.txtSearch.PaddingText = new System.Windows.Forms.Padding(15, 5, 25, 5);
            this.txtSearch.Radius = 10;
            this.txtSearch.ReadOnly = false;
            this.txtSearch.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtSearch.Shape = BaseControls.GreenShape.Rectangl;
            this.txtSearch.Side = 8;
            this.txtSearch.Size = new System.Drawing.Size(314, 35);
            this.txtSearch.TabIndex = 10;
            this.txtSearch.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtSearch.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.txtSearch.TextStyle = TextStyle.Normal;
            this.txtSearch.UseSystemPasswordChar = false;
            this.txtSearch.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(166)))), ((int)(((byte)(166)))));
            this.txtSearch.WaterMarkText = "ابحث برقم الفاتورة";
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            // 
            // chListInvoices
            // 
            this.chListInvoices.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chListInvoices.FormattingEnabled = true;
            this.chListInvoices.Location = new System.Drawing.Point(0, 30);
            this.chListInvoices.Margin = new System.Windows.Forms.Padding(2);
            this.chListInvoices.Name = "chListInvoices";
            this.chListInvoices.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.chListInvoices.Size = new System.Drawing.Size(314, 261);
            this.chListInvoices.TabIndex = 0;
            this.chListInvoices.SelectedIndexChanged += new System.EventHandler(this.checkedListBox1_SelectedIndexChanged);
            this.chListInvoices.SelectedValueChanged += new System.EventHandler(this.chListInvoices_SelectedValueChanged);
            this.chListInvoices.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.chListInvoices_KeyPress);
            this.chListInvoices.MouseMove += new System.Windows.Forms.MouseEventHandler(this.chListInvoices_MouseMove);
            // 
            // lbSelectedCount
            // 
            this.lbSelectedCount.ForeColor = System.Drawing.Color.Red;
            this.lbSelectedCount.Location = new System.Drawing.Point(3, -1);
            this.lbSelectedCount.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbSelectedCount.Name = "lbSelectedCount";
            this.lbSelectedCount.Size = new System.Drawing.Size(47, 26);
            this.lbSelectedCount.TabIndex = 33;
            this.lbSelectedCount.Text = "0";
            this.lbSelectedCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(54, -1);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(132, 26);
            this.label2.TabIndex = 33;
            this.label2.Text = "عدد الفواتير المحددة";
            // 
            // chSelectAll
            // 
            this.chSelectAll.AutoSize = true;
            this.chSelectAll.Dock = System.Windows.Forms.DockStyle.Top;
            this.chSelectAll.Location = new System.Drawing.Point(0, 0);
            this.chSelectAll.Margin = new System.Windows.Forms.Padding(2);
            this.chSelectAll.Name = "chSelectAll";
            this.chSelectAll.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.chSelectAll.Size = new System.Drawing.Size(314, 30);
            this.chSelectAll.TabIndex = 32;
            this.chSelectAll.Text = "تحديد الكل";
            this.chSelectAll.UseVisualStyleBackColor = true;
            this.chSelectAll.CheckedChanged += new System.EventHandler(this.chSelectAll_CheckedChanged);
            // 
            // toolStrip2
            // 
            this.toolStrip2.AutoSize = false;
            this.toolStrip2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(246)))), ((int)(((byte)(242)))));
            this.toolStrip2.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.toolStrip2.Font = new System.Drawing.Font("Changa", 9F);
            this.toolStrip2.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.toolStrip2.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.toolStrip2.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btnSand,
            this.btnDelete});
            this.toolStrip2.Location = new System.Drawing.Point(0, 478);
            this.toolStrip2.Name = "toolStrip2";
            this.toolStrip2.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.toolStrip2.Size = new System.Drawing.Size(1032, 45);
            this.toolStrip2.TabIndex = 12;
            this.toolStrip2.Text = "toolStrip2";
            // 
            // btnSand
            // 
            this.btnSand.BackColor = System.Drawing.Color.Transparent;
            this.btnSand.BackgorundColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnSand.BackgroundColor = System.Drawing.Color.White;
            this.btnSand.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnSand.BorderColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnSand.BorderWidth = 2;
            this.btnSand.CharSet = "f1d8";
            this.btnSand.Font = new System.Drawing.Font("Cairo", 9F, System.Drawing.FontStyle.Bold);
            this.btnSand.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnSand.IconAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSand.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnSand.IconColorIsActive = System.Drawing.Color.White;
            this.btnSand.IconIsShow = true;
            this.btnSand.IconSize = 13F;
            this.btnSand.IconStyle = FontAwesomeStyle.SharpSolid;
            this.btnSand.Name = "btnNew";
            this.btnSand.PaddingIcon = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnSand.PaddingText = new System.Windows.Forms.Padding(0);
            this.btnSand.Radius = 10;
            this.btnSand.Shape = BaseControls.GreenShape.RoundedRectangl;
            this.btnSand.Side = 8;
            this.btnSand.Size = new System.Drawing.Size(200, 42);
            this.btnSand.Text = "ارسال";
            this.btnSand.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnSand.TextColorIsActive = System.Drawing.Color.White;
            this.btnSand.Click += new System.EventHandler(this.btnSand_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.btnDelete.BackColor = System.Drawing.Color.Transparent;
            this.btnDelete.BackgorundColorIsActive = System.Drawing.Color.Transparent;
            this.btnDelete.BackgroundColor = System.Drawing.Color.Transparent;
            this.btnDelete.BorderColor = System.Drawing.Color.Transparent;
            this.btnDelete.BorderColorIsActive = System.Drawing.Color.Transparent;
            this.btnDelete.BorderWidth = 0;
            this.btnDelete.CharSet = "f111";
            this.btnDelete.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnDelete.IconAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnDelete.IconColor = System.Drawing.Color.SpringGreen;
            this.btnDelete.IconColorIsActive = System.Drawing.Color.SpringGreen;
            this.btnDelete.IconIsShow = true;
            this.btnDelete.IconSize = 10F;
            this.btnDelete.IconStyle = FontAwesomeStyle.Solid;
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.PaddingIcon = new System.Windows.Forms.Padding(0, 1, 0, 0);
            this.btnDelete.PaddingText = new System.Windows.Forms.Padding(0);
            this.btnDelete.Radius = 10;
            this.btnDelete.Shape = BaseControls.GreenShape.Round;
            this.btnDelete.Side = 8;
            this.btnDelete.Size = new System.Drawing.Size(31, 42);
            this.btnDelete.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnDelete.TextColorIsActive = System.Drawing.Color.Transparent;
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
            this.btnExecute.IconSize = 10F;
            this.btnExecute.IconStyle = FontAwesomeStyle.Regular;
            this.btnExecute.Location = new System.Drawing.Point(8, 35);
            this.btnExecute.Name = "btnExecute";
            this.btnExecute.PaddingIcon = new System.Windows.Forms.Padding(0);
            this.btnExecute.PaddingText = new System.Windows.Forms.Padding(0);
            this.btnExecute.Radius = 10;
            this.btnExecute.Shape = BaseControls.GreenShape.Round;
            this.btnExecute.Side = 8;
            this.btnExecute.Size = new System.Drawing.Size(19, 19);
            this.btnExecute.TabIndex = 515;
            this.btnExecute.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnExecute.TextColorIsActive = System.Drawing.Color.Transparent;
            this.btnExecute.Click += new System.EventHandler(this.btnExecute_Click);
            // 
            // frmBaseSand
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 24F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.ClientSize = new System.Drawing.Size(1032, 523);
            this.Controls.Add(this.btnExecute);
            this.Controls.Add(this.toolStrip2);
            this.Controls.Add(this.panel2);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "frmBaseSand";
            this.Text = "frmBaseSand";
            this.Controls.SetChildIndex(this.panel2, 0);
            this.Controls.SetChildIndex(this.toolStrip2, 0);
            this.Controls.SetChildIndex(this.btnExecute, 0);
            this.panel2.ResumeLayout(false);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel1.PerformLayout();
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.greenTabList1.ResumeLayout(false);
            this.tabListPage1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).EndInit();
            this.tabListPage2.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel2.PerformLayout();
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.splitContainer3.Panel1.ResumeLayout(false);
            this.splitContainer3.Panel2.ResumeLayout(false);
            this.splitContainer3.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer3)).EndInit();
            this.splitContainer3.ResumeLayout(false);
            this.splitContainer4.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer4)).EndInit();
            this.splitContainer4.ResumeLayout(false);
            this.toolStrip2.ResumeLayout(false);
            this.toolStrip2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.ToolStripLabel toolStripLabel1;
        private System.Windows.Forms.ToolStripLabel toolStripLabel3;
        private System.Windows.Forms.ToolStripLabel toolStripLabel5;
        private System.Windows.Forms.ToolStripLabel toolStripLabel7;
        private Green.GreenTabList greenTabList1;
        private Green.TabListPage tabListPage1;
        private Green.TabListPage tabListPage2;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private Green.GreenTextBox txtPurchaseOrderReference;
        private Green.GreenTextBox txtPurchaseOrderDescription;
        private Green.GreenTextBox txtSalesOrderReference;
        private Green.GreenTextBox txtSalesOrderDescription;
        private System.Windows.Forms.ToolStrip toolStrip2;
        private ToolStripGreenButton btnSand;
        private ToolStripGreenButton btnDelete;
        public System.Windows.Forms.Panel panel2;
        private Green.GreenTextBox txtSearch;
        public System.Windows.Forms.CheckedListBox chListInvoices;
        public Green.GreenButton btnExecute;
        public System.Windows.Forms.SplitContainer splitContainer3;
        public System.Windows.Forms.SplitContainer splitContainer4;
        private System.Windows.Forms.CheckBox chSelectAll;
        private System.Windows.Forms.DataGridView dgvProducts;
        public System.Windows.Forms.ToolStripLabel lbCustomerName;
        private System.Windows.Forms.ToolStrip toolStrip1;
        public System.Windows.Forms.ToolStripLabel lbTotal;
        public System.Windows.Forms.ToolStripLabel lbTaxTotal;
        public System.Windows.Forms.ToolStripLabel lbCurrency;
        private System.Windows.Forms.ToolStripLabel toolStripLabel2;
        public System.Windows.Forms.ToolStripLabel lbNetAmount;
        private System.Windows.Forms.Label lbSelectedCount;
        private System.Windows.Forms.Label label2;
    }
}