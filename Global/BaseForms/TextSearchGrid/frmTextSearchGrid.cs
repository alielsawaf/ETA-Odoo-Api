using Global.Helper;
using System.Windows.Forms;

namespace Management_Seles.Tools
{
    public partial class frmTextSearchGrid : Form
    {
        public frmTextSearchGrid()
        {
            InitializeComponent();
           
        }
        protected override bool ShowWithoutActivation { get { return true; } }

        protected override CreateParams CreateParams
        {
            get
            {
                //make sure Top Most property on form is set to false
                //otherwise this doesn't work
                int WS_EX_TOPMOST = 0x00000008;
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= WS_EX_TOPMOST;
                return cp;
            }
        }
        const int WM_PARENTNOTIFY = 0x210;
        const int WM_LBUTTONDOWN = 0x201;

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == WM_LBUTTONDOWN || (m.Msg == WM_PARENTNOTIFY &&
                (int)m.WParam == WM_LBUTTONDOWN))
                if (!this.ClientRectangle.Contains(
                                 this.PointToClient(Cursor.Position)))
                    this.Hide();
            base.WndProc(ref m);
        }

       
    }
}
