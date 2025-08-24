using EReceipt.SDK;
using EReceipt.SDK.Models.Response;
using InternalDatabase.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Green;
namespace EInvoice.Forms
{
    public partial class frmStatisticsReceipt : Form
    {
        private List<ReceiptRecent> lstResults = new List<ReceiptRecent>();

        public frmStatisticsReceipt()
        {
            InitializeComponent();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadData();
        }
        private async void LoadData()
        {
            //greenDateBetween1.FromDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);

            //new Thread(new ThreadStart(async () =>
            //{
            var startDate = greenDateBetween1.FromDate.Date;
            var endDate = greenDateBetween1.ToDate.Date;
            var orders = await Session.UnitOfWork.Order.GetBy(x => (x.Date.Date >= startDate && x.Date.Date <= endDate) &&(x.InvoiceType == InvoiceType.Receipt || x.InvoiceType == InvoiceType.ReturnReceipt), "Orderdetails.TaxableItems");

            LoadTaxType(orders);

            LoadStatistics(orders);
            LoadDataGrid(orders);
            //})).Start();
        }

        private void LoadDataGrid(IEnumerable<Order> orders)
        {
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.DataSource = orders.ToList();
            dataGridView1.Refresh();
        }

        private void LoadStatistics(IEnumerable<Order> orders)
        {
            var SalesNetTotal = orders.Where(x => x.InvoiceType == InvoiceType.Receipt).Sum(x => x.Total); 
            var SalesTotalTax = orders.Where(x => x.InvoiceType == InvoiceType.Receipt).Sum(x => x.TotalTax); 

            var ReturnSalesNetTotal = orders.Where(x => x.InvoiceType == InvoiceType.ReturnReceipt).Sum(x => x.Total); 
            var ReturnTotalTax = orders.Where(x => x.InvoiceType == InvoiceType.ReturnReceipt).Sum(x => x.TotalTax);
            ucSales.Value = SalesNetTotal.ToCurncey();
            ucReturnSales.Value=ReturnSalesNetTotal.ToCurncey();
            ucTotalTax.Value= (SalesTotalTax-ReturnTotalTax).ToCurncey();
            ucCount.Value = orders.Count().ToString();
           
        }

        private void LoadTaxType(IEnumerable<Order> orders)
        {

            var lst = orders.SelectMany(x => x.Orderdetails).SelectMany(x => x.TaxableItems).ToList();
            var lst2 = lst.GroupBy(x => x.taxType).Select(x => new { Amount = x.Sum(c => c.amount).ToCurrency2(), TaxName = Session.TaxTypes.FirstOrDefault(d => d.Code == x.Key).Desc_ar }).ToList();
            lgTaxType.ValueMember = "TaxName";
            lgTaxType.DataSource = lst2.ToList();
        }

        private void frmStatistics_Shown(object sender, EventArgs e)
        {
            clmOpen.DefaultCellStyle.Font =new Font( FontAwesomeStyle.Regular.ToEnumDisplay(),15);
            greenDateBetween1.FromDate = DateTime.Now;
            greenDateBetween1.ToDate = DateTime.Now;

            LoadData();
        }

        

        private void tableLayoutPanel2_CellPaint(object sender, TableLayoutCellPaintEventArgs e)
        {
            if (e.Row == 0)
                using (SolidBrush brush = new SolidBrush(Color.Gainsboro))
                    e.Graphics.FillRectangle(brush, e.CellBounds);
        }

        private void tableLayoutPanel4_CellPaint(object sender, TableLayoutCellPaintEventArgs e)
        {
            if (e.Row == 0)
                using (SolidBrush brush = new SolidBrush(Color.Gainsboro))
                    e.Graphics.FillRectangle(brush, e.CellBounds);
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (clmOpen.Index==e.ColumnIndex)
            {
                if (dataGridView1.Rows.Count == 0) return;
                var row = dataGridView1.CurrentRow.DataBoundItem as Order;
                API api = new API();
                var dateTimeIssued = Convert.ToDateTime(row.Date).ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ssZ");
                var url = api.QrCode(row.UUId, dateTimeIssued);
                Process.Start(url);
            }
        }

        private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex==clmOpen.Index)
            {
                e.Value = "f0ee".UnicodeToChar();
            }
        }

       
        private void dataGridView1_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
           
            
        }
    }
}
