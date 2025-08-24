
namespace EInvoice.Forms.Basic
{
    partial class frmCreateCodeItem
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            this.greenPanel1 = new Green.GreenPanel();
            this.greenLabel2 = new Green.GreenLabel();
            this.btnAddRow = new Green.GreenButton();
            this.label8 = new System.Windows.Forms.Label();
            this.rbGS1 = new Green.GreenRadioButton();
            this.rbEGS = new Green.GreenRadioButton();
            this.txtDescriptionE = new Green.GreenTextBox();
            this.txtDescriptionA = new Green.GreenTextBox();
            this.txtItemNameE = new Green.GreenTextBox();
            this.txtItemNameA = new Green.GreenTextBox();
            this.txtItemCode = new Green.GreenTextBox();
            this.txtParentCode = new Green.GreenTextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.greenPanel2 = new Green.GreenPanel();
            this.greenLabel1 = new Green.GreenLabel();
            this.dgv = new Green.GreenDataGrid();
            this.codeType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.parentCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.itemCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.codeName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.codeNameA = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.description = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.descriptionA = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Delete = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnSubmit = new Green.GreenButton();
            this.btnSatuts = new Green.GreenButton();
            this.label9 = new System.Windows.Forms.Label();
            this.greenPanel1.SuspendLayout();
            this.greenPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
            this.SuspendLayout();
            // 
            // greenPanel1
            // 
            this.greenPanel1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.greenPanel1.BackgroundColor = System.Drawing.Color.Transparent;
            this.greenPanel1.BorderColor = System.Drawing.Color.Black;
            this.greenPanel1.BorderWidth = 1;
            this.greenPanel1.Controls.Add(this.greenLabel2);
            this.greenPanel1.Controls.Add(this.btnAddRow);
            this.greenPanel1.Controls.Add(this.label8);
            this.greenPanel1.Controls.Add(this.rbGS1);
            this.greenPanel1.Controls.Add(this.rbEGS);
            this.greenPanel1.Controls.Add(this.txtDescriptionE);
            this.greenPanel1.Controls.Add(this.txtDescriptionA);
            this.greenPanel1.Controls.Add(this.txtItemNameE);
            this.greenPanel1.Controls.Add(this.txtItemNameA);
            this.greenPanel1.Controls.Add(this.txtItemCode);
            this.greenPanel1.Controls.Add(this.txtParentCode);
            this.greenPanel1.Controls.Add(this.label6);
            this.greenPanel1.Controls.Add(this.label5);
            this.greenPanel1.Controls.Add(this.label4);
            this.greenPanel1.Controls.Add(this.label3);
            this.greenPanel1.Controls.Add(this.label7);
            this.greenPanel1.Controls.Add(this.label2);
            this.greenPanel1.Location = new System.Drawing.Point(555, 55);
            this.greenPanel1.Name = "greenPanel1";
            this.greenPanel1.PaddingText = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.greenPanel1.Radius = 10;
            this.greenPanel1.RightToLeftLayout = false;
            this.greenPanel1.Shape = BaseContaner.GreenShape.Rectangl;
            this.greenPanel1.Side = 8;
            this.greenPanel1.Size = new System.Drawing.Size(452, 485);
            this.greenPanel1.TabIndex = 10;
            this.greenPanel1.TabStop = false;
            this.greenPanel1.TextAlignment = System.Drawing.ContentAlignment.TopCenter;
            // 
            // greenLabel2
            // 
            this.greenLabel2.BackgroundColor = System.Drawing.Color.Empty;
            this.greenLabel2.BorderColor = System.Drawing.Color.Transparent;
            this.greenLabel2.BorderWidth = 0;
            this.greenLabel2.CenterPoint = new System.Drawing.Point(20, 10);
            this.greenLabel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.greenLabel2.ForeColor = System.Drawing.Color.White;
            this.greenLabel2.GammaCorrection = false;
            this.greenLabel2.Gradient = new System.Drawing.Color[] {
        System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222))))),
        System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))))};
            this.greenLabel2.GradientStyle = Green.GreenLabel.GradientStyleMyEnum.Linear;
            this.greenLabel2.LinearGradientMode = System.Drawing.Drawing2D.LinearGradientMode.Horizontal;
            this.greenLabel2.Location = new System.Drawing.Point(0, 0);
            this.greenLabel2.Name = "greenLabel2";
            this.greenLabel2.PaddingText = new System.Windows.Forms.Padding(0);
            this.greenLabel2.Radius = 10;
            this.greenLabel2.Shape = BaseControls.GreenShape.Rectangl;
            this.greenLabel2.Side = 8;
            this.greenLabel2.Size = new System.Drawing.Size(452, 31);
            this.greenLabel2.SizeRec = new System.Drawing.Size(50, 200);
            this.greenLabel2.TabIndex = 5;
            this.greenLabel2.Text = "تكويد صنف جديد";
            this.greenLabel2.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.greenLabel2.WrapModes = System.Drawing.Drawing2D.WrapMode.Tile;
            // 
            // btnAddRow
            // 
            this.btnAddRow.BackgorundColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnAddRow.BackgroundColor = System.Drawing.Color.Empty;
            this.btnAddRow.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnAddRow.BorderColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnAddRow.BorderWidth = 1;
            this.btnAddRow.CharSet = "f055";
            this.btnAddRow.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddRow.Font = new System.Drawing.Font("Changa", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddRow.IconAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAddRow.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnAddRow.IconColorIsActive = System.Drawing.Color.White;
            this.btnAddRow.IconIsShow = true;
            this.btnAddRow.IconSize = 15F;
            this.btnAddRow.IconStyle = FontAwesomeStyle.Regular;
            this.btnAddRow.Location = new System.Drawing.Point(27, 437);
            this.btnAddRow.Name = "btnAddRow";
            this.btnAddRow.PaddingIcon = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.btnAddRow.PaddingText = new System.Windows.Forms.Padding(0);
            this.btnAddRow.Radius = 10;
            this.btnAddRow.Shape = BaseControls.GreenShape.RoundedRectangl;
            this.btnAddRow.Side = 8;
            this.btnAddRow.Size = new System.Drawing.Size(259, 40);
            this.btnAddRow.TabIndex = 4;
            this.btnAddRow.Text = "اضافة";
            this.btnAddRow.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnAddRow.TextColorIsActive = System.Drawing.Color.White;
            this.btnAddRow.Click += new System.EventHandler(this.btnAddRow_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(303, 278);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(123, 26);
            this.label8.TabIndex = 3;
            this.label8.Text = "اسم الصنف انجليزي";
            // 
            // rbGS1
            // 
            this.rbGS1.BackgroundColor = System.Drawing.Color.Gray;
            this.rbGS1.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.rbGS1.BorderWidth = 2;
            this.rbGS1.CharSet = "f007";
            this.rbGS1.Checked = false;
            this.rbGS1.CheckedColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.rbGS1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.rbGS1.IconAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.rbGS1.IconColor = System.Drawing.SystemColors.ControlText;
            this.rbGS1.IconSize = 20F;
            this.rbGS1.IconStyle = FontAwesomeStyle.Solid;
            this.rbGS1.Location = new System.Drawing.Point(21, 53);
            this.rbGS1.Name = "rbGS1";
            this.rbGS1.PaddingIcon = new System.Windows.Forms.Padding(0, 3, 0, 0);
            this.rbGS1.PaddingText = new System.Windows.Forms.Padding(0);
            this.rbGS1.Radius = 16;
            this.rbGS1.Shape = BaseControls.GreenShape.Polygon;
            this.rbGS1.Side = 8;
            this.rbGS1.Size = new System.Drawing.Size(103, 40);
            this.rbGS1.Style = Green.GreenCheckBox.MyEnum2.Circal;
            this.rbGS1.TabIndex = 2;
            this.rbGS1.Text = "GS1";
            this.rbGS1.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.rbGS1.UnCheckedColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.rbGS1.Visible = false;
            // 
            // rbEGS
            // 
            this.rbEGS.BackgroundColor = System.Drawing.Color.Gray;
            this.rbEGS.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.rbEGS.BorderWidth = 2;
            this.rbEGS.CharSet = "f007";
            this.rbEGS.Checked = true;
            this.rbEGS.CheckedColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.rbEGS.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.rbEGS.IconAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.rbEGS.IconColor = System.Drawing.SystemColors.ControlText;
            this.rbEGS.IconSize = 20F;
            this.rbEGS.IconStyle = FontAwesomeStyle.Solid;
            this.rbEGS.Location = new System.Drawing.Point(183, 53);
            this.rbEGS.Name = "rbEGS";
            this.rbEGS.PaddingIcon = new System.Windows.Forms.Padding(0, 3, 0, 0);
            this.rbEGS.PaddingText = new System.Windows.Forms.Padding(0);
            this.rbEGS.Radius = 16;
            this.rbEGS.Shape = BaseControls.GreenShape.Polygon;
            this.rbEGS.Side = 8;
            this.rbEGS.Size = new System.Drawing.Size(103, 40);
            this.rbEGS.Style = Green.GreenCheckBox.MyEnum2.Circal;
            this.rbEGS.TabIndex = 2;
            this.rbEGS.Text = "EGS";
            this.rbEGS.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.rbEGS.UnCheckedColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            // 
            // txtDescriptionE
            // 
            this.txtDescriptionE.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(238)))), ((int)(((byte)(240)))));
            this.txtDescriptionE.BackgroundColorIsActive = System.Drawing.Color.White;
            this.txtDescriptionE.BorderColor = System.Drawing.Color.DarkGray;
            this.txtDescriptionE.BorderIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.txtDescriptionE.BorderWidth = 1;
            this.txtDescriptionE.CharSet = "f007";
            this.txtDescriptionE.IconAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.txtDescriptionE.IconColor = System.Drawing.Color.Gainsboro;
            this.txtDescriptionE.IconColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.txtDescriptionE.IconIsShow = false;
            this.txtDescriptionE.IconSize = 12F;
            this.txtDescriptionE.IconStyle = FontAwesomeStyle.Solid;
            this.txtDescriptionE.isDigital = false;
            this.txtDescriptionE.LineColor = System.Drawing.Color.Empty;
            this.txtDescriptionE.LineColorIsActive = System.Drawing.Color.Empty;
            this.txtDescriptionE.Lines = new string[0];
            this.txtDescriptionE.Location = new System.Drawing.Point(27, 384);
            this.txtDescriptionE.Multiline = false;
            this.txtDescriptionE.Name = "txtDescriptionE";
            this.txtDescriptionE.PaddingIcon = new System.Windows.Forms.Padding(10, 2, 20, 0);
            this.txtDescriptionE.PaddingText = new System.Windows.Forms.Padding(15, 7, 15, 7);
            this.txtDescriptionE.Radius = 500;
            this.txtDescriptionE.ReadOnly = false;
            this.txtDescriptionE.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtDescriptionE.Shape = BaseControls.GreenShape.Rectangl;
            this.txtDescriptionE.Side = 8;
            this.txtDescriptionE.Size = new System.Drawing.Size(259, 41);
            this.txtDescriptionE.TabIndex = 1;
            this.txtDescriptionE.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtDescriptionE.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.txtDescriptionE.TextStyle = TextStyle.Normal;
            this.txtDescriptionE.UseSystemPasswordChar = false;
            this.txtDescriptionE.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(166)))), ((int)(((byte)(166)))));
            this.txtDescriptionE.WaterMarkText = "وصف للمنتج انجليزي";
            // 
            // txtDescriptionA
            // 
            this.txtDescriptionA.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(238)))), ((int)(((byte)(240)))));
            this.txtDescriptionA.BackgroundColorIsActive = System.Drawing.Color.White;
            this.txtDescriptionA.BorderColor = System.Drawing.Color.DarkGray;
            this.txtDescriptionA.BorderIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.txtDescriptionA.BorderWidth = 1;
            this.txtDescriptionA.CharSet = "f007";
            this.txtDescriptionA.IconAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.txtDescriptionA.IconColor = System.Drawing.Color.Gainsboro;
            this.txtDescriptionA.IconColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.txtDescriptionA.IconIsShow = false;
            this.txtDescriptionA.IconSize = 12F;
            this.txtDescriptionA.IconStyle = FontAwesomeStyle.Solid;
            this.txtDescriptionA.isDigital = false;
            this.txtDescriptionA.LineColor = System.Drawing.Color.Empty;
            this.txtDescriptionA.LineColorIsActive = System.Drawing.Color.Empty;
            this.txtDescriptionA.Lines = new string[0];
            this.txtDescriptionA.Location = new System.Drawing.Point(27, 327);
            this.txtDescriptionA.Multiline = false;
            this.txtDescriptionA.Name = "txtDescriptionA";
            this.txtDescriptionA.PaddingIcon = new System.Windows.Forms.Padding(10, 2, 20, 0);
            this.txtDescriptionA.PaddingText = new System.Windows.Forms.Padding(15, 7, 15, 7);
            this.txtDescriptionA.Radius = 500;
            this.txtDescriptionA.ReadOnly = false;
            this.txtDescriptionA.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtDescriptionA.Shape = BaseControls.GreenShape.Rectangl;
            this.txtDescriptionA.Side = 8;
            this.txtDescriptionA.Size = new System.Drawing.Size(259, 41);
            this.txtDescriptionA.TabIndex = 1;
            this.txtDescriptionA.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtDescriptionA.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.txtDescriptionA.TextStyle = TextStyle.Normal;
            this.txtDescriptionA.UseSystemPasswordChar = false;
            this.txtDescriptionA.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(166)))), ((int)(((byte)(166)))));
            this.txtDescriptionA.WaterMarkText = "وصف للمنتج عربي";
            // 
            // txtItemNameE
            // 
            this.txtItemNameE.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(238)))), ((int)(((byte)(240)))));
            this.txtItemNameE.BackgroundColorIsActive = System.Drawing.Color.White;
            this.txtItemNameE.BorderColor = System.Drawing.Color.DarkGray;
            this.txtItemNameE.BorderIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.txtItemNameE.BorderWidth = 1;
            this.txtItemNameE.CharSet = "f007";
            this.txtItemNameE.IconAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.txtItemNameE.IconColor = System.Drawing.Color.Gainsboro;
            this.txtItemNameE.IconColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.txtItemNameE.IconIsShow = false;
            this.txtItemNameE.IconSize = 12F;
            this.txtItemNameE.IconStyle = FontAwesomeStyle.Solid;
            this.txtItemNameE.isDigital = false;
            this.txtItemNameE.LineColor = System.Drawing.Color.Empty;
            this.txtItemNameE.LineColorIsActive = System.Drawing.Color.Empty;
            this.txtItemNameE.Lines = new string[0];
            this.txtItemNameE.Location = new System.Drawing.Point(27, 270);
            this.txtItemNameE.Multiline = false;
            this.txtItemNameE.Name = "txtItemNameE";
            this.txtItemNameE.PaddingIcon = new System.Windows.Forms.Padding(10, 2, 20, 0);
            this.txtItemNameE.PaddingText = new System.Windows.Forms.Padding(15, 7, 15, 7);
            this.txtItemNameE.Radius = 500;
            this.txtItemNameE.ReadOnly = false;
            this.txtItemNameE.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtItemNameE.Shape = BaseControls.GreenShape.Rectangl;
            this.txtItemNameE.Side = 8;
            this.txtItemNameE.Size = new System.Drawing.Size(259, 41);
            this.txtItemNameE.TabIndex = 1;
            this.txtItemNameE.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtItemNameE.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.txtItemNameE.TextStyle = TextStyle.Normal;
            this.txtItemNameE.UseSystemPasswordChar = false;
            this.txtItemNameE.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(166)))), ((int)(((byte)(166)))));
            this.txtItemNameE.WaterMarkText = "اسم الصنف انجليزي";
            // 
            // txtItemNameA
            // 
            this.txtItemNameA.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(238)))), ((int)(((byte)(240)))));
            this.txtItemNameA.BackgroundColorIsActive = System.Drawing.Color.White;
            this.txtItemNameA.BorderColor = System.Drawing.Color.DarkGray;
            this.txtItemNameA.BorderIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.txtItemNameA.BorderWidth = 1;
            this.txtItemNameA.CharSet = "f007";
            this.txtItemNameA.IconAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.txtItemNameA.IconColor = System.Drawing.Color.Gainsboro;
            this.txtItemNameA.IconColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.txtItemNameA.IconIsShow = false;
            this.txtItemNameA.IconSize = 12F;
            this.txtItemNameA.IconStyle = FontAwesomeStyle.Solid;
            this.txtItemNameA.isDigital = false;
            this.txtItemNameA.LineColor = System.Drawing.Color.Empty;
            this.txtItemNameA.LineColorIsActive = System.Drawing.Color.Empty;
            this.txtItemNameA.Lines = new string[0];
            this.txtItemNameA.Location = new System.Drawing.Point(27, 213);
            this.txtItemNameA.Multiline = false;
            this.txtItemNameA.Name = "txtItemNameA";
            this.txtItemNameA.PaddingIcon = new System.Windows.Forms.Padding(10, 2, 20, 0);
            this.txtItemNameA.PaddingText = new System.Windows.Forms.Padding(15, 7, 15, 7);
            this.txtItemNameA.Radius = 500;
            this.txtItemNameA.ReadOnly = false;
            this.txtItemNameA.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtItemNameA.Shape = BaseControls.GreenShape.Rectangl;
            this.txtItemNameA.Side = 8;
            this.txtItemNameA.Size = new System.Drawing.Size(259, 41);
            this.txtItemNameA.TabIndex = 1;
            this.txtItemNameA.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtItemNameA.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.txtItemNameA.TextStyle = TextStyle.Normal;
            this.txtItemNameA.UseSystemPasswordChar = false;
            this.txtItemNameA.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(166)))), ((int)(((byte)(166)))));
            this.txtItemNameA.WaterMarkText = "اسم الصنف عربي";
            // 
            // txtItemCode
            // 
            this.txtItemCode.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(238)))), ((int)(((byte)(240)))));
            this.txtItemCode.BackgroundColorIsActive = System.Drawing.Color.White;
            this.txtItemCode.BorderColor = System.Drawing.Color.DarkGray;
            this.txtItemCode.BorderIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.txtItemCode.BorderWidth = 1;
            this.txtItemCode.CharSet = "f007";
            this.txtItemCode.IconAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.txtItemCode.IconColor = System.Drawing.Color.Gainsboro;
            this.txtItemCode.IconColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.txtItemCode.IconIsShow = false;
            this.txtItemCode.IconSize = 12F;
            this.txtItemCode.IconStyle = FontAwesomeStyle.Solid;
            this.txtItemCode.isDigital = false;
            this.txtItemCode.LineColor = System.Drawing.Color.Empty;
            this.txtItemCode.LineColorIsActive = System.Drawing.Color.Empty;
            this.txtItemCode.Lines = new string[0];
            this.txtItemCode.Location = new System.Drawing.Point(27, 156);
            this.txtItemCode.Multiline = false;
            this.txtItemCode.Name = "txtItemCode";
            this.txtItemCode.PaddingIcon = new System.Windows.Forms.Padding(10, 2, 20, 0);
            this.txtItemCode.PaddingText = new System.Windows.Forms.Padding(15, 7, 15, 7);
            this.txtItemCode.Radius = 500;
            this.txtItemCode.ReadOnly = false;
            this.txtItemCode.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtItemCode.Shape = BaseControls.GreenShape.Rectangl;
            this.txtItemCode.Side = 8;
            this.txtItemCode.Size = new System.Drawing.Size(259, 41);
            this.txtItemCode.TabIndex = 1;
            this.txtItemCode.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtItemCode.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.txtItemCode.TextStyle = TextStyle.Normal;
            this.txtItemCode.UseSystemPasswordChar = false;
            this.txtItemCode.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(166)))), ((int)(((byte)(166)))));
            this.txtItemCode.WaterMarkText = "EG-674859545-123456784";
            // 
            // txtParentCode
            // 
            this.txtParentCode.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(238)))), ((int)(((byte)(240)))));
            this.txtParentCode.BackgroundColorIsActive = System.Drawing.Color.White;
            this.txtParentCode.BorderColor = System.Drawing.Color.DarkGray;
            this.txtParentCode.BorderIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.txtParentCode.BorderWidth = 1;
            this.txtParentCode.CharSet = "f007";
            this.txtParentCode.IconAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.txtParentCode.IconColor = System.Drawing.Color.Gainsboro;
            this.txtParentCode.IconColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.txtParentCode.IconIsShow = false;
            this.txtParentCode.IconSize = 12F;
            this.txtParentCode.IconStyle = FontAwesomeStyle.Solid;
            this.txtParentCode.isDigital = false;
            this.txtParentCode.LineColor = System.Drawing.Color.Empty;
            this.txtParentCode.LineColorIsActive = System.Drawing.Color.Empty;
            this.txtParentCode.Lines = new string[0];
            this.txtParentCode.Location = new System.Drawing.Point(27, 99);
            this.txtParentCode.Multiline = false;
            this.txtParentCode.Name = "txtParentCode";
            this.txtParentCode.PaddingIcon = new System.Windows.Forms.Padding(10, 2, 20, 0);
            this.txtParentCode.PaddingText = new System.Windows.Forms.Padding(15, 7, 15, 7);
            this.txtParentCode.Radius = 500;
            this.txtParentCode.ReadOnly = false;
            this.txtParentCode.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtParentCode.Shape = BaseControls.GreenShape.Rectangl;
            this.txtParentCode.Side = 8;
            this.txtParentCode.Size = new System.Drawing.Size(259, 41);
            this.txtParentCode.TabIndex = 1;
            this.txtParentCode.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtParentCode.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.txtParentCode.TextStyle = TextStyle.Normal;
            this.txtParentCode.UseSystemPasswordChar = false;
            this.txtParentCode.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(166)))), ((int)(((byte)(166)))));
            this.txtParentCode.WaterMarkText = "كود الصنف الاساسي ";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(295, 392);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(126, 26);
            this.label6.TabIndex = 0;
            this.label6.Text = "وصف للمنتج انجليزي";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(311, 335);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(114, 26);
            this.label5.TabIndex = 0;
            this.label5.Text = "وصف للمنتج عربي";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(319, 221);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(111, 26);
            this.label4.TabIndex = 0;
            this.label4.Text = "اسم الصنف عربي";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(343, 164);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(87, 26);
            this.label3.TabIndex = 0;
            this.label3.Text = "تكويد الصنف";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(365, 60);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(71, 26);
            this.label7.TabIndex = 0;
            this.label7.Text = "نوع الكود";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(298, 107);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(138, 26);
            this.label2.TabIndex = 0;
            this.label2.Text = "كود الصنف الاساسي";
            // 
            // greenPanel2
            // 
            this.greenPanel2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.greenPanel2.BackgroundColor = System.Drawing.Color.Transparent;
            this.greenPanel2.BorderColor = System.Drawing.Color.Black;
            this.greenPanel2.BorderWidth = 1;
            this.greenPanel2.Controls.Add(this.greenLabel1);
            this.greenPanel2.Controls.Add(this.dgv);
            this.greenPanel2.Location = new System.Drawing.Point(3, 55);
            this.greenPanel2.Name = "greenPanel2";
            this.greenPanel2.PaddingText = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.greenPanel2.Radius = 10;
            this.greenPanel2.RightToLeftLayout = false;
            this.greenPanel2.Shape = BaseContaner.GreenShape.Rectangl;
            this.greenPanel2.Side = 8;
            this.greenPanel2.Size = new System.Drawing.Size(548, 437);
            this.greenPanel2.TabIndex = 11;
            this.greenPanel2.TabStop = false;
            this.greenPanel2.TextAlignment = System.Drawing.ContentAlignment.TopCenter;
            // 
            // greenLabel1
            // 
            this.greenLabel1.BackgroundColor = System.Drawing.Color.Empty;
            this.greenLabel1.BorderColor = System.Drawing.Color.Transparent;
            this.greenLabel1.BorderWidth = 0;
            this.greenLabel1.CenterPoint = new System.Drawing.Point(20, 10);
            this.greenLabel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.greenLabel1.ForeColor = System.Drawing.Color.White;
            this.greenLabel1.GammaCorrection = false;
            this.greenLabel1.Gradient = new System.Drawing.Color[] {
        System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222))))),
        System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))))};
            this.greenLabel1.GradientStyle = Green.GreenLabel.GradientStyleMyEnum.Linear;
            this.greenLabel1.LinearGradientMode = System.Drawing.Drawing2D.LinearGradientMode.Horizontal;
            this.greenLabel1.Location = new System.Drawing.Point(0, 0);
            this.greenLabel1.Name = "greenLabel1";
            this.greenLabel1.PaddingText = new System.Windows.Forms.Padding(0);
            this.greenLabel1.Radius = 10;
            this.greenLabel1.Shape = BaseControls.GreenShape.Rectangl;
            this.greenLabel1.Side = 8;
            this.greenLabel1.Size = new System.Drawing.Size(548, 31);
            this.greenLabel1.SizeRec = new System.Drawing.Size(50, 200);
            this.greenLabel1.TabIndex = 2;
            this.greenLabel1.Text = "الاصناف";
            this.greenLabel1.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.greenLabel1.WrapModes = System.Drawing.Drawing2D.WrapMode.Tile;
            // 
            // dgv
            // 
            this.dgv.AllowUserToAddRows = false;
            this.dgv.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(172)))), ((int)(((byte)(89)))));
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(172)))), ((int)(((byte)(89)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White;
            this.dgv.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgv.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgv.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(252)))), ((int)(((byte)(251)))));
            this.dgv.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgv.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Changa", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Padding = new System.Windows.Forms.Padding(5);
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.codeType,
            this.parentCode,
            this.itemCode,
            this.codeName,
            this.codeNameA,
            this.description,
            this.descriptionA,
            this.Delete});
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Changa", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgv.EnableHeadersVisualStyles = false;
            this.dgv.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(176)))), ((int)(((byte)(234)))), ((int)(((byte)(205)))));
            this.dgv.Location = new System.Drawing.Point(9, 37);
            this.dgv.MultiSelect = false;
            this.dgv.Name = "dgv";
            this.dgv.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.dgv.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(172)))), ((int)(((byte)(89)))));
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Changa", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(172)))), ((int)(((byte)(89)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(32)))), ((int)(((byte)(43)))));
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.dgv.RowHeadersVisible = false;
            this.dgv.RowHeadersWidth = 50;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(172)))), ((int)(((byte)(89)))));
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(172)))), ((int)(((byte)(89)))));
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.White;
            this.dgv.RowsDefaultCellStyle = dataGridViewCellStyle5;
            this.dgv.RowTemplate.Height = 55;
            this.dgv.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv.Size = new System.Drawing.Size(533, 397);
            this.dgv.TabIndex = 1;
            this.dgv.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_CellClick);
            this.dgv.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_CellContentClick);
            this.dgv.DoubleClick += new System.EventHandler(this.dgv_DoubleClick);
            // 
            // codeType
            // 
            this.codeType.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.codeType.HeaderText = "نوع الكود";
            this.codeType.MinimumWidth = 6;
            this.codeType.Name = "codeType";
            this.codeType.Width = 104;
            // 
            // parentCode
            // 
            this.parentCode.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.parentCode.HeaderText = "الكود الاساسي";
            this.parentCode.MinimumWidth = 75;
            this.parentCode.Name = "parentCode";
            this.parentCode.Width = 138;
            // 
            // itemCode
            // 
            this.itemCode.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.itemCode.HeaderText = "التكويد";
            this.itemCode.MinimumWidth = 70;
            this.itemCode.Name = "itemCode";
            this.itemCode.Width = 87;
            // 
            // codeName
            // 
            this.codeName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.codeName.HeaderText = "الصنف E";
            this.codeName.MinimumWidth = 70;
            this.codeName.Name = "codeName";
            this.codeName.Width = 93;
            // 
            // codeNameA
            // 
            this.codeNameA.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.codeNameA.HeaderText = "الصنف ar";
            this.codeNameA.MinimumWidth = 70;
            this.codeNameA.Name = "codeNameA";
            this.codeNameA.Width = 99;
            // 
            // description
            // 
            this.description.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.description.HeaderText = "وصف E";
            this.description.MinimumWidth = 70;
            this.description.Name = "description";
            this.description.Width = 89;
            // 
            // descriptionA
            // 
            this.descriptionA.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.descriptionA.HeaderText = "وصف ar";
            this.descriptionA.MinimumWidth = 70;
            this.descriptionA.Name = "descriptionA";
            this.descriptionA.Width = 95;
            // 
            // Delete
            // 
            this.Delete.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.Delete.HeaderText = "حذف";
            this.Delete.MinimumWidth = 6;
            this.Delete.Name = "Delete";
            this.Delete.Width = 74;
            // 
            // btnSubmit
            // 
            this.btnSubmit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSubmit.BackgorundColorIsActive = System.Drawing.Color.White;
            this.btnSubmit.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnSubmit.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnSubmit.BorderColorIsActive = System.Drawing.Color.White;
            this.btnSubmit.BorderWidth = 1;
            this.btnSubmit.CharSet = "f70c";
            this.btnSubmit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSubmit.ForeColor = System.Drawing.Color.White;
            this.btnSubmit.IconAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSubmit.IconColor = System.Drawing.Color.White;
            this.btnSubmit.IconColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnSubmit.IconIsShow = true;
            this.btnSubmit.IconSize = 15F;
            this.btnSubmit.IconStyle = FontAwesomeStyle.Solid;
            this.btnSubmit.Location = new System.Drawing.Point(373, 502);
            this.btnSubmit.Name = "btnSubmit";
            this.btnSubmit.PaddingIcon = new System.Windows.Forms.Padding(15, 3, 0, 0);
            this.btnSubmit.PaddingText = new System.Windows.Forms.Padding(0);
            this.btnSubmit.Radius = 200;
            this.btnSubmit.Shape = BaseControls.GreenShape.RoundedRectangl;
            this.btnSubmit.Side = 8;
            this.btnSubmit.Size = new System.Drawing.Size(178, 41);
            this.btnSubmit.TabIndex = 30;
            this.btnSubmit.Text = "ارسال";
            this.btnSubmit.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnSubmit.TextColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(176)))), ((int)(((byte)(222)))));
            this.btnSubmit.Click += new System.EventHandler(this.btnSubmit_Click);
            // 
            // btnSatuts
            // 
            this.btnSatuts.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnSatuts.BackgorundColorIsActive = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(172)))), ((int)(((byte)(89)))));
            this.btnSatuts.BackgroundColor = System.Drawing.Color.Red;
            this.btnSatuts.BorderColor = System.Drawing.Color.Transparent;
            this.btnSatuts.BorderColorIsActive = System.Drawing.Color.Transparent;
            this.btnSatuts.BorderWidth = 0;
            this.btnSatuts.CharSet = "f002";
            this.btnSatuts.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSatuts.Enabled = false;
            this.btnSatuts.ForeColor = System.Drawing.Color.White;
            this.btnSatuts.IconAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnSatuts.IconColor = System.Drawing.Color.White;
            this.btnSatuts.IconColorIsActive = System.Drawing.Color.White;
            this.btnSatuts.IconIsShow = false;
            this.btnSatuts.IconSize = 10F;
            this.btnSatuts.IconStyle = FontAwesomeStyle.Solid;
            this.btnSatuts.Location = new System.Drawing.Point(6, 522);
            this.btnSatuts.Name = "btnSatuts";
            this.btnSatuts.PaddingIcon = new System.Windows.Forms.Padding(0, 2, 0, 0);
            this.btnSatuts.PaddingText = new System.Windows.Forms.Padding(0);
            this.btnSatuts.Radius = 200;
            this.btnSatuts.Shape = BaseControls.GreenShape.Round;
            this.btnSatuts.Side = 8;
            this.btnSatuts.Size = new System.Drawing.Size(15, 15);
            this.btnSatuts.TabIndex = 33;
            this.btnSatuts.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnSatuts.TextColorIsActive = System.Drawing.Color.White;
            // 
            // label9
            // 
            this.label9.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(27, 517);
            this.label9.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(45, 26);
            this.label9.TabIndex = 32;
            this.label9.Text = "الحالة";
            // 
            // frmCreateCodeItem
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 24F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1019, 552);
            this.Controls.Add(this.btnSatuts);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.btnSubmit);
            this.Controls.Add(this.greenPanel2);
            this.Controls.Add(this.greenPanel1);
            this.Name = "frmCreateCodeItem";
            this.Text = "تكويد الاصناف";
            this.Shown += new System.EventHandler(this.frmCreateCodeItem_Shown);
            this.Controls.SetChildIndex(this.greenPanel1, 0);
            this.Controls.SetChildIndex(this.greenPanel2, 0);
            this.Controls.SetChildIndex(this.btnSubmit, 0);
            this.Controls.SetChildIndex(this.label9, 0);
            this.Controls.SetChildIndex(this.btnSatuts, 0);
            this.greenPanel1.ResumeLayout(false);
            this.greenPanel1.PerformLayout();
            this.greenPanel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Green.GreenPanel greenPanel1;
        private Green.GreenPanel greenPanel2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label8;
        private Green.GreenRadioButton rbGS1;
        private Green.GreenRadioButton rbEGS;
        private System.Windows.Forms.Label label7;
        private Green.GreenButton btnAddRow;
        private Green.GreenLabel greenLabel2;
        private Green.GreenLabel greenLabel1;
        private Green.GreenButton btnSubmit;
        public Green.GreenButton btnSatuts;
        private System.Windows.Forms.Label label9;
        public Green.GreenTextBox txtDescriptionA;
        public Green.GreenTextBox txtItemNameE;
        public Green.GreenTextBox txtItemNameA;
        public Green.GreenTextBox txtItemCode;
        public Green.GreenTextBox txtParentCode;
        public Green.GreenTextBox txtDescriptionE;
        private System.Windows.Forms.DataGridViewTextBoxColumn codeType;
        private System.Windows.Forms.DataGridViewTextBoxColumn parentCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn itemCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn codeName;
        private System.Windows.Forms.DataGridViewTextBoxColumn codeNameA;
        private System.Windows.Forms.DataGridViewTextBoxColumn description;
        private System.Windows.Forms.DataGridViewTextBoxColumn descriptionA;
        private System.Windows.Forms.DataGridViewTextBoxColumn Delete;
        public Green.GreenDataGrid dgv;
    }
}