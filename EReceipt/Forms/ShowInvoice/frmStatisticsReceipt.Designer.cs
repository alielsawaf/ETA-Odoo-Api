namespace EInvoice.Forms
{
    partial class frmStatisticsReceipt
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
            RowMember rowMember1 = new RowMember();
            RowMember rowMember2 = new RowMember();
            this.panel1 = new System.Windows.Forms.Panel();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.ucReturnSales = new Books.UI.FormsBase.userWidget();
            this.ucTotalTax = new Books.UI.FormsBase.userWidget();
            this.ucSales = new Books.UI.FormsBase.userWidget();
            this.ucCount = new Books.UI.FormsBase.userWidget();
            this.splitContainer2 = new System.Windows.Forms.SplitContainer();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.lgTaxType = new Green.GreenListBoxImageWithItems();
            this.greenDateBetween1 = new Green.GreenDateBetween();
            this.btnSearch = new Green.GreenButton();
            this.clmOpen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmInvoiceId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmTax = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmReceiptType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).BeginInit();
            this.splitContainer2.Panel1.SuspendLayout();
            this.splitContainer2.Panel2.SuspendLayout();
            this.splitContainer2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.splitContainer1);
            this.panel1.Location = new System.Drawing.Point(8, 51);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(915, 441);
            this.panel1.TabIndex = 519;
            // 
            // splitContainer1
            // 
            this.splitContainer1.BackColor = System.Drawing.Color.Gainsboro;
            this.splitContainer1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            this.splitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.tableLayoutPanel1);
            this.splitContainer1.Panel1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.splitContainer2);
            this.splitContainer1.Panel2.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.splitContainer1.Size = new System.Drawing.Size(915, 441);
            this.splitContainer1.SplitterDistance = 107;
            this.splitContainer1.TabIndex = 0;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 4;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.Controls.Add(this.ucReturnSales, 2, 0);
            this.tableLayoutPanel1.Controls.Add(this.ucTotalTax, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.ucSales, 3, 0);
            this.tableLayoutPanel1.Controls.Add(this.ucCount, 1, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(913, 105);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // ucReturnSales
            // 
            this.ucReturnSales.BackColor = System.Drawing.Color.Transparent;
            this.ucReturnSales.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.ucReturnSales.BackgroundColorText = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.ucReturnSales.BorderColor = System.Drawing.Color.Transparent;
            this.ucReturnSales.BorderWidth = 0;
            this.ucReturnSales.CharSet = "e3f4";
            this.ucReturnSales.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ucReturnSales.Font = new System.Drawing.Font("Cairo", 8F);
            this.ucReturnSales.IconColor = System.Drawing.Color.White;
            this.ucReturnSales.IconSize = 20F;
            this.ucReturnSales.Location = new System.Drawing.Point(459, 5);
            this.ucReturnSales.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.ucReturnSales.Name = "ucReturnSales";
            this.ucReturnSales.PaddingIcon = new System.Windows.Forms.Padding(0, 3, 0, 0);
            this.ucReturnSales.Radius = 5;
            this.ucReturnSales.Size = new System.Drawing.Size(222, 95);
            this.ucReturnSales.TabIndex = 0;
            this.ucReturnSales.TitaForeColor = System.Drawing.Color.White;
            this.ucReturnSales.Tital = "ايصالات المرتجع";
            this.ucReturnSales.TitalFont = new System.Drawing.Font("khalaad al-arabeh 2", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.ucReturnSales.Value = "0";
            this.ucReturnSales.ValueForeColor = System.Drawing.Color.White;
            this.ucReturnSales.ValuelFont = new System.Drawing.Font("Cairo", 10F, System.Drawing.FontStyle.Bold);
            // 
            // ucTotalTax
            // 
            this.ucTotalTax.BackColor = System.Drawing.Color.Transparent;
            this.ucTotalTax.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.ucTotalTax.BackgroundColorText = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.ucTotalTax.BorderColor = System.Drawing.Color.Transparent;
            this.ucTotalTax.BorderWidth = 0;
            this.ucTotalTax.CharSet = "f1ec";
            this.ucTotalTax.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ucTotalTax.Font = new System.Drawing.Font("Cairo", 8F);
            this.ucTotalTax.IconColor = System.Drawing.Color.White;
            this.ucTotalTax.IconSize = 20F;
            this.ucTotalTax.Location = new System.Drawing.Point(3, 5);
            this.ucTotalTax.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.ucTotalTax.Name = "ucTotalTax";
            this.ucTotalTax.PaddingIcon = new System.Windows.Forms.Padding(0, 3, 0, 0);
            this.ucTotalTax.Radius = 5;
            this.ucTotalTax.Size = new System.Drawing.Size(222, 95);
            this.ucTotalTax.TabIndex = 0;
            this.ucTotalTax.TitaForeColor = System.Drawing.Color.White;
            this.ucTotalTax.Tital = "اجمال الضرائب";
            this.ucTotalTax.TitalFont = new System.Drawing.Font("khalaad al-arabeh 2", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.ucTotalTax.Value = "0";
            this.ucTotalTax.ValueForeColor = System.Drawing.Color.White;
            this.ucTotalTax.ValuelFont = new System.Drawing.Font("Cairo", 10F, System.Drawing.FontStyle.Bold);
            // 
            // ucSales
            // 
            this.ucSales.BackColor = System.Drawing.Color.Transparent;
            this.ucSales.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.ucSales.BackgroundColorText = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.ucSales.BorderColor = System.Drawing.Color.Transparent;
            this.ucSales.BorderWidth = 0;
            this.ucSales.CharSet = "f543";
            this.ucSales.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ucSales.Font = new System.Drawing.Font("Cairo", 8F);
            this.ucSales.IconColor = System.Drawing.Color.White;
            this.ucSales.IconSize = 20F;
            this.ucSales.Location = new System.Drawing.Point(687, 5);
            this.ucSales.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.ucSales.Name = "ucSales";
            this.ucSales.PaddingIcon = new System.Windows.Forms.Padding(0, 3, 0, 0);
            this.ucSales.Radius = 5;
            this.ucSales.Size = new System.Drawing.Size(223, 95);
            this.ucSales.TabIndex = 0;
            this.ucSales.TitaForeColor = System.Drawing.Color.White;
            this.ucSales.Tital = "ايصالات البيع";
            this.ucSales.TitalFont = new System.Drawing.Font("khalaad al-arabeh 2", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.ucSales.Value = "0";
            this.ucSales.ValueForeColor = System.Drawing.Color.White;
            this.ucSales.ValuelFont = new System.Drawing.Font("Cairo", 10F, System.Drawing.FontStyle.Bold);
            // 
            // ucCount
            // 
            this.ucCount.BackColor = System.Drawing.Color.Transparent;
            this.ucCount.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.ucCount.BackgroundColorText = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.ucCount.BorderColor = System.Drawing.Color.Transparent;
            this.ucCount.BorderWidth = 0;
            this.ucCount.CharSet = "e06f";
            this.ucCount.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ucCount.Font = new System.Drawing.Font("Cairo", 8F);
            this.ucCount.IconColor = System.Drawing.Color.White;
            this.ucCount.IconSize = 20F;
            this.ucCount.Location = new System.Drawing.Point(231, 5);
            this.ucCount.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.ucCount.Name = "ucCount";
            this.ucCount.PaddingIcon = new System.Windows.Forms.Padding(0, 3, 0, 0);
            this.ucCount.Radius = 5;
            this.ucCount.Size = new System.Drawing.Size(222, 95);
            this.ucCount.TabIndex = 0;
            this.ucCount.TitaForeColor = System.Drawing.Color.White;
            this.ucCount.Tital = "عدد الايصالات المرسلة";
            this.ucCount.TitalFont = new System.Drawing.Font("khalaad al-arabeh 2", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.ucCount.Value = "0";
            this.ucCount.ValueForeColor = System.Drawing.Color.White;
            this.ucCount.ValuelFont = new System.Drawing.Font("Cairo", 10F, System.Drawing.FontStyle.Bold);
            // 
            // splitContainer2
            // 
            this.splitContainer2.BackColor = System.Drawing.Color.Gainsboro;
            this.splitContainer2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.splitContainer2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer2.FixedPanel = System.Windows.Forms.FixedPanel.Panel2;
            this.splitContainer2.IsSplitterFixed = true;
            this.splitContainer2.Location = new System.Drawing.Point(0, 0);
            this.splitContainer2.Name = "splitContainer2";
            // 
            // splitContainer2.Panel1
            // 
            this.splitContainer2.Panel1.Controls.Add(this.dataGridView1);
            this.splitContainer2.Panel1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            // 
            // splitContainer2.Panel2
            // 
            this.splitContainer2.Panel2.Controls.Add(this.lgTaxType);
            this.splitContainer2.Panel2.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.splitContainer2.Size = new System.Drawing.Size(915, 330);
            this.splitContainer2.SplitterDistance = 632;
            this.splitContainer2.TabIndex = 0;
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.Gainsboro;
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White;
            this.dataGridView1.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridView1.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.dataGridView1.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(101)))), ((int)(((byte)(130)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Cairo", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Padding = new System.Windows.Forms.Padding(0, 5, 0, 5);
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(101)))), ((int)(((byte)(130)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.clmOpen,
            this.clmInvoiceId,
            this.clmStatus,
            this.clmTotal,
            this.clmTax,
            this.clmReceiptType});
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(101)))), ((int)(((byte)(130)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Cairo", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(101)))), ((int)(((byte)(130)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(101)))), ((int)(((byte)(130)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridView1.DefaultCellStyle = dataGridViewCellStyle3;
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView1.EnableHeadersVisualStyles = false;
            this.dataGridView1.Location = new System.Drawing.Point(0, 0);
            this.dataGridView1.MultiSelect = false;
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersVisible = false;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            dataGridViewCellStyle4.Padding = new System.Windows.Forms.Padding(0, 5, 0, 5);
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.White;
            this.dataGridView1.RowsDefaultCellStyle = dataGridViewCellStyle4;
            this.dataGridView1.RowTemplate.Height = 35;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(630, 328);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellDoubleClick);
            this.dataGridView1.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dataGridView1_CellFormatting);
            // 
            // lgTaxType
            // 
            this.lgTaxType.AutoSizeItem = false;
            this.lgTaxType.BackColorItem = System.Drawing.Color.Transparent;
            this.lgTaxType.BackColorItemIsActive = System.Drawing.Color.Transparent;
            this.lgTaxType.BackgroundColor = System.Drawing.Color.White;
            this.lgTaxType.BorderColor = System.Drawing.Color.Transparent;
            this.lgTaxType.BorderColorItem = System.Drawing.Color.Transparent;
            this.lgTaxType.BorderColorItemIsActive = System.Drawing.Color.Transparent;
            this.lgTaxType.BorderWidth = 0;
            this.lgTaxType.BorderWidthItem = 2;
            this.lgTaxType.CharSetDefualt = "";
            this.lgTaxType.DataSource = null;
            this.lgTaxType.DepthShadow = 1;
            this.lgTaxType.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lgTaxType.DrawShadow = false;
            this.lgTaxType.ForeColor = System.Drawing.Color.White;
            this.lgTaxType.IconColorDefualt = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.lgTaxType.IconColorDefualtIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.lgTaxType.ImageAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.lgTaxType.ImageMember = null;
            this.lgTaxType.ImagePadding = new System.Windows.Forms.Padding(35, 0, 0, 0);
            this.lgTaxType.Location = new System.Drawing.Point(0, 0);
            this.lgTaxType.MarginItem = new System.Windows.Forms.Padding(15, 10, 10, 15);
            this.lgTaxType.Name = "lgTaxType";
            this.lgTaxType.Radius = 10;
            this.lgTaxType.RadiusIsActive = 25;
            this.lgTaxType.RadiusItem = 25;
            rowMember1.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            rowMember1.BackgroundColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            rowMember1.BorderColor = System.Drawing.Color.White;
            rowMember1.BorderColorIsActive = System.Drawing.Color.White;
            rowMember1.BorderWidth = 1;
            rowMember1.Font = new System.Drawing.Font("Changa", 9F);
            rowMember1.ItemAlignment = System.Drawing.ContentAlignment.MiddleRight;
            rowMember1.ItemPadding = new System.Windows.Forms.Padding(0);
            rowMember1.PropertyName = "TaxName";
            rowMember1.Radius = 10;
            rowMember1.Size = new System.Drawing.Size(185, 50);
            rowMember1.Style = BaseContaner.GreenShape.RoundedRectangl;
            rowMember1.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            rowMember1.TextColor = System.Drawing.Color.White;
            rowMember1.TextColorIsActive = System.Drawing.Color.White;
            rowMember1.TextPadding = new System.Windows.Forms.Padding(0, 0, 3, 0);
            rowMember1.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            rowMember2.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            rowMember2.BackgroundColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            rowMember2.BorderColor = System.Drawing.Color.White;
            rowMember2.BorderColorIsActive = System.Drawing.Color.White;
            rowMember2.BorderWidth = 1;
            rowMember2.Font = new System.Drawing.Font("Cairo", 10F, System.Drawing.FontStyle.Bold);
            rowMember2.ItemAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            rowMember2.ItemPadding = new System.Windows.Forms.Padding(-5, 0, 0, 0);
            rowMember2.PropertyName = "Amount";
            rowMember2.Radius = 10;
            rowMember2.Size = new System.Drawing.Size(60, 50);
            rowMember2.Style = BaseContaner.GreenShape.RoundedRectangl;
            rowMember2.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            rowMember2.TextColor = System.Drawing.Color.Gold;
            rowMember2.TextColorIsActive = System.Drawing.Color.Gold;
            rowMember2.TextPadding = new System.Windows.Forms.Padding(0);
            rowMember2.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            this.lgTaxType.RowMembers = new RowMember[] {
        rowMember1,
        rowMember2};
            this.lgTaxType.SelectedIndex = 0;
            this.lgTaxType.SelectedItem = null;
            this.lgTaxType.SelectedValue = null;
            this.lgTaxType.Shape = BaseContaner.GreenShape.Rectangl;
            this.lgTaxType.ShowTestData = true;
            this.lgTaxType.Side = 8;
            this.lgTaxType.Size = new System.Drawing.Size(277, 328);
            this.lgTaxType.SizeImage = new System.Drawing.Size(50, 50);
            this.lgTaxType.SizeItem = new System.Drawing.Size(250, 50);
            this.lgTaxType.StyleItems = BaseContaner.GreenShape.RoundedRectangl;
            this.lgTaxType.StyleItemsIsActive = BaseContaner.GreenShape.RoundedRectangl;
            this.lgTaxType.TabIndex = 1;
            this.lgTaxType.TextAlignment = System.Drawing.ContentAlignment.BottomCenter;
            this.lgTaxType.ValueMember = null;
            // 
            // greenDateBetween1
            // 
            this.greenDateBetween1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.greenDateBetween1.ArrowSize = 15;
            this.greenDateBetween1.BackgroundColor = System.Drawing.Color.White;
            this.greenDateBetween1.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.greenDateBetween1.BorderWidth = 0;
            this.greenDateBetween1.Font = new System.Drawing.Font("Changa", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.greenDateBetween1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.greenDateBetween1.FromDate = new System.DateTime(2022, 8, 22, 7, 39, 59, 145);
            this.greenDateBetween1.IconSize = 15;
            this.greenDateBetween1.Location = new System.Drawing.Point(63, 6);
            this.greenDateBetween1.Name = "greenDateBetween1";
            this.greenDateBetween1.PaddingText = new System.Windows.Forms.Padding(0);
            this.greenDateBetween1.Radius = 10;
            this.greenDateBetween1.Shape = BaseControls.GreenShape.Rectangl;
            this.greenDateBetween1.Side = 8;
            this.greenDateBetween1.Size = new System.Drawing.Size(860, 42);
            this.greenDateBetween1.TabIndex = 518;
            this.greenDateBetween1.Text = "greenDateBetween1";
            this.greenDateBetween1.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.greenDateBetween1.ToDate = new System.DateTime(2022, 8, 22, 7, 39, 59, 146);
            // 
            // btnSearch
            // 
            this.btnSearch.BackgorundColorIsActive = System.Drawing.Color.Transparent;
            this.btnSearch.BackgroundColor = System.Drawing.Color.White;
            this.btnSearch.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnSearch.BorderColorIsActive = System.Drawing.Color.Transparent;
            this.btnSearch.BorderWidth = 0;
            this.btnSearch.CharSet = "f2f1";
            this.btnSearch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSearch.IconAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnSearch.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(101)))), ((int)(((byte)(130)))));
            this.btnSearch.IconColorIsActive = System.Drawing.Color.Red;
            this.btnSearch.IconIsShow = true;
            this.btnSearch.IconSize = 15F;
            this.btnSearch.IconStyle = FontAwesomeStyle.Regular;
            this.btnSearch.Location = new System.Drawing.Point(8, 6);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.PaddingIcon = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.btnSearch.PaddingText = new System.Windows.Forms.Padding(0);
            this.btnSearch.Radius = 10;
            this.btnSearch.Shape = BaseControls.GreenShape.Rectangl;
            this.btnSearch.Side = 8;
            this.btnSearch.Size = new System.Drawing.Size(49, 42);
            this.btnSearch.TabIndex = 513;
            this.btnSearch.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnSearch.TextColorIsActive = System.Drawing.Color.Transparent;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // clmOpen
            // 
            this.clmOpen.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.clmOpen.HeaderText = "فتح";
            this.clmOpen.MinimumWidth = 50;
            this.clmOpen.Name = "clmOpen";
            this.clmOpen.ReadOnly = true;
            this.clmOpen.Width = 50;
            // 
            // clmInvoiceId
            // 
            this.clmInvoiceId.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.clmInvoiceId.DataPropertyName = "InvoiceId";
            this.clmInvoiceId.HeaderText = "رقم الفاتورة";
            this.clmInvoiceId.Name = "clmInvoiceId";
            this.clmInvoiceId.ReadOnly = true;
            // 
            // clmStatus
            // 
            this.clmStatus.DataPropertyName = "Status";
            this.clmStatus.HeaderText = "الحالة";
            this.clmStatus.Name = "clmStatus";
            this.clmStatus.ReadOnly = true;
            // 
            // clmTotal
            // 
            this.clmTotal.DataPropertyName = "Total";
            this.clmTotal.HeaderText = "الاجمالي";
            this.clmTotal.Name = "clmTotal";
            this.clmTotal.ReadOnly = true;
            // 
            // clmTax
            // 
            this.clmTax.DataPropertyName = "TotalTax";
            this.clmTax.HeaderText = "الضريبة";
            this.clmTax.Name = "clmTax";
            this.clmTax.ReadOnly = true;
            // 
            // clmReceiptType
            // 
            this.clmReceiptType.DataPropertyName = "InvoiceType";
            this.clmReceiptType.HeaderText = "النوع";
            this.clmReceiptType.Name = "clmReceiptType";
            this.clmReceiptType.ReadOnly = true;
            // 
            // frmStatisticsReceipt
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Gainsboro;
            this.ClientSize = new System.Drawing.Size(931, 496);
            this.Controls.Add(this.greenDateBetween1);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.btnSearch);
            this.Font = new System.Drawing.Font("Cairo", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(101)))), ((int)(((byte)(130)))));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmStatisticsReceipt";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.Text = "احصائيات";
            this.Shown += new System.EventHandler(this.frmStatistics_Shown);
            this.panel1.ResumeLayout(false);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.splitContainer2.Panel1.ResumeLayout(false);
            this.splitContainer2.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).EndInit();
            this.splitContainer2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        public Green.GreenButton btnSearch;
        private Green.GreenDateBetween greenDateBetween1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.SplitContainer splitContainer2;
        private Green.GreenListBoxImageWithItems lgTaxType;
        private Books.UI.FormsBase.userWidget ucSales;
        private Books.UI.FormsBase.userWidget ucReturnSales;
        private Books.UI.FormsBase.userWidget ucCount;
        private Books.UI.FormsBase.userWidget ucTotalTax;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmOpen;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmInvoiceId;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmTotal;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmTax;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmReceiptType;
    }
}