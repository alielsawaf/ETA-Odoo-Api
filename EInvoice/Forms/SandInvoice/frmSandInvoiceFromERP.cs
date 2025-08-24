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

namespace EInvoice.Forms.SandInvoice
{
    public partial class frmSandInvoiceFromERP : frmBaseSand
    {


        public frmSandInvoiceFromERP()
        {
            InitializeComponent();
        }
        public override async void LoadData()
        {
            base.LoadData();
            var db = new ExternalDatabase.DataAcces.DataAccess(StaticData.Configuration.DataBaseType, StaticData.Configuration.ConnectionString);

            try
            {
                var lst = await db.GetListOfInvoiceByDate(dtFrom.Value, dtTo.Value);
                if (lst == null) return;

                Invoices = new BindingList<InvoiceExternal>(lst.Where(x => x.InvoiceType == InvoiceType.Invoice).ToList());
                GetInvoice();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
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
        private void dtFrom_ValueChanged(object sender, EventArgs e)
        {
        }

        private void dtTo_ValueChanged(object sender, EventArgs e)
        {
        }

        private void frmSandFromERP_Load(object sender, EventArgs e)
        {
            //dtFrom.MinDate = DateTime.Now.AddDays(-6);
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

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadData();
        }
    }
}
