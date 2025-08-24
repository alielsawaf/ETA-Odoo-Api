
namespace EInvoice.Forms.ShowInvoice
{
    partial class frmSearchDocuments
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
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.btnOpen = new System.Windows.Forms.ToolStripMenuItem();
            this.btnCheck = new System.Windows.Forms.ToolStripMenuItem();
            this.btnCanceled = new System.Windows.Forms.ToolStripMenuItem();
            this.btnReject = new System.Windows.Forms.ToolStripMenuItem();
            this.btnSavePdfAr = new System.Windows.Forms.ToolStripMenuItem();
            this.btnSavePdfEn = new System.Windows.Forms.ToolStripMenuItem();
            this.btnUpdateStatus = new System.Windows.Forms.ToolStripMenuItem();
            this.btnDeclineCancel = new System.Windows.Forms.ToolStripMenuItem();
            this.btnDeclineRejection = new System.Windows.Forms.ToolStripMenuItem();
            this.cbIssuerType = new System.Windows.Forms.ComboBox();
            this.btnSearch = new Green.GreenButton();
            this.greenPanelHeader1 = new Green.GreenPanelHeader();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.monthCalendar2 = new System.Windows.Forms.MonthCalendar();
            this.pDocumentTypeNames = new Green.GreenPanelHeader();
            this.cbStatus = new System.Windows.Forms.ComboBox();
            this.chStatus = new Green.GreenCheckBox();
            this.greenPanelHeader3 = new Green.GreenPanelHeader();
            this.cbInvoiceType = new System.Windows.Forms.ComboBox();
            this.chDirection = new Green.GreenCheckBox();
            this.greenPanelHeader4 = new Green.GreenPanelHeader();
            this.cbDocumentType = new System.Windows.Forms.ComboBox();
            this.chDocumentType = new Green.GreenCheckBox();
            this.pFileFormat = new Green.GreenPanelHeader();
            this.cbReceverType = new System.Windows.Forms.ComboBox();
            this.txtRecevierId = new Green.GreenTextBox();
            this.cbRecevier = new Green.GreenCheckBox();
            this.greenPanelHeader5 = new Green.GreenPanelHeader();
            this.txtIssuerId = new Green.GreenTextBox();
            this.chSupplier = new Green.GreenCheckBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.toolStripStatusLabel2 = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblCount = new System.Windows.Forms.ToolStripStatusLabel();
            this.btnAsyncLoaclDB = new ToolStripGreenButton();
            this.btnSavePdf = new ToolStripGreenButton();
            this.btnExportExcel = new ToolStripGreenButton();
            this.ProgressBar1 = new System.Windows.Forms.ToolStripProgressBar();
            this.txtpg = new System.Windows.Forms.ToolStripStatusLabel();
            this.greenPanelHeader2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.contextMenuStrip1.SuspendLayout();
            this.greenPanelHeader1.SuspendLayout();
            this.flowLayoutPanel1.SuspendLayout();
            this.pDocumentTypeNames.SuspendLayout();
            this.greenPanelHeader3.SuspendLayout();
            this.greenPanelHeader4.SuspendLayout();
            this.pFileFormat.SuspendLayout();
            this.greenPanelHeader5.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // greenPanelHeader2
            // 
            this.greenPanelHeader2.ArrowColor = System.Drawing.Color.Black;
            this.greenPanelHeader2.BackgroundColor = System.Drawing.Color.Transparent;
            this.greenPanelHeader2.BorderColor = System.Drawing.SystemColors.ControlText;
            this.greenPanelHeader2.BorderWidth = 1;
            this.greenPanelHeader2.Controls.Add(this.dataGridView1);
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
            this.greenPanelHeader2.Size = new System.Drawing.Size(876, 533);
            this.greenPanelHeader2.StoredHeight = 533;
            this.greenPanelHeader2.TabIndex = 507;
            this.greenPanelHeader2.Text = "البيانات";
            this.greenPanelHeader2.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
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
            this.dataGridView1.Location = new System.Drawing.Point(5, 48);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(5, 9, 5, 9);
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
            this.dataGridView1.Size = new System.Drawing.Size(865, 476);
            this.dataGridView1.TabIndex = 10;
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.AllowMerge = false;
            this.contextMenuStrip1.Font = new System.Drawing.Font("Changa", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(0, 0);
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btnOpen,
            this.btnCheck,
            this.btnCanceled,
            this.btnReject,
            this.btnSavePdfAr,
            this.btnSavePdfEn,
            this.btnUpdateStatus,
            this.btnDeclineCancel,
            this.btnDeclineRejection});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.contextMenuStrip1.Size = new System.Drawing.Size(192, 274);
            // 
            // btnOpen
            // 
            this.btnOpen.BackColor = System.Drawing.Color.White;
            this.btnOpen.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnOpen.Font = new System.Drawing.Font("Changa", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOpen.ForeColor = System.Drawing.Color.Black;
            this.btnOpen.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.btnOpen.Name = "btnOpen";
            this.btnOpen.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btnOpen.Size = new System.Drawing.Size(191, 30);
            this.btnOpen.Text = "فتح علي الموقع";
            this.btnOpen.Click += new System.EventHandler(this.btnOpen_Click);
            // 
            // btnCheck
            // 
            this.btnCheck.BackColor = System.Drawing.Color.White;
            this.btnCheck.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnCheck.Font = new System.Drawing.Font("Changa", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCheck.ForeColor = System.Drawing.Color.Black;
            this.btnCheck.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.btnCheck.Name = "btnCheck";
            this.btnCheck.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btnCheck.Size = new System.Drawing.Size(191, 30);
            this.btnCheck.Text = "فحص الحالة";
            this.btnCheck.Click += new System.EventHandler(this.btnCheck_Click);
            // 
            // btnCanceled
            // 
            this.btnCanceled.BackColor = System.Drawing.Color.White;
            this.btnCanceled.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnCanceled.Font = new System.Drawing.Font("Changa", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCanceled.ForeColor = System.Drawing.Color.Black;
            this.btnCanceled.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.btnCanceled.Name = "btnCanceled";
            this.btnCanceled.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btnCanceled.Size = new System.Drawing.Size(191, 30);
            this.btnCanceled.Text = "الغاء";
            this.btnCanceled.Click += new System.EventHandler(this.btnCanceled_Click);
            // 
            // btnReject
            // 
            this.btnReject.BackColor = System.Drawing.Color.White;
            this.btnReject.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnReject.Font = new System.Drawing.Font("Changa", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReject.ForeColor = System.Drawing.Color.Black;
            this.btnReject.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.btnReject.Name = "btnReject";
            this.btnReject.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btnReject.Size = new System.Drawing.Size(191, 30);
            this.btnReject.Text = "رفض";
            this.btnReject.Click += new System.EventHandler(this.btnReject_Click);
            // 
            // btnSavePdfAr
            // 
            this.btnSavePdfAr.BackColor = System.Drawing.Color.White;
            this.btnSavePdfAr.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnSavePdfAr.Font = new System.Drawing.Font("Changa", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSavePdfAr.ForeColor = System.Drawing.Color.Black;
            this.btnSavePdfAr.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.btnSavePdfAr.Name = "btnSavePdfAr";
            this.btnSavePdfAr.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btnSavePdfAr.Size = new System.Drawing.Size(191, 30);
            this.btnSavePdfAr.Text = "طباعة عربي";
            this.btnSavePdfAr.Click += new System.EventHandler(this.btnSavePdfAr_Click);
            // 
            // btnSavePdfEn
            // 
            this.btnSavePdfEn.BackColor = System.Drawing.Color.White;
            this.btnSavePdfEn.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnSavePdfEn.Font = new System.Drawing.Font("Changa", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSavePdfEn.ForeColor = System.Drawing.Color.Black;
            this.btnSavePdfEn.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.btnSavePdfEn.Name = "btnSavePdfEn";
            this.btnSavePdfEn.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btnSavePdfEn.Size = new System.Drawing.Size(191, 30);
            this.btnSavePdfEn.Text = "طباعة انجليزي";
            this.btnSavePdfEn.Click += new System.EventHandler(this.btnSavePdfEn_Click);
            // 
            // btnUpdateStatus
            // 
            this.btnUpdateStatus.BackColor = System.Drawing.Color.White;
            this.btnUpdateStatus.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnUpdateStatus.Font = new System.Drawing.Font("Changa", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdateStatus.ForeColor = System.Drawing.Color.Black;
            this.btnUpdateStatus.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.btnUpdateStatus.Name = "btnUpdateStatus";
            this.btnUpdateStatus.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btnUpdateStatus.Size = new System.Drawing.Size(191, 30);
            this.btnUpdateStatus.Text = "تحديث الحالة ";
            this.btnUpdateStatus.Click += new System.EventHandler(this.btnUpdateStatus_Click);
            // 
            // btnDeclineCancel
            // 
            this.btnDeclineCancel.BackColor = System.Drawing.Color.White;
            this.btnDeclineCancel.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnDeclineCancel.Font = new System.Drawing.Font("Changa", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeclineCancel.ForeColor = System.Drawing.Color.Black;
            this.btnDeclineCancel.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.btnDeclineCancel.Name = "btnDeclineCancel";
            this.btnDeclineCancel.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btnDeclineCancel.Size = new System.Drawing.Size(191, 30);
            this.btnDeclineCancel.Text = "اعتراض علي الالغاء";
            this.btnDeclineCancel.Click += new System.EventHandler(this.btnDeclineCancel_Click);
            // 
            // btnDeclineRejection
            // 
            this.btnDeclineRejection.BackColor = System.Drawing.Color.White;
            this.btnDeclineRejection.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnDeclineRejection.Font = new System.Drawing.Font("Changa", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeclineRejection.ForeColor = System.Drawing.Color.Black;
            this.btnDeclineRejection.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.btnDeclineRejection.Name = "btnDeclineRejection";
            this.btnDeclineRejection.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btnDeclineRejection.Size = new System.Drawing.Size(191, 30);
            this.btnDeclineRejection.Text = "اعتراض علي الرفض";
            this.btnDeclineRejection.Click += new System.EventHandler(this.btnDeclineRejection_Click);
            // 
            // cbIssuerType
            // 
            this.cbIssuerType.FormattingEnabled = true;
            this.cbIssuerType.Location = new System.Drawing.Point(11, 99);
            this.cbIssuerType.Margin = new System.Windows.Forms.Padding(2);
            this.cbIssuerType.Name = "cbIssuerType";
            this.cbIssuerType.Size = new System.Drawing.Size(212, 32);
            this.cbIssuerType.TabIndex = 512;
            // 
            // btnSearch
            // 
            this.btnSearch.BackgorundColorIsActive = System.Drawing.Color.Transparent;
            this.btnSearch.BackgroundColor = System.Drawing.Color.Empty;
            this.btnSearch.BorderColor = System.Drawing.Color.Transparent;
            this.btnSearch.BorderColorIsActive = System.Drawing.Color.Transparent;
            this.btnSearch.BorderWidth = 0;
            this.btnSearch.CharSet = "f2f1";
            this.btnSearch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSearch.ForeColor = System.Drawing.Color.Transparent;
            this.btnSearch.IconAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnSearch.IconColor = System.Drawing.Color.SpringGreen;
            this.btnSearch.IconColorIsActive = System.Drawing.Color.White;
            this.btnSearch.IconIsShow = true;
            this.btnSearch.IconSize = 15F;
            this.btnSearch.IconStyle = FontAwesomeStyle.Light;
            this.btnSearch.Location = new System.Drawing.Point(2, 5);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.PaddingIcon = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.btnSearch.PaddingText = new System.Windows.Forms.Padding(0);
            this.btnSearch.Radius = 10;
            this.btnSearch.Shape = BaseControls.GreenShape.RoundedRectangl;
            this.btnSearch.Side = 8;
            this.btnSearch.Size = new System.Drawing.Size(31, 26);
            this.btnSearch.TabIndex = 509;
            this.btnSearch.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnSearch.TextColorIsActive = System.Drawing.Color.Transparent;
            this.btnSearch.Click += new System.EventHandler(this.greenButton1_Click);
            // 
            // greenPanelHeader1
            // 
            this.greenPanelHeader1.ArrowColor = System.Drawing.Color.Black;
            this.greenPanelHeader1.BackgroundColor = System.Drawing.Color.Transparent;
            this.greenPanelHeader1.BorderColor = System.Drawing.SystemColors.ControlText;
            this.greenPanelHeader1.BorderWidth = 1;
            this.greenPanelHeader1.Controls.Add(this.btnSearch);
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
            this.greenPanelHeader1.Size = new System.Drawing.Size(287, 533);
            this.greenPanelHeader1.StoredHeight = 533;
            this.greenPanelHeader1.TabIndex = 508;
            this.greenPanelHeader1.Text = "التصفية";
            this.greenPanelHeader1.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.AutoScroll = true;
            this.flowLayoutPanel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.flowLayoutPanel1.Controls.Add(this.monthCalendar2);
            this.flowLayoutPanel1.Controls.Add(this.pDocumentTypeNames);
            this.flowLayoutPanel1.Controls.Add(this.greenPanelHeader3);
            this.flowLayoutPanel1.Controls.Add(this.greenPanelHeader4);
            this.flowLayoutPanel1.Controls.Add(this.pFileFormat);
            this.flowLayoutPanel1.Controls.Add(this.greenPanelHeader5);
            this.flowLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowLayoutPanel1.Location = new System.Drawing.Point(1, 45);
            this.flowLayoutPanel1.Margin = new System.Windows.Forms.Padding(2);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Padding = new System.Windows.Forms.Padding(8);
            this.flowLayoutPanel1.Size = new System.Drawing.Size(285, 487);
            this.flowLayoutPanel1.TabIndex = 509;
            // 
            // monthCalendar2
            // 
            this.monthCalendar2.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.monthCalendar2.Location = new System.Drawing.Point(33, 8);
            this.monthCalendar2.Margin = new System.Windows.Forms.Padding(7, 0, 0, 10);
            this.monthCalendar2.MaxSelectionCount = 31;
            this.monthCalendar2.Name = "monthCalendar2";
            this.monthCalendar2.TabIndex = 1;
            // 
            // pDocumentTypeNames
            // 
            this.pDocumentTypeNames.ArrowColor = System.Drawing.Color.White;
            this.pDocumentTypeNames.BackgroundColor = System.Drawing.Color.Transparent;
            this.pDocumentTypeNames.BorderColor = System.Drawing.SystemColors.ControlText;
            this.pDocumentTypeNames.BorderWidth = 1;
            this.pDocumentTypeNames.Controls.Add(this.cbStatus);
            this.pDocumentTypeNames.Controls.Add(this.chStatus);
            this.pDocumentTypeNames.CurrentHeight = 98;
            this.pDocumentTypeNames.Extendable = true;
            this.pDocumentTypeNames.HeaderBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.pDocumentTypeNames.HeaderForeColor = System.Drawing.Color.White;
            this.pDocumentTypeNames.HeaderHeight = 45;
            this.pDocumentTypeNames.IsOpen = false;
            this.pDocumentTypeNames.Location = new System.Drawing.Point(32, 183);
            this.pDocumentTypeNames.Name = "pDocumentTypeNames";
            this.pDocumentTypeNames.PaddingText = new System.Windows.Forms.Padding(0);
            this.pDocumentTypeNames.Radius = 10;
            this.pDocumentTypeNames.Shape = BaseContaner.GreenShape.Rectangl;
            this.pDocumentTypeNames.Side = 8;
            this.pDocumentTypeNames.Size = new System.Drawing.Size(232, 45);
            this.pDocumentTypeNames.StoredHeight = 99;
            this.pDocumentTypeNames.TabIndex = 506;
            this.pDocumentTypeNames.Text = "حالة الفاتورة";
            this.pDocumentTypeNames.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cbStatus
            // 
            this.cbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbStatus.FormattingEnabled = true;
            this.cbStatus.Items.AddRange(new object[] {
            "Valid",
            "Invalid"});
            this.cbStatus.Location = new System.Drawing.Point(26, 53);
            this.cbStatus.Margin = new System.Windows.Forms.Padding(2);
            this.cbStatus.Name = "cbStatus";
            this.cbStatus.Size = new System.Drawing.Size(180, 32);
            this.cbStatus.TabIndex = 1;
            // 
            // chStatus
            // 
            this.chStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.chStatus.BackgroundColor = System.Drawing.Color.White;
            this.chStatus.BorderColor = System.Drawing.Color.White;
            this.chStatus.BorderWidth = 2;
            this.chStatus.CharSet = "f007";
            this.chStatus.Checked = false;
            this.chStatus.CheckedColor = System.Drawing.Color.White;
            this.chStatus.ForeColor = System.Drawing.Color.White;
            this.chStatus.IconAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.chStatus.IconColor = System.Drawing.SystemColors.ControlText;
            this.chStatus.IconSize = 15F;
            this.chStatus.IconStyle = FontAwesomeStyle.Solid;
            this.chStatus.Location = new System.Drawing.Point(152, 8);
            this.chStatus.Name = "chStatus";
            this.chStatus.PaddingIcon = new System.Windows.Forms.Padding(0, 3, 0, 0);
            this.chStatus.PaddingText = new System.Windows.Forms.Padding(0, 0, 15, 0);
            this.chStatus.Radius = 5;
            this.chStatus.Shape = BaseControls.GreenShape.Polygon;
            this.chStatus.Side = 8;
            this.chStatus.Size = new System.Drawing.Size(72, 19);
            this.chStatus.Style = Green.GreenCheckBox.MyEnum2.Defulat;
            this.chStatus.TabIndex = 0;
            this.chStatus.Tag = "Active";
            this.chStatus.Text = "تفعيل";
            this.chStatus.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            this.chStatus.UnCheckedColor = System.Drawing.Color.White;
            // 
            // greenPanelHeader3
            // 
            this.greenPanelHeader3.ArrowColor = System.Drawing.Color.White;
            this.greenPanelHeader3.BackgroundColor = System.Drawing.Color.Transparent;
            this.greenPanelHeader3.BorderColor = System.Drawing.SystemColors.ControlText;
            this.greenPanelHeader3.BorderWidth = 1;
            this.greenPanelHeader3.Controls.Add(this.cbInvoiceType);
            this.greenPanelHeader3.Controls.Add(this.chDirection);
            this.greenPanelHeader3.CurrentHeight = 98;
            this.greenPanelHeader3.Extendable = true;
            this.greenPanelHeader3.HeaderBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.greenPanelHeader3.HeaderForeColor = System.Drawing.Color.White;
            this.greenPanelHeader3.HeaderHeight = 45;
            this.greenPanelHeader3.IsOpen = false;
            this.greenPanelHeader3.Location = new System.Drawing.Point(32, 234);
            this.greenPanelHeader3.Name = "greenPanelHeader3";
            this.greenPanelHeader3.PaddingText = new System.Windows.Forms.Padding(0);
            this.greenPanelHeader3.Radius = 10;
            this.greenPanelHeader3.Shape = BaseContaner.GreenShape.Rectangl;
            this.greenPanelHeader3.Side = 8;
            this.greenPanelHeader3.Size = new System.Drawing.Size(232, 45);
            this.greenPanelHeader3.StoredHeight = 92;
            this.greenPanelHeader3.TabIndex = 510;
            this.greenPanelHeader3.Text = "الفاتورة";
            this.greenPanelHeader3.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cbInvoiceType
            // 
            this.cbInvoiceType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbInvoiceType.FormattingEnabled = true;
            this.cbInvoiceType.Items.AddRange(new object[] {
            "Sent",
            "Received"});
            this.cbInvoiceType.Location = new System.Drawing.Point(26, 51);
            this.cbInvoiceType.Margin = new System.Windows.Forms.Padding(2);
            this.cbInvoiceType.Name = "cbInvoiceType";
            this.cbInvoiceType.Size = new System.Drawing.Size(180, 32);
            this.cbInvoiceType.TabIndex = 1;
            // 
            // chDirection
            // 
            this.chDirection.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.chDirection.BackgroundColor = System.Drawing.Color.White;
            this.chDirection.BorderColor = System.Drawing.Color.White;
            this.chDirection.BorderWidth = 2;
            this.chDirection.CharSet = "f007";
            this.chDirection.Checked = false;
            this.chDirection.CheckedColor = System.Drawing.Color.White;
            this.chDirection.ForeColor = System.Drawing.Color.White;
            this.chDirection.IconAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.chDirection.IconColor = System.Drawing.SystemColors.ControlText;
            this.chDirection.IconSize = 15F;
            this.chDirection.IconStyle = FontAwesomeStyle.Solid;
            this.chDirection.Location = new System.Drawing.Point(152, 8);
            this.chDirection.Name = "chDirection";
            this.chDirection.PaddingIcon = new System.Windows.Forms.Padding(0, 3, 0, 0);
            this.chDirection.PaddingText = new System.Windows.Forms.Padding(0, 0, 15, 0);
            this.chDirection.Radius = 5;
            this.chDirection.Shape = BaseControls.GreenShape.Polygon;
            this.chDirection.Side = 8;
            this.chDirection.Size = new System.Drawing.Size(72, 19);
            this.chDirection.Style = Green.GreenCheckBox.MyEnum2.Defulat;
            this.chDirection.TabIndex = 0;
            this.chDirection.Tag = "Active";
            this.chDirection.Text = "تفعيل";
            this.chDirection.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            this.chDirection.UnCheckedColor = System.Drawing.Color.White;
            // 
            // greenPanelHeader4
            // 
            this.greenPanelHeader4.ArrowColor = System.Drawing.Color.White;
            this.greenPanelHeader4.BackgroundColor = System.Drawing.Color.Transparent;
            this.greenPanelHeader4.BorderColor = System.Drawing.SystemColors.ControlText;
            this.greenPanelHeader4.BorderWidth = 1;
            this.greenPanelHeader4.Controls.Add(this.cbDocumentType);
            this.greenPanelHeader4.Controls.Add(this.chDocumentType);
            this.greenPanelHeader4.CurrentHeight = 98;
            this.greenPanelHeader4.Extendable = true;
            this.greenPanelHeader4.HeaderBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.greenPanelHeader4.HeaderForeColor = System.Drawing.Color.White;
            this.greenPanelHeader4.HeaderHeight = 45;
            this.greenPanelHeader4.IsOpen = false;
            this.greenPanelHeader4.Location = new System.Drawing.Point(32, 285);
            this.greenPanelHeader4.Name = "greenPanelHeader4";
            this.greenPanelHeader4.PaddingText = new System.Windows.Forms.Padding(0);
            this.greenPanelHeader4.Radius = 10;
            this.greenPanelHeader4.Shape = BaseContaner.GreenShape.Rectangl;
            this.greenPanelHeader4.Side = 8;
            this.greenPanelHeader4.Size = new System.Drawing.Size(232, 45);
            this.greenPanelHeader4.StoredHeight = 105;
            this.greenPanelHeader4.TabIndex = 511;
            this.greenPanelHeader4.Text = "نوع الفاتورة";
            this.greenPanelHeader4.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cbDocumentType
            // 
            this.cbDocumentType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbDocumentType.FormattingEnabled = true;
            this.cbDocumentType.Location = new System.Drawing.Point(26, 60);
            this.cbDocumentType.Margin = new System.Windows.Forms.Padding(2);
            this.cbDocumentType.Name = "cbDocumentType";
            this.cbDocumentType.Size = new System.Drawing.Size(180, 32);
            this.cbDocumentType.TabIndex = 1;
            // 
            // chDocumentType
            // 
            this.chDocumentType.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.chDocumentType.BackgroundColor = System.Drawing.Color.White;
            this.chDocumentType.BorderColor = System.Drawing.Color.White;
            this.chDocumentType.BorderWidth = 2;
            this.chDocumentType.CharSet = "f007";
            this.chDocumentType.Checked = false;
            this.chDocumentType.CheckedColor = System.Drawing.Color.White;
            this.chDocumentType.ForeColor = System.Drawing.Color.White;
            this.chDocumentType.IconAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.chDocumentType.IconColor = System.Drawing.SystemColors.ControlText;
            this.chDocumentType.IconSize = 15F;
            this.chDocumentType.IconStyle = FontAwesomeStyle.Solid;
            this.chDocumentType.Location = new System.Drawing.Point(152, 8);
            this.chDocumentType.Name = "chDocumentType";
            this.chDocumentType.PaddingIcon = new System.Windows.Forms.Padding(0, 3, 0, 0);
            this.chDocumentType.PaddingText = new System.Windows.Forms.Padding(0, 0, 15, 0);
            this.chDocumentType.Radius = 5;
            this.chDocumentType.Shape = BaseControls.GreenShape.Polygon;
            this.chDocumentType.Side = 8;
            this.chDocumentType.Size = new System.Drawing.Size(72, 19);
            this.chDocumentType.Style = Green.GreenCheckBox.MyEnum2.Defulat;
            this.chDocumentType.TabIndex = 0;
            this.chDocumentType.Tag = "Active";
            this.chDocumentType.Text = "تفعيل";
            this.chDocumentType.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            this.chDocumentType.UnCheckedColor = System.Drawing.Color.White;
            // 
            // pFileFormat
            // 
            this.pFileFormat.ArrowColor = System.Drawing.Color.White;
            this.pFileFormat.BackgroundColor = System.Drawing.Color.Transparent;
            this.pFileFormat.BorderColor = System.Drawing.SystemColors.ControlText;
            this.pFileFormat.BorderWidth = 1;
            this.pFileFormat.Controls.Add(this.cbReceverType);
            this.pFileFormat.Controls.Add(this.txtRecevierId);
            this.pFileFormat.Controls.Add(this.cbRecevier);
            this.pFileFormat.CurrentHeight = 106;
            this.pFileFormat.Extendable = true;
            this.pFileFormat.HeaderBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.pFileFormat.HeaderForeColor = System.Drawing.Color.White;
            this.pFileFormat.HeaderHeight = 45;
            this.pFileFormat.IsOpen = false;
            this.pFileFormat.Location = new System.Drawing.Point(32, 336);
            this.pFileFormat.Name = "pFileFormat";
            this.pFileFormat.PaddingText = new System.Windows.Forms.Padding(0);
            this.pFileFormat.Radius = 10;
            this.pFileFormat.Shape = BaseContaner.GreenShape.Rectangl;
            this.pFileFormat.Side = 8;
            this.pFileFormat.Size = new System.Drawing.Size(232, 45);
            this.pFileFormat.StoredHeight = 151;
            this.pFileFormat.TabIndex = 505;
            this.pFileFormat.Text = "العميل";
            this.pFileFormat.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cbReceverType
            // 
            this.cbReceverType.FormattingEnabled = true;
            this.cbReceverType.Location = new System.Drawing.Point(11, 102);
            this.cbReceverType.Margin = new System.Windows.Forms.Padding(2);
            this.cbReceverType.Name = "cbReceverType";
            this.cbReceverType.Size = new System.Drawing.Size(212, 32);
            this.cbReceverType.TabIndex = 3;
            // 
            // txtRecevierId
            // 
            this.txtRecevierId.BackgroundColor = System.Drawing.Color.Empty;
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
            this.txtRecevierId.Location = new System.Drawing.Point(11, 58);
            this.txtRecevierId.Multiline = false;
            this.txtRecevierId.Name = "txtRecevierId";
            this.txtRecevierId.PaddingIcon = new System.Windows.Forms.Padding(10, 2, 13, 0);
            this.txtRecevierId.PaddingText = new System.Windows.Forms.Padding(5, 3, 20, 3);
            this.txtRecevierId.Radius = 10;
            this.txtRecevierId.ReadOnly = false;
            this.txtRecevierId.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtRecevierId.Shape = BaseControls.GreenShape.Rectangl;
            this.txtRecevierId.Side = 8;
            this.txtRecevierId.Size = new System.Drawing.Size(211, 35);
            this.txtRecevierId.TabIndex = 2;
            this.txtRecevierId.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtRecevierId.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.txtRecevierId.TextStyle = TextStyle.Normal;
            this.txtRecevierId.UseSystemPasswordChar = false;
            this.txtRecevierId.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(166)))), ((int)(((byte)(166)))));
            this.txtRecevierId.WaterMarkText = "الرقم الضريبي للعميل";
            // 
            // cbRecevier
            // 
            this.cbRecevier.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cbRecevier.BackgroundColor = System.Drawing.Color.White;
            this.cbRecevier.BorderColor = System.Drawing.Color.White;
            this.cbRecevier.BorderWidth = 2;
            this.cbRecevier.CharSet = "f007";
            this.cbRecevier.Checked = false;
            this.cbRecevier.CheckedColor = System.Drawing.Color.White;
            this.cbRecevier.ForeColor = System.Drawing.Color.White;
            this.cbRecevier.IconAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.cbRecevier.IconColor = System.Drawing.SystemColors.ControlText;
            this.cbRecevier.IconSize = 15F;
            this.cbRecevier.IconStyle = FontAwesomeStyle.Solid;
            this.cbRecevier.Location = new System.Drawing.Point(152, 9);
            this.cbRecevier.Name = "cbRecevier";
            this.cbRecevier.PaddingIcon = new System.Windows.Forms.Padding(0, 3, 0, 0);
            this.cbRecevier.PaddingText = new System.Windows.Forms.Padding(0, 0, 15, 0);
            this.cbRecevier.Radius = 5;
            this.cbRecevier.Shape = BaseControls.GreenShape.Polygon;
            this.cbRecevier.Side = 8;
            this.cbRecevier.Size = new System.Drawing.Size(72, 19);
            this.cbRecevier.Style = Green.GreenCheckBox.MyEnum2.Defulat;
            this.cbRecevier.TabIndex = 0;
            this.cbRecevier.Tag = "Active";
            this.cbRecevier.Text = "تفعيل";
            this.cbRecevier.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            this.cbRecevier.UnCheckedColor = System.Drawing.Color.White;
            // 
            // greenPanelHeader5
            // 
            this.greenPanelHeader5.ArrowColor = System.Drawing.Color.White;
            this.greenPanelHeader5.BackgroundColor = System.Drawing.Color.Transparent;
            this.greenPanelHeader5.BorderColor = System.Drawing.SystemColors.ControlText;
            this.greenPanelHeader5.BorderWidth = 1;
            this.greenPanelHeader5.Controls.Add(this.cbIssuerType);
            this.greenPanelHeader5.Controls.Add(this.txtIssuerId);
            this.greenPanelHeader5.Controls.Add(this.chSupplier);
            this.greenPanelHeader5.CurrentHeight = 106;
            this.greenPanelHeader5.Extendable = true;
            this.greenPanelHeader5.HeaderBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.greenPanelHeader5.HeaderForeColor = System.Drawing.Color.White;
            this.greenPanelHeader5.HeaderHeight = 45;
            this.greenPanelHeader5.IsOpen = false;
            this.greenPanelHeader5.Location = new System.Drawing.Point(32, 387);
            this.greenPanelHeader5.Name = "greenPanelHeader5";
            this.greenPanelHeader5.PaddingText = new System.Windows.Forms.Padding(0);
            this.greenPanelHeader5.Radius = 10;
            this.greenPanelHeader5.Shape = BaseContaner.GreenShape.Rectangl;
            this.greenPanelHeader5.Side = 8;
            this.greenPanelHeader5.Size = new System.Drawing.Size(232, 45);
            this.greenPanelHeader5.StoredHeight = 143;
            this.greenPanelHeader5.TabIndex = 506;
            this.greenPanelHeader5.Text = "المورد";
            this.greenPanelHeader5.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtIssuerId
            // 
            this.txtIssuerId.BackgroundColor = System.Drawing.Color.Empty;
            this.txtIssuerId.BackgroundColorIsActive = System.Drawing.Color.Empty;
            this.txtIssuerId.BorderColor = System.Drawing.Color.Gainsboro;
            this.txtIssuerId.BorderIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(80)))), ((int)(((byte)(111)))));
            this.txtIssuerId.BorderWidth = 2;
            this.txtIssuerId.CharSet = "f007";
            this.txtIssuerId.IconAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.txtIssuerId.IconColor = System.Drawing.Color.Gainsboro;
            this.txtIssuerId.IconColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(80)))), ((int)(((byte)(111)))));
            this.txtIssuerId.IconIsShow = false;
            this.txtIssuerId.IconSize = 12F;
            this.txtIssuerId.IconStyle = FontAwesomeStyle.Solid;
            this.txtIssuerId.isDigital = false;
            this.txtIssuerId.LineColor = System.Drawing.Color.Empty;
            this.txtIssuerId.LineColorIsActive = System.Drawing.Color.Empty;
            this.txtIssuerId.Lines = new string[0];
            this.txtIssuerId.Location = new System.Drawing.Point(11, 52);
            this.txtIssuerId.Multiline = false;
            this.txtIssuerId.Name = "txtIssuerId";
            this.txtIssuerId.PaddingIcon = new System.Windows.Forms.Padding(10, 2, 13, 0);
            this.txtIssuerId.PaddingText = new System.Windows.Forms.Padding(5, 3, 20, 3);
            this.txtIssuerId.Radius = 10;
            this.txtIssuerId.ReadOnly = false;
            this.txtIssuerId.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtIssuerId.Shape = BaseControls.GreenShape.Rectangl;
            this.txtIssuerId.Side = 8;
            this.txtIssuerId.Size = new System.Drawing.Size(211, 35);
            this.txtIssuerId.TabIndex = 2;
            this.txtIssuerId.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtIssuerId.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.txtIssuerId.TextStyle = TextStyle.Normal;
            this.txtIssuerId.UseSystemPasswordChar = false;
            this.txtIssuerId.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(166)))), ((int)(((byte)(166)))));
            this.txtIssuerId.WaterMarkText = "الرقم الضريبي للمورد";
            // 
            // chSupplier
            // 
            this.chSupplier.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.chSupplier.BackgroundColor = System.Drawing.Color.White;
            this.chSupplier.BorderColor = System.Drawing.Color.White;
            this.chSupplier.BorderWidth = 2;
            this.chSupplier.CharSet = "f007";
            this.chSupplier.Checked = false;
            this.chSupplier.CheckedColor = System.Drawing.Color.White;
            this.chSupplier.ForeColor = System.Drawing.Color.White;
            this.chSupplier.IconAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.chSupplier.IconColor = System.Drawing.SystemColors.ControlText;
            this.chSupplier.IconSize = 15F;
            this.chSupplier.IconStyle = FontAwesomeStyle.Solid;
            this.chSupplier.Location = new System.Drawing.Point(152, 9);
            this.chSupplier.Name = "chSupplier";
            this.chSupplier.PaddingIcon = new System.Windows.Forms.Padding(0, 3, 0, 0);
            this.chSupplier.PaddingText = new System.Windows.Forms.Padding(0, 0, 15, 0);
            this.chSupplier.Radius = 5;
            this.chSupplier.Shape = BaseControls.GreenShape.Polygon;
            this.chSupplier.Side = 8;
            this.chSupplier.Size = new System.Drawing.Size(72, 19);
            this.chSupplier.Style = Green.GreenCheckBox.MyEnum2.Defulat;
            this.chSupplier.TabIndex = 0;
            this.chSupplier.Tag = "Active";
            this.chSupplier.Text = "تفعيل";
            this.chSupplier.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            this.chSupplier.UnCheckedColor = System.Drawing.Color.White;
            // 
            // panel2
            // 
            this.panel2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel2.Controls.Add(this.splitContainer1);
            this.panel2.Location = new System.Drawing.Point(11, 39);
            this.panel2.Margin = new System.Windows.Forms.Padding(2);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1166, 533);
            this.panel2.TabIndex = 509;
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitContainer1.IsSplitterFixed = true;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Margin = new System.Windows.Forms.Padding(2);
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
            this.splitContainer1.Size = new System.Drawing.Size(1166, 533);
            this.splitContainer1.SplitterDistance = 287;
            this.splitContainer1.SplitterWidth = 3;
            this.splitContainer1.TabIndex = 509;
            // 
            // statusStrip1
            // 
            this.statusStrip1.Font = new System.Drawing.Font("Cairo", 10F, System.Drawing.FontStyle.Bold);
            this.statusStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabel2,
            this.lblCount,
            this.btnAsyncLoaclDB,
            this.btnSavePdf,
            this.btnExportExcel,
            this.ProgressBar1,
            this.txtpg});
            this.statusStrip1.Location = new System.Drawing.Point(0, 574);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Padding = new System.Windows.Forms.Padding(11, 0, 1, 0);
            this.statusStrip1.Size = new System.Drawing.Size(1188, 46);
            this.statusStrip1.TabIndex = 510;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // toolStripStatusLabel2
            // 
            this.toolStripStatusLabel2.Font = new System.Drawing.Font("Cairo", 10F, System.Drawing.FontStyle.Bold);
            this.toolStripStatusLabel2.Name = "toolStripStatusLabel2";
            this.toolStripStatusLabel2.Size = new System.Drawing.Size(93, 41);
            this.toolStripStatusLabel2.Text = "عدد الفواتير :";
            // 
            // lblCount
            // 
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(32, 41);
            this.lblCount.Text = "0.0";
            // 
            // btnAsyncLoaclDB
            // 
            this.btnAsyncLoaclDB.BackColor = System.Drawing.Color.Transparent;
            this.btnAsyncLoaclDB.BackgorundColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnAsyncLoaclDB.BackgroundColor = System.Drawing.Color.White;
            this.btnAsyncLoaclDB.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnAsyncLoaclDB.BorderColorIsActive = System.Drawing.Color.Transparent;
            this.btnAsyncLoaclDB.BorderWidth = 2;
            this.btnAsyncLoaclDB.CharSet = "f2f1";
            this.btnAsyncLoaclDB.Font = new System.Drawing.Font("Cairo", 10F, System.Drawing.FontStyle.Bold);
            this.btnAsyncLoaclDB.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnAsyncLoaclDB.IconAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAsyncLoaclDB.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnAsyncLoaclDB.IconColorIsActive = System.Drawing.Color.White;
            this.btnAsyncLoaclDB.IconIsShow = true;
            this.btnAsyncLoaclDB.IconSize = 12F;
            this.btnAsyncLoaclDB.IconStyle = FontAwesomeStyle.Solid;
            this.btnAsyncLoaclDB.Name = "btnAsyncLoaclDB";
            this.btnAsyncLoaclDB.Padding = new System.Windows.Forms.Padding(4, 2, 2, 2);
            this.btnAsyncLoaclDB.PaddingIcon = new System.Windows.Forms.Padding(10, 2, 0, 0);
            this.btnAsyncLoaclDB.PaddingText = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this.btnAsyncLoaclDB.Radius = 10;
            this.btnAsyncLoaclDB.Shape = BaseControls.GreenShape.RoundedRectangl;
            this.btnAsyncLoaclDB.Side = 8;
            this.btnAsyncLoaclDB.Size = new System.Drawing.Size(256, 44);
            this.btnAsyncLoaclDB.Text = "تزامن مع قاعدة البيانات الداخلية";
            this.btnAsyncLoaclDB.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            this.btnAsyncLoaclDB.TextColorIsActive = System.Drawing.Color.White;
            this.btnAsyncLoaclDB.Click += new System.EventHandler(this.btnAsyncLoaclDB_Click);
            // 
            // btnSavePdf
            // 
            this.btnSavePdf.BackColor = System.Drawing.Color.Transparent;
            this.btnSavePdf.BackgorundColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnSavePdf.BackgroundColor = System.Drawing.Color.White;
            this.btnSavePdf.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnSavePdf.BorderColorIsActive = System.Drawing.Color.Transparent;
            this.btnSavePdf.BorderWidth = 2;
            this.btnSavePdf.CharSet = "f1c1";
            this.btnSavePdf.Font = new System.Drawing.Font("Cairo", 10F, System.Drawing.FontStyle.Bold);
            this.btnSavePdf.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnSavePdf.IconAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSavePdf.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnSavePdf.IconColorIsActive = System.Drawing.Color.White;
            this.btnSavePdf.IconIsShow = true;
            this.btnSavePdf.IconSize = 12F;
            this.btnSavePdf.IconStyle = FontAwesomeStyle.Solid;
            this.btnSavePdf.Name = "btnSavePdf";
            this.btnSavePdf.Padding = new System.Windows.Forms.Padding(4, 2, 2, 2);
            this.btnSavePdf.PaddingIcon = new System.Windows.Forms.Padding(10, 2, 0, 0);
            this.btnSavePdf.PaddingText = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this.btnSavePdf.Radius = 10;
            this.btnSavePdf.Shape = BaseControls.GreenShape.RoundedRectangl;
            this.btnSavePdf.Side = 8;
            this.btnSavePdf.Size = new System.Drawing.Size(186, 44);
            this.btnSavePdf.Text = "PDF حفظ كل الفواتير ";
            this.btnSavePdf.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            this.btnSavePdf.TextColorIsActive = System.Drawing.Color.White;
            this.btnSavePdf.Click += new System.EventHandler(this.btnSavePdf_Click);
            // 
            // btnExportExcel
            // 
            this.btnExportExcel.BackColor = System.Drawing.Color.Transparent;
            this.btnExportExcel.BackgorundColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnExportExcel.BackgroundColor = System.Drawing.Color.White;
            this.btnExportExcel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnExportExcel.BorderColorIsActive = System.Drawing.Color.Transparent;
            this.btnExportExcel.BorderWidth = 2;
            this.btnExportExcel.CharSet = "f65b";
            this.btnExportExcel.Font = new System.Drawing.Font("Cairo", 10F, System.Drawing.FontStyle.Bold);
            this.btnExportExcel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnExportExcel.IconAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnExportExcel.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnExportExcel.IconColorIsActive = System.Drawing.Color.White;
            this.btnExportExcel.IconIsShow = true;
            this.btnExportExcel.IconSize = 12F;
            this.btnExportExcel.IconStyle = FontAwesomeStyle.Solid;
            this.btnExportExcel.Name = "btnSavePdf";
            this.btnExportExcel.Padding = new System.Windows.Forms.Padding(4, 2, 2, 2);
            this.btnExportExcel.PaddingIcon = new System.Windows.Forms.Padding(10, 2, 0, 0);
            this.btnExportExcel.PaddingText = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this.btnExportExcel.Radius = 10;
            this.btnExportExcel.Shape = BaseControls.GreenShape.RoundedRectangl;
            this.btnExportExcel.Side = 8;
            this.btnExportExcel.Size = new System.Drawing.Size(192, 44);
            this.btnExportExcel.Text = "Excel حفظ كل الفواتير ";
            this.btnExportExcel.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            this.btnExportExcel.TextColorIsActive = System.Drawing.Color.White;
            this.btnExportExcel.Click += new System.EventHandler(this.btnExportExcel_Click);
            // 
            // ProgressBar1
            // 
            this.ProgressBar1.MarqueeAnimationSpeed = 0;
            this.ProgressBar1.Name = "ProgressBar1";
            this.ProgressBar1.Size = new System.Drawing.Size(320, 40);
            // 
            // txtpg
            // 
            this.txtpg.Name = "txtpg";
            this.txtpg.Size = new System.Drawing.Size(0, 41);
            // 
            // frmSearchDocuments
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 24F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1188, 620);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.panel2);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "frmSearchDocuments";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.Text = "البحث عن الفواتير";
            this.Load += new System.EventHandler(this.frmGetRecentDocuments_Load);
            this.Controls.SetChildIndex(this.panel2, 0);
            this.Controls.SetChildIndex(this.statusStrip1, 0);
            this.greenPanelHeader2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.contextMenuStrip1.ResumeLayout(false);
            this.greenPanelHeader1.ResumeLayout(false);
            this.flowLayoutPanel1.ResumeLayout(false);
            this.pDocumentTypeNames.ResumeLayout(false);
            this.greenPanelHeader3.ResumeLayout(false);
            this.greenPanelHeader4.ResumeLayout(false);
            this.pFileFormat.ResumeLayout(false);
            this.greenPanelHeader5.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Green.GreenPanelHeader greenPanelHeader2;
        public Green.GreenButton btnSearch;
        private System.Windows.Forms.DataGridView dataGridView1;
        private Green.GreenPanelHeader greenPanelHeader1;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.MonthCalendar monthCalendar2;
        private Green.GreenPanelHeader pFileFormat;
        private Green.GreenTextBox txtRecevierId;
        private Green.GreenCheckBox cbRecevier;
        private Green.GreenPanelHeader pDocumentTypeNames;
        private Green.GreenCheckBox chStatus;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.ComboBox cbStatus;
        private Green.GreenPanelHeader greenPanelHeader3;
        private System.Windows.Forms.ComboBox cbInvoiceType;
        private Green.GreenCheckBox chDirection;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private Green.GreenPanelHeader greenPanelHeader5;
        private Green.GreenTextBox txtIssuerId;
        private Green.GreenCheckBox chSupplier;
        private ToolStripGreenButton btnSavePdf;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem btnOpen;
        private System.Windows.Forms.ToolStripMenuItem btnCheck;
        private System.Windows.Forms.ToolStripMenuItem btnCanceled;
        private System.Windows.Forms.ToolStripMenuItem btnReject;
        private System.Windows.Forms.ToolStripMenuItem btnSavePdfAr;
        private System.Windows.Forms.ToolStripMenuItem btnSavePdfEn;
        private System.Windows.Forms.ToolStripMenuItem btnUpdateStatus;
        private System.Windows.Forms.ToolStripMenuItem btnDeclineCancel;
        private System.Windows.Forms.ToolStripMenuItem btnDeclineRejection;
        private System.Windows.Forms.ComboBox cbIssuerType;
        private System.Windows.Forms.ComboBox cbReceverType;
        private Green.GreenPanelHeader greenPanelHeader4;
        private System.Windows.Forms.ComboBox cbDocumentType;
        private Green.GreenCheckBox chDocumentType;
        private ToolStripGreenButton btnExportExcel;
        private System.Windows.Forms.ToolStripProgressBar ProgressBar1;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel2;
        private System.Windows.Forms.ToolStripStatusLabel lblCount;
        private System.Windows.Forms.ToolStripStatusLabel txtpg;
        private ToolStripGreenButton btnAsyncLoaclDB;
    }
}