using E_Invoice_System.Reports;
using EInvoice.SandInvoice;
using EInvoice.SDK;
using EInvoice.Services;
using Global.BaseForms;
using Global.Helper;
using InternalDatabase.Models;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Policy;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EInvoice.Forms.ShowInvoice
{
    public partial class frmPostedInvoice : frmMaster
    {
        public bool IsOpenSearch { get; set; }
        public Order Order { get; set; }

        public frmPostedInvoice()
        {
            InitializeComponent();
        }

        private async void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                btnSearch.Enabled = false;
                await GetData();
            }
            catch (Exception)
            {

            }
            finally
            {
                btnSearch.Enabled = true;
            }

        }
        private async Task GetData()
        {
            await BackgroundWorkerStatusDocuments.GetInvoiceNotAsyncAuto();

            OrderType orderType = OrderType.Sale;

            InvoiceType? invocieType = null;
            if (cbInvoiceType.SelectedItem != null)
            {
                invocieType = cbInvoiceType.Text.GetEnumValueFromDescription<InvoiceType>();
            }

            string BrancheId = null;
            if (cbOrderType.SelectedIndex == 0)
            {
                orderType = OrderType.Sale;
            }
            else
            {

                orderType = OrderType.Purchase;
            }
            if (cbBranches.SelectedItem != null)
            {
                var branch = cbBranches.SelectedItem as Branch;
                if (branch != null)
                    BrancheId = branch.BranchID;
            }
            InvoiceStatus invoiceStatus = InvoiceStatus.Valid;
            if (cbStatus.SelectedItem != null)
            {
                invoiceStatus = cbStatus.GetValueEunm<InvoiceStatus>();

            }

            var StartDate = monthCalendar1.SelectionStart;
            var EndDate = monthCalendar1.SelectionEnd;
            dataGridView1.AutoGenerateColumns = false;
            var lst = await Session.UnitOfWork.Order.GetBy(x =>
                                    (x.Date.Date >= StartDate.Date &&
                                    x.Date.Date <= EndDate.Date) &&
                                    (cbOrderType.SelectedItem != null ? x.OrderType == orderType : true) &&
                                    (invocieType != null ? x.InvoiceType == invocieType.Value : true) &&
                                    (cbStatus.SelectedItem != null ? x.Status == invoiceStatus : true) &&
                                      (BrancheId != null ? x.StoreId == BrancheId : true) &&
                                    (x.InvoiceType != global::InvoiceType.Receipt && x.InvoiceType != global::InvoiceType.ReturnReceipt) &&
                                (x.InvoiceId.Contains(txtSearch.Text) || x.UUId.Contains(txtSearch.Text) || x.Customer.Name.ToLower().Contains(txtSearch.Text.ToLower())), "Orderdetails.TaxableItems", "Customer");


            dataGridView1.DataSource = lst.OrderByDescending(x => x.CreationDate).ToList();


            lbLine.Text = lst.Count().ToString();
            lbTotal.Text = (lst.Where(x => x.InvoiceType == global::InvoiceType.Invoice).Sum(x => x.Total) + lst.Where(x => x.InvoiceType == global::InvoiceType.DebitNote).Sum(x => x.Total) - lst.Where(x => x.InvoiceType == global::InvoiceType.CreditNote).Sum(x => x.Total)).ToString();
            lbTaxTotal.Text = (lst.Where(x => x.InvoiceType == global::InvoiceType.Invoice).Sum(x => x.TotalTax) + lst.Where(x => x.InvoiceType == global::InvoiceType.DebitNote).Sum(x => x.TotalTax) - lst.Where(x => x.InvoiceType == global::InvoiceType.CreditNote).Sum(x => x.TotalTax)).ToString();


            if (dataGridView1.Rows.Count == 0)
            {
                lbLine.Text = "0";
                lbTotal.Text = "0";
                lbTaxTotal.Text = "0";
            }
        }

        private async void txtSearch_TextChanged(object sender, EventArgs e)
        {
            await GetData();
        }


        private async void frmPostedInvoice_Load(object sender, EventArgs e)
        {
            DataGridDesign.FormetCellStatus(dataGridView1);
            DataGridDesign.RightClickSelected(dataGridView1);
            DataGridDesign.DesignDataGridView(dataGridView1);
            foreach (InvoiceStatus item in (InvoiceStatus[])Enum.GetValues(typeof(InvoiceStatus)))
            {
                cbStatus.Items.Add(item);
            }
            foreach (var item in (InvoiceType[])Enum.GetValues(typeof(InvoiceType)))
            {

                if (item.ToEnumDisplay() != "R" && item.ToEnumDisplay() != "S")
                    cbInvoiceType.Items.Add(item.ToEnumDescription());
            }
            cbBranches.DataSource = await Session.UnitOfWork.Branch.GetAll();
            cbBranches.DisplayMember = nameof(Session.Branch.Name);
            cbBranches.ValueMember = nameof(Session.Branch.Id);
            await GetData();
        }



        private async void btnPrintAr_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count == 0) return;
            var row = dataGridView1.CurrentRow.DataBoundItem as Order;
            await ApiServices.DownloadPdf(row?.UUId, false, true, Language.Arabic);
        }

        private async void btnPrintEn_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count == 0) return;
            var row = dataGridView1.CurrentRow.DataBoundItem as Order;
            await ApiServices.DownloadPdf(row?.UUId, false, true, Language.English);
        }

        private void btnLocalPrint_Click(object sender, EventArgs e)
        {
            var row = dataGridView1.CurrentRow.DataBoundItem as Order;

            var rep = new repSalesA4Temp1();
            rep.Preview(row.Id.ToString());
        }

        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            var order = dataGridView1.CurrentRow.DataBoundItem as Order;
            int id = order.Id;

            var one = await Session.UnitOfWork.Order.GetFirst(x => x.Id == id, "Customer", "Orderdetails.TaxableItems");
            if (one == null) return;
            var frm = new frmCreateInvoice();
            frm.LoadData();
            frm.Current = one;
            frm.ShowDialog();
        }
        private async void btnCreateCreditNote_Click(object sender, EventArgs e)
        {
            var order = dataGridView1.CurrentRow.DataBoundItem as Order;
            if (order.OrderSanded != OrderSanded.Sanded)
            {
                Msg.Alart(AlartType.Error, "يجب ان تكون الفاتورة مرسلة ");
                return;
            }
            if (string.IsNullOrWhiteSpace(order.UUId))
            {
                Msg.Alart(AlartType.Error, "يجب التحقق من وجود UUID ");
                return;
            }
            if (order.Status != InvoiceStatus.Valid)
            {
                Msg.Alart(AlartType.Error, "يجب ان تكون الفاتورة صحيحة");
                return;
            }
            int id = order.Id;

            var one = await Session.UnitOfWork.Order.GetFirstAsNoTracking(x => x.Id == id, "Customer", "Orderdetails.TaxableItems");
            var frm = new frmCreateInvoice();
            frm.LoadData();
            one.InvoiceType = global::InvoiceType.CreditNote;
            frm.txtOldUUid.Text = one.UUId;
            one.Id = 0;
            one.UUId = null;
            one.SubmissionUUID = null;
            one.OrderSanded = OrderSanded.NotSent;
            one.Status = InvoiceStatus.NotAsync;
            frm.Current = one;
            frm.ShowDialog();
        }
        private async void btnCreateDebitNote_Click(object sender, EventArgs e)
        {
            var order = dataGridView1.CurrentRow.DataBoundItem as Order;
            if (order.OrderSanded != OrderSanded.Sanded)
            {
                Msg.Alart(AlartType.Error, "يجب ان تكون الفاتورة مرسلة ");
                return;
            }
            if (string.IsNullOrWhiteSpace(order.UUId))
            {
                Msg.Alart(AlartType.Error, "يجب التحقق من وجود UUID ");
                return;
            }
            if (order.Status != InvoiceStatus.Valid)
            {
                Msg.Alart(AlartType.Error, "يجب ان تكون الفاتورة صحيحة");
                return;
            }
            int id = order.Id;

            var one = await Session.UnitOfWork.Order.GetFirstAsNoTracking(x => x.Id == id, "Customer", "Orderdetails.TaxableItems");
            var frm = new frmCreateInvoice();
            frm.LoadData();
            one.InvoiceType = global::InvoiceType.CreditNote;
            frm.txtOldUUid.Text = one.UUId;
            one.Id = 0;
            one.UUId = null;
            one.SubmissionUUID = null;
            one.OrderSanded = OrderSanded.NotSent;
            one.Status = InvoiceStatus.NotAsync;
            frm.Current = one;
            frm.ShowDialog();
        }
        private async void btnLocalDelete_Click(object sender, EventArgs e)
        {
            string uuid = dataGridView1.CurrentRow.Cells[nameof(UUID)].Value.ToString();
            API aPI = new API();

            if (Msg.MsgBoxResult("هل تريد الحذف من قاعده البيانات الداخليه ؟"))
            {

                int id = dataGridView1.CurrentRow.Cells[nameof(Id)].Value.ToInt();

                var one = await Session.UnitOfWork.Order.GetFirst(x => x.Id == id);
                await Session.UnitOfWork.Order.Delete(one);
                Msg.Alart(AlartType.Save, "تم الحذف بنجاح");
                await GetData();

            }
        }

        private async void btnCheck_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count == 0) return;

            var row = dataGridView1.CurrentRow.DataBoundItem as Order;

            await ApiServices.ShowStatus(row.UUId);

        }


        private void dataGridView1_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                string consumerName = null;
                consumerName = ((Order)row.DataBoundItem).Customer.Name;
                row.Cells["CustomerName"].Value = consumerName;
            }
        }



        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            try
            {


                if (dataGridView1.RowCount == 0) return;
                SaveFileDialog open = new SaveFileDialog();
                open.FileName = Text;
                open.Filter = $"{Text} Doc (*.xlsx)|*.xlsx";
                //  open.Filter = "*.InfoDev";
                if (open.ShowDialog() == DialogResult.OK)
                {
                    ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;
                    FileInfo file = new FileInfo(open.FileName);
                    if (file.Exists)
                    {
                        file.IsReadOnly = false;
                        file.Delete();
                    }
                    using (ExcelPackage ep = new ExcelPackage(file))
                    {
                        var lst = dataGridView1.DataSource as List<Order>;
                        var ws = ep.Workbook.Worksheets.Add($"List Of {Text}");
                        var range = ws.Cells["A1"].LoadFromCollection(lst, true);
                        range.AutoFitColumns();
                        if (lst.Count > 1)
                        {
                            ws.Cells[lst.Count + 2, 6].Formula = $"=SUM(F1:F{lst.Count + 1})";
                            ws.Cells[lst.Count + 2, 7].Formula = $"=SUM(G1:G{lst.Count + 1})";
                            ws.Cells[lst.Count + 2, 8].Formula = $"=SUM(H1:H{lst.Count + 1})";

                        }

                        ep.Save();
                    }
                    Msg.Alart(AlartType.Save, "تم التصدير بنجاح");
                }
            }
            catch (Exception ex)
            {
                Msg.Alart(AlartType.Error, ex.Message);
            }
        }

        private async void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (IsOpenSearch)
            {
                if (dataGridView1.RowCount == 0) return;
                var order = dataGridView1.CurrentRow.DataBoundItem as Order;
                var one = await Session.UnitOfWork.Order.GetFirst(x => x.Id == order.Id, "Customer", "Orderdetails.TaxableItems");
                Order = one;
                this.Close();
            }
        }
        class ExportDetails
        {
            public string InvoiceType { get; set; }
            public string InvoiceId { get; set; }
            public string Customer { get; set; }
            public string Date { get; set; }
            public string ProductName { get; set; }
            public decimal UnitPrice { get; set; }
            public decimal Qty { get; set; }
            public decimal Net { get; set; }
            public decimal TotalTax { get; set; }
            public string UnitType { get; set; }
            public decimal Total { get; set; }
            public string Status { get; set; }
        }
        private void btnExportDetailsExcel_Click(object sender, EventArgs e)
        {
            try
            {

                if (dataGridView1.RowCount == 0) return;
                SaveFileDialog open = new SaveFileDialog();
                open.FileName = "تفاصيل الفواتير";
                open.Filter = $"{Text} Doc (*.xlsx)|*.xlsx";
                //  open.Filter = "*.InfoDev";
                if (open.ShowDialog() == DialogResult.OK)
                {
                    ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;
                    FileInfo file = new FileInfo(open.FileName);
                    if (file.Exists)
                    {
                        file.IsReadOnly = false;
                        file.Delete();
                    }
                    using (ExcelPackage ep = new ExcelPackage(file))
                    {
                        var lst = dataGridView1.DataSource as List<Order>;
                        var lstExprt = new List<ExportDetails>();
                        foreach (var order in lst)
                        {
                            foreach (var detail in order.Orderdetails)
                            {
                                var exportdetails = new ExportDetails
                                {
                                    InvoiceType = $"{order.InvoiceType.ToEnumDescription()} - {StaticData.Configuration.IssuerName}",
                                    Customer = order.Customer.Name,
                                    InvoiceId = order.InvoiceId,
                                    Date = order.Date.ToDateFormate(),
                                    ProductName = detail.ProductName,
                                    Qty = detail.Qty,
                                    Net = detail.Net,
                                    Total = detail.Total,
                                    TotalTax = detail.TaxableItems.Where(x => x.taxType != "T4").Sum(x => x.amount) - detail.TaxableItems.Where(x => x.taxType == "T4").Sum(x => x.amount),
                                    UnitPrice = detail.Price,
                                    UnitType = Session.Products.FirstOrDefault(x => x.Id == detail.ProductId).UnitCode,
                                    Status = order.Status.ToEnumDescription(),
                                };
                                lstExprt.Add(exportdetails);
                            }
                        }
                        var ws = ep.Workbook.Worksheets.Add($"List Of {Text}");
                        var range = ws.Cells["A1"].LoadFromCollection(lstExprt, true);
                        range.AutoFitColumns();
                        ExportDetails one;
                        ws.Cells["1:1"].First(c => c.Value.ToString() == nameof(one.InvoiceType)).Value = "اسم الشركة";
                        ws.Cells["1:1"].First(c => c.Value.ToString() == nameof(one.InvoiceId)).Value = "رقم الفاتورة";
                        ws.Cells["1:1"].First(c => c.Value.ToString() == nameof(one.Customer)).Value = "اسم العميل";
                        ws.Cells["1:1"].First(c => c.Value.ToString() == nameof(one.Date)).Value = "تاريخ الفاتورة";
                        ws.Cells["1:1"].First(c => c.Value.ToString() == nameof(one.ProductName)).Value = "اسم المنتج";
                        ws.Cells["1:1"].First(c => c.Value.ToString() == nameof(one.UnitPrice)).Value = "سعر الوحدة";
                        ws.Cells["1:1"].First(c => c.Value.ToString() == nameof(one.Qty)).Value = "كمية المنتج";
                        ws.Cells["1:1"].First(c => c.Value.ToString() == nameof(one.Net)).Value = "المبلغ الصافي";
                        ws.Cells["1:1"].First(c => c.Value.ToString() == nameof(one.UnitType)).Value = "وحدة قياس المنتج";
                        ws.Cells["1:1"].First(c => c.Value.ToString() == nameof(one.Total)).Value = "الاجمالي";
                        ep.Save();
                    }
                    Msg.Alart(AlartType.Save, "تم التصدير بنجاح");
                }
            }
            catch (Exception ex)
            {
                Msg.Alart(AlartType.Error, ex.Message);
            }
        }

        private async void btnSand_Click(object sender, EventArgs e)
        {
            this.btnSend.Enabled = false;
            var lst = dataGridView1.DataSource as List<Order>;
            var lstOfInvoiceExtarnal = new List<Global.Models.InvoiceExternal>();
            foreach (var item in lst)
            {
                lstOfInvoiceExtarnal.AddRange(ConvertOrderToInvoiceExternal.Convert(item));
            }
            ApiServices apiServices = new ApiServices();
            await apiServices.SendDocmument(lstOfInvoiceExtarnal);

            this.btnSend.Enabled = true;

        }
    }
}
