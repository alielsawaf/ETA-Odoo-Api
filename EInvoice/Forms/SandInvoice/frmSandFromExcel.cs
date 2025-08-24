using EInvoice.Manager;
using EInvoice.Services;
using Global.BaseForms;
using Global.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EInvoice.SandInvoice
{
    public partial class frmSandFromExcel : frmBaseSand
    {
        public frmSandFromExcel()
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
                        var dm = new DocumentManager();
                        var d = lst.Where(x => x.InvoiceType == InvoiceType.Invoice).GroupBy(x => x.InvoiceId).Select(x => x.ToList()).ToList();
                        //var dd = d.Select(dm.CreateDocument).Select(x => new
                        //{
                        //    Tax = x.taxTotals.Sum(sss => sss.amount),
                        //    Total = x.totalAmount,
                        //    TotalDiscount = x.totalDiscountAmount + x.totalItemsDiscountAmount,
                        //    TotalSales = x.totalSalesAmount,
                        //    Net = x.netAmount,
                        //}).First();

                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                }
            }

        }


        public override async Task Sand()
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
            await apiServices.SendDocmument(lstofInvoice);
            await base.Sand();
        }

        private void btnSearch_Click_1(object sender, EventArgs e)
        {
            LoadData();
        }
        public override void Sum()
        {
            if (chListInvoices.Items.Count == 0) return;
            DocumentManager dm = new DocumentManager();
            var CurrentInvocie = Invoices.Where(x => x.InvoiceId == chListInvoices.Text).ToList();
            var Doc = dm.CreateDocument(CurrentInvocie);
            if (Doc is null)
            {
                MessageBox.Show("من فضلك راجع بيانات العميل");
                return;
            }

            lbCustomerName.Text = Doc.receiver.name;
            lbTotal.Text = Doc.totalAmount.ToCurncey();
            lbNetAmount.Text = Doc.netAmount.ToCurncey();
            lbTaxTotal.Text = (Doc.taxTotals.Where(x => x.taxType != "T4").Sum(x => x.amount) - Doc.taxTotals.Where(x => x.taxType == "T4").Sum(x => x.amount)).ToCurncey();

            lbCurrency.Text = Doc.invoiceLines.FirstOrDefault().unitValue.currencySold;
            base.Sum();
        }
    }
}
