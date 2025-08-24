namespace Global.BaseForms.MessageBoxCustom
{

    partial class MsResult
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
            this.lab1 = new System.Windows.Forms.Label();
            this.GreenButton2 = new Green.GreenButton();
            this.btnSave = new Green.GreenButton();
            this.greenPanel1 = new Green.GreenPanel();
            this.greenPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lab1
            // 
            this.lab1.BackColor = System.Drawing.Color.Transparent;
            this.lab1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.lab1.Location = new System.Drawing.Point(23, 23);
            this.lab1.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.lab1.Name = "lab1";
            this.lab1.Size = new System.Drawing.Size(396, 174);
            this.lab1.TabIndex = 7;
            this.lab1.Text = " ";
            this.lab1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // GreenButton2
            // 
            this.GreenButton2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.GreenButton2.BackgorundColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.GreenButton2.BackgroundColor = System.Drawing.Color.Empty;
            this.GreenButton2.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.GreenButton2.BorderColorIsActive = System.Drawing.Color.Transparent;
            this.GreenButton2.BorderWidth = 4;
            this.GreenButton2.CharSet = "f0c7";
            this.GreenButton2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.GreenButton2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.GreenButton2.IconAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.GreenButton2.IconColor = System.Drawing.SystemColors.ControlText;
            this.GreenButton2.IconColorIsActive = System.Drawing.Color.White;
            this.GreenButton2.IconIsShow = false;
            this.GreenButton2.IconSize = 15F;
            this.GreenButton2.IconStyle = FontAwesomeStyle.Solid;
            this.GreenButton2.Location = new System.Drawing.Point(0, 204);
            this.GreenButton2.Name = "GreenButton2";
            this.GreenButton2.PaddingIcon = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.GreenButton2.PaddingText = new System.Windows.Forms.Padding(0);
            this.GreenButton2.Radius = 500;
            this.GreenButton2.Shape = BaseControls.GreenShape.RoundedRectangl;
            this.GreenButton2.Side = 8;
            this.GreenButton2.Size = new System.Drawing.Size(159, 70);
            this.GreenButton2.TabIndex = 9;
            this.GreenButton2.Text = "لا";
            this.GreenButton2.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.GreenButton2.TextColorIsActive = System.Drawing.Color.White;
            this.GreenButton2.Click += new System.EventHandler(this.buttonNew1_Click);
            // 
            // btnSave
            // 
            this.btnSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSave.BackgorundColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnSave.BackgroundColor = System.Drawing.Color.Empty;
            this.btnSave.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnSave.BorderColorIsActive = System.Drawing.Color.Transparent;
            this.btnSave.BorderWidth = 4;
            this.btnSave.CharSet = "f0c7";
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnSave.IconAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSave.IconColor = System.Drawing.SystemColors.ControlText;
            this.btnSave.IconColorIsActive = System.Drawing.Color.White;
            this.btnSave.IconIsShow = false;
            this.btnSave.IconSize = 15F;
            this.btnSave.IconStyle = FontAwesomeStyle.Solid;
            this.btnSave.Location = new System.Drawing.Point(333, 204);
            this.btnSave.Name = "btnSave";
            this.btnSave.PaddingIcon = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.btnSave.PaddingText = new System.Windows.Forms.Padding(0);
            this.btnSave.Radius = 500;
            this.btnSave.Shape = BaseControls.GreenShape.RoundedRectangl;
            this.btnSave.Side = 8;
            this.btnSave.Size = new System.Drawing.Size(159, 70);
            this.btnSave.TabIndex = 8;
            this.btnSave.Text = "نعم";
            this.btnSave.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnSave.TextColorIsActive = System.Drawing.Color.White;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // greenPanel1
            // 
            this.greenPanel1.BackgroundColor = System.Drawing.Color.Transparent;
            this.greenPanel1.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.greenPanel1.BorderWidth = 2;
            this.greenPanel1.Controls.Add(this.lab1);
            this.greenPanel1.Location = new System.Drawing.Point(24, 20);
            this.greenPanel1.Name = "greenPanel1";
            this.greenPanel1.PaddingText = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.greenPanel1.Radius = 10;
            this.greenPanel1.RightToLeftLayout = false;
            this.greenPanel1.Shape = BaseContaner.GreenShape.RoundedRectangl;
            this.greenPanel1.Side = 8;
            this.greenPanel1.Size = new System.Drawing.Size(442, 220);
            this.greenPanel1.TabIndex = 10;
            this.greenPanel1.TabStop = false;
            this.greenPanel1.TextAlignment = System.Drawing.ContentAlignment.TopCenter;
            // 
            // MsResult
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 30F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(252)))), ((int)(((byte)(251)))));
            this.ClientSize = new System.Drawing.Size(491, 286);
            this.Controls.Add(this.GreenButton2);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.greenPanel1);
            this.Font = new System.Drawing.Font("Cairo", 12F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.KeyPreview = true;
            this.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.Name = "MsResult";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "MsResult";
            this.Load += new System.EventHandler(this.MsResult_Load);
            this.greenPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Label lab1;
        private Green.GreenButton GreenButton2;
        private Green.GreenButton btnSave;
        private Green.GreenPanel greenPanel1;
    }
}