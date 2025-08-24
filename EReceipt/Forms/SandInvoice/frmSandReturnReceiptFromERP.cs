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

namespace EReceipt.Forms.SandInvoice
{
    public partial class frmSandReturnReceiptFromERP : frmBaseSand
    {
        public frmSandReturnReceiptFromERP()
        {
            InitializeComponent();
        }
        public override async void LoadData()
        {
            base.LoadData();
            var db = new ExternalDatabase.DataAcces.DataAccess(StaticData.Configuration.DataBaseType, StaticData.Configuration.ConnectionString);
            
                    try
                    {
                        var lst =await db.GetListOfInvoiceByDate(dtFrom.Value,dtTo.Value);
                        if (lst == null) return;

                        Invoices = new BindingList<InvoiceExternal>(lst.Where(x=>x.InvoiceType== InvoiceType.ReturnReceipt || x.InvoiceType== InvoiceType.ReturnReceiptWithoutReference).ToList());
                        GetInvoice();
                    }
                    catch
                    {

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
          await  apiServices.SendReceipt(lstofInvoice);
            await base.Sand();

        }


        private void frmSandFromERP_Load(object sender, EventArgs e)
        {
            dtFrom.MinDate = DateTime.Now.AddDays(-6);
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
            base.Sum();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadData();
        }
    }
}
