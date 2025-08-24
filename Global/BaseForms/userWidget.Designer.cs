
namespace Books.UI.FormsBase
{
    partial class userWidget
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.greenShapes1 = new Green.GreenShapes();
            this.greenIconAwesome1 = new Green.GreenIconAwesome();
            this.greenShapes2 = new Green.GreenShapes();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.greenShapes1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.greenShapes2)).BeginInit();
            this.SuspendLayout();
            // 
            // greenShapes1
            // 
            this.greenShapes1.BackgroundColor = System.Drawing.Color.Red;
            this.greenShapes1.BorderColor = System.Drawing.Color.Transparent;
            this.greenShapes1.BorderWidth = 0;
            this.greenShapes1.ContainerControl = this;
            this.greenShapes1.Font = new System.Drawing.Font("Cairo", 10F);
            this.greenShapes1.ForeColor = System.Drawing.Color.Black;
            this.greenShapes1.PaddingText = new System.Windows.Forms.Padding(0);
            this.greenShapes1.Radius = 20;
            this.greenShapes1.Rectangle = new System.Drawing.Rectangle(0, 0, 200, 100);
            this.greenShapes1.RotateAngle = 0F;
            this.greenShapes1.Shape = BaseContaner.GreenShape.RoundedRectangl;
            this.greenShapes1.Side = 8;
            this.greenShapes1.Text = null;
            this.greenShapes1.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // greenIconAwesome1
            // 
            this.greenIconAwesome1.BackgroundColor = System.Drawing.Color.Empty;
            this.greenIconAwesome1.BorderColor = System.Drawing.Color.Transparent;
            this.greenIconAwesome1.BorderWidth = 2;
            this.greenIconAwesome1.CharSet = "f007";
            this.greenIconAwesome1.IconAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.greenIconAwesome1.IconColor = System.Drawing.SystemColors.ControlText;
            this.greenIconAwesome1.IconSize = 20F;
            this.greenIconAwesome1.IconStyle = FontAwesomeStyle.Regular;
            this.greenIconAwesome1.Location = new System.Drawing.Point(3, 5);
            this.greenIconAwesome1.Name = "greenIconAwesome1";
            this.greenIconAwesome1.PaddingIcon = new System.Windows.Forms.Padding(0, 3, 0, 0);
            this.greenIconAwesome1.PaddingText = new System.Windows.Forms.Padding(0);
            this.greenIconAwesome1.Radius = 10;
            this.greenIconAwesome1.Shape = BaseControls.GreenShape.RoundedRectangl;
            this.greenIconAwesome1.Side = 8;
            this.greenIconAwesome1.Size = new System.Drawing.Size(59, 48);
            this.greenIconAwesome1.TabIndex = 0;
            this.greenIconAwesome1.Text = "greenIconAwesome1";
            this.greenIconAwesome1.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // greenShapes2
            // 
            this.greenShapes2.BackgroundColor = System.Drawing.Color.Transparent;
            this.greenShapes2.BorderColor = System.Drawing.Color.Transparent;
            this.greenShapes2.BorderWidth = 0;
            this.greenShapes2.ContainerControl = this;
            this.greenShapes2.Font = new System.Drawing.Font("Cairo", 10F);
            this.greenShapes2.ForeColor = System.Drawing.Color.Black;
            this.greenShapes2.PaddingText = new System.Windows.Forms.Padding(0);
            this.greenShapes2.Radius = 20;
            this.greenShapes2.Rectangle = new System.Drawing.Rectangle(0, 60, 200, 40);
            this.greenShapes2.RotateAngle = 0F;
            this.greenShapes2.Shape = BaseContaner.GreenShape.Rectangl;
            this.greenShapes2.Side = 8;
            this.greenShapes2.Text = null;
            this.greenShapes2.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Location = new System.Drawing.Point(14, 65);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(172, 31);
            this.label1.TabIndex = 1;
            this.label1.Text = "label1";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Location = new System.Drawing.Point(88, 5);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(105, 31);
            this.label2.TabIndex = 2;
            this.label2.Text = "0";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // userWidget
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.greenIconAwesome1);
            this.Font = new System.Drawing.Font("Cairo", 8F);
            this.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.Name = "userWidget";
            this.Size = new System.Drawing.Size(200, 101);
            this.Load += new System.EventHandler(this.userWidget_Load);
            ((System.ComponentModel.ISupportInitialize)(this.greenShapes1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.greenShapes2)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Green.GreenShapes greenShapes1;
        private Green.GreenIconAwesome greenIconAwesome1;
        private Green.GreenShapes greenShapes2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
    }
}
