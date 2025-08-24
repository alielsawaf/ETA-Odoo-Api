using Global.BaseForms;
using License.Core.Helper;
using Licenses;
using Newtonsoft.Json;
using System;
using System.Linq;
using System.Windows.Forms;

namespace EInvoice.Forms.Basic
{
    public partial class UserAccount : UserControl
    {
        public UserAccount()
        {
            InitializeComponent();
            //lbUserName.Text = Session.User.Name;
        }

        private void GreenButton71_Click(object sender, EventArgs e)
        {
            new frmChangePassword().ShowDialog();
        }

        private void GreenButton1_Click(object sender, EventArgs e)
        {
            frmLicenseInfo frm = new frmLicenseInfo();
            frm.KeyInfo = Session.KeyInfo;
            frm.ShowDialog();
        }

        private void greenButton3_Click(object sender, EventArgs e)
        {
            frmLicense frm = new frmLicense();
            frm.ShowDialog();
        }

        private void greenButton2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private async void UserAccount_Load(object sender, EventArgs e)
        {
            var productid = ComputerInfo.ProductId();
            var setting = await Session.UnitOfWork.Setting.GetFirstWithoutFilter(x => x.ProductId== productid);
            KeyManger km = new KeyManger(productid);
            cbCustomerConfigraution.DataSource = km.UnCode(setting.LicenseKey).CustomerConfigurations.ToList();
            cbCustomerConfigraution.DisplayMember = "IssuerName";
            var Configuration = StaticData.Configuration;

            cbCustomerConfigraution.SelectedItem = StaticData.Configuration;
        }


        private async void btnSaveConfigraution_Click(object sender, EventArgs e)
        {
            if (cbCustomerConfigraution.SelectedItem != null)
            {
                var customerConfiguration = cbCustomerConfigraution.SelectedItem as CustomerConfiguration;
                var setting = Info.Setting;
                setting.CustomerConfiguration = JsonConvert.SerializeObject(customerConfiguration).Encrypt();
                await Session.UnitOfWork.Setting.Update(setting);
                Application.Restart();
                Environment.Exit(3);
            }
        }

        private void greenButton4_Click(object sender, EventArgs e)
        {
            var frm = new frmBranch();
            frm.Current = Session.Branch;
            frm.ShowDialog();
        }

        private void cbCustomerConfigraution_Format(object sender, ListControlConvertEventArgs e)
        {
            if (StaticData.Configuration.InvoiceLicenseType == InvoiceLicenseType.EInvoice) return;
            string IssuerName = ((CustomerConfiguration)e.ListItem).IssuerName;
            string PosSerial = ((CustomerConfiguration)e.ListItem).PosSerial;
            e.Value = $"{IssuerName} {PosSerial}";
        }

        private void btnSendSetting_Click(object sender, EventArgs e)
        {
            var frm = new frmSendSetting();
            frm.ShowDialog();
        }
    }
}
