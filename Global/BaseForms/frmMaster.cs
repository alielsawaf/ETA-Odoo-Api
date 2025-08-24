using System;
using System.Drawing;
using System.Windows.Forms;

namespace Global.BaseForms
{
    public partial class frmMaster : Form
    {
        public frmMaster()
        {
            InitializeComponent();
        }

        #region FormMove
        bool drag;
        int mousex, mousey;
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (!DesignMode) greenPanelGradient1.Text = this.Text;
        }
        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.KeyCode == Keys.Escape) this.Close();

        }
        private void panel3_MouseDown(object sender, MouseEventArgs e)
        {
            drag = true;// 'Sets the variable drag to true.

            mousex = Cursor.Position.X - this.Left; //'Sets variable mousex

            mousey = Cursor.Position.Y - this.Top; //'Sets variable mousey
        }

        private void panel3_MouseMove(object sender, MouseEventArgs e)
        {
            if (drag)
            {
                this.Top = Cursor.Position.Y - mousey;
                this.Left = Cursor.Position.X - mousex;
            }
        }

        private void GreenButton4_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void label1_TextChanged(object sender, EventArgs e)
        {

        }
        public override string Text { get => base.Text; set { base.Text = value; greenPanelGradient1.Text = this.Text; } }
        private void BaseForm_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnMinmaze_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }
        public int width, height;
        public Point location;
        private void BtnMaxmaze_Click(object sender, EventArgs e)
        {



            if (Width == Screen.PrimaryScreen.Bounds.Width)
            {
                Width = width;
                Height = height;
                this.Location = location;
                btnMaxmaze.CharSet = "f065";
            }
            else
            {
                width = this.Width;
                height = this.Height;
                location = this.Location;
                this.Width = Screen.PrimaryScreen.Bounds.Width;
                this.Height = Screen.PrimaryScreen.Bounds.Height - 40;

                this.Location = new Point();

                this.StartPosition = FormStartPosition.Manual;
                btnMaxmaze.CharSet = "f78c";

            }
        }

        private void panel3_MouseUp(object sender, MouseEventArgs e)
        {
            drag = false;
        }

       
        #endregion
    }
}
