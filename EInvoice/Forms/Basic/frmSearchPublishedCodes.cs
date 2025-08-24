using EInvoice.SDK;
using EInvoice.SDK.Model.Response;
using Global.BaseForms;
using InternalDatabase.Models;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EInvoice.Forms.Basic
{
    public partial class frmSearchPublishedCodes : frmMaster
    {
        public frmSearchPublishedCodes()
        {
            InitializeComponent();
        }
        API api = new API();
        async Task LoadData()
        {
            btnExecute.Enabled = false;
            dataGridView1.Enabled = false;
            var lst = await api.SearchPublishedCodes(txtName.Text, txtGPCCode.Text, txtDescrapation.Text, txtCount.Value.ToString(), cbCode.Text);
            if (lst == null)
            {
                this.Enabled = true;
                btnExecute.Enabled = true;
                txtTotalPages.Text = "0";
                txtTotalCount.Text = "0";
                dataGridView1.DataSource = null;
                return;

            }
            btnExecute.Enabled = true;
            dataGridView1.Enabled = true;

            dataGridView1.DataSource = lst.result.ToList();
            txtCount.Maximum = lst.metadata.totalPages == 0 ? 1 : lst.metadata.totalPages;
            txtTotalPages.Text = lst.metadata.totalPages.ToString();
            txtTotalCount.Text = lst.metadata.totalCount.ToString();
        }
        private async void frmSearchPublishedCodes_Load(object sender, EventArgs e)
        {
            cbCode.SelectedIndex = 0;
            dataGridView1.AutoGenerateColumns = false;
            await LoadData();
        }

        private async void txtCount_ValueChanged(object sender, EventArgs e)
        {
            await LoadData();
        }

        private async void btnExecute_Click(object sender, EventArgs e)
        {
            await LoadData();
        }

        private void btnSubmtCode_Click(object sender, EventArgs e)
        {
            if (dataGridView1.RowCount == 0)
            {
                btnSubmtCode.Enabled = true;
                return;
            }
            frmCreateCodeItem frm;
            frm = Application.OpenForms[nameof(frmCreateCodeItem)] as frmCreateCodeItem;
            int CountInDataGrid = 0;
            Product product;
            if (frm == null)
            {
                frm = new frmCreateCodeItem();
                frm.Width = 750;
                product = Session.Products.LastOrDefault(x => x.ItemCode.StartsWith("EG"));
            }
            else
            {
                product = null;
                CountInDataGrid = frm.dgv.RowCount;
            }
            var row = dataGridView1.CurrentRow.DataBoundItem as Result;
            string gpc;
            if (cbCode.Text=="EGS")
            {
                gpc = row.codeLookupValue.StartsWith("1000")?row.codeLookupValue:row.parentCodeLookupValue;

            }
            else
            {
                gpc = row.parentCodeLookupValue;
            }
             product = Session.Products.LastOrDefault(x => x.ItemCode.StartsWith("EG"));
            var index = "01";
            if (product != null)
            {
                var num = int.TryParse(product.ItemCode.Split('-')[2], out int lastNumber);
                if (num)
                {
                    index = (lastNumber+ CountInDataGrid + 1).ToString();
                }
            }
            frm.txtParentCode.Text = gpc;
            frm.txtItemNameA.Text = string.IsNullOrWhiteSpace(row.codeDescriptionSecondaryLang) ? row.codeNameSecondaryLang : row.codeDescriptionSecondaryLang;
            frm.txtItemNameE.Text = string.IsNullOrWhiteSpace(row.codeDescriptionPrimaryLang)?row.codeNamePrimaryLang:row.codeDescriptionPrimaryLang;
            frm.txtDescriptionE.Text = row.codeNamePrimaryLang;
            frm.txtDescriptionA.Text = row.codeNameSecondaryLang;
            frm.txtItemCode.Text = $"EG-{StaticData.Configuration.IssuerId}-{index}";
            frm.WindowState = FormWindowState.Normal;
            frm.Show();
            frm.BringToFront();
            frm.Activate();
           
        }

        private void dataGridView1_MouseDown(object sender, MouseEventArgs e)
        {
            if (dataGridView1.Rows.Count == 0) return;
            if (e.Button == MouseButtons.Right)
            {
                var hti = dataGridView1.HitTest(e.X, e.Y);
                dataGridView1.ClearSelection();
                dataGridView1.Rows[hti.RowIndex].Selected = true;
                dataGridView1.Rows[hti.RowIndex].Cells[0].Selected = true;
            }
        }
    }
}
