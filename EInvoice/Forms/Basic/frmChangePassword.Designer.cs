
namespace EInvoice.Forms.Basic
{
    partial class frmChangePassword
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
            this.btnSave = new Green.GreenButton();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtNewPassword = new Green.GreenTextBox();
            this.txtOldPassword = new Green.GreenTextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtConfimPassword = new Green.GreenTextBox();
            this.txtName = new Green.GreenTextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnSave
            // 
            this.btnSave.BackgorundColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(172)))), ((int)(((byte)(89)))));
            this.btnSave.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(101)))), ((int)(((byte)(130)))));
            this.btnSave.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(163)))), ((int)(((byte)(221)))), ((int)(((byte)(203)))));
            this.btnSave.BorderColorIsActive = System.Drawing.Color.Transparent;
            this.btnSave.BorderWidth = 2;
            this.btnSave.CharSet = "f70c";
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.IconAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSave.IconColor = System.Drawing.Color.White;
            this.btnSave.IconColorIsActive = System.Drawing.Color.White;
            this.btnSave.IconIsShow = true;
            this.btnSave.IconSize = 15F;
            this.btnSave.IconStyle = FontAwesomeStyle.Solid;
            this.btnSave.Location = new System.Drawing.Point(148, 454);
            this.btnSave.Name = "btnSave";
            this.btnSave.PaddingIcon = new System.Windows.Forms.Padding(15, 3, 0, 0);
            this.btnSave.PaddingText = new System.Windows.Forms.Padding(0);
            this.btnSave.Radius = 200;
            this.btnSave.Shape = BaseControls.GreenShape.RoundedRectangl;
            this.btnSave.Side = 8;
            this.btnSave.Size = new System.Drawing.Size(308, 49);
            this.btnSave.TabIndex = 3;
            this.btnSave.Text = "حفظ";
            this.btnSave.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnSave.TextColorIsActive = System.Drawing.Color.White;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(291, 280);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(169, 26);
            this.label2.TabIndex = 26;
            this.label2.Text = "ادخل كلمة المرور الجديدة";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(289, 196);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(171, 26);
            this.label3.TabIndex = 27;
            this.label3.Text = "ادخل كلمة المرور القديمة";
            // 
            // txtNewPassword
            // 
            this.txtNewPassword.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(238)))), ((int)(((byte)(240)))));
            this.txtNewPassword.BackgroundColorIsActive = System.Drawing.Color.White;
            this.txtNewPassword.BorderColor = System.Drawing.Color.DarkGray;
            this.txtNewPassword.BorderIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(101)))), ((int)(((byte)(130)))));
            this.txtNewPassword.BorderWidth = 2;
            this.txtNewPassword.CharSet = "f023";
            this.txtNewPassword.IconAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.txtNewPassword.IconColor = System.Drawing.Color.Gainsboro;
            this.txtNewPassword.IconColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(101)))), ((int)(((byte)(130)))));
            this.txtNewPassword.IconIsShow = true;
            this.txtNewPassword.IconSize = 12F;
            this.txtNewPassword.IconStyle = FontAwesomeStyle.Solid;
            this.txtNewPassword.isDigital = false;
            this.txtNewPassword.LineColor = System.Drawing.Color.Empty;
            this.txtNewPassword.LineColorIsActive = System.Drawing.Color.Empty;
            this.txtNewPassword.Lines = new string[0];
            this.txtNewPassword.Location = new System.Drawing.Point(148, 311);
            this.txtNewPassword.Multiline = false;
            this.txtNewPassword.Name = "txtNewPassword";
            this.txtNewPassword.PaddingIcon = new System.Windows.Forms.Padding(10, 2, 20, 0);
            this.txtNewPassword.PaddingText = new System.Windows.Forms.Padding(15, 7, 15, 7);
            this.txtNewPassword.Radius = 500;
            this.txtNewPassword.ReadOnly = false;
            this.txtNewPassword.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtNewPassword.Shape = BaseControls.GreenShape.RoundedRectangl;
            this.txtNewPassword.Side = 8;
            this.txtNewPassword.Size = new System.Drawing.Size(308, 43);
            this.txtNewPassword.TabIndex = 1;
            this.txtNewPassword.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtNewPassword.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.txtNewPassword.TextStyle = TextStyle.Normal;
            this.txtNewPassword.UseSystemPasswordChar = true;
            this.txtNewPassword.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(166)))), ((int)(((byte)(166)))));
            this.txtNewPassword.WaterMarkText = "ادخل كلمة المرور الجديدة";
            // 
            // txtOldPassword
            // 
            this.txtOldPassword.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(238)))), ((int)(((byte)(240)))));
            this.txtOldPassword.BackgroundColorIsActive = System.Drawing.Color.White;
            this.txtOldPassword.BorderColor = System.Drawing.Color.DarkGray;
            this.txtOldPassword.BorderIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(101)))), ((int)(((byte)(130)))));
            this.txtOldPassword.BorderWidth = 2;
            this.txtOldPassword.CharSet = "f023";
            this.txtOldPassword.IconAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.txtOldPassword.IconColor = System.Drawing.Color.Gainsboro;
            this.txtOldPassword.IconColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(101)))), ((int)(((byte)(130)))));
            this.txtOldPassword.IconIsShow = true;
            this.txtOldPassword.IconSize = 12F;
            this.txtOldPassword.IconStyle = FontAwesomeStyle.Solid;
            this.txtOldPassword.isDigital = false;
            this.txtOldPassword.LineColor = System.Drawing.Color.Empty;
            this.txtOldPassword.LineColorIsActive = System.Drawing.Color.Empty;
            this.txtOldPassword.Lines = new string[0];
            this.txtOldPassword.Location = new System.Drawing.Point(148, 227);
            this.txtOldPassword.Multiline = false;
            this.txtOldPassword.Name = "txtOldPassword";
            this.txtOldPassword.PaddingIcon = new System.Windows.Forms.Padding(10, 2, 20, 0);
            this.txtOldPassword.PaddingText = new System.Windows.Forms.Padding(15, 7, 15, 7);
            this.txtOldPassword.Radius = 500;
            this.txtOldPassword.ReadOnly = false;
            this.txtOldPassword.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtOldPassword.Shape = BaseControls.GreenShape.RoundedRectangl;
            this.txtOldPassword.Side = 8;
            this.txtOldPassword.Size = new System.Drawing.Size(308, 43);
            this.txtOldPassword.TabIndex = 0;
            this.txtOldPassword.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtOldPassword.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.txtOldPassword.TextStyle = TextStyle.Normal;
            this.txtOldPassword.UseSystemPasswordChar = true;
            this.txtOldPassword.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(166)))), ((int)(((byte)(166)))));
            this.txtOldPassword.WaterMarkText = "ادخل كلمة المرور القديمة";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(314, 364);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(145, 26);
            this.label4.TabIndex = 29;
            this.label4.Text = "اعد ادخال كلمة المرور";
            // 
            // txtConfimPassword
            // 
            this.txtConfimPassword.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(238)))), ((int)(((byte)(240)))));
            this.txtConfimPassword.BackgroundColorIsActive = System.Drawing.Color.White;
            this.txtConfimPassword.BorderColor = System.Drawing.Color.DarkGray;
            this.txtConfimPassword.BorderIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(101)))), ((int)(((byte)(130)))));
            this.txtConfimPassword.BorderWidth = 2;
            this.txtConfimPassword.CharSet = "f023";
            this.txtConfimPassword.IconAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.txtConfimPassword.IconColor = System.Drawing.Color.Gainsboro;
            this.txtConfimPassword.IconColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(101)))), ((int)(((byte)(130)))));
            this.txtConfimPassword.IconIsShow = true;
            this.txtConfimPassword.IconSize = 12F;
            this.txtConfimPassword.IconStyle = FontAwesomeStyle.Solid;
            this.txtConfimPassword.isDigital = false;
            this.txtConfimPassword.LineColor = System.Drawing.Color.Empty;
            this.txtConfimPassword.LineColorIsActive = System.Drawing.Color.Empty;
            this.txtConfimPassword.Lines = new string[0];
            this.txtConfimPassword.Location = new System.Drawing.Point(148, 395);
            this.txtConfimPassword.Multiline = false;
            this.txtConfimPassword.Name = "txtConfimPassword";
            this.txtConfimPassword.PaddingIcon = new System.Windows.Forms.Padding(10, 2, 20, 0);
            this.txtConfimPassword.PaddingText = new System.Windows.Forms.Padding(15, 7, 15, 7);
            this.txtConfimPassword.Radius = 500;
            this.txtConfimPassword.ReadOnly = false;
            this.txtConfimPassword.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtConfimPassword.Shape = BaseControls.GreenShape.RoundedRectangl;
            this.txtConfimPassword.Side = 8;
            this.txtConfimPassword.Size = new System.Drawing.Size(308, 43);
            this.txtConfimPassword.TabIndex = 2;
            this.txtConfimPassword.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtConfimPassword.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.txtConfimPassword.TextStyle = TextStyle.Normal;
            this.txtConfimPassword.UseSystemPasswordChar = true;
            this.txtConfimPassword.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(166)))), ((int)(((byte)(166)))));
            this.txtConfimPassword.WaterMarkText = "اعد ادخال كلمة المرور";
            // 
            // txtName
            // 
            this.txtName.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(238)))), ((int)(((byte)(240)))));
            this.txtName.BackgroundColorIsActive = System.Drawing.Color.White;
            this.txtName.BorderColor = System.Drawing.Color.DarkGray;
            this.txtName.BorderIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(101)))), ((int)(((byte)(130)))));
            this.txtName.BorderWidth = 2;
            this.txtName.CharSet = "f007";
            this.txtName.IconAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.txtName.IconColor = System.Drawing.Color.Gainsboro;
            this.txtName.IconColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(101)))), ((int)(((byte)(130)))));
            this.txtName.IconIsShow = true;
            this.txtName.IconSize = 12F;
            this.txtName.IconStyle = FontAwesomeStyle.Solid;
            this.txtName.isDigital = false;
            this.txtName.LineColor = System.Drawing.Color.Empty;
            this.txtName.LineColorIsActive = System.Drawing.Color.Empty;
            this.txtName.Lines = new string[0];
            this.txtName.Location = new System.Drawing.Point(150, 150);
            this.txtName.Multiline = false;
            this.txtName.Name = "txtName";
            this.txtName.PaddingIcon = new System.Windows.Forms.Padding(10, 2, 20, 0);
            this.txtName.PaddingText = new System.Windows.Forms.Padding(15, 7, 15, 7);
            this.txtName.Radius = 500;
            this.txtName.ReadOnly = false;
            this.txtName.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtName.Shape = BaseControls.GreenShape.RoundedRectangl;
            this.txtName.Side = 8;
            this.txtName.Size = new System.Drawing.Size(308, 43);
            this.txtName.TabIndex = 0;
            this.txtName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtName.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.txtName.TextStyle = TextStyle.Normal;
            this.txtName.UseSystemPasswordChar = false;
            this.txtName.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(166)))), ((int)(((byte)(166)))));
            this.txtName.WaterMarkText = "اسم المستخدم";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(355, 121);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(104, 26);
            this.label5.TabIndex = 27;
            this.label5.Text = "اسم المستخدم";
            // 
            // frmChangePassword
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 24F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(608, 540);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtConfimPassword);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.txtNewPassword);
            this.Controls.Add(this.txtOldPassword);
            this.Margin = new System.Windows.Forms.Padding(3, 7, 3, 7);
            this.Name = "frmChangePassword";
            this.Text = "تعديل المستخدم";
            this.Load += new System.EventHandler(this.frmChangePassword_Load);
            this.Controls.SetChildIndex(this.txtOldPassword, 0);
            this.Controls.SetChildIndex(this.txtNewPassword, 0);
            this.Controls.SetChildIndex(this.txtName, 0);
            this.Controls.SetChildIndex(this.label3, 0);
            this.Controls.SetChildIndex(this.label5, 0);
            this.Controls.SetChildIndex(this.label2, 0);
            this.Controls.SetChildIndex(this.btnSave, 0);
            this.Controls.SetChildIndex(this.txtConfimPassword, 0);
            this.Controls.SetChildIndex(this.label4, 0);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Green.GreenButton btnSave;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private Green.GreenTextBox txtNewPassword;
        private Green.GreenTextBox txtOldPassword;
        private System.Windows.Forms.Label label4;
        private Green.GreenTextBox txtConfimPassword;
        private Green.GreenTextBox txtName;
        private System.Windows.Forms.Label label5;
    }
}