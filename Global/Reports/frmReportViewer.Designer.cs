namespace E_Invoice_System.Reports
{
    partial class frmReportViewer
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmReportViewer));
            this.printPreviewControl1 = new CoolPrintPreview.CoolPrintPreviewControl();
            this._toolStrip = new System.Windows.Forms.ToolStrip();
            this._btnZoom = new System.Windows.Forms.ToolStripSplitButton();
            this._itemActualSize = new System.Windows.Forms.ToolStripMenuItem();
            this._itemFullPage = new System.Windows.Forms.ToolStripMenuItem();
            this._itemPageWidth = new System.Windows.Forms.ToolStripMenuItem();
            this._itemTwoPages = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripSeparator();
            this._item500 = new System.Windows.Forms.ToolStripMenuItem();
            this._item200 = new System.Windows.Forms.ToolStripMenuItem();
            this._item150 = new System.Windows.Forms.ToolStripMenuItem();
            this._item100 = new System.Windows.Forms.ToolStripMenuItem();
            this._item75 = new System.Windows.Forms.ToolStripMenuItem();
            this._item50 = new System.Windows.Forms.ToolStripMenuItem();
            this._item25 = new System.Windows.Forms.ToolStripMenuItem();
            this._item10 = new System.Windows.Forms.ToolStripMenuItem();
            this._btnFirst = new System.Windows.Forms.ToolStripButton();
            this._btnPrev = new System.Windows.Forms.ToolStripButton();
            this._txtStartPage = new System.Windows.Forms.ToolStripTextBox();
            this._lblPageCount = new System.Windows.Forms.ToolStripLabel();
            this._btnNext = new System.Windows.Forms.ToolStripButton();
            this._btnLast = new System.Windows.Forms.ToolStripButton();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.btnSavePdf = new Green.GreenButton();
            this.btnPrint = new Green.GreenButton();
            this.btnPrinterSetup = new Green.GreenButton();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this._toolStrip.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // printPreviewControl1
            // 
            this.printPreviewControl1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.printPreviewControl1.BackColor = System.Drawing.Color.Gainsboro;
            this.printPreviewControl1.Document = null;
            this.printPreviewControl1.Location = new System.Drawing.Point(8, 72);
            this.printPreviewControl1.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.printPreviewControl1.Name = "printPreviewControl1";
            this.printPreviewControl1.Size = new System.Drawing.Size(795, 287);
            this.printPreviewControl1.TabIndex = 0;
            this.printPreviewControl1.StartPageChanged += new System.EventHandler(this.printPreviewControl1_StartPageChanged);
            // 
            // _toolStrip
            // 
            this._toolStrip.Dock = System.Windows.Forms.DockStyle.Fill;
            this._toolStrip.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this._toolStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this._btnZoom,
            this._btnFirst,
            this._btnPrev,
            this._txtStartPage,
            this._lblPageCount,
            this._btnNext,
            this._btnLast});
            this._toolStrip.Location = new System.Drawing.Point(0, 0);
            this._toolStrip.Name = "_toolStrip";
            this._toolStrip.Size = new System.Drawing.Size(254, 43);
            this._toolStrip.TabIndex = 9;
            this._toolStrip.Text = "toolStrip1";
            // 
            // _btnZoom
            // 
            this._btnZoom.AutoToolTip = false;
            this._btnZoom.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this._itemActualSize,
            this._itemFullPage,
            this._itemPageWidth,
            this._itemTwoPages,
            this.toolStripMenuItem1,
            this._item500,
            this._item200,
            this._item150,
            this._item100,
            this._item75,
            this._item50,
            this._item25,
            this._item10});
            this._btnZoom.Image = ((System.Drawing.Image)(resources.GetObject("_btnZoom.Image")));
            this._btnZoom.ImageTransparentColor = System.Drawing.Color.Magenta;
            this._btnZoom.Name = "_btnZoom";
            this._btnZoom.Size = new System.Drawing.Size(71, 40);
            this._btnZoom.Text = "&Zoom";
            this._btnZoom.DropDownItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this._btnZoom_DropDownItemClicked);
            // 
            // _itemActualSize
            // 
            this._itemActualSize.Image = ((System.Drawing.Image)(resources.GetObject("_itemActualSize.Image")));
            this._itemActualSize.Name = "_itemActualSize";
            this._itemActualSize.Size = new System.Drawing.Size(135, 22);
            this._itemActualSize.Text = "Actual Size";
            // 
            // _itemFullPage
            // 
            this._itemFullPage.Image = ((System.Drawing.Image)(resources.GetObject("_itemFullPage.Image")));
            this._itemFullPage.Name = "_itemFullPage";
            this._itemFullPage.Size = new System.Drawing.Size(135, 22);
            this._itemFullPage.Text = "Full Page";
            // 
            // _itemPageWidth
            // 
            this._itemPageWidth.Image = ((System.Drawing.Image)(resources.GetObject("_itemPageWidth.Image")));
            this._itemPageWidth.Name = "_itemPageWidth";
            this._itemPageWidth.Size = new System.Drawing.Size(135, 22);
            this._itemPageWidth.Text = "Page Width";
            // 
            // _itemTwoPages
            // 
            this._itemTwoPages.Image = ((System.Drawing.Image)(resources.GetObject("_itemTwoPages.Image")));
            this._itemTwoPages.Name = "_itemTwoPages";
            this._itemTwoPages.Size = new System.Drawing.Size(135, 22);
            this._itemTwoPages.Text = "Two Pages";
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(132, 6);
            // 
            // _item500
            // 
            this._item500.Name = "_item500";
            this._item500.Size = new System.Drawing.Size(135, 22);
            this._item500.Text = "500%";
            // 
            // _item200
            // 
            this._item200.Name = "_item200";
            this._item200.Size = new System.Drawing.Size(135, 22);
            this._item200.Text = "200%";
            // 
            // _item150
            // 
            this._item150.Name = "_item150";
            this._item150.Size = new System.Drawing.Size(135, 22);
            this._item150.Text = "150%";
            // 
            // _item100
            // 
            this._item100.Name = "_item100";
            this._item100.Size = new System.Drawing.Size(135, 22);
            this._item100.Text = "100%";
            // 
            // _item75
            // 
            this._item75.Name = "_item75";
            this._item75.Size = new System.Drawing.Size(135, 22);
            this._item75.Text = "75%";
            // 
            // _item50
            // 
            this._item50.Name = "_item50";
            this._item50.Size = new System.Drawing.Size(135, 22);
            this._item50.Text = "50%";
            // 
            // _item25
            // 
            this._item25.Name = "_item25";
            this._item25.Size = new System.Drawing.Size(135, 22);
            this._item25.Text = "25%";
            // 
            // _item10
            // 
            this._item10.Name = "_item10";
            this._item10.Size = new System.Drawing.Size(135, 22);
            this._item10.Text = "10%";
            // 
            // _btnFirst
            // 
            this._btnFirst.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this._btnFirst.Image = ((System.Drawing.Image)(resources.GetObject("_btnFirst.Image")));
            this._btnFirst.ImageTransparentColor = System.Drawing.Color.Red;
            this._btnFirst.Name = "_btnFirst";
            this._btnFirst.Size = new System.Drawing.Size(23, 40);
            this._btnFirst.Text = "First Page";
            this._btnFirst.Click += new System.EventHandler(this._btnFirst_Click);
            // 
            // _btnPrev
            // 
            this._btnPrev.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this._btnPrev.Image = ((System.Drawing.Image)(resources.GetObject("_btnPrev.Image")));
            this._btnPrev.ImageTransparentColor = System.Drawing.Color.Red;
            this._btnPrev.Name = "_btnPrev";
            this._btnPrev.Size = new System.Drawing.Size(23, 40);
            this._btnPrev.Text = "Previous Page";
            this._btnPrev.Click += new System.EventHandler(this._btnPrev_Click);
            // 
            // _txtStartPage
            // 
            this._txtStartPage.AutoSize = false;
            this._txtStartPage.Font = new System.Drawing.Font("Segoe UI", 9F);
            this._txtStartPage.Name = "_txtStartPage";
            this._txtStartPage.Size = new System.Drawing.Size(37, 23);
            this._txtStartPage.TextBoxTextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this._txtStartPage.Validating += new System.ComponentModel.CancelEventHandler(this._txtStartPage_Validating);
            // 
            // _lblPageCount
            // 
            this._lblPageCount.Name = "_lblPageCount";
            this._lblPageCount.Size = new System.Drawing.Size(10, 40);
            this._lblPageCount.Text = " ";
            // 
            // _btnNext
            // 
            this._btnNext.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this._btnNext.Image = ((System.Drawing.Image)(resources.GetObject("_btnNext.Image")));
            this._btnNext.ImageTransparentColor = System.Drawing.Color.Red;
            this._btnNext.Name = "_btnNext";
            this._btnNext.Size = new System.Drawing.Size(23, 40);
            this._btnNext.Text = "Next Page";
            this._btnNext.Click += new System.EventHandler(this._btnNext_Click);
            // 
            // _btnLast
            // 
            this._btnLast.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this._btnLast.Image = ((System.Drawing.Image)(resources.GetObject("_btnLast.Image")));
            this._btnLast.ImageTransparentColor = System.Drawing.Color.Red;
            this._btnLast.Name = "_btnLast";
            this._btnLast.Size = new System.Drawing.Size(23, 40);
            this._btnLast.Text = "Last Page";
            this._btnLast.Click += new System.EventHandler(this._btnLast_Click);
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.tableLayoutPanel1.BackColor = System.Drawing.Color.Transparent;
            this.tableLayoutPanel1.ColumnCount = 4;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 58F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 58F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 58F));
            this.tableLayoutPanel1.Controls.Add(this._toolStrip, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.btnSavePdf, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.btnPrint, 3, 0);
            this.tableLayoutPanel1.Controls.Add(this.btnPrinterSetup, 2, 0);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(221, 16);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(428, 43);
            this.tableLayoutPanel1.TabIndex = 4;
            // 
            // btnSavePdf
            // 
            this.btnSavePdf.BackgorundColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(172)))), ((int)(((byte)(89)))));
            this.btnSavePdf.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnSavePdf.BorderColor = System.Drawing.Color.Transparent;
            this.btnSavePdf.BorderColorIsActive = System.Drawing.Color.Transparent;
            this.btnSavePdf.BorderWidth = 0;
            this.btnSavePdf.CharSet = "f019";
            this.btnSavePdf.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSavePdf.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnSavePdf.IconAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnSavePdf.IconColor = System.Drawing.SystemColors.ControlText;
            this.btnSavePdf.IconColorIsActive = System.Drawing.Color.White;
            this.btnSavePdf.IconIsShow = true;
            this.btnSavePdf.IconSize = 15F;
            this.btnSavePdf.IconStyle = FontAwesomeStyle.Light;
            this.btnSavePdf.Location = new System.Drawing.Point(257, 3);
            this.btnSavePdf.Name = "btnSavePdf";
            this.btnSavePdf.PaddingIcon = new System.Windows.Forms.Padding(0, 2, 0, 0);
            this.btnSavePdf.PaddingText = new System.Windows.Forms.Padding(0);
            this.btnSavePdf.Radius = 2;
            this.btnSavePdf.Shape = BaseControls.GreenShape.RoundedRectangl;
            this.btnSavePdf.Side = 8;
            this.btnSavePdf.Size = new System.Drawing.Size(52, 37);
            this.btnSavePdf.TabIndex = 0;
            this.btnSavePdf.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnSavePdf.TextColorIsActive = System.Drawing.Color.White;
            this.toolTip1.SetToolTip(this.btnSavePdf, "حفظ PDF");
            this.btnSavePdf.Click += new System.EventHandler(this.btnSavePdf_Click);
            // 
            // btnPrint
            // 
            this.btnPrint.BackgorundColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(172)))), ((int)(((byte)(89)))));
            this.btnPrint.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnPrint.BorderColor = System.Drawing.Color.Transparent;
            this.btnPrint.BorderColorIsActive = System.Drawing.Color.Transparent;
            this.btnPrint.BorderWidth = 0;
            this.btnPrint.CharSet = "f02f";
            this.btnPrint.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPrint.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnPrint.IconAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnPrint.IconColor = System.Drawing.SystemColors.ControlText;
            this.btnPrint.IconColorIsActive = System.Drawing.Color.White;
            this.btnPrint.IconIsShow = true;
            this.btnPrint.IconSize = 15F;
            this.btnPrint.IconStyle = FontAwesomeStyle.Light;
            this.btnPrint.Location = new System.Drawing.Point(373, 3);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.PaddingIcon = new System.Windows.Forms.Padding(0, 2, 0, 0);
            this.btnPrint.PaddingText = new System.Windows.Forms.Padding(0);
            this.btnPrint.Radius = 2;
            this.btnPrint.Shape = BaseControls.GreenShape.RoundedRectangl;
            this.btnPrint.Side = 8;
            this.btnPrint.Size = new System.Drawing.Size(52, 37);
            this.btnPrint.TabIndex = 0;
            this.btnPrint.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnPrint.TextColorIsActive = System.Drawing.Color.White;
            this.toolTip1.SetToolTip(this.btnPrint, "طباعة التقرير");
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // btnPrinterSetup
            // 
            this.btnPrinterSetup.BackgorundColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(172)))), ((int)(((byte)(89)))));
            this.btnPrinterSetup.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnPrinterSetup.BorderColor = System.Drawing.Color.Transparent;
            this.btnPrinterSetup.BorderColorIsActive = System.Drawing.Color.Transparent;
            this.btnPrinterSetup.BorderWidth = 0;
            this.btnPrinterSetup.CharSet = "f877";
            this.btnPrinterSetup.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPrinterSetup.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnPrinterSetup.IconAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnPrinterSetup.IconColor = System.Drawing.SystemColors.ControlText;
            this.btnPrinterSetup.IconColorIsActive = System.Drawing.Color.White;
            this.btnPrinterSetup.IconIsShow = true;
            this.btnPrinterSetup.IconSize = 15F;
            this.btnPrinterSetup.IconStyle = FontAwesomeStyle.Light;
            this.btnPrinterSetup.Location = new System.Drawing.Point(315, 3);
            this.btnPrinterSetup.Name = "btnPrinterSetup";
            this.btnPrinterSetup.PaddingIcon = new System.Windows.Forms.Padding(0, 2, 0, 0);
            this.btnPrinterSetup.PaddingText = new System.Windows.Forms.Padding(0);
            this.btnPrinterSetup.Radius = 2;
            this.btnPrinterSetup.Shape = BaseControls.GreenShape.RoundedRectangl;
            this.btnPrinterSetup.Side = 8;
            this.btnPrinterSetup.Size = new System.Drawing.Size(52, 37);
            this.btnPrinterSetup.TabIndex = 0;
            this.btnPrinterSetup.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnPrinterSetup.TextColorIsActive = System.Drawing.Color.White;
            this.toolTip1.SetToolTip(this.btnPrinterSetup, "اعدادات الطباعة");
            this.btnPrinterSetup.Click += new System.EventHandler(this.btnPrinterSetup_Click);
            // 
            // frmReportViewer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 24F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(811, 362);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Controls.Add(this.printPreviewControl1);
            this.Font = new System.Drawing.Font("Cairo", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(5, 9, 5, 9);
            this.Name = "frmReportViewer";
            this.Text = "عرض";
            this.Load += new System.EventHandler(this.frmReport_Load);
            this._toolStrip.ResumeLayout(false);
            this._toolStrip.PerformLayout();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private CoolPrintPreview.CoolPrintPreviewControl printPreviewControl1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.ToolStrip _toolStrip;
        private System.Windows.Forms.ToolStripSplitButton _btnZoom;
        private System.Windows.Forms.ToolStripMenuItem _itemActualSize;
        private System.Windows.Forms.ToolStripMenuItem _itemFullPage;
        private System.Windows.Forms.ToolStripMenuItem _itemPageWidth;
        private System.Windows.Forms.ToolStripMenuItem _itemTwoPages;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem _item500;
        private System.Windows.Forms.ToolStripMenuItem _item200;
        private System.Windows.Forms.ToolStripMenuItem _item150;
        private System.Windows.Forms.ToolStripMenuItem _item100;
        private System.Windows.Forms.ToolStripMenuItem _item75;
        private System.Windows.Forms.ToolStripMenuItem _item50;
        private System.Windows.Forms.ToolStripMenuItem _item25;
        private System.Windows.Forms.ToolStripMenuItem _item10;
        private System.Windows.Forms.ToolStripButton _btnFirst;
        private System.Windows.Forms.ToolStripButton _btnPrev;
        private System.Windows.Forms.ToolStripTextBox _txtStartPage;
        private System.Windows.Forms.ToolStripLabel _lblPageCount;
        private System.Windows.Forms.ToolStripButton _btnNext;
        private System.Windows.Forms.ToolStripButton _btnLast;
        private System.Windows.Forms.ToolTip toolTip1;
        private Green.GreenButton btnPrint;
        private Green.GreenButton btnPrinterSetup;
        private Green.GreenButton btnSavePdf;
    }
}