using EReceipt.SDK;
using EReceipt.SDK.Models.Response;
using EReceipt.Services;
using Global.BaseForms;
using Global.Helper;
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
    public partial class frmGetRecentReceipts : frmMaster
    {
        public frmGetRecentReceipts()
        {
            InitializeComponent();
        }
        List<ReceiptRecent> lstResults;
        API api = new API();
        public async void LoadData()
        {
            try
            {

                var PageNo = txtCount.Value.ToInt();
                string DocumentTypeCode = "";
                if (cbDocumentTypeCode.SelectedItem != null)
                {
                    DocumentTypeCode = ((InvoiceType)Enum.Parse(typeof(InvoiceType), cbDocumentTypeCode.Text)).ToEnumDisplay();
                    //if (DocumentTypeCode == "R")
                    //    DocumentTypeCode = "r";
                }
                var mddel = new ModelGetRecentReceipt
                {
                    PageNo = PageNo,
                    PageSize = 100,
                    PaymentMethod = cbPaymentMethod.GetValueEunm<PaymentMethod>().ToString(),
                    Status = cbStatus.Text,
                    Uuid = txtUUId.Text,
                    SubmissionUuid = txtSubmissionUUID.Text,
                    ReceiptNumber = txtReceiptNumber.Text,
                    ReceiverName = txtRecevierName.Text,
                    ReceiverRegisterationNumber = txtRecevierId.Text,
                    DocumentTypeCode = DocumentTypeCode,
                    Direction = cbDirection.Text,
                    SortBy = cbSortBy.Text,
                    SortDir = cbSortDir.Text,
                };
                var GetRecentDocumentsModel = await api.GetRecentReceipts(mddel);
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


        }


        private void frmGetRecentDocuments_Load(object sender, EventArgs e)
        {
            DataGridDesign.FormetCellStatus(dataGridView1);
            DataGridDesign.RightClickSelected(dataGridView1);
            DataGridDesign.DesignDataGridView(dataGridView1);
            cbPaymentMethod.FillCompoBoxFromEunm<PaymentMethod>();
            foreach (var item in (InvoiceType[])Enum.GetValues(typeof(InvoiceType)))
            {

                if (item.ToEnumDisplay() == "S" || item.ToEnumDisplay() == "R" ||item.ToEnumDisplay()=="RWR")
                    cbDocumentTypeCode.Items.Add(item.ToString());

            }
            cbDocumentTypeCode.SelectedIndex = 0;
            cbSortBy.SelectedIndex = 1;
            cbSortDir.SelectedIndex = 2;
            LoadData();
        }

        private void txtCount_ValueChanged(object sender, EventArgs e)
        {
            LoadData();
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
                if (DocumentModel==null)
                {
                    Msg.Alart(AlartType.help, "حاول بعد مرة اخري بعد قليل");
                    return;
                }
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

       
        private void greenButton1_Click_1(object sender, EventArgs e)
        {
            LoadData();
        }


        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count == 0) return;
            var row = dataGridView1.CurrentRow.DataBoundItem as ReceiptRecent;

            var dateTimeIssued = Convert.ToDateTime(row.dateTimeIssued).ToString("yyyy-MM-ddTHH:mm:ssZ");
            var url = api.Print(row.uuid, dateTimeIssued);
            Process.Start(url);
        }

    }
}
