using EInvoice.Forms.Basic;
using EInvoice.SDK;
using EInvoice.Services;
using Green;
using System;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;

namespace EInvoice.Forms
{
    public partial class frmMainEInvoice : Form
    {
        public frmMainEInvoice()
        {
            InitializeComponent();
        }


        #region FormMove
        bool drag;
        int mousex, mousey;
        protected override void OnLoad(EventArgs e)
        {


            base.OnLoad(e);
            if (!DesignMode)
            {
                lbUserName.Text = Info.User.Name;
                lbIssuerName.Text = StaticData.Configuration.IssuerName;
                lbInviroment.Text = StaticData.Configuration.EnvironmentPortal.ToEnumDisplay();
                txtVersion.Text = $"Version: {Info.Setting.DatabaseVersion}";
                Bitmap img = new Bitmap("f737".ToImage(new System.Drawing.Size(50, 50), Color.White, FontAwesomeStyle.Solid));


                this.Icon = System.Drawing.Icon.FromHandle(img.GetHicon());
            }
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




        private void BaseForm_TextChanged(object sender, EventArgs e)
        {
            label1.Text = this.Text;
        }


        private void btnMinmaze_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        Green.GreenContextMenu ContextMenu1 = new Green.GreenContextMenu(new UserAccount());
        private void greenButton1_Click(object sender, EventArgs e)
        {
            ContextMenu1.DropShadowEnabled = true;
            ContextMenu1.Show(greenButton1,ShowType.CenterParent);
        }

        

        private void btnMaxmaze_Click(object sender, EventArgs e)
        {
            if (this.WindowState == FormWindowState.Maximized)
            {
                this.WindowState = FormWindowState.Normal;

                btnMaxmaze.CharSet = "f065";
            }
            else
            {
                this.WindowState = FormWindowState.Maximized;
                btnMaxmaze.CharSet = "f78c";

            }
            greenToggleCustom1_CheckedChanged(null, null);
        }

        private void panel1_DoubleClick(object sender, EventArgs e)
        {
            btnMaxmaze_Click(sender, e);
        }

        private  void frmMain_Load(object sender, EventArgs e)
        {
            API.GetToken();


            var frm = new frmStatistics();
            frm.TopLevel = false;
            frm.Dock = DockStyle.Fill;
            pOpenStatisicts.Controls.Add(frm);
            //frm.WindowState = FormWindowState.Maximized;
            frm.Show();



        }


        private void panel3_MouseUp(object sender, MouseEventArgs e)
        {
            drag = false;
        }


        #endregion

       
        private void btnUpdateToken_Click(object sender, EventArgs e)
        {
            API.GetToken();
            if (!string.IsNullOrWhiteSpace(StaticData.Token)) Msg.Alart(AlartType.Save, "Update Succssefully ...!!");
            else Msg.Alart(AlartType.Error, "Not Token Generate ...!!");
        }

        private void frmMain_Shown(object sender, EventArgs e)
        {
            
            //Task.Run(() =>
            //{

            //    API.GetToken();

            //});
        }



       
        private void Open_Click(object sender, EventArgs e)
        {
            Green.GreenButton btn = sender as Green.GreenButton;
            var FormName = btn.Tag.ToString();
            var formInst = Assembly.GetExecutingAssembly().GetTypes().FirstOrDefault(x => x.Name == FormName);
            if (formInst == null)
            {
                Msg.Alart(AlartType.Error, "اسم غير موجود ");
                return;
            }
            var frm = Activator.CreateInstance(formInst) as Form;

            frm.Owner = this;
            frm.Show();
        }

        private void btnExportTemplateExcel_Click(object sender, EventArgs e)
        {
            Session.ExportTemplateExcel(InvoiceType.Invoice);
        }

        private void greenToggleCustom1_CheckedChanged(object sender, EventArgs e)
        {
            panel3.Visible = false;
            if (!greenToggleCustom1.Checked)
            {
                splitContainer1.SplitterDistance = 67;
            }
            else
            {
                splitContainer1.SplitterDistance = 250;
            }
            splitContainer1.Width = splitContainer1.Panel1.Width + splitContainer1.Panel2.Width;

            panel3.Visible = true;

            
        }

       

    }


}
