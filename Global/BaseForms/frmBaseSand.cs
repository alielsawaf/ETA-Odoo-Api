using Global.CodeTypesModel;
using Global.Helper;
using Global.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Global.BaseForms
{
    public partial class frmBaseSand : frmMaster
    {

        public frmBaseSand()
        {
            InitializeComponent();
            this.Load += FrmBaseSand_Load;
        }
        public BindingList<InvoiceExternal> Invoices = new BindingList<InvoiceExternal>();
        public InvoiceType InvoiceType { get; set; }
        private void FrmBaseSand_Load(object sender, EventArgs e)
        {
            if (!DesignMode)
            {

                DataGridDesign.DesignDataGridView(dgvProducts);
                LoadData();
            }
        }

        public virtual void LoadData()
        {


        }
        public virtual void GetInvoice()
        {
            dgvProducts.DataSource = null;

            var lst = Invoices.DistinctBy(x => x.InvoiceId).ToList();
            chListInvoices.Items.Clear();
            lst.ForEach(x => chListInvoices.Items.Add(x.InvoiceId));
        }


        private void cbUnitSubType_Format(object sender, ListControlConvertEventArgs e)
        {
            string Desc_ar = ((TaxSubTypeMolel)e.ListItem).Desc_ar;
            string Code = ((TaxSubTypeMolel)e.ListItem).Code;
            e.Value = Desc_ar + "   (" + Code + ")";
        }

        private void cbUnitType_Format(object sender, ListControlConvertEventArgs e)
        {
            string Desc_ar = ((ModelType)e.ListItem).Desc_ar;
            string Code = ((ModelType)e.ListItem).Code;
            e.Value = Desc_ar + "   (" + Code + ")";
        }


        private void SelectProducts(string InvoiceId)
        {
            var lst = Invoices.Where(x => x.InvoiceId == InvoiceId).ToList();
            //MessageBox.Show(lst.First().Date.ToString());
            dgvProducts.DataSource = lst;

            Sum();
        }

        public virtual async Task Sand()
        {
            await Task.CompletedTask;
        }
        public virtual void Sum()
        {

        }
        private void dgvProducts_SelectionChanged(object sender, EventArgs e)
        {

        }

        private async void btnSand_Click(object sender, EventArgs e)
        {
            btnSand.Enabled = false;
            await Sand();
            try
            {
                if (this != null)
                    btnSand.Enabled = true;
            }
            catch (Exception)
            {

            }
           
        }

        private void checkedListBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (chListInvoices.SelectedItem == null) return;
            tabListPage2.ClearText();
            var row = chListInvoices.Text;
            SelectProducts(row);
            var one = Invoices.FirstOrDefault(x => x.InvoiceId == row);
            txtPurchaseOrderDescription.Text = one.PurchaseOrderDescription;
            txtPurchaseOrderReference.Text = one.PurchaseOrderReference;
            txtSalesOrderDescription.Text = one.SalesOrderDescription;
            txtSalesOrderReference.Text = one.SalesOrderReference;
            dgvProducts.Columns[nameof(one.PurchaseOrderDescription)].Visible = false;
            dgvProducts.Columns[nameof(one.PurchaseOrderReference)].Visible = false;
            dgvProducts.Columns[nameof(one.SalesOrderDescription)].Visible = false;
            dgvProducts.Columns[nameof(one.SalesOrderReference)].Visible = false;
            dgvProducts.Columns[nameof(one.Customer)].Visible = false;
            dgvProducts.Columns[nameof(one.ItemId)].Visible = false;
            dgvProducts.Columns[nameof(one.Product)].Visible = false;
            //dgvProducts.Columns[nameof(one.TaxsLine)].Visible = false;
            dgvProducts.Columns[nameof(one.PaymentMethod)].Visible = false;
            dgvProducts.Columns[nameof(one.ReferenceOldUUID)].Visible = false;
            lbSelectedCount.Text = chListInvoices.CheckedItems.Count.ToString();


        }

        private void txtSalesOrderDescription_TextChanged(object sender, EventArgs e)
        {
        }

        void WhenDescraptionChange()
        {
            if (dgvProducts.DataSource == null) return;
            var lst = dgvProducts.DataSource as List<InvoiceExternal>;
            var header = lst.FirstOrDefault();
            var index = Invoices.IndexOf(header);
            Invoices.Remove(header);


            header.PurchaseOrderDescription = txtPurchaseOrderDescription.Text;
            header.PurchaseOrderReference = txtPurchaseOrderReference.Text;
            header.SalesOrderDescription = txtSalesOrderDescription.Text;
            header.SalesOrderReference = txtSalesOrderReference.Text;

            Invoices.Insert(index, header);
            Msg.Alart(AlartType.Save, "تم تحديث الصفن بنجاح");
        }

        private void btnExecute_Click(object sender, EventArgs e)
        {
            WhenDescraptionChange();
        }

        private void chSelectAll_CheckedChanged(object sender, EventArgs e)
        {
            if (chSelectAll.Checked)
            {
                for (int i = 0; i < chListInvoices.Items.Count; i++) // loop to set all items checked or unchecked
                {
                    chListInvoices.SetItemChecked(i, true);
                }
            }
            else
            {
                for (int i = 0; i < chListInvoices.Items.Count; i++) // loop to set all items checked or unchecked
                {
                    chListInvoices.SetItemChecked(i, false);
                }
            }
            lbSelectedCount.Text = chListInvoices.CheckedItems.Count.ToString();

        }

        protected override async void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.KeyCode == Keys.F10) await Sand();

        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            dgvProducts.DataSource = null;
            var lst = Invoices.Where(X => X.InvoiceId.ToLower().Contains(txtSearch.Text.ToLower())).DistinctBy(x => x.InvoiceId).ToList();
            chListInvoices.Items.Clear();
            lst.ForEach(x => chListInvoices.Items.Add(x.InvoiceId));
        }

        private void chListInvoices_SelectedValueChanged(object sender, EventArgs e)
        {
            lbSelectedCount.Text = chListInvoices.CheckedItems.Count.ToString();

        }

        private void chListInvoices_MouseMove(object sender, MouseEventArgs e)
        {
            lbSelectedCount.Text = chListInvoices.CheckedItems.Count.ToString();

        }

        private void chListInvoices_KeyPress(object sender, KeyPressEventArgs e)
        {
            lbSelectedCount.Text = chListInvoices.CheckedItems.Count.ToString();

        }
    }
}
