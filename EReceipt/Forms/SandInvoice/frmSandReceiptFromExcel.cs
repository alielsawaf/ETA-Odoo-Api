using EReceipt.Manager;
using EReceipt.Services;
using Global.BaseForms;
using Global.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EReceipt.SandInvoice
{
    public partial class frmSandReceiptFromExcel : frmBaseSand
    {
        public frmSandReceiptFromExcel()
        {
            InitializeComponent();
        }
        public override void LoadData()
        {
            base.LoadData();
            var db = new ExternalDatabase.DataAcces.DataAccess(StaticData.Configuration.DataBaseType, StaticData.Configuration.ConnectionString);
            btnSearch.Focus();
            using (var openFileDialog1 = new OpenFileDialog { Filter = "Excel Workbook|*.xls;*.xlsx;*.xlsm", ValidateNames = true })
            {
                if (openFileDialog1.ShowDialog() == DialogResult.OK)
                {

                    try
                    {
                        var lst = db.GetInvoicesFormExcel(openFileDialog1.FileName);
                        if (lst == null) return;

                        Invoices = new BindingList<InvoiceExternal>(lst);
                        GetInvoice();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                }
            }

        }


        public override  async Task Sand()
        {
         
            var AllInvoiceChecked = chListInvoices.CheckedItems.OfType<string>().ToArray();
            if (AllInvoiceChecked.Count() == 0) return;
            var lstofInvoice = new List<InvoiceExternal>();
            ApiServices apiServices = new ApiServices();
            foreach (var item in AllInvoiceChecked)
            {
                var invoice = Invoices.Where(x => x.InvoiceId == item).ToList();
                lstofInvoice.AddRange(invoice);


            }
          await apiServices.SendReceipt(lstofInvoice);
            await base.Sand();

        }

        private void btnSearch_Click_1(object sender, EventArgs e)
        {
            LoadData();
        }
        public override void Sum()
        {
            if (chListInvoices.Items.Count == 0) return;
            ReceiptManager dm = new ReceiptManager();
            var CurrentInvocie = Invoices.Where(x => x.InvoiceId == chListInvoices.Text).ToList();
            var receipt = dm.ProcessReceipt(CurrentInvocie);
            lbCustomerName.Text = receipt.buyer.name;
            lbNetAmount.Text = receipt.netAmount.ToCurncey();
            lbTotal.Text = receipt.totalAmount.ToCurncey();
            lbTaxTotal.Text = (receipt.taxTotals.Where(x => x.taxType != "T4").Sum(x => x.amount) - receipt.taxTotals.Where(x => x.taxType == "T4").Sum(x => x.amount)).ToCurncey();
            lbCurrency.Text = receipt.header.currency;

        }
    }
}
