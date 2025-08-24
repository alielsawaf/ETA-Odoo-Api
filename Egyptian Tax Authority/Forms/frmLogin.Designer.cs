
namespace Egyptian_Tax_Authority.Forms
{
    partial class frmLogin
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmLogin));
            this.txtName = new Green.GreenTextBox();
            this.txtPassword = new Green.GreenTextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.btnClose = new Green.GreenButton();
            this.btnLogin = new Green.GreenButton();
            this.txtVersion = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label4 = new System.Windows.Forms.Label();
            this.btnWhatsapp = new Green.GreenButton();
            this.btnYoutube = new Green.GreenButton();
            this.btnFacebook = new Green.GreenButton();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // txtName
            // 
            this.txtName.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(240)))));
            this.txtName.BackgroundColorIsActive = System.Drawing.Color.White;
            this.txtName.BorderColor = System.Drawing.Color.Gainsboro;
            this.txtName.BorderIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.txtName.BorderWidth = 0;
            this.txtName.CharSet = "f007";
            this.txtName.Font = new System.Drawing.Font("Changa", 10F);
            this.txtName.IconAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.txtName.IconColor = System.Drawing.Color.Gainsboro;
            this.txtName.IconColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.txtName.IconIsShow = true;
            this.txtName.IconSize = 12F;
            this.txtName.IconStyle = FontAwesomeStyle.Solid;
            this.txtName.isDigital = false;
            this.txtName.LineColor = System.Drawing.Color.Empty;
            this.txtName.LineColorIsActive = System.Drawing.Color.Empty;
            this.txtName.Lines = new string[0];
            this.txtName.Location = new System.Drawing.Point(470, 162);
            this.txtName.Multiline = false;
            this.txtName.Name = "txtName";
            this.txtName.PaddingIcon = new System.Windows.Forms.Padding(10, 2, 20, 0);
            this.txtName.PaddingText = new System.Windows.Forms.Padding(28, 7, 28, 7);
            this.txtName.Radius = 10;
            this.txtName.ReadOnly = false;
            this.txtName.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtName.Shape = BaseControls.GreenShape.RoundedRectangl;
            this.txtName.Side = 8;
            this.txtName.Size = new System.Drawing.Size(283, 39);
            this.txtName.TabIndex = 0;
            this.txtName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtName.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.txtName.TextStyle = TextStyle.Normal;
            this.txtName.UseSystemPasswordChar = false;
            this.txtName.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(166)))), ((int)(((byte)(166)))));
            this.txtName.WaterMarkText = "User Name";
            this.txtName.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtName_KeyDown);
            // 
            // txtPassword
            // 
            this.txtPassword.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(240)))));
            this.txtPassword.BackgroundColorIsActive = System.Drawing.Color.White;
            this.txtPassword.BorderColor = System.Drawing.Color.Gainsboro;
            this.txtPassword.BorderIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.txtPassword.BorderWidth = 0;
            this.txtPassword.CharSet = "f023";
            this.txtPassword.Font = new System.Drawing.Font("Changa", 10F);
            this.txtPassword.IconAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.txtPassword.IconColor = System.Drawing.Color.Gainsboro;
            this.txtPassword.IconColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.txtPassword.IconIsShow = true;
            this.txtPassword.IconSize = 12F;
            this.txtPassword.IconStyle = FontAwesomeStyle.Solid;
            this.txtPassword.isDigital = false;
            this.txtPassword.LineColor = System.Drawing.Color.Empty;
            this.txtPassword.LineColorIsActive = System.Drawing.Color.Empty;
            this.txtPassword.Lines = new string[0];
            this.txtPassword.Location = new System.Drawing.Point(470, 231);
            this.txtPassword.Multiline = false;
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PaddingIcon = new System.Windows.Forms.Padding(10, 2, 20, 0);
            this.txtPassword.PaddingText = new System.Windows.Forms.Padding(28, 7, 28, 7);
            this.txtPassword.Radius = 10;
            this.txtPassword.ReadOnly = false;
            this.txtPassword.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtPassword.Shape = BaseControls.GreenShape.RoundedRectangl;
            this.txtPassword.Side = 8;
            this.txtPassword.Size = new System.Drawing.Size(283, 39);
            this.txtPassword.TabIndex = 1;
            this.txtPassword.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtPassword.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.txtPassword.TextStyle = TextStyle.Normal;
            this.txtPassword.UseSystemPasswordChar = true;
            this.txtPassword.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(166)))), ((int)(((byte)(166)))));
            this.txtPassword.WaterMarkText = "Password";
            this.txtPassword.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtPassword_KeyDown);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(465, 134);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(47, 26);
            this.label1.TabIndex = 22;
            this.label1.Text = "Name";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(465, 202);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(71, 26);
            this.label2.TabIndex = 22;
            this.label2.Text = "Password";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Calibri", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.label3.Location = new System.Drawing.Point(27, 19);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(160, 19);
            this.label3.TabIndex = 23;
            this.label3.Text = "Egyptian Tax Authority";
            // 
            // btnClose
            // 
            this.btnClose.BackgorundColorIsActive = System.Drawing.Color.White;
            this.btnClose.BackgroundColor = System.Drawing.Color.Empty;
            this.btnClose.BorderColor = System.Drawing.Color.Transparent;
            this.btnClose.BorderColorIsActive = System.Drawing.Color.Transparent;
            this.btnClose.BorderWidth = 1;
            this.btnClose.CharSet = "f00d";
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClose.IconAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnClose.IconColor = System.Drawing.Color.Gainsboro;
            this.btnClose.IconColorIsActive = System.Drawing.Color.Red;
            this.btnClose.IconIsShow = true;
            this.btnClose.IconSize = 15F;
            this.btnClose.IconStyle = FontAwesomeStyle.Light;
            this.btnClose.Location = new System.Drawing.Point(738, 9);
            this.btnClose.Name = "btnClose";
            this.btnClose.PaddingIcon = new System.Windows.Forms.Padding(0, 3, 0, 0);
            this.btnClose.PaddingText = new System.Windows.Forms.Padding(0, 0, 15, 0);
            this.btnClose.Radius = 10;
            this.btnClose.Shape = BaseControls.GreenShape.RoundedRectangl;
            this.btnClose.Side = 8;
            this.btnClose.Size = new System.Drawing.Size(36, 29);
            this.btnClose.TabIndex = 24;
            this.btnClose.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnClose.TextColorIsActive = System.Drawing.Color.Transparent;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnLogin
            // 
            this.btnLogin.BackgorundColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnLogin.BackgroundColor = System.Drawing.Color.White;
            this.btnLogin.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnLogin.BorderColorIsActive = System.Drawing.Color.White;
            this.btnLogin.BorderWidth = 2;
            this.btnLogin.CharSet = "f70c";
            this.btnLogin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogin.Font = new System.Drawing.Font("Changa", 10F);
            this.btnLogin.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnLogin.IconAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLogin.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnLogin.IconColorIsActive = System.Drawing.Color.White;
            this.btnLogin.IconIsShow = true;
            this.btnLogin.IconSize = 15F;
            this.btnLogin.IconStyle = FontAwesomeStyle.Solid;
            this.btnLogin.Location = new System.Drawing.Point(470, 292);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.PaddingIcon = new System.Windows.Forms.Padding(15, 3, 0, 0);
            this.btnLogin.PaddingText = new System.Windows.Forms.Padding(0);
            this.btnLogin.Radius = 10;
            this.btnLogin.Shape = BaseControls.GreenShape.RoundedRectangl;
            this.btnLogin.Side = 8;
            this.btnLogin.Size = new System.Drawing.Size(283, 41);
            this.btnLogin.TabIndex = 2;
            this.btnLogin.Text = "تسجيل الدخول";
            this.btnLogin.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnLogin.TextColorIsActive = System.Drawing.Color.White;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            // 
            // txtVersion
            // 
            this.txtVersion.AutoSize = true;
            this.txtVersion.Font = new System.Drawing.Font("Changa", 8F);
            this.txtVersion.ForeColor = System.Drawing.Color.Black;
            this.txtVersion.Location = new System.Drawing.Point(111, 38);
            this.txtVersion.Name = "txtVersion";
            this.txtVersion.Size = new System.Drawing.Size(76, 20);
            this.txtVersion.TabIndex = 28;
            this.txtVersion.Text = "Version: 2.0.0";
            this.txtVersion.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(31, 109);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(363, 250);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 29;
            this.pictureBox1.TabStop = false;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F);
            this.label4.Location = new System.Drawing.Point(464, 66);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(218, 31);
            this.label4.TabIndex = 30;
            this.label4.Text = "Welcome Back :)";
            // 
            // btnWhatsapp
            // 
            this.btnWhatsapp.BackgorundColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnWhatsapp.BackgroundColor = System.Drawing.Color.White;
            this.btnWhatsapp.BorderColor = System.Drawing.Color.Transparent;
            this.btnWhatsapp.BorderColorIsActive = System.Drawing.Color.White;
            this.btnWhatsapp.BorderWidth = 2;
            this.btnWhatsapp.CharSet = "f232";
            this.btnWhatsapp.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnWhatsapp.Font = new System.Drawing.Font("Cairo", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.btnWhatsapp.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnWhatsapp.IconAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnWhatsapp.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnWhatsapp.IconColorIsActive = System.Drawing.Color.White;
            this.btnWhatsapp.IconIsShow = true;
            this.btnWhatsapp.IconSize = 15F;
            this.btnWhatsapp.IconStyle = FontAwesomeStyle.Brand;
            this.btnWhatsapp.Location = new System.Drawing.Point(642, 348);
            this.btnWhatsapp.Name = "btnWhatsapp";
            this.btnWhatsapp.PaddingIcon = new System.Windows.Forms.Padding(0, 2, 0, 0);
            this.btnWhatsapp.PaddingText = new System.Windows.Forms.Padding(0);
            this.btnWhatsapp.Radius = 5;
            this.btnWhatsapp.Shape = BaseControls.GreenShape.RoundedRectangl;
            this.btnWhatsapp.Side = 8;
            this.btnWhatsapp.Size = new System.Drawing.Size(40, 40);
            this.btnWhatsapp.TabIndex = 31;
            this.btnWhatsapp.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnWhatsapp.TextColorIsActive = System.Drawing.Color.Transparent;
            this.btnWhatsapp.Click += new System.EventHandler(this.btnWhatsapp_Click);
            // 
            // btnYoutube
            // 
            this.btnYoutube.BackgorundColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnYoutube.BackgroundColor = System.Drawing.Color.White;
            this.btnYoutube.BorderColor = System.Drawing.Color.Transparent;
            this.btnYoutube.BorderColorIsActive = System.Drawing.Color.White;
            this.btnYoutube.BorderWidth = 2;
            this.btnYoutube.CharSet = "f167";
            this.btnYoutube.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnYoutube.Font = new System.Drawing.Font("Cairo", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.btnYoutube.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnYoutube.IconAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnYoutube.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnYoutube.IconColorIsActive = System.Drawing.Color.White;
            this.btnYoutube.IconIsShow = true;
            this.btnYoutube.IconSize = 15F;
            this.btnYoutube.IconStyle = FontAwesomeStyle.Brand;
            this.btnYoutube.Location = new System.Drawing.Point(583, 348);
            this.btnYoutube.Name = "btnYoutube";
            this.btnYoutube.PaddingIcon = new System.Windows.Forms.Padding(0, 2, 0, 0);
            this.btnYoutube.PaddingText = new System.Windows.Forms.Padding(0);
            this.btnYoutube.Radius = 5;
            this.btnYoutube.Shape = BaseControls.GreenShape.RoundedRectangl;
            this.btnYoutube.Side = 8;
            this.btnYoutube.Size = new System.Drawing.Size(40, 40);
            this.btnYoutube.TabIndex = 32;
            this.btnYoutube.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnYoutube.TextColorIsActive = System.Drawing.Color.Transparent;
            this.btnYoutube.Click += new System.EventHandler(this.btnYoutube_Click);
            // 
            // btnFacebook
            // 
            this.btnFacebook.BackgorundColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnFacebook.BackgroundColor = System.Drawing.Color.White;
            this.btnFacebook.BorderColor = System.Drawing.Color.Transparent;
            this.btnFacebook.BorderColorIsActive = System.Drawing.Color.White;
            this.btnFacebook.BorderWidth = 2;
            this.btnFacebook.CharSet = "f39e";
            this.btnFacebook.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFacebook.Font = new System.Drawing.Font("Cairo", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.btnFacebook.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnFacebook.IconAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnFacebook.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnFacebook.IconColorIsActive = System.Drawing.Color.White;
            this.btnFacebook.IconIsShow = true;
            this.btnFacebook.IconSize = 15F;
            this.btnFacebook.IconStyle = FontAwesomeStyle.Brand;
            this.btnFacebook.Location = new System.Drawing.Point(524, 348);
            this.btnFacebook.Name = "btnFacebook";
            this.btnFacebook.PaddingIcon = new System.Windows.Forms.Padding(0, 2, 0, 0);
            this.btnFacebook.PaddingText = new System.Windows.Forms.Padding(0);
            this.btnFacebook.Radius = 5;
            this.btnFacebook.Shape = BaseControls.GreenShape.RoundedRectangl;
            this.btnFacebook.Side = 8;
            this.btnFacebook.Size = new System.Drawing.Size(40, 40);
            this.btnFacebook.TabIndex = 33;
            this.btnFacebook.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnFacebook.TextColorIsActive = System.Drawing.Color.Transparent;
            this.btnFacebook.Click += new System.EventHandler(this.btnFacebook_Click);
            // 
            // frmLogin
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(786, 440);
            this.Controls.Add(this.btnWhatsapp);
            this.Controls.Add(this.btnYoutube);
            this.Controls.Add(this.btnFacebook);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.txtVersion);
            this.Controls.Add(this.btnLogin);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.txtName);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("Cairo", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.KeyPreview = true;
            this.Margin = new System.Windows.Forms.Padding(3, 6, 3, 6);
            this.Name = "frmLogin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "تسجيل الدخول";
            this.Load += new System.EventHandler(this.frmLogin_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private Green.GreenTextBox txtName;
        private Green.GreenTextBox txtPassword;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private Green.GreenButton btnClose;
        private Green.GreenButton btnLogin;
        private System.Windows.Forms.Label txtVersion;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label4;
        private Green.GreenButton btnWhatsapp;
        private Green.GreenButton btnYoutube;
        private Green.GreenButton btnFacebook;
    }
}