
using E_Invoice_System.Reports;
using EReceipt.SandInvoice;
using EReceipt.SDK;
using EReceipt.Services;
using Global.BaseForms;
using Global.Helper;
using InternalDatabase.Models;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EReceipt.Forms.ShowInvoice
{
    public partial class frmPostedReceipt : frmMaster
    {
        public frmPostedReceipt()
        {
            InitializeComponent();
        }
        public bool IsOpenSearch { get; set; } = false;
        public string UUid { get; set; }
        API api = new API();

        private async void btnSearch_Click(object sender, EventArgs e)
        {


            await GetData();
        }
        private async Task GetData()
        {
            try
            {
                await BackgroundWorkerStatusReceipts.GetReceiptNotAsyncAuto();
                OrderType? orderType = null;
                string BrancheId = null;
                if (cbOrderType.SelectedItem != null)
                {

                    orderType = cbOrderType.GetValueEunm<OrderType>();
                }
                InvoiceType? invocieType = null;
                if (cbInvoiceType.SelectedItem != null)
                {
                    invocieType = cbInvoiceType.Text.GetEnumValueFromDescription<InvoiceType>();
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
                                        (x.InvoiceType == global::InvoiceType.Receipt || x.InvoiceType == global::InvoiceType.ReturnReceipt || x.InvoiceType== global::InvoiceType.ReturnReceiptWithoutReference) &&
                                    (x.InvoiceId.Contains(txtSearch.Text) || x.UUId.Contains(txtSearch.Text) || x.Customer.Name.ToLower().Contains(txtSearch.Text.ToLower())), "Customer");


                dataGridView1.DataSource = lst.OrderByDescending(x => x.CreationDate).ToList();



                lbLine.Text = lst.Count().ToString();
                lbTotal.Text = lst.Sum(x => x.Total).ToString();
                lbTaxTotal.Text = lst.Sum(x => x.TotalTax).ToString();
                if (dataGridView1.Rows.Count == 0)
                {
                    lbLine.Text = "0";
                    lbTotal.Text = "0";
                    lbTaxTotal.Text = "0";
                }
            }
            catch (Exception)
            {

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

                if (item.ToEnumDisplay() == "S" || item.ToEnumDisplay() == "R" || item.ToEnumDisplay() == "RWR")
                    cbInvoiceType.Items.Add(item.ToEnumDescription());

            }
            cbBranches.DataSource = await Session.UnitOfWork.Branch.GetAll();
            cbBranches.DisplayMember = nameof(Session.Branch.Name);
            cbBranches.ValueMember = nameof(Session.Branch.Id);
            await GetData();
        }





        private void btnLocalPrint_Click(object sender, EventArgs e)
        {
            var id = dataGridView1.CurrentRow.Cells[nameof(Id)].Value.ToString();
            var rep = new repReceipt();
            rep.Preview(id);
            //var rep = new repSalesA4Temp1();
            //rep.Preview(id);
        }

        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            int id = dataGridView1.CurrentRow.Cells[nameof(Id)].Value.ToInt();

            var one = await Session.UnitOfWork.Order.GetFirst(x => x.Id == id, "Orderdetails", "Customer", "Orderdetails.TaxableItems");
            if (one == null) return;
            var frm = new frmCreateReceipt();
            frm.Current = one;
            frm.ShowDialog();
        }

        private async void btnLocalDelete_Click(object sender, EventArgs e)
        {
            string uuid = dataGridView1.CurrentRow.Cells[nameof(UUID)].Value.ToString();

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
            try
            {

                var row = dataGridView1.CurrentRow.DataBoundItem as Order;
                var Status =await ApiServices.ShowStatus(new DocumentSummaryModel { SubmissionUUID= row.SubmissionUUID, InvoiceId =row.InvoiceId, UUID=row.UUId });
                
                row.Status= Status;
                dataGridView1.Refresh();

            }
            catch (Exception)
            {

            }




        }


        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (IsOpenSearch)
            {
                if (dataGridView1.RowCount == 0) return;
                var order = dataGridView1.CurrentRow.DataBoundItem as Order;
                UUid = order.UUId;
                this.Close();
            }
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

        private void btnPrintFromSite_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count == 0) return;
            var row = dataGridView1.CurrentRow.DataBoundItem as Order;

            var dateTimeIssued = Convert.ToDateTime(row.Date).ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ssZ");
            var url = api.Print(row.UUId, dateTimeIssued);
            Process.Start(url);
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

        private async void btnSend_Click(object sender, EventArgs e)
        {
            this.btnSend.Enabled = false;
            var lst = dataGridView1.DataSource as List<Order>;
            var lstOfInvoiceExtarnal = new List<Global.Models.InvoiceExternal>();
            foreach (var item in lst)
            {
                lstOfInvoiceExtarnal.AddRange(ConvertOrderToInvoiceExternal.Convert(item));
            }
            ApiServices apiServices = new ApiServices();
            await apiServices.SendReceipt(lstOfInvoiceExtarnal);

            this.btnSend.Enabled = true;
        }
    }
}
