using EInvoice.SDK;
using EInvoice.SDK.Models.Request;
using Global.BaseForms;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace EInvoice.Forms.Basic
{
    public partial class frmSearchMyEGSCodeUsageRequests : frmMaster
    {
        public frmSearchMyEGSCodeUsageRequests()
        {
            InitializeComponent();
        }
        API api = new API();
        async Task LoadData()
        {
            btnExecute.Enabled = false;
            dataGridView1.Enabled = false;
            var model = new ReqSearchMyEGSCodeUsageRequests
            {
                Status = cbStatus.Text,
                Active = txtIsActive.Checked,
                CodeName = txtCodeName.Text,
                ItemCode = txtItemCode.Text,
                OrderDirections = cbOrderDirections.Text,
                Pn = txtCount.Value.ToString(),

            };
            var lst = await api.SearchMyEGSCodeUsageRequests(model);
            btnExecute.Enabled = true;
            dataGridView1.Enabled = true;
            if (lst == null || lst.result.Count == 0)
            {
                txtTotalPages.Text = "0";
                txtTotalCount.Text = "0";
                dataGridView1.DataSource = null;
                return;

            }

            dataGridView1.DataSource = lst.result.ToList();

            txtCount.Maximum = lst.metadata.totalPages == 0 ? 1 : lst.metadata.totalPages;
            txtTotalPages.Text = lst.metadata.totalPages.ToString();
            txtTotalCount.Text = lst.metadata.totalCount.ToString();
        }
        private async void btnExecute_Click(object sender, EventArgs e)
        {
            await LoadData();
        }

        private async void frmSearchMyEGSCodeUsageRequests_Load(object sender, EventArgs e)
        {
            dataGridView1.AutoGenerateColumns = false;
            await LoadData();
        }

        private async void txtCount_ValueChanged(object sender, EventArgs e)
        {
            await LoadData();
        }
    }
}
