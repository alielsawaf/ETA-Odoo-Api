
namespace EInvoice.Forms.ShowInvoice
{
    partial class frmGetRecentDocuments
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
            this.btnCanceled = new System.Windows.Forms.ToolStripMenuItem();
            this.btnReject = new System.Windows.Forms.ToolStripMenuItem();
            this.btnSavePdfAr = new System.Windows.Forms.ToolStripMenuItem();
            this.btnSavePdfEn = new System.Windows.Forms.ToolStripMenuItem();
            this.btnUpdateStatus = new System.Windows.Forms.ToolStripMenuItem();
            this.btnDeclineCancel = new System.Windows.Forms.ToolStripMenuItem();
            this.btnDeclineRejection = new System.Windows.Forms.ToolStripMenuItem();
            this.txtCount = new System.Windows.Forms.NumericUpDown();
            this.greenButton1 = new Green.GreenButton();
            this.greenPanelHeader1 = new Green.GreenPanelHeader();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.pDate = new Green.GreenPanelHeader();
            this.monthCalendar2 = new System.Windows.Forms.MonthCalendar();
            this.chDate = new Green.GreenCheckBox();
            this.pSize = new Green.GreenPanelHeader();
            this.txtSubmissionUUID = new Green.GreenTextBox();
            this.txtInternalID = new Green.GreenTextBox();
            this.txtUUId = new Green.GreenTextBox();
            this.chNumber = new Green.GreenCheckBox();
            this.pFileFormat = new Green.GreenPanelHeader();
            this.txtRecevierName = new Green.GreenTextBox();
            this.txtRecevierId = new Green.GreenTextBox();
            this.cbRecevier = new Green.GreenCheckBox();
            this.pDocumentTypeNames = new Green.GreenPanelHeader();
            this.cbCancel = new System.Windows.Forms.ComboBox();
            this.cbStatus = new System.Windows.Forms.ComboBox();
            this.chStatus = new Green.GreenCheckBox();
            this.greenPanelHeader3 = new Green.GreenPanelHeader();
            this.cbInvoiceType = new System.Windows.Forms.ComboBox();
            this.chInvoiceType = new Green.GreenCheckBox();
            this.greenPanelHeader4 = new Green.GreenPanelHeader();
            this.cbBills = new System.Windows.Forms.ComboBox();
            this.chBills = new Green.GreenCheckBox();
            this.greenPanelHeader5 = new Green.GreenPanelHeader();
            this.txtIssuerName = new Green.GreenTextBox();
            this.txtIssuerId = new Green.GreenTextBox();
            this.chSupplier = new Green.GreenCheckBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.txtTotalCount = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel2 = new System.Windows.Forms.ToolStripStatusLabel();
            this.txtTotalPages = new System.Windows.Forms.ToolStripStatusLabel();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.btnAsyncLoaclDB = new ToolStripGreenButton();
            this.btnSavePdf = new ToolStripGreenButton();
            this.greenPanelHeader2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.contextMenuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtCount)).BeginInit();
            this.greenPanelHeader1.SuspendLayout();
            this.flowLayoutPanel1.SuspendLayout();
            this.pDate.SuspendLayout();
            this.pSize.SuspendLayout();
            this.pFileFormat.SuspendLayout();
            this.pDocumentTypeNames.SuspendLayout();
            this.greenPanelHeader3.SuspendLayout();
            this.greenPanelHeader4.SuspendLayout();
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
            this.greenPanelHeader2.Controls.Add(this.label2);
            this.greenPanelHeader2.Controls.Add(this.dataGridView1);
            this.greenPanelHeader2.Controls.Add(this.txtCount);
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
            this.greenPanelHeader2.Size = new System.Drawing.Size(786, 635);
            this.greenPanelHeader2.StoredHeight = 635;
            this.greenPanelHeader2.TabIndex = 507;
            this.greenPanelHeader2.Text = "البيانات";
            this.greenPanelHeader2.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(104, 12);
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
            this.dataGridView1.Location = new System.Drawing.Point(6, 48);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(6, 12, 6, 12);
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
            this.dataGridView1.Size = new System.Drawing.Size(774, 586);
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
            // txtCount
            // 
            this.txtCount.Location = new System.Drawing.Point(6, 7);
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
            this.txtCount.TabIndex = 510;
            this.txtCount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtCount.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.txtCount.ValueChanged += new System.EventHandler(this.txtCount_ValueChanged);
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
            this.greenButton1.Location = new System.Drawing.Point(3, 6);
            this.greenButton1.Name = "greenButton1";
            this.greenButton1.PaddingIcon = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.greenButton1.PaddingText = new System.Windows.Forms.Padding(0);
            this.greenButton1.Radius = 10;
            this.greenButton1.Shape = BaseControls.GreenShape.RoundedRectangl;
            this.greenButton1.Side = 8;
            this.greenButton1.Size = new System.Drawing.Size(40, 33);
            this.greenButton1.TabIndex = 509;
            this.greenButton1.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.greenButton1.TextColorIsActive = System.Drawing.Color.Transparent;
            this.greenButton1.Click += new System.EventHandler(this.greenButton1_Click);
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
            this.greenPanelHeader1.HeaderHeight = 45;
            this.greenPanelHeader1.IsOpen = true;
            this.greenPanelHeader1.Location = new System.Drawing.Point(0, 0);
            this.greenPanelHeader1.Name = "greenPanelHeader1";
            this.greenPanelHeader1.PaddingText = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.greenPanelHeader1.Radius = 10;
            this.greenPanelHeader1.Shape = BaseContaner.GreenShape.Rectangl;
            this.greenPanelHeader1.Side = 8;
            this.greenPanelHeader1.Size = new System.Drawing.Size(342, 635);
            this.greenPanelHeader1.StoredHeight = 635;
            this.greenPanelHeader1.TabIndex = 508;
            this.greenPanelHeader1.Text = "التصفية";
            this.greenPanelHeader1.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.AutoScroll = true;
            this.flowLayoutPanel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.flowLayoutPanel1.Controls.Add(this.pDate);
            this.flowLayoutPanel1.Controls.Add(this.pSize);
            this.flowLayoutPanel1.Controls.Add(this.pFileFormat);
            this.flowLayoutPanel1.Controls.Add(this.pDocumentTypeNames);
            this.flowLayoutPanel1.Controls.Add(this.greenPanelHeader3);
            this.flowLayoutPanel1.Controls.Add(this.greenPanelHeader4);
            this.flowLayoutPanel1.Controls.Add(this.greenPanelHeader5);
            this.flowLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowLayoutPanel1.Location = new System.Drawing.Point(1, 45);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Padding = new System.Windows.Forms.Padding(10);
            this.flowLayoutPanel1.Size = new System.Drawing.Size(340, 589);
            this.flowLayoutPanel1.TabIndex = 509;
            // 
            // pDate
            // 
            this.pDate.ArrowColor = System.Drawing.Color.White;
            this.pDate.BackgroundColor = System.Drawing.Color.Transparent;
            this.pDate.BorderColor = System.Drawing.SystemColors.ControlText;
            this.pDate.BorderWidth = 1;
            this.pDate.Controls.Add(this.monthCalendar2);
            this.pDate.Controls.Add(this.chDate);
            this.pDate.CurrentHeight = 222;
            this.pDate.Extendable = true;
            this.pDate.HeaderBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.pDate.HeaderForeColor = System.Drawing.Color.White;
            this.pDate.HeaderHeight = 45;
            this.pDate.IsOpen = false;
            this.pDate.Location = new System.Drawing.Point(17, 13);
            this.pDate.Name = "pDate";
            this.pDate.PaddingText = new System.Windows.Forms.Padding(0);
            this.pDate.Radius = 10;
            this.pDate.Shape = BaseContaner.GreenShape.Rectangl;
            this.pDate.Side = 8;
            this.pDate.Size = new System.Drawing.Size(298, 45);
            this.pDate.StoredHeight = 230;
            this.pDate.TabIndex = 502;
            this.pDate.Text = "الفترة";
            this.pDate.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // monthCalendar2
            // 
            this.monthCalendar2.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.monthCalendar2.Location = new System.Drawing.Point(36, 54);
            this.monthCalendar2.MaxSelectionCount = 80000;
            this.monthCalendar2.Name = "monthCalendar2";
            this.monthCalendar2.TabIndex = 1;
            // 
            // chDate
            // 
            this.chDate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.chDate.BackgroundColor = System.Drawing.Color.White;
            this.chDate.BorderColor = System.Drawing.Color.White;
            this.chDate.BorderWidth = 2;
            this.chDate.CharSet = "f007";
            this.chDate.Checked = false;
            this.chDate.CheckedColor = System.Drawing.Color.White;
            this.chDate.ForeColor = System.Drawing.Color.White;
            this.chDate.IconAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.chDate.IconColor = System.Drawing.SystemColors.ControlText;
            this.chDate.IconSize = 15F;
            this.chDate.IconStyle = FontAwesomeStyle.Solid;
            this.chDate.Location = new System.Drawing.Point(207, 11);
            this.chDate.Name = "chDate";
            this.chDate.PaddingIcon = new System.Windows.Forms.Padding(0, 3, 0, 0);
            this.chDate.PaddingText = new System.Windows.Forms.Padding(0, 0, 15, 0);
            this.chDate.Radius = 8;
            this.chDate.Shape = BaseControls.GreenShape.Polygon;
            this.chDate.Side = 8;
            this.chDate.Size = new System.Drawing.Size(81, 25);
            this.chDate.Style = Green.GreenCheckBox.MyEnum2.Defulat;
            this.chDate.TabIndex = 0;
            this.chDate.Tag = "Active";
            this.chDate.Text = "تفعيل";
            this.chDate.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            this.chDate.UnCheckedColor = System.Drawing.Color.White;
            // 
            // pSize
            // 
            this.pSize.ArrowColor = System.Drawing.Color.White;
            this.pSize.BackgroundColor = System.Drawing.Color.Transparent;
            this.pSize.BorderColor = System.Drawing.SystemColors.ControlText;
            this.pSize.BorderWidth = 1;
            this.pSize.Controls.Add(this.txtSubmissionUUID);
            this.pSize.Controls.Add(this.txtInternalID);
            this.pSize.Controls.Add(this.txtUUId);
            this.pSize.Controls.Add(this.chNumber);
            this.pSize.CurrentHeight = 106;
            this.pSize.Extendable = true;
            this.pSize.HeaderBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.pSize.HeaderForeColor = System.Drawing.Color.White;
            this.pSize.HeaderHeight = 45;
            this.pSize.IsOpen = false;
            this.pSize.Location = new System.Drawing.Point(17, 64);
            this.pSize.Name = "pSize";
            this.pSize.PaddingText = new System.Windows.Forms.Padding(0);
            this.pSize.Radius = 10;
            this.pSize.Shape = BaseContaner.GreenShape.Rectangl;
            this.pSize.Side = 8;
            this.pSize.Size = new System.Drawing.Size(298, 45);
            this.pSize.StoredHeight = 217;
            this.pSize.TabIndex = 509;
            this.pSize.Text = "رقم الفاتورة";
            this.pSize.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtSubmissionUUID
            // 
            this.txtSubmissionUUID.BackgroundColor = System.Drawing.Color.Empty;
            this.txtSubmissionUUID.BackgroundColorIsActive = System.Drawing.Color.Empty;
            this.txtSubmissionUUID.BorderColor = System.Drawing.Color.Gainsboro;
            this.txtSubmissionUUID.BorderIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(80)))), ((int)(((byte)(111)))));
            this.txtSubmissionUUID.BorderWidth = 2;
            this.txtSubmissionUUID.CharSet = "f007";
            this.txtSubmissionUUID.IconAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.txtSubmissionUUID.IconColor = System.Drawing.Color.Gainsboro;
            this.txtSubmissionUUID.IconColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(80)))), ((int)(((byte)(111)))));
            this.txtSubmissionUUID.IconIsShow = false;
            this.txtSubmissionUUID.IconSize = 12F;
            this.txtSubmissionUUID.IconStyle = FontAwesomeStyle.Solid;
            this.txtSubmissionUUID.isDigital = false;
            this.txtSubmissionUUID.LineColor = System.Drawing.Color.Empty;
            this.txtSubmissionUUID.LineColorIsActive = System.Drawing.Color.Empty;
            this.txtSubmissionUUID.Lines = new string[0];
            this.txtSubmissionUUID.Location = new System.Drawing.Point(14, 160);
            this.txtSubmissionUUID.Multiline = false;
            this.txtSubmissionUUID.Name = "txtSubmissionUUID";
            this.txtSubmissionUUID.PaddingIcon = new System.Windows.Forms.Padding(10, 2, 13, 0);
            this.txtSubmissionUUID.PaddingText = new System.Windows.Forms.Padding(5, 10, 20, 10);
            this.txtSubmissionUUID.Radius = 10;
            this.txtSubmissionUUID.ReadOnly = false;
            this.txtSubmissionUUID.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtSubmissionUUID.Shape = BaseControls.GreenShape.Rectangl;
            this.txtSubmissionUUID.Side = 8;
            this.txtSubmissionUUID.Size = new System.Drawing.Size(271, 49);
            this.txtSubmissionUUID.TabIndex = 2;
            this.txtSubmissionUUID.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtSubmissionUUID.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.txtSubmissionUUID.TextStyle = TextStyle.Normal;
            this.txtSubmissionUUID.UseSystemPasswordChar = false;
            this.txtSubmissionUUID.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(166)))), ((int)(((byte)(166)))));
            this.txtSubmissionUUID.WaterMarkText = "SubmissionUUID";
            // 
            // txtInternalID
            // 
            this.txtInternalID.BackgroundColor = System.Drawing.Color.Empty;
            this.txtInternalID.BackgroundColorIsActive = System.Drawing.Color.Empty;
            this.txtInternalID.BorderColor = System.Drawing.Color.Gainsboro;
            this.txtInternalID.BorderIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(80)))), ((int)(((byte)(111)))));
            this.txtInternalID.BorderWidth = 2;
            this.txtInternalID.CharSet = "f007";
            this.txtInternalID.IconAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.txtInternalID.IconColor = System.Drawing.Color.Gainsboro;
            this.txtInternalID.IconColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(80)))), ((int)(((byte)(111)))));
            this.txtInternalID.IconIsShow = false;
            this.txtInternalID.IconSize = 12F;
            this.txtInternalID.IconStyle = FontAwesomeStyle.Solid;
            this.txtInternalID.isDigital = false;
            this.txtInternalID.LineColor = System.Drawing.Color.Empty;
            this.txtInternalID.LineColorIsActive = System.Drawing.Color.Empty;
            this.txtInternalID.Lines = new string[0];
            this.txtInternalID.Location = new System.Drawing.Point(14, 105);
            this.txtInternalID.Multiline = false;
            this.txtInternalID.Name = "txtInternalID";
            this.txtInternalID.PaddingIcon = new System.Windows.Forms.Padding(10, 2, 13, 0);
            this.txtInternalID.PaddingText = new System.Windows.Forms.Padding(5, 10, 20, 10);
            this.txtInternalID.Radius = 10;
            this.txtInternalID.ReadOnly = false;
            this.txtInternalID.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtInternalID.Shape = BaseControls.GreenShape.Rectangl;
            this.txtInternalID.Side = 8;
            this.txtInternalID.Size = new System.Drawing.Size(271, 49);
            this.txtInternalID.TabIndex = 2;
            this.txtInternalID.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtInternalID.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.txtInternalID.TextStyle = TextStyle.Normal;
            this.txtInternalID.UseSystemPasswordChar = false;
            this.txtInternalID.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(166)))), ((int)(((byte)(166)))));
            this.txtInternalID.WaterMarkText = "InternalID";
            // 
            // txtUUId
            // 
            this.txtUUId.BackgroundColor = System.Drawing.Color.Empty;
            this.txtUUId.BackgroundColorIsActive = System.Drawing.Color.Empty;
            this.txtUUId.BorderColor = System.Drawing.Color.Gainsboro;
            this.txtUUId.BorderIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(80)))), ((int)(((byte)(111)))));
            this.txtUUId.BorderWidth = 2;
            this.txtUUId.CharSet = "f007";
            this.txtUUId.IconAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.txtUUId.IconColor = System.Drawing.Color.Gainsboro;
            this.txtUUId.IconColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(80)))), ((int)(((byte)(111)))));
            this.txtUUId.IconIsShow = false;
            this.txtUUId.IconSize = 12F;
            this.txtUUId.IconStyle = FontAwesomeStyle.Solid;
            this.txtUUId.isDigital = false;
            this.txtUUId.LineColor = System.Drawing.Color.Empty;
            this.txtUUId.LineColorIsActive = System.Drawing.Color.Empty;
            this.txtUUId.Lines = new string[0];
            this.txtUUId.Location = new System.Drawing.Point(14, 50);
            this.txtUUId.Multiline = false;
            this.txtUUId.Name = "txtUUId";
            this.txtUUId.PaddingIcon = new System.Windows.Forms.Padding(10, 2, 13, 0);
            this.txtUUId.PaddingText = new System.Windows.Forms.Padding(5, 10, 20, 10);
            this.txtUUId.Radius = 10;
            this.txtUUId.ReadOnly = false;
            this.txtUUId.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtUUId.Shape = BaseControls.GreenShape.Rectangl;
            this.txtUUId.Side = 8;
            this.txtUUId.Size = new System.Drawing.Size(271, 49);
            this.txtUUId.TabIndex = 1;
            this.txtUUId.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtUUId.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.txtUUId.TextStyle = TextStyle.Normal;
            this.txtUUId.UseSystemPasswordChar = false;
            this.txtUUId.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(166)))), ((int)(((byte)(166)))));
            this.txtUUId.WaterMarkText = "UUID";
            // 
            // chNumber
            // 
            this.chNumber.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.chNumber.BackgroundColor = System.Drawing.Color.White;
            this.chNumber.BorderColor = System.Drawing.Color.White;
            this.chNumber.BorderWidth = 2;
            this.chNumber.CharSet = "f007";
            this.chNumber.Checked = false;
            this.chNumber.CheckedColor = System.Drawing.Color.White;
            this.chNumber.ForeColor = System.Drawing.Color.White;
            this.chNumber.IconAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.chNumber.IconColor = System.Drawing.SystemColors.ControlText;
            this.chNumber.IconSize = 15F;
            this.chNumber.IconStyle = FontAwesomeStyle.Solid;
            this.chNumber.Location = new System.Drawing.Point(207, 11);
            this.chNumber.Name = "chNumber";
            this.chNumber.PaddingIcon = new System.Windows.Forms.Padding(0, 3, 0, 0);
            this.chNumber.PaddingText = new System.Windows.Forms.Padding(0, 0, 15, 0);
            this.chNumber.Radius = 8;
            this.chNumber.Shape = BaseControls.GreenShape.Polygon;
            this.chNumber.Side = 8;
            this.chNumber.Size = new System.Drawing.Size(81, 25);
            this.chNumber.Style = Green.GreenCheckBox.MyEnum2.Defulat;
            this.chNumber.TabIndex = 0;
            this.chNumber.Tag = "Active";
            this.chNumber.Text = "تفعيل";
            this.chNumber.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            this.chNumber.UnCheckedColor = System.Drawing.Color.White;
            // 
            // pFileFormat
            // 
            this.pFileFormat.ArrowColor = System.Drawing.Color.White;
            this.pFileFormat.BackgroundColor = System.Drawing.Color.Transparent;
            this.pFileFormat.BorderColor = System.Drawing.SystemColors.ControlText;
            this.pFileFormat.BorderWidth = 1;
            this.pFileFormat.Controls.Add(this.txtRecevierName);
            this.pFileFormat.Controls.Add(this.txtRecevierId);
            this.pFileFormat.Controls.Add(this.cbRecevier);
            this.pFileFormat.CurrentHeight = 106;
            this.pFileFormat.Extendable = true;
            this.pFileFormat.HeaderBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.pFileFormat.HeaderForeColor = System.Drawing.Color.White;
            this.pFileFormat.HeaderHeight = 45;
            this.pFileFormat.IsOpen = false;
            this.pFileFormat.Location = new System.Drawing.Point(17, 115);
            this.pFileFormat.Name = "pFileFormat";
            this.pFileFormat.PaddingText = new System.Windows.Forms.Padding(0);
            this.pFileFormat.Radius = 10;
            this.pFileFormat.Shape = BaseContaner.GreenShape.Rectangl;
            this.pFileFormat.Side = 8;
            this.pFileFormat.Size = new System.Drawing.Size(298, 45);
            this.pFileFormat.StoredHeight = 168;
            this.pFileFormat.TabIndex = 505;
            this.pFileFormat.Text = "العميل";
            this.pFileFormat.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtRecevierName
            // 
            this.txtRecevierName.BackgroundColor = System.Drawing.Color.Empty;
            this.txtRecevierName.BackgroundColorIsActive = System.Drawing.Color.Empty;
            this.txtRecevierName.BorderColor = System.Drawing.Color.Gainsboro;
            this.txtRecevierName.BorderIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(80)))), ((int)(((byte)(111)))));
            this.txtRecevierName.BorderWidth = 2;
            this.txtRecevierName.CharSet = "f007";
            this.txtRecevierName.IconAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.txtRecevierName.IconColor = System.Drawing.Color.Gainsboro;
            this.txtRecevierName.IconColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(80)))), ((int)(((byte)(111)))));
            this.txtRecevierName.IconIsShow = false;
            this.txtRecevierName.IconSize = 12F;
            this.txtRecevierName.IconStyle = FontAwesomeStyle.Solid;
            this.txtRecevierName.isDigital = false;
            this.txtRecevierName.LineColor = System.Drawing.Color.Empty;
            this.txtRecevierName.LineColorIsActive = System.Drawing.Color.Empty;
            this.txtRecevierName.Lines = new string[0];
            this.txtRecevierName.Location = new System.Drawing.Point(14, 107);
            this.txtRecevierName.Multiline = false;
            this.txtRecevierName.Name = "txtRecevierName";
            this.txtRecevierName.PaddingIcon = new System.Windows.Forms.Padding(10, 2, 13, 0);
            this.txtRecevierName.PaddingText = new System.Windows.Forms.Padding(5, 10, 20, 10);
            this.txtRecevierName.Radius = 10;
            this.txtRecevierName.ReadOnly = false;
            this.txtRecevierName.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtRecevierName.Shape = BaseControls.GreenShape.Rectangl;
            this.txtRecevierName.Side = 8;
            this.txtRecevierName.Size = new System.Drawing.Size(271, 49);
            this.txtRecevierName.TabIndex = 2;
            this.txtRecevierName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtRecevierName.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.txtRecevierName.TextStyle = TextStyle.Normal;
            this.txtRecevierName.UseSystemPasswordChar = false;
            this.txtRecevierName.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(166)))), ((int)(((byte)(166)))));
            this.txtRecevierName.WaterMarkText = "اسم العميل";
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
            this.txtRecevierId.Location = new System.Drawing.Point(14, 52);
            this.txtRecevierId.Multiline = false;
            this.txtRecevierId.Name = "txtRecevierId";
            this.txtRecevierId.PaddingIcon = new System.Windows.Forms.Padding(10, 2, 13, 0);
            this.txtRecevierId.PaddingText = new System.Windows.Forms.Padding(5, 10, 20, 10);
            this.txtRecevierId.Radius = 10;
            this.txtRecevierId.ReadOnly = false;
            this.txtRecevierId.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtRecevierId.Shape = BaseControls.GreenShape.Rectangl;
            this.txtRecevierId.Side = 8;
            this.txtRecevierId.Size = new System.Drawing.Size(271, 49);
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
            this.cbRecevier.Location = new System.Drawing.Point(207, 11);
            this.cbRecevier.Name = "cbRecevier";
            this.cbRecevier.PaddingIcon = new System.Windows.Forms.Padding(0, 3, 0, 0);
            this.cbRecevier.PaddingText = new System.Windows.Forms.Padding(0, 0, 15, 0);
            this.cbRecevier.Radius = 8;
            this.cbRecevier.Shape = BaseControls.GreenShape.Polygon;
            this.cbRecevier.Side = 8;
            this.cbRecevier.Size = new System.Drawing.Size(81, 25);
            this.cbRecevier.Style = Green.GreenCheckBox.MyEnum2.Defulat;
            this.cbRecevier.TabIndex = 0;
            this.cbRecevier.Tag = "Active";
            this.cbRecevier.Text = "تفعيل";
            this.cbRecevier.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            this.cbRecevier.UnCheckedColor = System.Drawing.Color.White;
            // 
            // pDocumentTypeNames
            // 
            this.pDocumentTypeNames.ArrowColor = System.Drawing.Color.White;
            this.pDocumentTypeNames.BackgroundColor = System.Drawing.Color.Transparent;
            this.pDocumentTypeNames.BorderColor = System.Drawing.SystemColors.ControlText;
            this.pDocumentTypeNames.BorderWidth = 1;
            this.pDocumentTypeNames.Controls.Add(this.cbCancel);
            this.pDocumentTypeNames.Controls.Add(this.cbStatus);
            this.pDocumentTypeNames.Controls.Add(this.chStatus);
            this.pDocumentTypeNames.CurrentHeight = 98;
            this.pDocumentTypeNames.Extendable = true;
            this.pDocumentTypeNames.HeaderBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.pDocumentTypeNames.HeaderForeColor = System.Drawing.Color.White;
            this.pDocumentTypeNames.HeaderHeight = 45;
            this.pDocumentTypeNames.IsOpen = false;
            this.pDocumentTypeNames.Location = new System.Drawing.Point(17, 166);
            this.pDocumentTypeNames.Name = "pDocumentTypeNames";
            this.pDocumentTypeNames.PaddingText = new System.Windows.Forms.Padding(0);
            this.pDocumentTypeNames.Radius = 10;
            this.pDocumentTypeNames.Shape = BaseContaner.GreenShape.Rectangl;
            this.pDocumentTypeNames.Side = 8;
            this.pDocumentTypeNames.Size = new System.Drawing.Size(298, 45);
            this.pDocumentTypeNames.StoredHeight = 146;
            this.pDocumentTypeNames.TabIndex = 506;
            this.pDocumentTypeNames.Text = "حالة الفاتورة";
            this.pDocumentTypeNames.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cbCancel
            // 
            this.cbCancel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbCancel.FormattingEnabled = true;
            this.cbCancel.Items.AddRange(new object[] {
            "Cancelled",
            "Rejected"});
            this.cbCancel.Location = new System.Drawing.Point(33, 94);
            this.cbCancel.Name = "cbCancel";
            this.cbCancel.Size = new System.Drawing.Size(230, 32);
            this.cbCancel.TabIndex = 2;
            // 
            // cbStatus
            // 
            this.cbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbStatus.FormattingEnabled = true;
            this.cbStatus.Items.AddRange(new object[] {
            "Valid",
            "Invalid"});
            this.cbStatus.Location = new System.Drawing.Point(33, 56);
            this.cbStatus.Name = "cbStatus";
            this.cbStatus.Size = new System.Drawing.Size(230, 32);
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
            this.chStatus.Location = new System.Drawing.Point(207, 10);
            this.chStatus.Name = "chStatus";
            this.chStatus.PaddingIcon = new System.Windows.Forms.Padding(0, 3, 0, 0);
            this.chStatus.PaddingText = new System.Windows.Forms.Padding(0, 0, 15, 0);
            this.chStatus.Radius = 8;
            this.chStatus.Shape = BaseControls.GreenShape.Polygon;
            this.chStatus.Side = 8;
            this.chStatus.Size = new System.Drawing.Size(81, 25);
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
            this.greenPanelHeader3.Controls.Add(this.chInvoiceType);
            this.greenPanelHeader3.CurrentHeight = 98;
            this.greenPanelHeader3.Extendable = true;
            this.greenPanelHeader3.HeaderBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.greenPanelHeader3.HeaderForeColor = System.Drawing.Color.White;
            this.greenPanelHeader3.HeaderHeight = 45;
            this.greenPanelHeader3.IsOpen = false;
            this.greenPanelHeader3.Location = new System.Drawing.Point(17, 217);
            this.greenPanelHeader3.Name = "greenPanelHeader3";
            this.greenPanelHeader3.PaddingText = new System.Windows.Forms.Padding(0);
            this.greenPanelHeader3.Radius = 10;
            this.greenPanelHeader3.Shape = BaseContaner.GreenShape.Rectangl;
            this.greenPanelHeader3.Side = 8;
            this.greenPanelHeader3.Size = new System.Drawing.Size(298, 45);
            this.greenPanelHeader3.StoredHeight = 105;
            this.greenPanelHeader3.TabIndex = 510;
            this.greenPanelHeader3.Text = "نوع الفاتورة";
            this.greenPanelHeader3.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cbInvoiceType
            // 
            this.cbInvoiceType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbInvoiceType.FormattingEnabled = true;
            this.cbInvoiceType.Items.AddRange(new object[] {
            "فاتورة",
            "اشعار دائن",
            "اشعار مدين"});
            this.cbInvoiceType.Location = new System.Drawing.Point(33, 56);
            this.cbInvoiceType.Name = "cbInvoiceType";
            this.cbInvoiceType.Size = new System.Drawing.Size(230, 32);
            this.cbInvoiceType.TabIndex = 1;
            // 
            // chInvoiceType
            // 
            this.chInvoiceType.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.chInvoiceType.BackgroundColor = System.Drawing.Color.White;
            this.chInvoiceType.BorderColor = System.Drawing.Color.White;
            this.chInvoiceType.BorderWidth = 2;
            this.chInvoiceType.CharSet = "f007";
            this.chInvoiceType.Checked = false;
            this.chInvoiceType.CheckedColor = System.Drawing.Color.White;
            this.chInvoiceType.ForeColor = System.Drawing.Color.White;
            this.chInvoiceType.IconAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.chInvoiceType.IconColor = System.Drawing.SystemColors.ControlText;
            this.chInvoiceType.IconSize = 15F;
            this.chInvoiceType.IconStyle = FontAwesomeStyle.Solid;
            this.chInvoiceType.Location = new System.Drawing.Point(207, 10);
            this.chInvoiceType.Name = "chInvoiceType";
            this.chInvoiceType.PaddingIcon = new System.Windows.Forms.Padding(0, 3, 0, 0);
            this.chInvoiceType.PaddingText = new System.Windows.Forms.Padding(0, 0, 15, 0);
            this.chInvoiceType.Radius = 8;
            this.chInvoiceType.Shape = BaseControls.GreenShape.Polygon;
            this.chInvoiceType.Side = 8;
            this.chInvoiceType.Size = new System.Drawing.Size(81, 25);
            this.chInvoiceType.Style = Green.GreenCheckBox.MyEnum2.Defulat;
            this.chInvoiceType.TabIndex = 0;
            this.chInvoiceType.Tag = "Active";
            this.chInvoiceType.Text = "تفعيل";
            this.chInvoiceType.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            this.chInvoiceType.UnCheckedColor = System.Drawing.Color.White;
            // 
            // greenPanelHeader4
            // 
            this.greenPanelHeader4.ArrowColor = System.Drawing.Color.White;
            this.greenPanelHeader4.BackgroundColor = System.Drawing.Color.Transparent;
            this.greenPanelHeader4.BorderColor = System.Drawing.SystemColors.ControlText;
            this.greenPanelHeader4.BorderWidth = 1;
            this.greenPanelHeader4.Controls.Add(this.cbBills);
            this.greenPanelHeader4.Controls.Add(this.chBills);
            this.greenPanelHeader4.CurrentHeight = 98;
            this.greenPanelHeader4.Extendable = true;
            this.greenPanelHeader4.HeaderBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.greenPanelHeader4.HeaderForeColor = System.Drawing.Color.White;
            this.greenPanelHeader4.HeaderHeight = 45;
            this.greenPanelHeader4.IsOpen = false;
            this.greenPanelHeader4.Location = new System.Drawing.Point(17, 268);
            this.greenPanelHeader4.Name = "greenPanelHeader4";
            this.greenPanelHeader4.PaddingText = new System.Windows.Forms.Padding(0);
            this.greenPanelHeader4.Radius = 10;
            this.greenPanelHeader4.Shape = BaseContaner.GreenShape.Rectangl;
            this.greenPanelHeader4.Side = 8;
            this.greenPanelHeader4.Size = new System.Drawing.Size(298, 45);
            this.greenPanelHeader4.StoredHeight = 105;
            this.greenPanelHeader4.TabIndex = 511;
            this.greenPanelHeader4.Text = "الفواتير";
            this.greenPanelHeader4.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cbBills
            // 
            this.cbBills.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbBills.FormattingEnabled = true;
            this.cbBills.Items.AddRange(new object[] {
            "مبيعات",
            "مشتريات"});
            this.cbBills.Location = new System.Drawing.Point(33, 56);
            this.cbBills.Name = "cbBills";
            this.cbBills.Size = new System.Drawing.Size(230, 32);
            this.cbBills.TabIndex = 1;
            // 
            // chBills
            // 
            this.chBills.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.chBills.BackgroundColor = System.Drawing.Color.White;
            this.chBills.BorderColor = System.Drawing.Color.White;
            this.chBills.BorderWidth = 2;
            this.chBills.CharSet = "f007";
            this.chBills.Checked = false;
            this.chBills.CheckedColor = System.Drawing.Color.White;
            this.chBills.ForeColor = System.Drawing.Color.White;
            this.chBills.IconAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.chBills.IconColor = System.Drawing.SystemColors.ControlText;
            this.chBills.IconSize = 15F;
            this.chBills.IconStyle = FontAwesomeStyle.Solid;
            this.chBills.Location = new System.Drawing.Point(207, 10);
            this.chBills.Name = "chBills";
            this.chBills.PaddingIcon = new System.Windows.Forms.Padding(0, 3, 0, 0);
            this.chBills.PaddingText = new System.Windows.Forms.Padding(0, 0, 15, 0);
            this.chBills.Radius = 8;
            this.chBills.Shape = BaseControls.GreenShape.Polygon;
            this.chBills.Side = 8;
            this.chBills.Size = new System.Drawing.Size(81, 25);
            this.chBills.Style = Green.GreenCheckBox.MyEnum2.Defulat;
            this.chBills.TabIndex = 0;
            this.chBills.Tag = "Active";
            this.chBills.Text = "تفعيل";
            this.chBills.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            this.chBills.UnCheckedColor = System.Drawing.Color.White;
            // 
            // greenPanelHeader5
            // 
            this.greenPanelHeader5.ArrowColor = System.Drawing.Color.White;
            this.greenPanelHeader5.BackgroundColor = System.Drawing.Color.Transparent;
            this.greenPanelHeader5.BorderColor = System.Drawing.SystemColors.ControlText;
            this.greenPanelHeader5.BorderWidth = 1;
            this.greenPanelHeader5.Controls.Add(this.txtIssuerName);
            this.greenPanelHeader5.Controls.Add(this.txtIssuerId);
            this.greenPanelHeader5.Controls.Add(this.chSupplier);
            this.greenPanelHeader5.CurrentHeight = 106;
            this.greenPanelHeader5.Extendable = true;
            this.greenPanelHeader5.HeaderBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.greenPanelHeader5.HeaderForeColor = System.Drawing.Color.White;
            this.greenPanelHeader5.HeaderHeight = 45;
            this.greenPanelHeader5.IsOpen = false;
            this.greenPanelHeader5.Location = new System.Drawing.Point(17, 319);
            this.greenPanelHeader5.Name = "greenPanelHeader5";
            this.greenPanelHeader5.PaddingText = new System.Windows.Forms.Padding(0);
            this.greenPanelHeader5.Radius = 10;
            this.greenPanelHeader5.Shape = BaseContaner.GreenShape.Rectangl;
            this.greenPanelHeader5.Side = 8;
            this.greenPanelHeader5.Size = new System.Drawing.Size(298, 45);
            this.greenPanelHeader5.StoredHeight = 168;
            this.greenPanelHeader5.TabIndex = 506;
            this.greenPanelHeader5.Text = "المورد";
            this.greenPanelHeader5.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtIssuerName
            // 
            this.txtIssuerName.BackgroundColor = System.Drawing.Color.Empty;
            this.txtIssuerName.BackgroundColorIsActive = System.Drawing.Color.Empty;
            this.txtIssuerName.BorderColor = System.Drawing.Color.Gainsboro;
            this.txtIssuerName.BorderIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(80)))), ((int)(((byte)(111)))));
            this.txtIssuerName.BorderWidth = 2;
            this.txtIssuerName.CharSet = "f007";
            this.txtIssuerName.IconAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.txtIssuerName.IconColor = System.Drawing.Color.Gainsboro;
            this.txtIssuerName.IconColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(80)))), ((int)(((byte)(111)))));
            this.txtIssuerName.IconIsShow = false;
            this.txtIssuerName.IconSize = 12F;
            this.txtIssuerName.IconStyle = FontAwesomeStyle.Solid;
            this.txtIssuerName.isDigital = false;
            this.txtIssuerName.LineColor = System.Drawing.Color.Empty;
            this.txtIssuerName.LineColorIsActive = System.Drawing.Color.Empty;
            this.txtIssuerName.Lines = new string[0];
            this.txtIssuerName.Location = new System.Drawing.Point(14, 107);
            this.txtIssuerName.Multiline = false;
            this.txtIssuerName.Name = "txtIssuerName";
            this.txtIssuerName.PaddingIcon = new System.Windows.Forms.Padding(10, 2, 13, 0);
            this.txtIssuerName.PaddingText = new System.Windows.Forms.Padding(5, 10, 20, 10);
            this.txtIssuerName.Radius = 10;
            this.txtIssuerName.ReadOnly = false;
            this.txtIssuerName.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtIssuerName.Shape = BaseControls.GreenShape.Rectangl;
            this.txtIssuerName.Side = 8;
            this.txtIssuerName.Size = new System.Drawing.Size(271, 49);
            this.txtIssuerName.TabIndex = 2;
            this.txtIssuerName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtIssuerName.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.txtIssuerName.TextStyle = TextStyle.Normal;
            this.txtIssuerName.UseSystemPasswordChar = false;
            this.txtIssuerName.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(166)))), ((int)(((byte)(166)))));
            this.txtIssuerName.WaterMarkText = "اسم المورد";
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
            this.txtIssuerId.Location = new System.Drawing.Point(14, 52);
            this.txtIssuerId.Multiline = false;
            this.txtIssuerId.Name = "txtIssuerId";
            this.txtIssuerId.PaddingIcon = new System.Windows.Forms.Padding(10, 2, 13, 0);
            this.txtIssuerId.PaddingText = new System.Windows.Forms.Padding(5, 10, 20, 10);
            this.txtIssuerId.Radius = 10;
            this.txtIssuerId.ReadOnly = false;
            this.txtIssuerId.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtIssuerId.Shape = BaseControls.GreenShape.Rectangl;
            this.txtIssuerId.Side = 8;
            this.txtIssuerId.Size = new System.Drawing.Size(271, 49);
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
            this.chSupplier.Location = new System.Drawing.Point(207, 11);
            this.chSupplier.Name = "chSupplier";
            this.chSupplier.PaddingIcon = new System.Windows.Forms.Padding(0, 3, 0, 0);
            this.chSupplier.PaddingText = new System.Windows.Forms.Padding(0, 0, 15, 0);
            this.chSupplier.Radius = 8;
            this.chSupplier.Shape = BaseControls.GreenShape.Polygon;
            this.chSupplier.Side = 8;
            this.chSupplier.Size = new System.Drawing.Size(81, 25);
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
            this.panel2.Location = new System.Drawing.Point(4, 55);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1132, 635);
            this.panel2.TabIndex = 509;
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitContainer1.IsSplitterFixed = true;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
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
            this.splitContainer1.Size = new System.Drawing.Size(1132, 635);
            this.splitContainer1.SplitterDistance = 342;
            this.splitContainer1.TabIndex = 509;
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
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabel1,
            this.txtTotalCount,
            this.toolStripStatusLabel2,
            this.txtTotalPages,
            this.btnAsyncLoaclDB,
            this.btnSavePdf});
            this.statusStrip1.Location = new System.Drawing.Point(0, 693);
            this.statusStrip1.Name = "statusStrip1";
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
            this.btnAsyncLoaclDB.BorderColorIsActive = System.Drawing.Color.Transparent;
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
            this.btnAsyncLoaclDB.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.btnAsyncLoaclDB.PaddingIcon = new System.Windows.Forms.Padding(10, 2, 0, 0);
            this.btnAsyncLoaclDB.PaddingText = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this.btnAsyncLoaclDB.Radius = 10;
            this.btnAsyncLoaclDB.Shape = BaseControls.GreenShape.RoundedRectangl;
            this.btnAsyncLoaclDB.Side = 8;
            this.btnAsyncLoaclDB.Size = new System.Drawing.Size(250, 40);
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
            this.btnSavePdf.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnSavePdf.IconAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSavePdf.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnSavePdf.IconColorIsActive = System.Drawing.Color.White;
            this.btnSavePdf.IconIsShow = true;
            this.btnSavePdf.IconSize = 12F;
            this.btnSavePdf.IconStyle = FontAwesomeStyle.Solid;
            this.btnSavePdf.Name = "btnSavePdf";
            this.btnSavePdf.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.btnSavePdf.PaddingIcon = new System.Windows.Forms.Padding(10, 2, 0, 0);
            this.btnSavePdf.PaddingText = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this.btnSavePdf.Radius = 10;
            this.btnSavePdf.Shape = BaseControls.GreenShape.RoundedRectangl;
            this.btnSavePdf.Side = 8;
            this.btnSavePdf.Size = new System.Drawing.Size(190, 40);
            this.btnSavePdf.Text = "PDF حفظ كل الفواتير ";
            this.btnSavePdf.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            this.btnSavePdf.TextColorIsActive = System.Drawing.Color.White;
            this.btnSavePdf.Click += new System.EventHandler(this.btnSavePdf_Click);
            // 
            // frmGetRecentDocuments
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 24F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1137, 735);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.panel2);
            this.Name = "frmGetRecentDocuments";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.Text = "الفواتير التي اضيفت مؤخرا";
            this.Load += new System.EventHandler(this.frmGetRecentDocuments_Load);
            this.Controls.SetChildIndex(this.panel2, 0);
            this.Controls.SetChildIndex(this.statusStrip1, 0);
            this.greenPanelHeader2.ResumeLayout(false);
            this.greenPanelHeader2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.contextMenuStrip1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.txtCount)).EndInit();
            this.greenPanelHeader1.ResumeLayout(false);
            this.flowLayoutPanel1.ResumeLayout(false);
            this.pDate.ResumeLayout(false);
            this.pSize.ResumeLayout(false);
            this.pFileFormat.ResumeLayout(false);
            this.pDocumentTypeNames.ResumeLayout(false);
            this.greenPanelHeader3.ResumeLayout(false);
            this.greenPanelHeader4.ResumeLayout(false);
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
        public Green.GreenButton greenButton1;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.NumericUpDown txtCount;
        private Green.GreenPanelHeader greenPanelHeader1;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private Green.GreenPanelHeader pDate;
        private System.Windows.Forms.MonthCalendar monthCalendar2;
        private Green.GreenCheckBox chDate;
        private Green.GreenPanelHeader pSize;
        private Green.GreenTextBox txtSubmissionUUID;
        private Green.GreenTextBox txtInternalID;
        private Green.GreenTextBox txtUUId;
        private Green.GreenCheckBox chNumber;
        private Green.GreenPanelHeader pFileFormat;
        private Green.GreenTextBox txtRecevierName;
        private Green.GreenTextBox txtRecevierId;
        private Green.GreenCheckBox cbRecevier;
        private Green.GreenPanelHeader pDocumentTypeNames;
        private Green.GreenCheckBox chStatus;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.ComboBox cbStatus;
        private System.Windows.Forms.Label label2;
        private Green.GreenPanelHeader greenPanelHeader3;
        private System.Windows.Forms.ComboBox cbInvoiceType;
        private Green.GreenCheckBox chInvoiceType;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;
        private System.Windows.Forms.ToolStripStatusLabel txtTotalCount;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel2;
        private System.Windows.Forms.ToolStripStatusLabel txtTotalPages;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private Green.GreenPanelHeader greenPanelHeader4;
        private System.Windows.Forms.ComboBox cbBills;
        private Green.GreenCheckBox chBills;
        private System.Windows.Forms.ComboBox cbCancel;
        private Green.GreenPanelHeader greenPanelHeader5;
        private Green.GreenTextBox txtIssuerName;
        private Green.GreenTextBox txtIssuerId;
        private Green.GreenCheckBox chSupplier;
        private ToolStripGreenButton btnAsyncLoaclDB;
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
    }
}