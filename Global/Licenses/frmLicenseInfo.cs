using License.Core.Helper;
using System;
using System.Windows.Forms;

namespace Licenses
{
    public partial class frmLicenseInfo : Form
    {

        public frmLicenseInfo()
        {
            InitializeComponent();
        }

        private void GreenButton4_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        public KeyInfo KeyInfo
        {
            set
            {
                if (value!=null)
                {
                    KeyManger keyManger = new KeyManger(ComputerInfo.ProductId());
                    var key = Session.KeyInfo;
                    lbProductId.Text = ComputerInfo.ProductId();
                    lbCustomr.Text = key.Customer;
                    lbActivetionMethod.Text = key.ActivetionMethod.ToEnumDisplay();
                    lbTypeLicense.Text = key.TypeLicense.ToEnumDisplay();
                    lbFrom.Text = key.From.Value.ToString("yyyy/MM/dd");
                    if (key.To == null)
                    {
                        lbTo.Text = "غير محدودة";
                    }
                    else
                    {
                        lbTo.Text = key.To.Value.ToString("yyyy/MM/dd");
                    }

                }
            }
        }
        private void frmLicenseInfo_Load(object sender, EventArgs e)
        {
            label7.Text = $"Version: {Info.Setting.DatabaseVersion}";
        }

        private void GreenButton4_Click_1(object sender, EventArgs e)
        {
            Close();
        }
    }
}
