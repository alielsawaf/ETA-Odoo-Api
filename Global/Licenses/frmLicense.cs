using InternalDatabase.Models;
using License.Core.Helper;
using Newtonsoft.Json;
using System;
using System.Linq;
using System.Threading;
using System.Windows.Forms;
using UpdatesNewVersions;

namespace Licenses
{
    public partial class frmLicense : Form
    {
        public frmLicense()
        {
            InitializeComponent();
        }
        public bool IsAccept { get; set; } = false;
        private void frmLicense_Load(object sender, EventArgs e)
        {
            txtProductId.Text = ComputerInfo.ProductId();
        }

        private void btnCopy_Click(object sender, EventArgs e)
        {
            var text = txtProductId.Text;
            Thread thread = new Thread(() => Clipboard.SetText(text));
            thread.SetApartmentState(ApartmentState.STA); //Set the thread to STA
            thread.Start();
            thread.Join();

        }

        private void btnPast_Click(object sender, EventArgs e)
        {
            txtLicense.Text = GetText();
        }
        public static string GetText()
        {
            string ReturnValue = string.Empty;
            Thread STAThread = new Thread(
                delegate ()
                {
                    // Use a fully qualified name for Clipboard otherwise it
                    // will end up calling itself.
                    ReturnValue = System.Windows.Forms.Clipboard.GetText();
                });
            STAThread.SetApartmentState(ApartmentState.STA);
            STAThread.Start();
            STAThread.Join();

            return ReturnValue;
        }
        private async void btnCheck_Click(object sender, EventArgs e)
        {
            if (txtProductId.Text.Trim() == "")
            {
                return;
            }
            if (string.IsNullOrWhiteSpace(txtLicense.Text))
            {
                MessageBox.Show("برجاء ادخال الرخصة");
                return;
            }
            KeyManger keyManger = new KeyManger(txtProductId.Text);

            if (keyManger.Valid(txtLicense.Text))
            {
                var key = keyManger.UnCode(txtLicense.Text);

                var setting = await Session.UnitOfWork.Setting.GetFirstWithoutFilter(x => x.ProductId == key.ProductId);
                if (setting != null)
                {
                    UpdateSetting(setting,key.CustomerConfigurations.First());
                }
                else
                {
                    SaveNewSetting(key.CustomerConfigurations.First());
                }

                Session.KeyInfo = key;



                IsAccept = true;

                this.Hide();
                Msg.Alart(AlartType.Save, "تم الحفظ بنجاح");

                
            }
            else
            {
                Msg.Alart(AlartType.Error, "هذه الرخصة غير صالحة");

            }

        }

        private async void SaveNewSetting(CustomerConfiguration customerConfiguration)
        {
            var entity = new Setting
            {
                ProductId = txtProductId.Text,
                LicenseKey = txtLicense.Text,
                DatabaseVersion = Updates.TargetDatabaseVersion,
                CustomerConfiguration = JsonConvert.SerializeObject(customerConfiguration).Encrypt(),
            };
            await Session.UnitOfWork.Setting.Add(entity);
        }

        private async void UpdateSetting(Setting setting, CustomerConfiguration customerConfiguration)
        {
            setting.LicenseKey = txtLicense.Text;
            setting.CustomerConfiguration = JsonConvert.SerializeObject(customerConfiguration).Encrypt();
            await Session.UnitOfWork.Setting.Update(setting);

        }

        private void GreenButton4_Click(object sender, EventArgs e)
        {
            Environment.Exit(3);
            Application.Exit();
        }

        private void greenButton1_Click(object sender, EventArgs e)
        {

        }

        private void frmLicense_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!IsAccept)
            {
                Environment.Exit(3);
                Application.Exit();
            }
        }
    }
}
