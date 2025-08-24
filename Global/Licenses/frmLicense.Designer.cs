
namespace Licenses
{
    partial class frmLicense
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.GreenButton4 = new Green.GreenButton();
            this.label2 = new System.Windows.Forms.Label();
            this.txtProductId = new Green.GreenTextBox();
            this.txtLicense = new Green.GreenTextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.btnCopy = new Green.GreenButton();
            this.btnPast = new Green.GreenButton();
            this.btnCheck = new Green.GreenButton();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.GreenButton4);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(80)))), ((int)(((byte)(111)))));
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(554, 53);
            this.panel1.TabIndex = 9;
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label1.Font = new System.Drawing.Font("Cairo", 12F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(371, 12);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(180, 29);
            this.label1.TabIndex = 9;
            this.label1.Text = "التفعيل";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // GreenButton4
            // 
            this.GreenButton4.BackgorundColorIsActive = System.Drawing.Color.White;
            this.GreenButton4.BackgroundColor = System.Drawing.Color.Empty;
            this.GreenButton4.BorderColor = System.Drawing.Color.Transparent;
            this.GreenButton4.BorderColorIsActive = System.Drawing.Color.Transparent;
            this.GreenButton4.BorderWidth = 1;
            this.GreenButton4.CharSet = "f00d";
            this.GreenButton4.Cursor = System.Windows.Forms.Cursors.Hand;
            this.GreenButton4.IconAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.GreenButton4.IconColor = System.Drawing.Color.White;
            this.GreenButton4.IconColorIsActive = System.Drawing.Color.Red;
            this.GreenButton4.IconIsShow = true;
            this.GreenButton4.IconSize = 15F;
            this.GreenButton4.IconStyle = FontAwesomeStyle.Light;
            this.GreenButton4.Location = new System.Drawing.Point(3, 12);
            this.GreenButton4.Name = "GreenButton4";
            this.GreenButton4.PaddingIcon = new System.Windows.Forms.Padding(0, 3, 0, 0);
            this.GreenButton4.PaddingText = new System.Windows.Forms.Padding(0, 0, 15, 0);
            this.GreenButton4.Radius = 10;
            this.GreenButton4.Shape = BaseControls.GreenShape.RoundedRectangl;
            this.GreenButton4.Side = 8;
            this.GreenButton4.Size = new System.Drawing.Size(36, 29);
            this.GreenButton4.TabIndex = 4;
            this.GreenButton4.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.GreenButton4.TextColorIsActive = System.Drawing.Color.Transparent;
            this.GreenButton4.Click += new System.EventHandler(this.GreenButton4_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Cairo", 12F);
            this.label2.Location = new System.Drawing.Point(12, 67);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(158, 30);
            this.label2.TabIndex = 24;
            this.label2.Text = "الرقم التعريفي للجهاز";
            // 
            // txtProductId
            // 
            this.txtProductId.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(238)))), ((int)(((byte)(240)))));
            this.txtProductId.BackgroundColorIsActive = System.Drawing.Color.White;
            this.txtProductId.BorderColor = System.Drawing.Color.DarkGray;
            this.txtProductId.BorderIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(101)))), ((int)(((byte)(130)))));
            this.txtProductId.BorderWidth = 2;
            this.txtProductId.CharSet = "f109";
            this.txtProductId.IconAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.txtProductId.IconColor = System.Drawing.Color.Gainsboro;
            this.txtProductId.IconColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(101)))), ((int)(((byte)(130)))));
            this.txtProductId.IconIsShow = true;
            this.txtProductId.IconSize = 12F;
            this.txtProductId.IconStyle = FontAwesomeStyle.Solid;
            this.txtProductId.isDigital = false;
            this.txtProductId.LineColor = System.Drawing.Color.Empty;
            this.txtProductId.LineColorIsActive = System.Drawing.Color.Empty;
            this.txtProductId.Lines = new string[0];
            this.txtProductId.Location = new System.Drawing.Point(12, 103);
            this.txtProductId.Multiline = false;
            this.txtProductId.Name = "txtProductId";
            this.txtProductId.PaddingIcon = new System.Windows.Forms.Padding(10, 2, 20, 0);
            this.txtProductId.PaddingText = new System.Windows.Forms.Padding(15, 7, 15, 7);
            this.txtProductId.Radius = 10;
            this.txtProductId.ReadOnly = true;
            this.txtProductId.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtProductId.Shape = BaseControls.GreenShape.Rectangl;
            this.txtProductId.Side = 8;
            this.txtProductId.Size = new System.Drawing.Size(486, 38);
            this.txtProductId.TabIndex = 0;
            this.txtProductId.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtProductId.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.txtProductId.TextStyle = TextStyle.Normal;
            this.txtProductId.UseSystemPasswordChar = false;
            this.txtProductId.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(166)))), ((int)(((byte)(166)))));
            this.txtProductId.WaterMarkText = "رزم التعريف للجهاز";
            // 
            // txtLicense
            // 
            this.txtLicense.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(238)))), ((int)(((byte)(240)))));
            this.txtLicense.BackgroundColorIsActive = System.Drawing.Color.White;
            this.txtLicense.BorderColor = System.Drawing.Color.DarkGray;
            this.txtLicense.BorderIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(101)))), ((int)(((byte)(130)))));
            this.txtLicense.BorderWidth = 2;
            this.txtLicense.CharSet = "f007";
            this.txtLicense.IconAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.txtLicense.IconColor = System.Drawing.Color.Gainsboro;
            this.txtLicense.IconColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(101)))), ((int)(((byte)(130)))));
            this.txtLicense.IconIsShow = false;
            this.txtLicense.IconSize = 12F;
            this.txtLicense.IconStyle = FontAwesomeStyle.Solid;
            this.txtLicense.isDigital = false;
            this.txtLicense.LineColor = System.Drawing.Color.Empty;
            this.txtLicense.LineColorIsActive = System.Drawing.Color.Empty;
            this.txtLicense.Lines = new string[0];
            this.txtLicense.Location = new System.Drawing.Point(12, 183);
            this.txtLicense.Multiline = true;
            this.txtLicense.Name = "txtLicense";
            this.txtLicense.PaddingIcon = new System.Windows.Forms.Padding(10, 2, 20, 0);
            this.txtLicense.PaddingText = new System.Windows.Forms.Padding(15, 7, 15, 7);
            this.txtLicense.Radius = 10;
            this.txtLicense.ReadOnly = false;
            this.txtLicense.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtLicense.Shape = BaseControls.GreenShape.Rectangl;
            this.txtLicense.Side = 8;
            this.txtLicense.Size = new System.Drawing.Size(486, 112);
            this.txtLicense.TabIndex = 1;
            this.txtLicense.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtLicense.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.txtLicense.TextStyle = TextStyle.Normal;
            this.txtLicense.UseSystemPasswordChar = false;
            this.txtLicense.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(166)))), ((int)(((byte)(166)))));
            this.txtLicense.WaterMarkText = "الرخصة";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Cairo", 12F);
            this.label3.Location = new System.Drawing.Point(12, 150);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(60, 30);
            this.label3.TabIndex = 26;
            this.label3.Text = "الرخصة";
            // 
            // btnCopy
            // 
            this.btnCopy.BackgorundColorIsActive = System.Drawing.Color.Transparent;
            this.btnCopy.BackgroundColor = System.Drawing.Color.Empty;
            this.btnCopy.BorderColor = System.Drawing.Color.Transparent;
            this.btnCopy.BorderColorIsActive = System.Drawing.Color.Transparent;
            this.btnCopy.BorderWidth = 1;
            this.btnCopy.CharSet = "f0c5";
            this.btnCopy.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCopy.IconAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnCopy.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnCopy.IconColorIsActive = System.Drawing.Color.Red;
            this.btnCopy.IconIsShow = true;
            this.btnCopy.IconSize = 15F;
            this.btnCopy.IconStyle = FontAwesomeStyle.Solid;
            this.btnCopy.Location = new System.Drawing.Point(506, 103);
            this.btnCopy.Name = "btnCopy";
            this.btnCopy.PaddingIcon = new System.Windows.Forms.Padding(0, 2, 0, 0);
            this.btnCopy.PaddingText = new System.Windows.Forms.Padding(0);
            this.btnCopy.Radius = 10;
            this.btnCopy.Shape = BaseControls.GreenShape.RoundedRectangl;
            this.btnCopy.Side = 8;
            this.btnCopy.Size = new System.Drawing.Size(36, 40);
            this.btnCopy.TabIndex = 27;
            this.btnCopy.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnCopy.TextColorIsActive = System.Drawing.Color.White;
            this.btnCopy.Click += new System.EventHandler(this.btnCopy_Click);
            // 
            // btnPast
            // 
            this.btnPast.BackgorundColorIsActive = System.Drawing.Color.Transparent;
            this.btnPast.BackgroundColor = System.Drawing.Color.Empty;
            this.btnPast.BorderColor = System.Drawing.Color.Transparent;
            this.btnPast.BorderColorIsActive = System.Drawing.Color.Transparent;
            this.btnPast.BorderWidth = 1;
            this.btnPast.CharSet = "f0ea";
            this.btnPast.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPast.IconAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnPast.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnPast.IconColorIsActive = System.Drawing.Color.Red;
            this.btnPast.IconIsShow = true;
            this.btnPast.IconSize = 15F;
            this.btnPast.IconStyle = FontAwesomeStyle.Solid;
            this.btnPast.Location = new System.Drawing.Point(504, 215);
            this.btnPast.Name = "btnPast";
            this.btnPast.PaddingIcon = new System.Windows.Forms.Padding(0, 2, 0, 0);
            this.btnPast.PaddingText = new System.Windows.Forms.Padding(0);
            this.btnPast.Radius = 10;
            this.btnPast.Shape = BaseControls.GreenShape.RoundedRectangl;
            this.btnPast.Side = 8;
            this.btnPast.Size = new System.Drawing.Size(36, 40);
            this.btnPast.TabIndex = 27;
            this.btnPast.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnPast.TextColorIsActive = System.Drawing.Color.White;
            this.btnPast.Click += new System.EventHandler(this.btnPast_Click);
            // 
            // btnCheck
            // 
            this.btnCheck.BackgorundColorIsActive = System.Drawing.Color.White;
            this.btnCheck.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnCheck.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(163)))), ((int)(((byte)(221)))), ((int)(((byte)(203)))));
            this.btnCheck.BorderColorIsActive = System.Drawing.Color.Transparent;
            this.btnCheck.BorderWidth = 2;
            this.btnCheck.CharSet = "f70c";
            this.btnCheck.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCheck.ForeColor = System.Drawing.Color.White;
            this.btnCheck.IconAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCheck.IconColor = System.Drawing.Color.White;
            this.btnCheck.IconColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnCheck.IconIsShow = true;
            this.btnCheck.IconSize = 15F;
            this.btnCheck.IconStyle = FontAwesomeStyle.Solid;
            this.btnCheck.Location = new System.Drawing.Point(17, 301);
            this.btnCheck.Name = "btnCheck";
            this.btnCheck.PaddingIcon = new System.Windows.Forms.Padding(15, 3, 0, 0);
            this.btnCheck.PaddingText = new System.Windows.Forms.Padding(0);
            this.btnCheck.Radius = 200;
            this.btnCheck.Shape = BaseControls.GreenShape.RoundedRectangl;
            this.btnCheck.Side = 8;
            this.btnCheck.Size = new System.Drawing.Size(166, 41);
            this.btnCheck.TabIndex = 28;
            this.btnCheck.Text = "فحص";
            this.btnCheck.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnCheck.TextColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnCheck.Click += new System.EventHandler(this.btnCheck_Click);
            // 
            // frmLicense
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(252)))), ((int)(((byte)(251)))));
            this.ClientSize = new System.Drawing.Size(554, 361);
            this.Controls.Add(this.btnCheck);
            this.Controls.Add(this.btnPast);
            this.Controls.Add(this.btnCopy);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtLicense);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtProductId);
            this.Controls.Add(this.panel1);
            this.Font = new System.Drawing.Font("Cairo", 8F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(101)))), ((int)(((byte)(130)))));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.Name = "frmLicense";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmLicense";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmLicense_FormClosing);
            this.Load += new System.EventHandler(this.frmLicense_Load);
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private Green.GreenButton GreenButton4;
        private System.Windows.Forms.Label label2;
        private Green.GreenTextBox txtProductId;
        private Green.GreenTextBox txtLicense;
        private System.Windows.Forms.Label label3;
        private Green.GreenButton btnCopy;
        private Green.GreenButton btnPast;
        private Green.GreenButton btnCheck;
    }
}