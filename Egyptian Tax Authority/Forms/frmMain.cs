using EInvoice.Forms;
using EInvoice.Forms.Basic;
using EInvoice.SDK;
using Green;
using License.Core.Helper;
using System;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Session;

namespace Egyptian_Tax_Authority.Forms
{
    public partial class frmMain : Form
    {
        public frmMain()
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
            ContextMenu1.Show(greenButton1, ShowType.CenterParent);
        }


        public int width, height;
        public Point location;
        private void btnMaxmaze_Click(object sender, EventArgs e)
        {
            this.Hide();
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
            this.Show();
        }

        private void panel1_DoubleClick(object sender, EventArgs e)
        {
            btnMaxmaze_Click(sender, e);
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            //API.GetToken();
            //Session.CreateFileExcelInvoice();

            var frmEInvoiceStatistics = new frmStatistics();
            frmEInvoiceStatistics.TopLevel = false;
            frmEInvoiceStatistics.Dock = DockStyle.Fill;
            tabListPage1.Controls.Add(frmEInvoiceStatistics);
            frmEInvoiceStatistics.Show();

            var frmEReceiptStatistics = new frmStatisticsReceipt();
            frmEReceiptStatistics.TopLevel = false;
            frmEReceiptStatistics.Dock = DockStyle.Fill;
            tabListPage2.Controls.Add(frmEReceiptStatistics);
            //frm.WindowState = FormWindowState.Maximized;
            frmEReceiptStatistics.Show();

            //LocalDbServices.UpdateStatus();

            //await   new EReceipt.Services.LocalDbServices().UpdateStatus();


        }


        private void panel3_MouseUp(object sender, MouseEventArgs e)
        {
            drag = false;
        }


        #endregion


        private void frmMain_Shown(object sender, EventArgs e)
        {

            txtSearchForms.DataSource = Session.AllFormsModels;
            Task.Run(() =>
            {

                if (StaticData.Configuration.InvoiceLicenseType == InvoiceLicenseType.EInvoice)
                {
                    API.GetToken();
                }
                else if (StaticData.Configuration.InvoiceLicenseType == InvoiceLicenseType.ERecepit)
                {

                    EReceipt.SDK.API.AuthenticatePOS();
                }
                else
                {
                    EReceipt.SDK.API.AuthenticatePOS();
                    API.GetToken();
                }

            });
            txtSearchForms.Focus();
        }




        private void OpenEInvoice_Click(object sender, EventArgs e)
        {
            Green.GreenButton btn = sender as Green.GreenButton;
            var FormName = btn.Tag.ToString();
            var formInst = Assembly.Load("EInvoice").GetTypes().FirstOrDefault(x => x.Name == FormName);
            if (formInst == null)
            {
                Msg.Alart(AlartType.Error, "اسم غير موجود ");
                return;
            }
            var frm = Activator.CreateInstance(formInst) as Form;

            frm.Owner = this;
            frm.Show();
        }

        private void OpenEReceipt_Click(object sender, EventArgs e)
        {
            Green.GreenButton btn = sender as Green.GreenButton;
            var FormName = btn.Tag.ToString();
            var formInst = Assembly.Load("EReceipt").GetTypes().FirstOrDefault(x => x.Name == FormName);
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
            if (greenTabList1.SelectedPage == tabListPage1)
                Session.ExportTemplateExcel(InvoiceType.Invoice);
            else
                Session.ExportTemplateExcel(InvoiceType.Receipt);

        }

        private void textWithGrid1_Search(object sender, EventArgs e)
        {
            txtSearchForms.DataSource = Session.AllFormsModels.Where(x => x.FormText.ToLower().Contains(txtSearchForms.Text.ToLower())).ToList();
        }

        private void textWithGrid1_SelectRow(object sender, Management_Seles.Tools.SelectRowChangeEventArgs e)
        {
            if (e.SelectedItem == null) return;
            var one = e.SelectedItem as FormModel;
            var formInst = Assembly.Load("EInvoice").GetTypes().FirstOrDefault(x => x.Name == one.FromName);
            if (formInst == null)
            {
                formInst = Assembly.Load("EReceipt").GetTypes().FirstOrDefault(x => x.Name == one.FromName);
            }
            var frm = Activator.CreateInstance(formInst) as Form;
            frm.Owner = this;
            frm.Show();
        }

        private async void btnUpdateToken_Click(object sender, EventArgs e)
        {
            if (StaticData.Configuration.InvoiceLicenseType == InvoiceLicenseType.EInvoice)
            {
                API.GetToken();
                if (!string.IsNullOrWhiteSpace(StaticData.Token))
                    Msg.Alart(AlartType.Save, "Update Succssefully ...!!");
                else Msg.Alart(AlartType.Error, "Not Token Generate ...!!");
            }
            else if (StaticData.Configuration.InvoiceLicenseType == InvoiceLicenseType.ERecepit)
            {

                EReceipt.SDK.API.AuthenticatePOS();
            }
            else
            {
                API.GetToken();
                EReceipt.SDK.API.AuthenticatePOS();

                if (!string.IsNullOrWhiteSpace(StaticData.Token))
                {
                    Msg.Alart(AlartType.Save, "Update Succssefully Invoice...!!");
                }
                else if (!string.IsNullOrWhiteSpace(StaticData.Configuration.ClientId))
                {
                    Msg.Alart(AlartType.Error, "Not Token Generate ...!!");
                }

                await Task.Delay(1000);
                if (!string.IsNullOrWhiteSpace(StaticData.TokenPos))
                {
                    Msg.Alart(AlartType.Save, "Update Succssefully Receipt...!!");
                }
                else if (!string.IsNullOrWhiteSpace(StaticData.Configuration.PosClientId))
                {

                    Msg.Alart(AlartType.Error, "Not Token Generate ...!!");
                }
            }
        }



    }


}
