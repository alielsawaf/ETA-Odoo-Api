namespace EInvoice.SandInvoice
{
    partial class frmSandFromExcel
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
            this.btnSearch = new Green.GreenButton();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer3)).BeginInit();
            this.splitContainer3.Panel1.SuspendLayout();
            this.splitContainer3.Panel2.SuspendLayout();
            this.splitContainer3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer4)).BeginInit();
            this.splitContainer4.Panel1.SuspendLayout();
            this.splitContainer4.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel2
            // 
            this.panel2.Margin = new System.Windows.Forms.Padding(3);
            // 
            // chListInvoices
            // 
            this.chListInvoices.Margin = new System.Windows.Forms.Padding(3);
            this.chListInvoices.Size = new System.Drawing.Size(313, 274);
            // 
            // splitContainer3
            // 
            this.splitContainer3.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitContainer3.IsSplitterFixed = true;
            this.splitContainer3.Margin = new System.Windows.Forms.Padding(3);
            this.splitContainer3.SplitterDistance = 88;
            // 
            // splitContainer4
            // 
            this.splitContainer4.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitContainer4.Margin = new System.Windows.Forms.Padding(3);
            // 
            // splitContainer4.Panel1
            // 
            this.splitContainer4.Panel1.Controls.Add(this.btnSearch);
            this.splitContainer4.Size = new System.Drawing.Size(313, 88);
            this.splitContainer4.SplitterDistance = 48;
            // 
            // btnSearch
            // 
            this.btnSearch.BackgorundColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnSearch.BackgroundColor = System.Drawing.Color.White;
            this.btnSearch.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnSearch.BorderColorIsActive = System.Drawing.Color.White;
            this.btnSearch.BorderWidth = 2;
            this.btnSearch.CharSet = "f65b";
            this.btnSearch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSearch.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnSearch.Font = new System.Drawing.Font("Changa", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnSearch.IconAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSearch.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnSearch.IconColorIsActive = System.Drawing.Color.White;
            this.btnSearch.IconIsShow = true;
            this.btnSearch.IconSize = 15F;
            this.btnSearch.IconStyle = FontAwesomeStyle.Solid;
            this.btnSearch.Location = new System.Drawing.Point(0, 0);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.PaddingIcon = new System.Windows.Forms.Padding(10, 2, 0, 0);
            this.btnSearch.PaddingText = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.btnSearch.Radius = 10;
            this.btnSearch.Shape = BaseControls.GreenShape.RoundedRectangl;
            this.btnSearch.Side = 8;
            this.btnSearch.Size = new System.Drawing.Size(313, 48);
            this.btnSearch.TabIndex = 31;
            this.btnSearch.Text = "تحميل اكسيل";
            this.btnSearch.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            this.btnSearch.TextColorIsActive = System.Drawing.Color.White;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click_1);
            // 
            // frmSandFromExcel
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 24F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1032, 523);
            this.Margin = new System.Windows.Forms.Padding(2, 4, 2, 4);
            this.Name = "frmSandFromExcel";
            this.Text = "ارسال فاتورة من اكسيل";
            this.splitContainer3.Panel1.ResumeLayout(false);
            this.splitContainer3.Panel2.ResumeLayout(false);
            this.splitContainer3.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer3)).EndInit();
            this.splitContainer3.ResumeLayout(false);
            this.splitContainer4.Panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer4)).EndInit();
            this.splitContainer4.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Green.GreenButton btnSearch;
    }
}