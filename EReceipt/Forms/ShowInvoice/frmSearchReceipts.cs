using EReceipt.SDK;
using EReceipt.SDK.Models.Response;
using EReceipt.Services;
using Global.BaseForms;
using Global.Helper;
using Green;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EReceipt.Forms.ShowInvoice
{
    public partial class frmSearchReceipts : frmMaster
    {
        public frmSearchReceipts()
        {
            InitializeComponent();
        }
        List<ReceiptRecent> lstResults;
        API api = new API();
        public async Task LoadData()
        {
            try
            {
                greenButton1.Enabled = false;
                DateTime? StartDate = null;
                DateTime? EndDate = null;
                if (txtdate.Visible)
                {
                    StartDate = txtdate.SelectionStart.Date;
                    EndDate = txtdate.SelectionEnd;
                }
                var PageNo = txtCount.Value.ToInt();
                string DocumentTypeCode = "";
                if (cbDocumentTypeCode.SelectedItem != null)
                {
                    DocumentTypeCode = ((InvoiceType)Enum.Parse(typeof(InvoiceType), cbDocumentTypeCode.Text)).ToEnumDisplay();
                    //if (DocumentTypeCode == "R")
                    //    DocumentTypeCode = "r";
                }
                var mddel = new ModelGetSearchReceipt
                {
                    DateTimeIssuedFrom = StartDate,
                    DateTimeIssuedTo = EndDate,
                    FreeText = txtFreeText.Text,
                    PageNo = PageNo,
                    PageSize = 100,
                    ReceiverName = txtRecevierName.Text,
                    ReceiverRegisterationNumber = txtRecevierId.Text,
                    DocumentTypeCode = DocumentTypeCode,
                    Direction = cbDirection.Text,
                    SortBy = cbSortBy.Text,
                    SortDir = cbSortDir.Text,
                };
                var GetRecentDocumentsModel = await api.SearchReceipts(mddel);
                greenButton1.Enabled = true;
                if (GetRecentDocumentsModel == null)
                {
                    if (lstResults != null)
                        lstResults.Clear();
                    dataGridView1.DataSource = null;

                    return;
                }
                lstResults = GetRecentDocumentsModel.receipts;
                txtTotalCount.Text = GetRecentDocumentsModel.metadata.totalCount.ToString();
                txtTotalPages.Text = GetRecentDocumentsModel.metadata.totalPages.ToString();
                if (GetRecentDocumentsModel.metadata.totalPages.ToInt() > 0)
                {

                    txtCount.Maximum = GetRecentDocumentsModel.metadata.totalPages.ToInt();
                    dataGridView1.DataSource = lstResults;
                }

            }
            catch
            {

            }
            greenButton1.Enabled = true;


        }

        private async void frmGetRecentDocuments_Load(object sender, EventArgs e)
        {
            DataGridDesign.FormetCellStatus(dataGridView1);
            DataGridDesign.RightClickSelected(dataGridView1);
            DataGridDesign.DesignDataGridView(dataGridView1);
            foreach (var item in (InvoiceType[])Enum.GetValues(typeof(InvoiceType)))
            {
                if (item.ToEnumDisplay() == "S" || item.ToEnumDisplay() == "R" || item.ToEnumDisplay() == "RWR")
                    cbDocumentTypeCode.Items.Add(item.ToString());
            }
            cbDocumentTypeCode.SelectedIndex = 0;
            cbSortBy.SelectedIndex = 1;
            cbSortDir.SelectedIndex = 2;
            await LoadData();
        }

        private async void txtCount_ValueChanged(object sender, EventArgs e)
        {
            await LoadData();
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView1.RowCount == 0) return;


        }



        private async void btnAsyncLoaclDB_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count == 0) return;
            this.Cursor = Cursors.WaitCursor;
            var lst = dataGridView1.DataSource as List<ReceiptRecent>;
            foreach (var item in lst)
            {
                await SyncToLoaclDb(item);
            }
            Msg.Alart(AlartType.Update);
            this.Cursor = Cursors.Default;

        }

        private async Task SyncToLoaclDb(ReceiptRecent item)
        {
            try
            {

                API api = new API();
                var DocumentModel = await api.GetReceipt(item.uuid);
                var lstOfDocument = new List<EReceipt.SDK.Models.Request.Receipt>();
                lstOfDocument.Add(DocumentModel.ReceiptSended);
                await OrderServices.SaveOrder(lstOfDocument, item.submissionUuid, item.uuid, item.status);

            }
            catch
            {

                this.Cursor = Cursors.Default;
            }


        }







        private void btnOpen_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count == 0) return;
            var row = dataGridView1.CurrentRow.DataBoundItem as ReceiptRecent;

            var dateTimeIssued = Convert.ToDateTime(row.dateTimeIssued).ToString("yyyy-MM-ddTHH:mm:ssZ");
            var url = api.QrCode(row.uuid, dateTimeIssued);
            Process.Start(url);
        }



        private async void btnUpdateStatus_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count == 0) return;
            var rowItem = dataGridView1.CurrentRow.DataBoundItem as ReceiptRecent;
            this.Cursor = Cursors.WaitCursor;
            await SyncToLoaclDb(rowItem);
            Msg.Alart(AlartType.Update);
            this.Cursor = Cursors.Default;
        }

        private async void btnCheck_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count == 0) return;
            var row = dataGridView1.CurrentRow.DataBoundItem as ReceiptRecent;

            var s = await api.GetReceiptDetails(row.uuid);
            MessageBox.Show(s.receipt.status);

        }

        private async void greenButton1_Click_1(object sender, EventArgs e)
        {
            await LoadData();
        }


        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count == 0) return;
            var row = dataGridView1.CurrentRow.DataBoundItem as ReceiptRecent;

            var dateTimeIssued = Convert.ToDateTime(row.dateTimeIssued).ToString("yyyy-MM-ddTHH:mm:ssZ");
            var url = api.Print(row.uuid, dateTimeIssued);
            Process.Start(url);
        }

        private void greenCheckBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (greenCheckBox1.Checked)
            {
                txtdate.Visible = true;
            }
            else
            {
                txtdate.Visible = false;
            }
        }

        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.RowCount == 0) return;
                SaveFileDialog open = new SaveFileDialog();

                open.FileName = $"تصدير الايصالات";
                open.Filter = $"{Text} Doc (*.xlsx)|*.xlsx";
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
                        var lst = dataGridView1.DataSource as List<ReceiptRecent>;
                        var ws = ep.Workbook.Worksheets.Add($"List Of {Text}");
                        var range = ws.Cells["A1"].LoadFromCollection(lst, true);
                        range.AutoFitColumns();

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
    }
}
