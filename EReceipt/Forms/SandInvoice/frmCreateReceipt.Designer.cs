namespace EReceipt.SandInvoice
{
    partial class frmCreateReceipt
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
            this.panel2 = new System.Windows.Forms.Panel();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.splitContainer2 = new System.Windows.Forms.SplitContainer();
            this.greenTabList1 = new Green.GreenTabList();
            this.tabListPage1 = new Green.TabListPage();
            this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            this.txtPrice = new Green.GreenTextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.txtQty = new Green.GreenTextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.btnAddRow = new Green.GreenButton();
            this.txtProduct = new Management_Seles.Tools.TextWithGrid();
            this.clmProductName = new System.Windows.Forms.DataGridViewColumn();
            this.clmItemCode = new System.Windows.Forms.DataGridViewColumn();
            this.dgvRow = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.btnRemoveRow = new System.Windows.Forms.ToolStripMenuItem();
            this.tabListPage2 = new Green.TabListPage();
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
            this.toolStripGreenButton1 = new ToolStripGreenToggleCustom();
            this.dgvTax = new System.Windows.Forms.DataGridView();
            this.TaxType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TaxSubType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Value = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.contextMenuStrip2 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.btnRemoveTax = new System.Windows.Forms.ToolStripMenuItem();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.cbTaxSubType = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.cbTaxType = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtTaxValue = new System.Windows.Forms.NumericUpDown();
            this.btnAddTaxToGrid = new Green.GreenButton();
            this.btnAddAllTax = new Green.GreenButton();
            this.tableLayoutPanel4 = new System.Windows.Forms.TableLayoutPanel();
            this.label27 = new System.Windows.Forms.Label();
            this.btnAddServicesToAllProducts = new Green.GreenButton();
            this.txtServices = new Green.GreenTextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btnUpdateCustomer = new Green.GreenButton();
            this.label19 = new System.Windows.Forms.Label();
            this.txtOldUUid = new Green.GreenTextBox();
            this.btnGetOldUUId = new Green.GreenButton();
            this.label18 = new System.Windows.Forms.Label();
            this.txtInvoiceId = new Green.GreenTextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.btnGenaratEReceiptId = new Green.GreenButton();
            this.txtCustomer = new Management_Seles.Tools.TextWithGrid();
            this.dataGridViewColumn1 = new System.Windows.Forms.DataGridViewColumn();
            this.dataGridViewColumn2 = new System.Windows.Forms.DataGridViewColumn();
            this.label14 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.txtExchangeRate = new Green.GreenTextBox();
            this.cbInvoiceType = new System.Windows.Forms.ComboBox();
            this.dtDate = new System.Windows.Forms.DateTimePicker();
            this.txtCurrencies = new Management_Seles.Tools.TextWithGrid();
            this.dataGridViewColumn3 = new System.Windows.Forms.DataGridViewColumn();
            this.label17 = new System.Windows.Forms.Label();
            this.cbPaymentMethod = new System.Windows.Forms.ComboBox();
            this.txtExtraInvoiceDiscount = new Green.GreenTextBox();
            this.cbCustomerType = new System.Windows.Forms.ComboBox();
            this.label20 = new System.Windows.Forms.Label();
            this.cbBranches = new System.Windows.Forms.ComboBox();
            this.toolStrip2 = new System.Windows.Forms.ToolStrip();
            this.btnNewInvoice = new ToolStripGreenButton();
            this.btnSave = new ToolStripGreenButton();
            this.btnSand = new ToolStripGreenButton();
            this.btnDelete = new ToolStripGreenButton();
            this.txtSalesOrderDescription = new Green.GreenTextBox();
            this.txtSalesOrderReference = new Green.GreenTextBox();
            this.txtPurchaseOrderDescription = new Green.GreenTextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txtPurchaseOrderReference = new Green.GreenTextBox();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).BeginInit();
            this.splitContainer2.Panel1.SuspendLayout();
            this.splitContainer2.Panel2.SuspendLayout();
            this.splitContainer2.SuspendLayout();
            this.greenTabList1.SuspendLayout();
            this.tabListPage1.SuspendLayout();
            this.tableLayoutPanel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRow)).BeginInit();
            this.contextMenuStrip1.SuspendLayout();
            this.toolStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTax)).BeginInit();
            this.contextMenuStrip2.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtTaxValue)).BeginInit();
            this.tableLayoutPanel4.SuspendLayout();
            this.toolStrip2.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel2
            // 
            this.panel2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel2.Controls.Add(this.splitContainer1);
            this.panel2.Location = new System.Drawing.Point(7, 44);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1181, 536);
            this.panel2.TabIndex = 11;
            // 
            // splitContainer1
            // 
            this.splitContainer1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.splitContainer2);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.tableLayoutPanel4);
            this.splitContainer1.Size = new System.Drawing.Size(1181, 536);
            this.splitContainer1.SplitterDistance = 804;
            this.splitContainer1.TabIndex = 0;
            // 
            // splitContainer2
            // 
            this.splitContainer2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer2.Location = new System.Drawing.Point(0, 0);
            this.splitContainer2.Name = "splitContainer2";
            this.splitContainer2.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer2.Panel1
            // 
            this.splitContainer2.Panel1.Controls.Add(this.greenTabList1);
            this.splitContainer2.Panel1.Controls.Add(this.toolStrip1);
            // 
            // splitContainer2.Panel2
            // 
            this.splitContainer2.Panel2.Controls.Add(this.dgvTax);
            this.splitContainer2.Panel2.Controls.Add(this.tableLayoutPanel1);
            this.splitContainer2.Size = new System.Drawing.Size(802, 534);
            this.splitContainer2.SplitterDistance = 369;
            this.splitContainer2.TabIndex = 0;
            // 
            // greenTabList1
            // 
            this.greenTabList1.BackColorHeader = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(246)))), ((int)(((byte)(242)))));
            this.greenTabList1.BorderColorIsActive = System.Drawing.Color.White;
            this.greenTabList1.Controls.Add(this.tabListPage1);
            this.greenTabList1.Controls.Add(this.tabListPage2);
            this.greenTabList1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.greenTabList1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(107)))), ((int)(((byte)(131)))));
            this.greenTabList1.HeaderSize = new System.Drawing.Size(120, 25);
            this.greenTabList1.IconAlign = System.Drawing.ContentAlignment.TopCenter;
            this.greenTabList1.IconColor = System.Drawing.Color.White;
            this.greenTabList1.IconColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(194)))), ((int)(((byte)(133)))));
            this.greenTabList1.Location = new System.Drawing.Point(0, 0);
            this.greenTabList1.Name = "greenTabList1";
            this.greenTabList1.PaddingIcon = new System.Windows.Forms.Padding(0, 5, 0, 0);
            this.greenTabList1.Paddingtext = new System.Windows.Forms.Padding(0);
            this.greenTabList1.PageSelectdColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.greenTabList1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.greenTabList1.ShowIcons = false;
            this.greenTabList1.Size = new System.Drawing.Size(802, 340);
            this.greenTabList1.TabIndex = 0;
            this.greenTabList1.TabStyel = Green.GreenTabList.MyEnumTabStyel.Horizontal;
            this.greenTabList1.TapFillWidth = false;
            this.greenTabList1.TextAlignment = System.Drawing.ContentAlignment.BottomCenter;
            this.greenTabList1.TextColorIsActive = System.Drawing.Color.White;
            // 
            // tabListPage1
            // 
            this.tabListPage1.CharSet = "f007";
            this.tabListPage1.Controls.Add(this.tableLayoutPanel3);
            this.tabListPage1.Controls.Add(this.dgvRow);
            this.tabListPage1.IconSize = 15F;
            this.tabListPage1.IconStyle = FontAwesomeStyle.Solid;
            this.tabListPage1.Name = "tabListPage1";
            this.tabListPage1.Size = new System.Drawing.Size(800, 314);
            this.tabListPage1.TabIndex = 0;
            this.tabListPage1.TabVisible = true;
            this.tabListPage1.Text = "تفاصيل الفاتورة";
            // 
            // tableLayoutPanel3
            // 
            this.tableLayoutPanel3.ColumnCount = 7;
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 60F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 62F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 107F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 54F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 109F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 41F));
            this.tableLayoutPanel3.Controls.Add(this.txtPrice, 5, 0);
            this.tableLayoutPanel3.Controls.Add(this.label9, 0, 0);
            this.tableLayoutPanel3.Controls.Add(this.txtQty, 3, 0);
            this.tableLayoutPanel3.Controls.Add(this.label10, 2, 0);
            this.tableLayoutPanel3.Controls.Add(this.label11, 4, 0);
            this.tableLayoutPanel3.Controls.Add(this.btnAddRow, 6, 0);
            this.tableLayoutPanel3.Controls.Add(this.txtProduct, 1, 0);
            this.tableLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Top;
            this.tableLayoutPanel3.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel3.Name = "tableLayoutPanel3";
            this.tableLayoutPanel3.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.tableLayoutPanel3.RowCount = 1;
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel3.Size = new System.Drawing.Size(800, 36);
            this.tableLayoutPanel3.TabIndex = 3;
            // 
            // txtPrice
            // 
            this.txtPrice.BackgroundColor = System.Drawing.Color.Gainsboro;
            this.txtPrice.BackgroundColorIsActive = System.Drawing.Color.White;
            this.txtPrice.BorderColor = System.Drawing.Color.Gainsboro;
            this.txtPrice.BorderIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.txtPrice.BorderWidth = 1;
            this.txtPrice.CharSet = "f007";
            this.txtPrice.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtPrice.Font = new System.Drawing.Font("Changa", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPrice.IconAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.txtPrice.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.txtPrice.IconColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.txtPrice.IconIsShow = false;
            this.txtPrice.IconSize = 12F;
            this.txtPrice.IconStyle = FontAwesomeStyle.Solid;
            this.txtPrice.isDigital = true;
            this.txtPrice.LineColor = System.Drawing.Color.Empty;
            this.txtPrice.LineColorIsActive = System.Drawing.Color.Empty;
            this.txtPrice.Lines = new string[0];
            this.txtPrice.Location = new System.Drawing.Point(44, 3);
            this.txtPrice.Multiline = false;
            this.txtPrice.Name = "txtPrice";
            this.txtPrice.PaddingIcon = new System.Windows.Forms.Padding(0);
            this.txtPrice.PaddingText = new System.Windows.Forms.Padding(15, 3, 20, 3);
            this.txtPrice.Radius = 10;
            this.txtPrice.ReadOnly = false;
            this.txtPrice.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtPrice.Shape = BaseControls.GreenShape.Rectangl;
            this.txtPrice.Side = 8;
            this.txtPrice.Size = new System.Drawing.Size(103, 31);
            this.txtPrice.TabIndex = 40;
            this.txtPrice.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtPrice.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.txtPrice.TextStyle = TextStyle.Normal;
            this.txtPrice.UseSystemPasswordChar = false;
            this.txtPrice.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(166)))), ((int)(((byte)(166)))));
            this.txtPrice.WaterMarkText = "السعر";
            this.txtPrice.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtPrice_KeyDown);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label9.Location = new System.Drawing.Point(743, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(54, 36);
            this.label9.TabIndex = 0;
            this.label9.Text = "الصنف";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtQty
            // 
            this.txtQty.BackgroundColor = System.Drawing.Color.Gainsboro;
            this.txtQty.BackgroundColorIsActive = System.Drawing.Color.White;
            this.txtQty.BorderColor = System.Drawing.Color.Gainsboro;
            this.txtQty.BorderIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.txtQty.BorderWidth = 1;
            this.txtQty.CharSet = "f007";
            this.txtQty.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtQty.Font = new System.Drawing.Font("Changa", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtQty.IconAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.txtQty.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.txtQty.IconColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.txtQty.IconIsShow = false;
            this.txtQty.IconSize = 12F;
            this.txtQty.IconStyle = FontAwesomeStyle.Solid;
            this.txtQty.isDigital = true;
            this.txtQty.LineColor = System.Drawing.Color.Empty;
            this.txtQty.LineColorIsActive = System.Drawing.Color.Empty;
            this.txtQty.Lines = new string[0];
            this.txtQty.Location = new System.Drawing.Point(207, 3);
            this.txtQty.Multiline = false;
            this.txtQty.Name = "txtQty";
            this.txtQty.PaddingIcon = new System.Windows.Forms.Padding(0);
            this.txtQty.PaddingText = new System.Windows.Forms.Padding(15, 3, 20, 3);
            this.txtQty.Radius = 10;
            this.txtQty.ReadOnly = false;
            this.txtQty.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtQty.Shape = BaseControls.GreenShape.Rectangl;
            this.txtQty.Side = 8;
            this.txtQty.Size = new System.Drawing.Size(101, 31);
            this.txtQty.TabIndex = 41;
            this.txtQty.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtQty.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.txtQty.TextStyle = TextStyle.Normal;
            this.txtQty.UseSystemPasswordChar = false;
            this.txtQty.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(166)))), ((int)(((byte)(166)))));
            this.txtQty.WaterMarkText = "الكمية";
            this.txtQty.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtQty_KeyDown);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label10.Location = new System.Drawing.Point(314, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(56, 36);
            this.label10.TabIndex = 0;
            this.label10.Text = "الكمية";
            this.label10.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label11.Location = new System.Drawing.Point(153, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(48, 36);
            this.label11.TabIndex = 0;
            this.label11.Text = "السعر";
            this.label11.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnAddRow
            // 
            this.btnAddRow.BackgorundColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnAddRow.BackgroundColor = System.Drawing.Color.White;
            this.btnAddRow.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnAddRow.BorderColorIsActive = System.Drawing.Color.White;
            this.btnAddRow.BorderWidth = 2;
            this.btnAddRow.CharSet = "f349";
            this.btnAddRow.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddRow.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnAddRow.IconAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnAddRow.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnAddRow.IconColorIsActive = System.Drawing.Color.White;
            this.btnAddRow.IconIsShow = true;
            this.btnAddRow.IconSize = 15F;
            this.btnAddRow.IconStyle = FontAwesomeStyle.Regular;
            this.btnAddRow.Location = new System.Drawing.Point(3, 3);
            this.btnAddRow.Name = "btnAddRow";
            this.btnAddRow.PaddingIcon = new System.Windows.Forms.Padding(0, 2, 0, 0);
            this.btnAddRow.PaddingText = new System.Windows.Forms.Padding(0);
            this.btnAddRow.Radius = 10;
            this.btnAddRow.Shape = BaseControls.GreenShape.Rectangl;
            this.btnAddRow.Side = 8;
            this.btnAddRow.Size = new System.Drawing.Size(35, 30);
            this.btnAddRow.TabIndex = 3;
            this.btnAddRow.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnAddRow.TextColorIsActive = System.Drawing.Color.White;
            this.btnAddRow.Click += new System.EventHandler(this.btnAddRow_Click);
            // 
            // txtProduct
            // 
            this.txtProduct.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.txtProduct.BackgroundColorIsActive = System.Drawing.Color.White;
            this.txtProduct.BorderColor = System.Drawing.Color.Gainsboro;
            this.txtProduct.BorderIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(107)))), ((int)(((byte)(131)))));
            this.txtProduct.BorderWidth = 1;
            this.txtProduct.CharSet = "f007";
            this.txtProduct.Columns = new System.Windows.Forms.DataGridViewColumn[] {
        this.clmProductName,
        this.clmItemCode};
            this.txtProduct.DataSource = null;
            this.txtProduct.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtProduct.DropDawnListOpen = false;
            this.txtProduct.Font = new System.Drawing.Font("Changa", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtProduct.IconAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.txtProduct.IconColor = System.Drawing.Color.Gainsboro;
            this.txtProduct.IconColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(107)))), ((int)(((byte)(131)))));
            this.txtProduct.IconIsShow = false;
            this.txtProduct.IconSize = 12F;
            this.txtProduct.IconStyle = FontAwesomeStyle.Solid;
            this.txtProduct.isDigital = false;
            this.txtProduct.LineColor = System.Drawing.Color.Empty;
            this.txtProduct.LineColorIsActive = System.Drawing.Color.Empty;
            this.txtProduct.Lines = new string[0];
            this.txtProduct.Location = new System.Drawing.Point(376, 3);
            this.txtProduct.Multiline = false;
            this.txtProduct.Name = "txtProduct";
            this.txtProduct.PaddingIcon = new System.Windows.Forms.Padding(0);
            this.txtProduct.PaddingText = new System.Windows.Forms.Padding(15, 3, 20, 3);
            this.txtProduct.Radius = 10;
            this.txtProduct.ReadOnly = false;
            this.txtProduct.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtProduct.SelectedItem = null;
            this.txtProduct.Shape = BaseControls.GreenShape.Rectangl;
            this.txtProduct.Side = 8;
            this.txtProduct.Size = new System.Drawing.Size(361, 31);
            this.txtProduct.TabIndex = 4;
            this.txtProduct.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtProduct.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.txtProduct.TextStyle = TextStyle.Normal;
            this.txtProduct.UseSystemPasswordChar = false;
            this.txtProduct.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(166)))), ((int)(((byte)(166)))));
            this.txtProduct.WaterMarkText = "اكتب جزء من اسم الصنف او اضغط F4";
            this.txtProduct.SelectRow += new System.EventHandler<Management_Seles.Tools.SelectRowChangeEventArgs>(this.txtProduct_SelectRow);
            this.txtProduct.Search += new System.EventHandler(this.txtProduct_Search);
            // 
            // clmProductName
            // 
            this.clmProductName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.clmProductName.DataPropertyName = "Name";
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.clmProductName.DefaultCellStyle = dataGridViewCellStyle1;
            this.clmProductName.HeaderText = "اسم الصنف";
            this.clmProductName.MinimumWidth = 10;
            this.clmProductName.Name = "clmProductName";
            this.clmProductName.ReadOnly = true;
            // 
            // clmItemCode
            // 
            this.clmItemCode.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.clmItemCode.DataPropertyName = "ItemCode";
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.clmItemCode.DefaultCellStyle = dataGridViewCellStyle2;
            this.clmItemCode.HeaderText = "كود الصنف";
            this.clmItemCode.MinimumWidth = 10;
            this.clmItemCode.Name = "clmItemCode";
            this.clmItemCode.ReadOnly = true;
            // 
            // dgvRow
            // 
            this.dgvRow.AllowUserToAddRows = false;
            this.dgvRow.AllowUserToDeleteRows = false;
            this.dgvRow.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvRow.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRow.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2,
            this.Column3,
            this.Column4,
            this.Column5,
            this.Column6,
            this.Column7,
            this.Column8});
            this.dgvRow.Location = new System.Drawing.Point(0, 42);
            this.dgvRow.Name = "dgvRow";
            this.dgvRow.RowHeadersVisible = false;
            this.dgvRow.RowHeadersWidth = 82;
            this.dgvRow.RowTemplate.ContextMenuStrip = this.contextMenuStrip1;
            this.dgvRow.RowTemplate.Height = 35;
            this.dgvRow.Size = new System.Drawing.Size(798, 269);
            this.dgvRow.TabIndex = 2;
            this.dgvRow.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvRow_CellEndEdit);
            this.dgvRow.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.dgvRow_DataError);
            this.dgvRow.SelectionChanged += new System.EventHandler(this.dgvRow_SelectionChanged);
            this.dgvRow.MouseDown += new System.Windows.Forms.MouseEventHandler(this.dgvRow_MouseDown);
            // 
            // Column1
            // 
            this.Column1.DataPropertyName = "ItemName";
            this.Column1.HeaderText = "الصنف";
            this.Column1.Name = "Column1";
            // 
            // Column2
            // 
            this.Column2.DataPropertyName = "Qty";
            this.Column2.HeaderText = "الكمية";
            this.Column2.Name = "Column2";
            // 
            // Column3
            // 
            this.Column3.DataPropertyName = "SalesPrice";
            this.Column3.HeaderText = "سعر الوحدة";
            this.Column3.Name = "Column3";
            // 
            // Column4
            // 
            this.Column4.DataPropertyName = "ItemCode";
            this.Column4.HeaderText = "كود الصنف";
            this.Column4.Name = "Column4";
            // 
            // Column5
            // 
            this.Column5.DataPropertyName = "DiscountPercent";
            this.Column5.HeaderText = "نسبة الخصم";
            this.Column5.Name = "Column5";
            // 
            // Column6
            // 
            this.Column6.DataPropertyName = "DiscountAmount";
            this.Column6.HeaderText = "قيمة الخصم";
            this.Column6.Name = "Column6";
            // 
            // Column7
            // 
            this.Column7.DataPropertyName = "ItemsDiscountAfterTax";
            this.Column7.HeaderText = "الخصم بعد الضريبة";
            this.Column7.Name = "Column7";
            // 
            // Column8
            // 
            this.Column8.DataPropertyName = "InvoiceType";
            this.Column8.HeaderText = "النوع";
            this.Column8.Name = "Column8";
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Font = new System.Drawing.Font("Changa", 9F);
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btnRemoveRow});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.contextMenuStrip1.Size = new System.Drawing.Size(106, 30);
            // 
            // btnRemoveRow
            // 
            this.btnRemoveRow.Name = "btnRemoveRow";
            this.btnRemoveRow.Size = new System.Drawing.Size(105, 26);
            this.btnRemoveRow.Text = "حذف";
            this.btnRemoveRow.Click += new System.EventHandler(this.btnRemoveRow_Click);
            // 
            // tabListPage2
            // 
            this.tabListPage2.AutoScroll = true;
            this.tabListPage2.CharSet = "f007";
            this.tabListPage2.IconSize = 15F;
            this.tabListPage2.IconStyle = FontAwesomeStyle.Solid;
            this.tabListPage2.Name = "tabListPage2";
            this.tabListPage2.Size = new System.Drawing.Size(800, 314);
            this.tabListPage2.TabIndex = 1;
            this.tabListPage2.TabVisible = true;
            this.tabListPage2.Text = "بيانات اخري";
            // 
            // toolStrip1
            // 
            this.toolStrip1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.toolStrip1.Font = new System.Drawing.Font("Changa", 10F, System.Drawing.FontStyle.Bold);
            this.toolStrip1.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.toolStrip1.ImageScalingSize = new System.Drawing.Size(32, 32);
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
            this.lbCurrency,
            this.toolStripGreenButton1});
            this.toolStrip1.Location = new System.Drawing.Point(0, 340);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Padding = new System.Windows.Forms.Padding(0, 0, 2, 0);
            this.toolStrip1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.toolStrip1.Size = new System.Drawing.Size(802, 29);
            this.toolStrip1.TabIndex = 0;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // toolStripLabel1
            // 
            this.toolStripLabel1.Font = new System.Drawing.Font("Changa", 9F);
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
            this.toolStripLabel2.Font = new System.Drawing.Font("Changa", 9F);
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
            this.toolStripLabel3.Font = new System.Drawing.Font("Changa", 9F);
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
            this.toolStripLabel5.Font = new System.Drawing.Font("Changa", 9F);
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
            this.toolStripLabel7.Font = new System.Drawing.Font("Changa", 9F);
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
            // toolStripGreenButton1
            // 
            this.toolStripGreenButton1.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.toolStripGreenButton1.BackColor = System.Drawing.Color.Transparent;
            this.toolStripGreenButton1.BackgroundColor = System.Drawing.Color.Black;
            this.toolStripGreenButton1.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.toolStripGreenButton1.BorderWidth = 0;
            this.toolStripGreenButton1.CharSetChecked = "e099";
            this.toolStripGreenButton1.CharSetUnChecked = "e099";
            this.toolStripGreenButton1.Checked = false;
            this.toolStripGreenButton1.CheckedColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.toolStripGreenButton1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.toolStripGreenButton1.IconAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.toolStripGreenButton1.IconSize = 12F;
            this.toolStripGreenButton1.IconStyle = FontAwesomeStyle.Regular;
            this.toolStripGreenButton1.Name = "toolStripGreenButton1";
            this.toolStripGreenButton1.PaddingIcon = new System.Windows.Forms.Padding(0, 1, 0, 0);
            this.toolStripGreenButton1.PaddingText = new System.Windows.Forms.Padding(0);
            this.toolStripGreenButton1.Radius = 10;
            this.toolStripGreenButton1.Shape = BaseControls.GreenShape.Round;
            this.toolStripGreenButton1.Side = 8;
            this.toolStripGreenButton1.Size = new System.Drawing.Size(6, 26);
            this.toolStripGreenButton1.Style = Green.GreenCheckBox.MyEnum2.RoundedRectangle;
            this.toolStripGreenButton1.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.toolStripGreenButton1.TextUnChecked = "";
            this.toolStripGreenButton1.UnCheckedColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.toolStripGreenButton1.Click += new System.EventHandler(this.toolStripGreenButton1_Click);
            // 
            // dgvTax
            // 
            this.dgvTax.AllowUserToAddRows = false;
            this.dgvTax.AllowUserToDeleteRows = false;
            this.dgvTax.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTax.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.TaxType,
            this.TaxSubType,
            this.Value});
            this.dgvTax.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvTax.Location = new System.Drawing.Point(0, 34);
            this.dgvTax.MultiSelect = false;
            this.dgvTax.Name = "dgvTax";
            this.dgvTax.ReadOnly = true;
            this.dgvTax.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.dgvTax.RowHeadersWidth = 82;
            this.dgvTax.RowTemplate.ContextMenuStrip = this.contextMenuStrip2;
            this.dgvTax.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTax.Size = new System.Drawing.Size(802, 127);
            this.dgvTax.TabIndex = 1;
            this.dgvTax.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.dgvTax_DataError);
            this.dgvTax.MouseDown += new System.Windows.Forms.MouseEventHandler(this.dgvTax_MouseDown);
            // 
            // TaxType
            // 
            this.TaxType.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.TaxType.DataPropertyName = "TaxType";
            this.TaxType.HeaderText = "TaxType";
            this.TaxType.MinimumWidth = 10;
            this.TaxType.Name = "TaxType";
            this.TaxType.ReadOnly = true;
            this.TaxType.Width = 86;
            // 
            // TaxSubType
            // 
            this.TaxSubType.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.TaxSubType.DataPropertyName = "TaxSubType";
            this.TaxSubType.HeaderText = "TaxSubType";
            this.TaxSubType.MinimumWidth = 10;
            this.TaxSubType.Name = "TaxSubType";
            this.TaxSubType.ReadOnly = true;
            this.TaxSubType.Width = 109;
            // 
            // Value
            // 
            this.Value.DataPropertyName = "Value";
            this.Value.HeaderText = "Value";
            this.Value.MinimumWidth = 100;
            this.Value.Name = "Value";
            this.Value.ReadOnly = true;
            this.Value.Width = 200;
            // 
            // contextMenuStrip2
            // 
            this.contextMenuStrip2.Font = new System.Drawing.Font("Changa", 9F);
            this.contextMenuStrip2.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.contextMenuStrip2.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btnRemoveTax});
            this.contextMenuStrip2.Name = "contextMenuStrip2";
            this.contextMenuStrip2.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.contextMenuStrip2.Size = new System.Drawing.Size(106, 30);
            // 
            // btnRemoveTax
            // 
            this.btnRemoveTax.Name = "btnRemoveTax";
            this.btnRemoveTax.Size = new System.Drawing.Size(105, 26);
            this.btnRemoveTax.Text = "حذف";
            this.btnRemoveTax.Click += new System.EventHandler(this.btnRemoveTax_Click);
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 8;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 39F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 84F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 37F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tableLayoutPanel1.Controls.Add(this.cbTaxSubType, 3, 0);
            this.tableLayoutPanel1.Controls.Add(this.label2, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.label3, 2, 0);
            this.tableLayoutPanel1.Controls.Add(this.cbTaxType, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.label4, 4, 0);
            this.tableLayoutPanel1.Controls.Add(this.txtTaxValue, 5, 0);
            this.tableLayoutPanel1.Controls.Add(this.btnAddTaxToGrid, 6, 0);
            this.tableLayoutPanel1.Controls.Add(this.btnAddAllTax, 7, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.tableLayoutPanel1.Font = new System.Drawing.Font("Changa", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(802, 34);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // cbTaxSubType
            // 
            this.cbTaxSubType.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cbTaxSubType.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cbTaxSubType.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cbTaxSubType.FormattingEnabled = true;
            this.cbTaxSubType.Location = new System.Drawing.Point(210, 3);
            this.cbTaxSubType.Name = "cbTaxSubType";
            this.cbTaxSubType.Size = new System.Drawing.Size(252, 28);
            this.cbTaxSubType.TabIndex = 1;
            this.cbTaxSubType.Format += new System.Windows.Forms.ListControlConvertEventHandler(this.cbUnitSubType_Format);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label2.Location = new System.Drawing.Point(766, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(33, 34);
            this.label2.TabIndex = 0;
            this.label2.Text = "النوع";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label3.Location = new System.Drawing.Point(468, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(34, 34);
            this.label3.TabIndex = 0;
            this.label3.Text = "فرعي";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cbTaxType
            // 
            this.cbTaxType.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cbTaxType.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cbTaxType.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cbTaxType.FormattingEnabled = true;
            this.cbTaxType.Location = new System.Drawing.Point(508, 3);
            this.cbTaxType.Name = "cbTaxType";
            this.cbTaxType.Size = new System.Drawing.Size(252, 28);
            this.cbTaxType.TabIndex = 1;
            this.cbTaxType.SelectedIndexChanged += new System.EventHandler(this.cbUnitType_SelectedIndexChanged);
            this.cbTaxType.Format += new System.Windows.Forms.ListControlConvertEventHandler(this.cbUnitType_Format);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label4.Location = new System.Drawing.Point(160, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(44, 34);
            this.label4.TabIndex = 0;
            this.label4.Text = "القيمة";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtTaxValue
            // 
            this.txtTaxValue.DecimalPlaces = 2;
            this.txtTaxValue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtTaxValue.Location = new System.Drawing.Point(76, 3);
            this.txtTaxValue.Maximum = new decimal(new int[] {
            2000,
            0,
            0,
            0});
            this.txtTaxValue.Name = "txtTaxValue";
            this.txtTaxValue.Size = new System.Drawing.Size(78, 27);
            this.txtTaxValue.TabIndex = 2;
            this.txtTaxValue.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtTaxValue.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtTaxValue_KeyDown);
            // 
            // btnAddTaxToGrid
            // 
            this.btnAddTaxToGrid.BackgorundColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnAddTaxToGrid.BackgroundColor = System.Drawing.Color.White;
            this.btnAddTaxToGrid.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnAddTaxToGrid.BorderColorIsActive = System.Drawing.Color.White;
            this.btnAddTaxToGrid.BorderWidth = 2;
            this.btnAddTaxToGrid.CharSet = "f349";
            this.btnAddTaxToGrid.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddTaxToGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnAddTaxToGrid.IconAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnAddTaxToGrid.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnAddTaxToGrid.IconColorIsActive = System.Drawing.Color.White;
            this.btnAddTaxToGrid.IconIsShow = true;
            this.btnAddTaxToGrid.IconSize = 15F;
            this.btnAddTaxToGrid.IconStyle = FontAwesomeStyle.Regular;
            this.btnAddTaxToGrid.Location = new System.Drawing.Point(39, 3);
            this.btnAddTaxToGrid.Name = "btnAddTaxToGrid";
            this.btnAddTaxToGrid.PaddingIcon = new System.Windows.Forms.Padding(0, 2, 0, 0);
            this.btnAddTaxToGrid.PaddingText = new System.Windows.Forms.Padding(0);
            this.btnAddTaxToGrid.Radius = 10;
            this.btnAddTaxToGrid.Shape = BaseControls.GreenShape.Rectangl;
            this.btnAddTaxToGrid.Side = 8;
            this.btnAddTaxToGrid.Size = new System.Drawing.Size(31, 28);
            this.btnAddTaxToGrid.TabIndex = 3;
            this.btnAddTaxToGrid.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnAddTaxToGrid.TextColorIsActive = System.Drawing.Color.White;
            this.btnAddTaxToGrid.Click += new System.EventHandler(this.btnAddTaxToGrid_Click);
            // 
            // btnAddAllTax
            // 
            this.btnAddAllTax.BackgorundColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnAddAllTax.BackgroundColor = System.Drawing.Color.White;
            this.btnAddAllTax.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnAddAllTax.BorderColorIsActive = System.Drawing.Color.White;
            this.btnAddAllTax.BorderWidth = 2;
            this.btnAddAllTax.CharSet = "e1d0";
            this.btnAddAllTax.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddAllTax.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnAddAllTax.IconAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnAddAllTax.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnAddAllTax.IconColorIsActive = System.Drawing.Color.White;
            this.btnAddAllTax.IconIsShow = true;
            this.btnAddAllTax.IconSize = 15F;
            this.btnAddAllTax.IconStyle = FontAwesomeStyle.Regular;
            this.btnAddAllTax.Location = new System.Drawing.Point(3, 3);
            this.btnAddAllTax.Name = "btnAddAllTax";
            this.btnAddAllTax.PaddingIcon = new System.Windows.Forms.Padding(0, 2, 0, 0);
            this.btnAddAllTax.PaddingText = new System.Windows.Forms.Padding(0);
            this.btnAddAllTax.Radius = 10;
            this.btnAddAllTax.Shape = BaseControls.GreenShape.Rectangl;
            this.btnAddAllTax.Side = 8;
            this.btnAddAllTax.Size = new System.Drawing.Size(30, 28);
            this.btnAddAllTax.TabIndex = 3;
            this.btnAddAllTax.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnAddAllTax.TextColorIsActive = System.Drawing.Color.White;
            this.btnAddAllTax.Click += new System.EventHandler(this.btnAddAllTax_Click);
            // 
            // tableLayoutPanel4
            // 
            this.tableLayoutPanel4.ColumnCount = 4;
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 45F));
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 22.47706F));
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 77.52293F));
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 156F));
            this.tableLayoutPanel4.Controls.Add(this.label27, 3, 10);
            this.tableLayoutPanel4.Controls.Add(this.btnAddServicesToAllProducts, 0, 9);
            this.tableLayoutPanel4.Controls.Add(this.txtServices, 1, 9);
            this.tableLayoutPanel4.Controls.Add(this.label1, 3, 9);
            this.tableLayoutPanel4.Controls.Add(this.btnUpdateCustomer, 0, 2);
            this.tableLayoutPanel4.Controls.Add(this.label19, 3, 7);
            this.tableLayoutPanel4.Controls.Add(this.txtOldUUid, 1, 8);
            this.tableLayoutPanel4.Controls.Add(this.btnGetOldUUId, 0, 8);
            this.tableLayoutPanel4.Controls.Add(this.label18, 3, 8);
            this.tableLayoutPanel4.Controls.Add(this.txtInvoiceId, 1, 0);
            this.tableLayoutPanel4.Controls.Add(this.label12, 3, 0);
            this.tableLayoutPanel4.Controls.Add(this.label13, 3, 1);
            this.tableLayoutPanel4.Controls.Add(this.btnGenaratEReceiptId, 0, 0);
            this.tableLayoutPanel4.Controls.Add(this.txtCustomer, 0, 1);
            this.tableLayoutPanel4.Controls.Add(this.label14, 3, 3);
            this.tableLayoutPanel4.Controls.Add(this.label15, 3, 4);
            this.tableLayoutPanel4.Controls.Add(this.label16, 3, 5);
            this.tableLayoutPanel4.Controls.Add(this.txtExchangeRate, 0, 5);
            this.tableLayoutPanel4.Controls.Add(this.cbInvoiceType, 0, 3);
            this.tableLayoutPanel4.Controls.Add(this.dtDate, 0, 4);
            this.tableLayoutPanel4.Controls.Add(this.txtCurrencies, 2, 5);
            this.tableLayoutPanel4.Controls.Add(this.label17, 3, 6);
            this.tableLayoutPanel4.Controls.Add(this.cbPaymentMethod, 0, 6);
            this.tableLayoutPanel4.Controls.Add(this.txtExtraInvoiceDiscount, 0, 7);
            this.tableLayoutPanel4.Controls.Add(this.cbCustomerType, 1, 2);
            this.tableLayoutPanel4.Controls.Add(this.label20, 3, 2);
            this.tableLayoutPanel4.Controls.Add(this.cbBranches, 0, 10);
            this.tableLayoutPanel4.Dock = System.Windows.Forms.DockStyle.Top;
            this.tableLayoutPanel4.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel4.Name = "tableLayoutPanel4";
            this.tableLayoutPanel4.RowCount = 11;
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 9.090909F));
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 9.090909F));
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 9.090909F));
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 9.090909F));
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 9.090909F));
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 9.090909F));
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 9.090909F));
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 9.090909F));
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 9.090909F));
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 9.090909F));
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 9.090909F));
            this.tableLayoutPanel4.Size = new System.Drawing.Size(371, 382);
            this.tableLayoutPanel4.TabIndex = 0;
            // 
            // label27
            // 
            this.label27.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(246)))), ((int)(((byte)(242)))));
            this.label27.Dock = System.Windows.Forms.DockStyle.Top;
            this.label27.Location = new System.Drawing.Point(217, 340);
            this.label27.Name = "label27";
            this.label27.Size = new System.Drawing.Size(151, 35);
            this.label27.TabIndex = 53;
            this.label27.Text = "رقم الفرع";
            this.label27.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnAddServicesToAllProducts
            // 
            this.btnAddServicesToAllProducts.BackgorundColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnAddServicesToAllProducts.BackgroundColor = System.Drawing.Color.White;
            this.btnAddServicesToAllProducts.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnAddServicesToAllProducts.BorderColorIsActive = System.Drawing.Color.White;
            this.btnAddServicesToAllProducts.BorderWidth = 2;
            this.btnAddServicesToAllProducts.CharSet = "f319";
            this.btnAddServicesToAllProducts.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddServicesToAllProducts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnAddServicesToAllProducts.ForeColor = System.Drawing.Color.White;
            this.btnAddServicesToAllProducts.IconAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnAddServicesToAllProducts.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnAddServicesToAllProducts.IconColorIsActive = System.Drawing.Color.White;
            this.btnAddServicesToAllProducts.IconIsShow = true;
            this.btnAddServicesToAllProducts.IconSize = 12F;
            this.btnAddServicesToAllProducts.IconStyle = FontAwesomeStyle.Solid;
            this.btnAddServicesToAllProducts.Location = new System.Drawing.Point(3, 309);
            this.btnAddServicesToAllProducts.Name = "btnAddServicesToAllProducts";
            this.btnAddServicesToAllProducts.PaddingIcon = new System.Windows.Forms.Padding(0, 2, 0, 0);
            this.btnAddServicesToAllProducts.PaddingText = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.btnAddServicesToAllProducts.Radius = 200;
            this.btnAddServicesToAllProducts.Shape = BaseControls.GreenShape.Rectangl;
            this.btnAddServicesToAllProducts.Side = 8;
            this.btnAddServicesToAllProducts.Size = new System.Drawing.Size(39, 28);
            this.btnAddServicesToAllProducts.TabIndex = 11;
            this.btnAddServicesToAllProducts.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            this.btnAddServicesToAllProducts.TextColorIsActive = System.Drawing.Color.White;
            this.btnAddServicesToAllProducts.Click += new System.EventHandler(this.btnAddServicesToAllProducts_Click);
            // 
            // txtServices
            // 
            this.txtServices.BackgroundColor = System.Drawing.Color.Gainsboro;
            this.txtServices.BackgroundColorIsActive = System.Drawing.Color.White;
            this.txtServices.BorderColor = System.Drawing.Color.Gainsboro;
            this.txtServices.BorderIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.txtServices.BorderWidth = 1;
            this.txtServices.CharSet = "f007";
            this.tableLayoutPanel4.SetColumnSpan(this.txtServices, 2);
            this.txtServices.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtServices.Font = new System.Drawing.Font("Changa", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtServices.IconAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.txtServices.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.txtServices.IconColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.txtServices.IconIsShow = false;
            this.txtServices.IconSize = 12F;
            this.txtServices.IconStyle = FontAwesomeStyle.Solid;
            this.txtServices.isDigital = true;
            this.txtServices.LineColor = System.Drawing.Color.Empty;
            this.txtServices.LineColorIsActive = System.Drawing.Color.Empty;
            this.txtServices.Lines = new string[] {
        "0"};
            this.txtServices.Location = new System.Drawing.Point(48, 309);
            this.txtServices.Multiline = false;
            this.txtServices.Name = "txtServices";
            this.txtServices.PaddingIcon = new System.Windows.Forms.Padding(10, 2, 13, 0);
            this.txtServices.PaddingText = new System.Windows.Forms.Padding(15, 3, 20, 3);
            this.txtServices.Radius = 10;
            this.txtServices.ReadOnly = false;
            this.txtServices.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtServices.Shape = BaseControls.GreenShape.Rectangl;
            this.txtServices.Side = 8;
            this.txtServices.Size = new System.Drawing.Size(163, 31);
            this.txtServices.TabIndex = 9;
            this.txtServices.Text = "0";
            this.txtServices.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtServices.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.txtServices.TextStyle = TextStyle.Normal;
            this.txtServices.UseSystemPasswordChar = false;
            this.txtServices.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(166)))), ((int)(((byte)(166)))));
            this.txtServices.WaterMarkText = "اضافة خدمة علي كل الاصناف بنسبة";
            this.txtServices.TextChanged += new System.EventHandler(this.txtServices_TextChanged);
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(246)))), ((int)(((byte)(242)))));
            this.label1.Location = new System.Drawing.Point(217, 306);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(132, 34);
            this.label1.TabIndex = 56;
            this.label1.Text = "الخدمة";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnUpdateCustomer
            // 
            this.btnUpdateCustomer.BackgorundColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnUpdateCustomer.BackgroundColor = System.Drawing.Color.White;
            this.btnUpdateCustomer.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnUpdateCustomer.BorderColorIsActive = System.Drawing.Color.White;
            this.btnUpdateCustomer.BorderWidth = 2;
            this.btnUpdateCustomer.CharSet = "f509";
            this.btnUpdateCustomer.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUpdateCustomer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnUpdateCustomer.ForeColor = System.Drawing.Color.White;
            this.btnUpdateCustomer.IconAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnUpdateCustomer.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnUpdateCustomer.IconColorIsActive = System.Drawing.Color.White;
            this.btnUpdateCustomer.IconIsShow = true;
            this.btnUpdateCustomer.IconSize = 10F;
            this.btnUpdateCustomer.IconStyle = FontAwesomeStyle.SharpSolid;
            this.btnUpdateCustomer.Location = new System.Drawing.Point(3, 71);
            this.btnUpdateCustomer.Name = "btnUpdateCustomer";
            this.btnUpdateCustomer.PaddingIcon = new System.Windows.Forms.Padding(0);
            this.btnUpdateCustomer.PaddingText = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.btnUpdateCustomer.Radius = 200;
            this.btnUpdateCustomer.Shape = BaseControls.GreenShape.Rectangl;
            this.btnUpdateCustomer.Side = 8;
            this.btnUpdateCustomer.Size = new System.Drawing.Size(39, 28);
            this.btnUpdateCustomer.TabIndex = 46;
            this.btnUpdateCustomer.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            this.btnUpdateCustomer.TextColorIsActive = System.Drawing.Color.White;
            this.btnUpdateCustomer.Click += new System.EventHandler(this.btnUpdateCustomer_Click);
            // 
            // label19
            // 
            this.label19.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(246)))), ((int)(((byte)(242)))));
            this.label19.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label19.Location = new System.Drawing.Point(217, 238);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(151, 34);
            this.label19.TabIndex = 53;
            this.label19.Text = "خصم علي الايصال";
            this.label19.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtOldUUid
            // 
            this.txtOldUUid.BackgroundColor = System.Drawing.Color.Gainsboro;
            this.txtOldUUid.BackgroundColorIsActive = System.Drawing.Color.White;
            this.txtOldUUid.BorderColor = System.Drawing.Color.Gainsboro;
            this.txtOldUUid.BorderIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(107)))), ((int)(((byte)(131)))));
            this.txtOldUUid.BorderWidth = 0;
            this.txtOldUUid.CharSet = "f007";
            this.tableLayoutPanel4.SetColumnSpan(this.txtOldUUid, 2);
            this.txtOldUUid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtOldUUid.Font = new System.Drawing.Font("Changa", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtOldUUid.IconAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.txtOldUUid.IconColor = System.Drawing.Color.Gainsboro;
            this.txtOldUUid.IconColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(107)))), ((int)(((byte)(131)))));
            this.txtOldUUid.IconIsShow = false;
            this.txtOldUUid.IconSize = 12F;
            this.txtOldUUid.IconStyle = FontAwesomeStyle.Solid;
            this.txtOldUUid.isDigital = false;
            this.txtOldUUid.LineColor = System.Drawing.Color.Empty;
            this.txtOldUUid.LineColorIsActive = System.Drawing.Color.Empty;
            this.txtOldUUid.Lines = new string[0];
            this.txtOldUUid.Location = new System.Drawing.Point(48, 275);
            this.txtOldUUid.Multiline = false;
            this.txtOldUUid.Name = "txtOldUUid";
            this.txtOldUUid.PaddingIcon = new System.Windows.Forms.Padding(10, 2, 13, 0);
            this.txtOldUUid.PaddingText = new System.Windows.Forms.Padding(15, 3, 20, 3);
            this.txtOldUUid.Radius = 10;
            this.txtOldUUid.ReadOnly = false;
            this.txtOldUUid.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtOldUUid.Shape = BaseControls.GreenShape.Rectangl;
            this.txtOldUUid.Side = 8;
            this.txtOldUUid.Size = new System.Drawing.Size(163, 29);
            this.txtOldUUid.TabIndex = 9;
            this.txtOldUUid.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtOldUUid.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.txtOldUUid.TextStyle = TextStyle.Normal;
            this.txtOldUUid.UseSystemPasswordChar = false;
            this.txtOldUUid.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(166)))), ((int)(((byte)(166)))));
            this.txtOldUUid.WaterMarkText = "old UUId";
            this.txtOldUUid.TextChanged += new System.EventHandler(this.txtOldUUid_TextChanged);
            // 
            // btnGetOldUUId
            // 
            this.btnGetOldUUId.BackgorundColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnGetOldUUId.BackgroundColor = System.Drawing.Color.White;
            this.btnGetOldUUId.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnGetOldUUId.BorderColorIsActive = System.Drawing.Color.White;
            this.btnGetOldUUId.BorderWidth = 2;
            this.btnGetOldUUId.CharSet = "f319";
            this.btnGetOldUUId.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGetOldUUId.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnGetOldUUId.ForeColor = System.Drawing.Color.White;
            this.btnGetOldUUId.IconAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnGetOldUUId.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnGetOldUUId.IconColorIsActive = System.Drawing.Color.White;
            this.btnGetOldUUId.IconIsShow = true;
            this.btnGetOldUUId.IconSize = 12F;
            this.btnGetOldUUId.IconStyle = FontAwesomeStyle.Solid;
            this.btnGetOldUUId.Location = new System.Drawing.Point(3, 275);
            this.btnGetOldUUId.Name = "btnGetOldUUId";
            this.btnGetOldUUId.PaddingIcon = new System.Windows.Forms.Padding(0, 2, 0, 0);
            this.btnGetOldUUId.PaddingText = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.btnGetOldUUId.Radius = 200;
            this.btnGetOldUUId.Shape = BaseControls.GreenShape.Rectangl;
            this.btnGetOldUUId.Side = 8;
            this.btnGetOldUUId.Size = new System.Drawing.Size(39, 28);
            this.btnGetOldUUId.TabIndex = 10;
            this.btnGetOldUUId.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            this.btnGetOldUUId.TextColorIsActive = System.Drawing.Color.White;
            this.btnGetOldUUId.Click += new System.EventHandler(this.btnGetOldUUId_Click);
            // 
            // label18
            // 
            this.label18.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(246)))), ((int)(((byte)(242)))));
            this.label18.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label18.Location = new System.Drawing.Point(217, 272);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(151, 34);
            this.label18.TabIndex = 55;
            this.label18.Text = "old UUId";
            this.label18.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtInvoiceId
            // 
            this.txtInvoiceId.BackgroundColor = System.Drawing.Color.Gainsboro;
            this.txtInvoiceId.BackgroundColorIsActive = System.Drawing.Color.White;
            this.txtInvoiceId.BorderColor = System.Drawing.Color.Gainsboro;
            this.txtInvoiceId.BorderIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(107)))), ((int)(((byte)(131)))));
            this.txtInvoiceId.BorderWidth = 0;
            this.txtInvoiceId.CharSet = "f007";
            this.tableLayoutPanel4.SetColumnSpan(this.txtInvoiceId, 2);
            this.txtInvoiceId.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtInvoiceId.Font = new System.Drawing.Font("Changa", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtInvoiceId.IconAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.txtInvoiceId.IconColor = System.Drawing.Color.Gainsboro;
            this.txtInvoiceId.IconColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(107)))), ((int)(((byte)(131)))));
            this.txtInvoiceId.IconIsShow = false;
            this.txtInvoiceId.IconSize = 12F;
            this.txtInvoiceId.IconStyle = FontAwesomeStyle.Solid;
            this.txtInvoiceId.isDigital = false;
            this.txtInvoiceId.LineColor = System.Drawing.Color.Empty;
            this.txtInvoiceId.LineColorIsActive = System.Drawing.Color.Empty;
            this.txtInvoiceId.Lines = new string[0];
            this.txtInvoiceId.Location = new System.Drawing.Point(48, 3);
            this.txtInvoiceId.Multiline = false;
            this.txtInvoiceId.Name = "txtInvoiceId";
            this.txtInvoiceId.PaddingIcon = new System.Windows.Forms.Padding(10, 2, 13, 0);
            this.txtInvoiceId.PaddingText = new System.Windows.Forms.Padding(15, 3, 20, 3);
            this.txtInvoiceId.Radius = 10;
            this.txtInvoiceId.ReadOnly = false;
            this.txtInvoiceId.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtInvoiceId.Shape = BaseControls.GreenShape.Rectangl;
            this.txtInvoiceId.Side = 8;
            this.txtInvoiceId.Size = new System.Drawing.Size(163, 29);
            this.txtInvoiceId.TabIndex = 0;
            this.txtInvoiceId.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtInvoiceId.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.txtInvoiceId.TextStyle = TextStyle.Normal;
            this.txtInvoiceId.UseSystemPasswordChar = false;
            this.txtInvoiceId.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(166)))), ((int)(((byte)(166)))));
            this.txtInvoiceId.WaterMarkText = "ادخل رقم الفاتورة";
            // 
            // label12
            // 
            this.label12.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(246)))), ((int)(((byte)(242)))));
            this.label12.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label12.Location = new System.Drawing.Point(217, 0);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(151, 34);
            this.label12.TabIndex = 35;
            this.label12.Text = "ر. الفاتورة";
            this.label12.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label13
            // 
            this.label13.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(246)))), ((int)(((byte)(242)))));
            this.label13.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label13.Location = new System.Drawing.Point(217, 34);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(151, 34);
            this.label13.TabIndex = 35;
            this.label13.Text = "العميل";
            this.label13.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnGenaratEReceiptId
            // 
            this.btnGenaratEReceiptId.BackgorundColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnGenaratEReceiptId.BackgroundColor = System.Drawing.Color.White;
            this.btnGenaratEReceiptId.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnGenaratEReceiptId.BorderColorIsActive = System.Drawing.Color.White;
            this.btnGenaratEReceiptId.BorderWidth = 2;
            this.btnGenaratEReceiptId.CharSet = "f319";
            this.btnGenaratEReceiptId.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGenaratEReceiptId.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnGenaratEReceiptId.ForeColor = System.Drawing.Color.White;
            this.btnGenaratEReceiptId.IconAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnGenaratEReceiptId.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnGenaratEReceiptId.IconColorIsActive = System.Drawing.Color.White;
            this.btnGenaratEReceiptId.IconIsShow = true;
            this.btnGenaratEReceiptId.IconSize = 12F;
            this.btnGenaratEReceiptId.IconStyle = FontAwesomeStyle.Solid;
            this.btnGenaratEReceiptId.Location = new System.Drawing.Point(3, 3);
            this.btnGenaratEReceiptId.Name = "btnGenaratEReceiptId";
            this.btnGenaratEReceiptId.PaddingIcon = new System.Windows.Forms.Padding(0, 2, 0, 0);
            this.btnGenaratEReceiptId.PaddingText = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.btnGenaratEReceiptId.Radius = 200;
            this.btnGenaratEReceiptId.Shape = BaseControls.GreenShape.Rectangl;
            this.btnGenaratEReceiptId.Side = 8;
            this.btnGenaratEReceiptId.Size = new System.Drawing.Size(39, 28);
            this.btnGenaratEReceiptId.TabIndex = 44;
            this.btnGenaratEReceiptId.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            this.btnGenaratEReceiptId.TextColorIsActive = System.Drawing.Color.White;
            this.btnGenaratEReceiptId.Click += new System.EventHandler(this.btnGenaratEReceiptId_Click);
            // 
            // txtCustomer
            // 
            this.txtCustomer.BackgroundColor = System.Drawing.Color.Gainsboro;
            this.txtCustomer.BackgroundColorIsActive = System.Drawing.Color.White;
            this.txtCustomer.BorderColor = System.Drawing.Color.Gainsboro;
            this.txtCustomer.BorderIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(107)))), ((int)(((byte)(131)))));
            this.txtCustomer.BorderWidth = 0;
            this.txtCustomer.CharSet = "f007";
            this.txtCustomer.Columns = new System.Windows.Forms.DataGridViewColumn[] {
        this.dataGridViewColumn1,
        this.dataGridViewColumn2};
            this.tableLayoutPanel4.SetColumnSpan(this.txtCustomer, 3);
            this.txtCustomer.DataSource = null;
            this.txtCustomer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtCustomer.DropDawnListOpen = false;
            this.txtCustomer.IconAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.txtCustomer.IconColor = System.Drawing.Color.Gainsboro;
            this.txtCustomer.IconColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(107)))), ((int)(((byte)(131)))));
            this.txtCustomer.IconIsShow = false;
            this.txtCustomer.IconSize = 12F;
            this.txtCustomer.IconStyle = FontAwesomeStyle.Solid;
            this.txtCustomer.isDigital = false;
            this.txtCustomer.LineColor = System.Drawing.Color.Empty;
            this.txtCustomer.LineColorIsActive = System.Drawing.Color.Empty;
            this.txtCustomer.Lines = new string[0];
            this.txtCustomer.Location = new System.Drawing.Point(3, 37);
            this.txtCustomer.Multiline = false;
            this.txtCustomer.Name = "txtCustomer";
            this.txtCustomer.PaddingIcon = new System.Windows.Forms.Padding(0);
            this.txtCustomer.PaddingText = new System.Windows.Forms.Padding(5, 3, 5, 3);
            this.txtCustomer.Radius = 10;
            this.txtCustomer.ReadOnly = false;
            this.txtCustomer.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtCustomer.SelectedItem = null;
            this.txtCustomer.Shape = BaseControls.GreenShape.Rectangl;
            this.txtCustomer.Side = 8;
            this.txtCustomer.Size = new System.Drawing.Size(208, 31);
            this.txtCustomer.TabIndex = 1;
            this.txtCustomer.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtCustomer.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.txtCustomer.TextStyle = TextStyle.Normal;
            this.txtCustomer.UseSystemPasswordChar = false;
            this.txtCustomer.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(166)))), ((int)(((byte)(166)))));
            this.txtCustomer.WaterMarkText = "اسم العميل F4";
            this.txtCustomer.SelectRow += new System.EventHandler<Management_Seles.Tools.SelectRowChangeEventArgs>(this.txtCustomer_SelectRow);
            this.txtCustomer.Search += new System.EventHandler(this.txtCustomer_Search);
            // 
            // dataGridViewColumn1
            // 
            this.dataGridViewColumn1.DataPropertyName = "Name";
            this.dataGridViewColumn1.HeaderText = "الاسم";
            this.dataGridViewColumn1.MinimumWidth = 10;
            this.dataGridViewColumn1.Name = "dataGridViewColumn1";
            this.dataGridViewColumn1.ReadOnly = true;
            // 
            // dataGridViewColumn2
            // 
            this.dataGridViewColumn2.DataPropertyName = "RegistrationNumber";
            this.dataGridViewColumn2.HeaderText = "ر.الضريبي";
            this.dataGridViewColumn2.MinimumWidth = 10;
            this.dataGridViewColumn2.Name = "dataGridViewColumn2";
            this.dataGridViewColumn2.ReadOnly = true;
            // 
            // label14
            // 
            this.label14.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(246)))), ((int)(((byte)(242)))));
            this.label14.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label14.Location = new System.Drawing.Point(217, 102);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(151, 34);
            this.label14.TabIndex = 47;
            this.label14.Text = "نوع الفاتورة";
            this.label14.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label15
            // 
            this.label15.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(246)))), ((int)(((byte)(242)))));
            this.label15.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label15.Location = new System.Drawing.Point(217, 136);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(151, 34);
            this.label15.TabIndex = 49;
            this.label15.Text = "التاريخ";
            this.label15.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label16
            // 
            this.label16.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(246)))), ((int)(((byte)(242)))));
            this.label16.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label16.Location = new System.Drawing.Point(217, 170);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(151, 34);
            this.label16.TabIndex = 51;
            this.label16.Text = "العملة";
            this.label16.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtExchangeRate
            // 
            this.txtExchangeRate.BackgroundColor = System.Drawing.Color.Gainsboro;
            this.txtExchangeRate.BackgroundColorIsActive = System.Drawing.Color.White;
            this.txtExchangeRate.BorderColor = System.Drawing.Color.Gainsboro;
            this.txtExchangeRate.BorderIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(107)))), ((int)(((byte)(131)))));
            this.txtExchangeRate.BorderWidth = 0;
            this.txtExchangeRate.CharSet = "f007";
            this.tableLayoutPanel4.SetColumnSpan(this.txtExchangeRate, 2);
            this.txtExchangeRate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtExchangeRate.Font = new System.Drawing.Font("Changa", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtExchangeRate.IconAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.txtExchangeRate.IconColor = System.Drawing.Color.Gainsboro;
            this.txtExchangeRate.IconColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(172)))), ((int)(((byte)(89)))));
            this.txtExchangeRate.IconIsShow = false;
            this.txtExchangeRate.IconSize = 12F;
            this.txtExchangeRate.IconStyle = FontAwesomeStyle.Solid;
            this.txtExchangeRate.isDigital = true;
            this.txtExchangeRate.LineColor = System.Drawing.Color.Empty;
            this.txtExchangeRate.LineColorIsActive = System.Drawing.Color.Empty;
            this.txtExchangeRate.Lines = new string[] {
        "1"};
            this.txtExchangeRate.Location = new System.Drawing.Point(3, 173);
            this.txtExchangeRate.Multiline = false;
            this.txtExchangeRate.Name = "txtExchangeRate";
            this.txtExchangeRate.PaddingIcon = new System.Windows.Forms.Padding(10, 2, 13, 0);
            this.txtExchangeRate.PaddingText = new System.Windows.Forms.Padding(10, 3, 0, 3);
            this.txtExchangeRate.Radius = 10;
            this.txtExchangeRate.ReadOnly = false;
            this.txtExchangeRate.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtExchangeRate.Shape = BaseControls.GreenShape.Rectangl;
            this.txtExchangeRate.Side = 8;
            this.txtExchangeRate.Size = new System.Drawing.Size(77, 29);
            this.txtExchangeRate.TabIndex = 6;
            this.txtExchangeRate.Text = "1";
            this.txtExchangeRate.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtExchangeRate.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.txtExchangeRate.TextStyle = TextStyle.Normal;
            this.txtExchangeRate.UseSystemPasswordChar = false;
            this.txtExchangeRate.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(166)))), ((int)(((byte)(166)))));
            this.txtExchangeRate.WaterMarkText = "التحويل";
            this.txtExchangeRate.TextChanged += new System.EventHandler(this.txtExchangeRate_TextChanged);
            // 
            // cbInvoiceType
            // 
            this.tableLayoutPanel4.SetColumnSpan(this.cbInvoiceType, 3);
            this.cbInvoiceType.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cbInvoiceType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbInvoiceType.FormattingEnabled = true;
            this.cbInvoiceType.Location = new System.Drawing.Point(3, 105);
            this.cbInvoiceType.Name = "cbInvoiceType";
            this.cbInvoiceType.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cbInvoiceType.Size = new System.Drawing.Size(208, 32);
            this.cbInvoiceType.TabIndex = 3;
            this.cbInvoiceType.SelectedIndexChanged += new System.EventHandler(this.cbInvoiceType_SelectedIndexChanged);
            // 
            // dtDate
            // 
            this.tableLayoutPanel4.SetColumnSpan(this.dtDate, 3);
            this.dtDate.CustomFormat = "yyyy/MM/dd  HH:mm";
            this.dtDate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtDate.Location = new System.Drawing.Point(3, 139);
            this.dtDate.Name = "dtDate";
            this.dtDate.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.dtDate.Size = new System.Drawing.Size(208, 32);
            this.dtDate.TabIndex = 4;
            this.dtDate.ValueChanged += new System.EventHandler(this.dtDate_ValueChanged);
            // 
            // txtCurrencies
            // 
            this.txtCurrencies.BackgroundColor = System.Drawing.Color.Gainsboro;
            this.txtCurrencies.BackgroundColorIsActive = System.Drawing.Color.Empty;
            this.txtCurrencies.BorderColor = System.Drawing.Color.Gainsboro;
            this.txtCurrencies.BorderIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(107)))), ((int)(((byte)(131)))));
            this.txtCurrencies.BorderWidth = 0;
            this.txtCurrencies.CharSet = "f2e8";
            this.txtCurrencies.Columns = new System.Windows.Forms.DataGridViewColumn[] {
        this.dataGridViewColumn3};
            this.txtCurrencies.DataSource = null;
            this.txtCurrencies.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtCurrencies.DropDawnListOpen = false;
            this.txtCurrencies.IconAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.txtCurrencies.IconColor = System.Drawing.Color.Gainsboro;
            this.txtCurrencies.IconColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(107)))), ((int)(((byte)(131)))));
            this.txtCurrencies.IconIsShow = true;
            this.txtCurrencies.IconSize = 12F;
            this.txtCurrencies.IconStyle = FontAwesomeStyle.Solid;
            this.txtCurrencies.isDigital = false;
            this.txtCurrencies.LineColor = System.Drawing.Color.Empty;
            this.txtCurrencies.LineColorIsActive = System.Drawing.Color.Empty;
            this.txtCurrencies.Lines = new string[0];
            this.txtCurrencies.Location = new System.Drawing.Point(86, 173);
            this.txtCurrencies.Multiline = false;
            this.txtCurrencies.Name = "txtCurrencies";
            this.txtCurrencies.PaddingIcon = new System.Windows.Forms.Padding(10, 2, 13, 0);
            this.txtCurrencies.PaddingText = new System.Windows.Forms.Padding(15, 3, 20, 3);
            this.txtCurrencies.Radius = 2;
            this.txtCurrencies.ReadOnly = false;
            this.txtCurrencies.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtCurrencies.SelectedItem = null;
            this.txtCurrencies.Shape = BaseControls.GreenShape.RoundedRectangl;
            this.txtCurrencies.Side = 8;
            this.txtCurrencies.Size = new System.Drawing.Size(125, 31);
            this.txtCurrencies.TabIndex = 5;
            this.txtCurrencies.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtCurrencies.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.txtCurrencies.TextStyle = TextStyle.Normal;
            this.txtCurrencies.UseSystemPasswordChar = false;
            this.txtCurrencies.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(166)))), ((int)(((byte)(166)))));
            this.txtCurrencies.WaterMarkText = "اسم العملة F4";
            this.txtCurrencies.SelectRow += new System.EventHandler<Management_Seles.Tools.SelectRowChangeEventArgs>(this.txtCurrencies_SelectRow);
            this.txtCurrencies.Search += new System.EventHandler(this.txtCurrencies_Search);
            // 
            // dataGridViewColumn3
            // 
            this.dataGridViewColumn3.DataPropertyName = "Desc_en";
            this.dataGridViewColumn3.HeaderText = "Name";
            this.dataGridViewColumn3.MinimumWidth = 10;
            this.dataGridViewColumn3.Name = "dataGridViewColumn3";
            this.dataGridViewColumn3.ReadOnly = true;
            // 
            // label17
            // 
            this.label17.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(246)))), ((int)(((byte)(242)))));
            this.label17.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label17.Location = new System.Drawing.Point(217, 204);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(151, 34);
            this.label17.TabIndex = 51;
            this.label17.Text = "ط.الدفع";
            this.label17.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cbPaymentMethod
            // 
            this.tableLayoutPanel4.SetColumnSpan(this.cbPaymentMethod, 3);
            this.cbPaymentMethod.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cbPaymentMethod.FormattingEnabled = true;
            this.cbPaymentMethod.Location = new System.Drawing.Point(3, 207);
            this.cbPaymentMethod.Name = "cbPaymentMethod";
            this.cbPaymentMethod.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cbPaymentMethod.Size = new System.Drawing.Size(208, 32);
            this.cbPaymentMethod.TabIndex = 7;
            this.cbPaymentMethod.SelectedIndexChanged += new System.EventHandler(this.cbPaymentMethod_SelectedIndexChanged);
            // 
            // txtExtraInvoiceDiscount
            // 
            this.txtExtraInvoiceDiscount.BackgroundColor = System.Drawing.Color.Gainsboro;
            this.txtExtraInvoiceDiscount.BackgroundColorIsActive = System.Drawing.Color.White;
            this.txtExtraInvoiceDiscount.BorderColor = System.Drawing.Color.Gainsboro;
            this.txtExtraInvoiceDiscount.BorderIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.txtExtraInvoiceDiscount.BorderWidth = 1;
            this.txtExtraInvoiceDiscount.CharSet = "f007";
            this.tableLayoutPanel4.SetColumnSpan(this.txtExtraInvoiceDiscount, 3);
            this.txtExtraInvoiceDiscount.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtExtraInvoiceDiscount.Font = new System.Drawing.Font("Changa", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtExtraInvoiceDiscount.IconAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.txtExtraInvoiceDiscount.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.txtExtraInvoiceDiscount.IconColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.txtExtraInvoiceDiscount.IconIsShow = false;
            this.txtExtraInvoiceDiscount.IconSize = 12F;
            this.txtExtraInvoiceDiscount.IconStyle = FontAwesomeStyle.Solid;
            this.txtExtraInvoiceDiscount.isDigital = true;
            this.txtExtraInvoiceDiscount.LineColor = System.Drawing.Color.Empty;
            this.txtExtraInvoiceDiscount.LineColorIsActive = System.Drawing.Color.Empty;
            this.txtExtraInvoiceDiscount.Lines = new string[0];
            this.txtExtraInvoiceDiscount.Location = new System.Drawing.Point(3, 241);
            this.txtExtraInvoiceDiscount.Multiline = false;
            this.txtExtraInvoiceDiscount.Name = "txtExtraInvoiceDiscount";
            this.txtExtraInvoiceDiscount.PaddingIcon = new System.Windows.Forms.Padding(10, 2, 13, 0);
            this.txtExtraInvoiceDiscount.PaddingText = new System.Windows.Forms.Padding(15, 3, 20, 3);
            this.txtExtraInvoiceDiscount.Radius = 10;
            this.txtExtraInvoiceDiscount.ReadOnly = false;
            this.txtExtraInvoiceDiscount.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtExtraInvoiceDiscount.Shape = BaseControls.GreenShape.Rectangl;
            this.txtExtraInvoiceDiscount.Side = 8;
            this.txtExtraInvoiceDiscount.Size = new System.Drawing.Size(208, 31);
            this.txtExtraInvoiceDiscount.TabIndex = 8;
            this.txtExtraInvoiceDiscount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtExtraInvoiceDiscount.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.txtExtraInvoiceDiscount.TextStyle = TextStyle.Normal;
            this.txtExtraInvoiceDiscount.UseSystemPasswordChar = false;
            this.txtExtraInvoiceDiscount.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(166)))), ((int)(((byte)(166)))));
            this.txtExtraInvoiceDiscount.WaterMarkText = "خصم اضافي علي اجمالي الايصال";
            this.txtExtraInvoiceDiscount.TextChanged += new System.EventHandler(this.txtExtraInvoiceDiscount_TextChanged);
            // 
            // cbCustomerType
            // 
            this.tableLayoutPanel4.SetColumnSpan(this.cbCustomerType, 2);
            this.cbCustomerType.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cbCustomerType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.Simple;
            this.cbCustomerType.Enabled = false;
            this.cbCustomerType.FormattingEnabled = true;
            this.cbCustomerType.Location = new System.Drawing.Point(48, 71);
            this.cbCustomerType.Name = "cbCustomerType";
            this.cbCustomerType.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cbCustomerType.Size = new System.Drawing.Size(163, 28);
            this.cbCustomerType.TabIndex = 2;
            // 
            // label20
            // 
            this.label20.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(246)))), ((int)(((byte)(242)))));
            this.label20.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label20.Location = new System.Drawing.Point(217, 68);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(151, 34);
            this.label20.TabIndex = 35;
            this.label20.Text = "نوع العميل";
            this.label20.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cbBranches
            // 
            this.tableLayoutPanel4.SetColumnSpan(this.cbBranches, 3);
            this.cbBranches.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cbBranches.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbBranches.FormattingEnabled = true;
            this.cbBranches.Location = new System.Drawing.Point(3, 343);
            this.cbBranches.Name = "cbBranches";
            this.cbBranches.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cbBranches.Size = new System.Drawing.Size(208, 32);
            this.cbBranches.TabIndex = 59;
            this.cbBranches.SelectedIndexChanged += new System.EventHandler(this.cbBranches_SelectedIndexChanged);
            // 
            // toolStrip2
            // 
            this.toolStrip2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(246)))), ((int)(((byte)(242)))));
            this.toolStrip2.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.toolStrip2.Font = new System.Drawing.Font("Changa", 9F);
            this.toolStrip2.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.toolStrip2.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.toolStrip2.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btnNewInvoice,
            this.btnSave,
            this.btnSand,
            this.btnDelete});
            this.toolStrip2.Location = new System.Drawing.Point(0, 597);
            this.toolStrip2.Name = "toolStrip2";
            this.toolStrip2.Padding = new System.Windows.Forms.Padding(0, 0, 2, 0);
            this.toolStrip2.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.toolStrip2.Size = new System.Drawing.Size(1200, 39);
            this.toolStrip2.TabIndex = 12;
            this.toolStrip2.Text = "toolStrip2";
            // 
            // btnNewInvoice
            // 
            this.btnNewInvoice.BackColor = System.Drawing.Color.Transparent;
            this.btnNewInvoice.BackgorundColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnNewInvoice.BackgroundColor = System.Drawing.Color.White;
            this.btnNewInvoice.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnNewInvoice.BorderColorIsActive = System.Drawing.Color.White;
            this.btnNewInvoice.BorderWidth = 2;
            this.btnNewInvoice.CharSet = "f1ea";
            this.btnNewInvoice.Font = new System.Drawing.Font("Cairo", 9F, System.Drawing.FontStyle.Bold);
            this.btnNewInvoice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnNewInvoice.IconAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNewInvoice.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnNewInvoice.IconColorIsActive = System.Drawing.Color.White;
            this.btnNewInvoice.IconIsShow = true;
            this.btnNewInvoice.IconSize = 13F;
            this.btnNewInvoice.IconStyle = FontAwesomeStyle.Solid;
            this.btnNewInvoice.Name = "btnNew";
            this.btnNewInvoice.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.btnNewInvoice.PaddingIcon = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnNewInvoice.PaddingText = new System.Windows.Forms.Padding(0);
            this.btnNewInvoice.Radius = 10;
            this.btnNewInvoice.Shape = BaseControls.GreenShape.RoundedRectangl;
            this.btnNewInvoice.Side = 8;
            this.btnNewInvoice.Size = new System.Drawing.Size(155, 36);
            this.btnNewInvoice.Text = "جديد";
            this.btnNewInvoice.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnNewInvoice.TextColorIsActive = System.Drawing.Color.White;
            this.btnNewInvoice.Click += new System.EventHandler(this.btnNewInvoice_Click);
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
            this.btnSave.IconSize = 13F;
            this.btnSave.IconStyle = FontAwesomeStyle.Solid;
            this.btnSave.Name = "btnNew";
            this.btnSave.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.btnSave.PaddingIcon = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnSave.PaddingText = new System.Windows.Forms.Padding(0);
            this.btnSave.Radius = 10;
            this.btnSave.Shape = BaseControls.GreenShape.RoundedRectangl;
            this.btnSave.Side = 8;
            this.btnSave.Size = new System.Drawing.Size(155, 36);
            this.btnSave.Text = "حفظ";
            this.btnSave.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnSave.TextColorIsActive = System.Drawing.Color.White;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnSand
            // 
            this.btnSand.BackColor = System.Drawing.Color.Transparent;
            this.btnSand.BackgorundColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnSand.BackgroundColor = System.Drawing.Color.White;
            this.btnSand.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnSand.BorderColorIsActive = System.Drawing.Color.White;
            this.btnSand.BorderWidth = 2;
            this.btnSand.CharSet = "f1d8";
            this.btnSand.Font = new System.Drawing.Font("Cairo", 9F, System.Drawing.FontStyle.Bold);
            this.btnSand.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnSand.IconAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSand.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnSand.IconColorIsActive = System.Drawing.Color.White;
            this.btnSand.IconIsShow = true;
            this.btnSand.IconSize = 13F;
            this.btnSand.IconStyle = FontAwesomeStyle.Solid;
            this.btnSand.Name = "btnNew";
            this.btnSand.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.btnSand.PaddingIcon = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnSand.PaddingText = new System.Windows.Forms.Padding(0);
            this.btnSand.Radius = 10;
            this.btnSand.Shape = BaseControls.GreenShape.RoundedRectangl;
            this.btnSand.Side = 8;
            this.btnSand.Size = new System.Drawing.Size(155, 36);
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
            this.btnDelete.Size = new System.Drawing.Size(40, 36);
            this.btnDelete.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnDelete.TextColorIsActive = System.Drawing.Color.Transparent;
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
            this.txtSalesOrderDescription.Location = new System.Drawing.Point(5, 114);
            this.txtSalesOrderDescription.Multiline = false;
            this.txtSalesOrderDescription.Name = "txtSalesOrderDescription";
            this.txtSalesOrderDescription.PaddingIcon = new System.Windows.Forms.Padding(10, 2, 13, 0);
            this.txtSalesOrderDescription.PaddingText = new System.Windows.Forms.Padding(10, 5, 10, 5);
            this.txtSalesOrderDescription.Radius = 10;
            this.txtSalesOrderDescription.ReadOnly = false;
            this.txtSalesOrderDescription.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtSalesOrderDescription.Shape = BaseControls.GreenShape.Rectangl;
            this.txtSalesOrderDescription.Side = 8;
            this.txtSalesOrderDescription.Size = new System.Drawing.Size(285, 35);
            this.txtSalesOrderDescription.TabIndex = 9;
            this.txtSalesOrderDescription.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtSalesOrderDescription.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.txtSalesOrderDescription.TextStyle = TextStyle.Normal;
            this.txtSalesOrderDescription.UseSystemPasswordChar = false;
            this.txtSalesOrderDescription.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(166)))), ((int)(((byte)(166)))));
            this.txtSalesOrderDescription.WaterMarkText = "SalesOrderDescription";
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
            this.txtSalesOrderReference.Location = new System.Drawing.Point(5, 77);
            this.txtSalesOrderReference.Multiline = false;
            this.txtSalesOrderReference.Name = "txtSalesOrderReference";
            this.txtSalesOrderReference.PaddingIcon = new System.Windows.Forms.Padding(10, 2, 13, 0);
            this.txtSalesOrderReference.PaddingText = new System.Windows.Forms.Padding(10, 5, 10, 5);
            this.txtSalesOrderReference.Radius = 10;
            this.txtSalesOrderReference.ReadOnly = false;
            this.txtSalesOrderReference.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtSalesOrderReference.Shape = BaseControls.GreenShape.Rectangl;
            this.txtSalesOrderReference.Side = 8;
            this.txtSalesOrderReference.Size = new System.Drawing.Size(285, 35);
            this.txtSalesOrderReference.TabIndex = 9;
            this.txtSalesOrderReference.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtSalesOrderReference.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.txtSalesOrderReference.TextStyle = TextStyle.Normal;
            this.txtSalesOrderReference.UseSystemPasswordChar = false;
            this.txtSalesOrderReference.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(166)))), ((int)(((byte)(166)))));
            this.txtSalesOrderReference.WaterMarkText = "SalesOrderReference";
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
            this.txtPurchaseOrderDescription.Location = new System.Drawing.Point(5, 40);
            this.txtPurchaseOrderDescription.Multiline = false;
            this.txtPurchaseOrderDescription.Name = "txtPurchaseOrderDescription";
            this.txtPurchaseOrderDescription.PaddingIcon = new System.Windows.Forms.Padding(10, 2, 13, 0);
            this.txtPurchaseOrderDescription.PaddingText = new System.Windows.Forms.Padding(10, 5, 10, 5);
            this.txtPurchaseOrderDescription.Radius = 10;
            this.txtPurchaseOrderDescription.ReadOnly = false;
            this.txtPurchaseOrderDescription.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtPurchaseOrderDescription.Shape = BaseControls.GreenShape.Rectangl;
            this.txtPurchaseOrderDescription.Side = 8;
            this.txtPurchaseOrderDescription.Size = new System.Drawing.Size(285, 35);
            this.txtPurchaseOrderDescription.TabIndex = 9;
            this.txtPurchaseOrderDescription.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtPurchaseOrderDescription.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.txtPurchaseOrderDescription.TextStyle = TextStyle.Normal;
            this.txtPurchaseOrderDescription.UseSystemPasswordChar = false;
            this.txtPurchaseOrderDescription.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(166)))), ((int)(((byte)(166)))));
            this.txtPurchaseOrderDescription.WaterMarkText = "PurchaseOrderDescription";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label8.Location = new System.Drawing.Point(296, 111);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(173, 40);
            this.label8.TabIndex = 0;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label7.Location = new System.Drawing.Point(296, 74);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(173, 37);
            this.label7.TabIndex = 0;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label6.Location = new System.Drawing.Point(296, 37);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(173, 37);
            this.label6.TabIndex = 0;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label5.Location = new System.Drawing.Point(296, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(173, 37);
            this.label5.TabIndex = 0;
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
            this.txtPurchaseOrderReference.Location = new System.Drawing.Point(5, 3);
            this.txtPurchaseOrderReference.Multiline = false;
            this.txtPurchaseOrderReference.Name = "txtPurchaseOrderReference";
            this.txtPurchaseOrderReference.PaddingIcon = new System.Windows.Forms.Padding(10, 2, 13, 0);
            this.txtPurchaseOrderReference.PaddingText = new System.Windows.Forms.Padding(10, 5, 10, 5);
            this.txtPurchaseOrderReference.Radius = 10;
            this.txtPurchaseOrderReference.ReadOnly = false;
            this.txtPurchaseOrderReference.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtPurchaseOrderReference.Shape = BaseControls.GreenShape.Rectangl;
            this.txtPurchaseOrderReference.Side = 8;
            this.txtPurchaseOrderReference.Size = new System.Drawing.Size(285, 35);
            this.txtPurchaseOrderReference.TabIndex = 9;
            this.txtPurchaseOrderReference.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtPurchaseOrderReference.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.txtPurchaseOrderReference.TextStyle = TextStyle.Normal;
            this.txtPurchaseOrderReference.UseSystemPasswordChar = false;
            this.txtPurchaseOrderReference.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(166)))), ((int)(((byte)(166)))));
            this.txtPurchaseOrderReference.WaterMarkText = "PurchaseOrderReference";
            // 
            // frmCreateReceipt
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 24F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 636);
            this.Controls.Add(this.toolStrip2);
            this.Controls.Add(this.panel2);
            this.Name = "frmCreateReceipt";
            this.Text = "انشاء ايصال";
            this.Shown += new System.EventHandler(this.frmCreateReceipt_Shown);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmCreateReceipt_KeyDown);
            this.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.frmCreateReceipt_KeyPress);
            this.Controls.SetChildIndex(this.panel2, 0);
            this.Controls.SetChildIndex(this.toolStrip2, 0);
            this.panel2.ResumeLayout(false);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.splitContainer2.Panel1.ResumeLayout(false);
            this.splitContainer2.Panel1.PerformLayout();
            this.splitContainer2.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).EndInit();
            this.splitContainer2.ResumeLayout(false);
            this.greenTabList1.ResumeLayout(false);
            this.tabListPage1.ResumeLayout(false);
            this.tableLayoutPanel3.ResumeLayout(false);
            this.tableLayoutPanel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRow)).EndInit();
            this.contextMenuStrip1.ResumeLayout(false);
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTax)).EndInit();
            this.contextMenuStrip2.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtTaxValue)).EndInit();
            this.tableLayoutPanel4.ResumeLayout(false);
            this.toolStrip2.ResumeLayout(false);
            this.toolStrip2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.SplitContainer splitContainer2;
        private System.Windows.Forms.ToolStripLabel toolStripLabel1;
        private System.Windows.Forms.ToolStripLabel lbCustomerName;
        private System.Windows.Forms.ToolStripLabel toolStripLabel3;
        private System.Windows.Forms.ToolStripLabel lbTotal;
        private System.Windows.Forms.ToolStripLabel toolStripLabel5;
        private System.Windows.Forms.ToolStripLabel lbTaxTotal;
        private System.Windows.Forms.ToolStripLabel toolStripLabel7;
        private System.Windows.Forms.ToolStripLabel lbCurrency;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.ComboBox cbTaxSubType;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cbTaxType;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.NumericUpDown txtTaxValue;
        private Green.GreenButton btnAddTaxToGrid;
        private System.Windows.Forms.DataGridView dgvTax;
        private Green.GreenTabList greenTabList1;
        private Green.TabListPage tabListPage1;
        private System.Windows.Forms.ToolStrip toolStrip2;
        private ToolStripGreenButton btnSand;
        private ToolStripGreenButton btnDelete;
        private System.Windows.Forms.DataGridView dgvRow;
        public System.Windows.Forms.Panel panel2;
        private ToolStripGreenButton btnSave;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private Green.GreenButton btnAddRow;
        private Management_Seles.Tools.TextWithGrid txtProduct;
        private System.Windows.Forms.DataGridViewColumn clmProductName;
        private System.Windows.Forms.DataGridViewColumn clmItemCode;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel4;
        private Green.GreenTextBox txtInvoiceId;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label13;
        private Green.GreenButton btnGenaratEReceiptId;
        private Management_Seles.Tools.TextWithGrid txtCustomer;
        private System.Windows.Forms.DataGridViewColumn dataGridViewColumn1;
        private System.Windows.Forms.DataGridViewColumn dataGridViewColumn2;
        private System.Windows.Forms.ComboBox cbCustomerType;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.ComboBox cbInvoiceType;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.DateTimePicker dtDate;
        private System.Windows.Forms.Label label16;
        private Green.GreenTextBox txtExchangeRate;
        private System.Windows.Forms.DataGridViewTextBoxColumn TaxType;
        private System.Windows.Forms.DataGridViewTextBoxColumn TaxSubType;
        private System.Windows.Forms.DataGridViewTextBoxColumn Value;
        private Management_Seles.Tools.TextWithGrid txtCurrencies;
        private System.Windows.Forms.DataGridViewColumn dataGridViewColumn3;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.ComboBox cbPaymentMethod;
        private Green.TabListPage tabListPage2;
        private Green.GreenTextBox txtSalesOrderDescription;
        private Green.GreenTextBox txtSalesOrderReference;
        private Green.GreenTextBox txtPurchaseOrderDescription;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private Green.GreenTextBox txtPurchaseOrderReference;
        private ToolStripGreenToggleCustom toolStripGreenButton1;
        private Green.GreenTextBox txtOldUUid;
        private Green.GreenButton btnGetOldUUId;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.ToolStripLabel toolStripLabel2;
        private System.Windows.Forms.ToolStripLabel lbNetAmount;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip2;
        private System.Windows.Forms.ToolStripMenuItem btnRemoveTax;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem btnRemoveRow;
        private Green.GreenTextBox txtPrice;
        private Green.GreenTextBox txtQty;
        private System.Windows.Forms.Label label19;
        private Green.GreenTextBox txtExtraInvoiceDiscount;
        private System.Windows.Forms.Label label20;
        private Green.GreenButton btnUpdateCustomer;
        private Green.GreenButton btnAddAllTax;
        private ToolStripGreenButton btnNewInvoice;
        private Green.GreenButton btnAddServicesToAllProducts;
        private Green.GreenTextBox txtServices;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label27;
        private System.Windows.Forms.ComboBox cbBranches;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column4;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column5;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column6;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column7;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column8;
    }
}