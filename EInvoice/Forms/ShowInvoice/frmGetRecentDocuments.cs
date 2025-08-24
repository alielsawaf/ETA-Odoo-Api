using EInvoice.SDK;
using EInvoice.SDK.Model.Request;
using EInvoice.SDK.Models.Response;
using EInvoice.Services;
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

namespace EInvoice.Forms.ShowInvoice
{
    public partial class frmGetRecentDocuments : frmMaster
    {
        public frmGetRecentDocuments()
        {
            InitializeComponent();
        }
        List<RecentDocument> lstResults;
        public async Task LoadData()
        {
            try
            {
                API aPI = new API();
                var GetRecentDocumentsModel = await aPI.GetRecentDocuments(txtCount.Value.ToString());
                if (GetRecentDocumentsModel == null) return;
                lstResults = GetRecentDocumentsModel.result;
                FilterGrid();
                txtTotalCount.Text = GetRecentDocumentsModel.metadata.totalCount.ToString();
                txtTotalPages.Text = GetRecentDocumentsModel.metadata.totalPages.ToString();
                if (GetRecentDocumentsModel.metadata.totalPages.ToInt() > 0)
                {
                    txtCount.Maximum = GetRecentDocumentsModel?.metadata.totalPages == 0 ? 1 : GetRecentDocumentsModel.metadata.totalPages;
                }

            }
            catch
            {

            }


        }

        private void FilterGrid()
        {
            var StartDate = monthCalendar2.SelectionStart;
            var EndDate = monthCalendar2.SelectionEnd;
            var internalId = txtInternalID.Text;
            var uuid = txtUUId.Text;
            var submissionUUID = txtSubmissionUUID.Text;
            var receiverId = txtRecevierId.Text;
            var receiverName = txtRecevierName.Text;
            var IssuerId = txtIssuerId.Text;
            var IssuerName = txtIssuerName.Text;
            var status = cbStatus.Text;
            var documentTypeNameSecondaryLang = cbInvoiceType.Text;
            var bills = cbBills.Text;
            var CancelOrReject = cbCancel.Text;
            var lst = lstResults.Where(x =>
            (!chDate.Checked ? true :
            x.dateTimeIssued.ToDateTime().Day >= StartDate.Day &&
            x.dateTimeIssued.ToDateTime().Month >= StartDate.Month &&
            x.dateTimeIssued.ToDateTime().Year >= StartDate.Year &&
            x.dateTimeIssued.ToDateTime().Day <= EndDate.Day &&
            x.dateTimeIssued.ToDateTime().Month <= EndDate.Month &&
            x.dateTimeIssued.ToDateTime().Year <= EndDate.Year) &&
            (!chNumber.Checked || string.IsNullOrWhiteSpace(internalId) ? true : x.internalId == internalId) &&
            (!chNumber.Checked || string.IsNullOrWhiteSpace(uuid) ? true : x.uuid == uuid) &&
            (!chNumber.Checked || string.IsNullOrWhiteSpace(submissionUUID) ? true : x.submissionUUID == submissionUUID) &&
            (!cbRecevier.Checked || string.IsNullOrWhiteSpace(receiverId) ? true : x.receiverId == receiverId) &&
            (!cbRecevier.Checked || string.IsNullOrWhiteSpace(receiverName) ? true : x.receiverName.Contains(receiverName)) &&
            (!chSupplier.Checked || string.IsNullOrWhiteSpace(IssuerId) ? true : x.issuerId == IssuerId) &&
            (!chSupplier.Checked || string.IsNullOrWhiteSpace(IssuerName) ? true : x.issuerName.Contains(IssuerName)) &&
            (!chStatus.Checked || string.IsNullOrWhiteSpace(status) ? true : x.status == status) &&
            (!chInvoiceType.Checked || string.IsNullOrWhiteSpace(documentTypeNameSecondaryLang) ? true : x.documentTypeNameSecondaryLang == documentTypeNameSecondaryLang) &&
            (!chBills.Checked || string.IsNullOrWhiteSpace(bills) ? true : bills == "مشتريات" ? x.receiverId == StaticData.Configuration.IssuerId : x.receiverId != StaticData.Configuration.IssuerId) &&
            (!chStatus.Checked || string.IsNullOrWhiteSpace(CancelOrReject) ? true : CancelOrReject == "Cancelled" ? x.cancelRequestDate != null : x.rejectRequestDate != null)




              ).ToList();
            dataGridView1.DataSource = lst;
            if (dataGridView1.ColumnCount == 0) return;
            dataGridView1.Columns["publicUrl"].Visible = false;
            dataGridView1.Columns["createdByUserId"].Visible = false;

        }

        private async void frmGetRecentDocuments_Load(object sender, EventArgs e)
        {
            DataGridDesign.FormetCellStatus(dataGridView1);
            DataGridDesign.RightClickSelected(dataGridView1);
            DataGridDesign.DesignDataGridView(dataGridView1);
            await LoadData();
        }

        private void greenButton1_Click(object sender, EventArgs e)
        {
            //LoadData();
            FilterGrid();
        }

        private async void txtCount_ValueChanged(object sender, EventArgs e)
        {
            await LoadData();
        }




        private async void btnAsyncLoaclDB_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count == 0) return;
            this.Cursor = Cursors.WaitCursor;
            var lst = dataGridView1.DataSource as List<RecentDocument>;
            foreach (var item in lst)
            {
                await SyncToLoaclDb(item);
            }
            Msg.Alart(AlartType.Update,"تم التزامن بنجاح");
            this.Cursor = Cursors.Default;

        }

        private async Task SyncToLoaclDb(RecentDocument item)
        {
            try
            {
                API api = new API();
                var DocumentModel = await api.GetDocuments(item.uuid);
                if(DocumentModel.DocumentSanded == null) return;
                var lstOfDocument = new List<Document>();
                lstOfDocument.Add(DocumentModel.DocumentSanded);
                await OrderServices.SaveOrder(lstOfDocument, item.submissionUUID, item.uuid, item.status);
                api = null;
                lstOfDocument = null;
            }
            catch
            {

                this.Cursor = Cursors.Default;
            }


        }

        private async void btnSavePdf_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count == 0) return;
            FolderBrowserDialog sfd = new FolderBrowserDialog();
            //this.Enabled = false;
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                var lst = dataGridView1.DataSource as List<RecentDocument>;
                foreach (var item in lst)
                {

                    try
                    {
                        string fileName = $@"{sfd.SelectedPath}\\{item.internalId}.pdf";
                        await ApiServices.DownloadPdf(item.uuid, false,false,  Language.Arabic, fileName);
                        
                    }
                    catch (Exception)
                    {

                        continue;
                    }
                }
                //this.Enabled = true;

                Msg.Alart(AlartType.Save);
            }

        }



        private async void btnCanceled_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count == 0) return;
            var rowItem = dataGridView1.CurrentRow.DataBoundItem as RecentDocument;

            await ApiServices.CancelDocument(rowItem.uuid);

        }

        private void btnOpen_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count == 0) return;
            Process.Start(dataGridView1.CurrentRow.Cells["publicUrl"].Value.ToString());
        }

        private async void btnReject_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count == 0) return;
            var uuid = dataGridView1.CurrentRow.Cells["uuid"].Value.ToString();
            API api = new API();
            await api.CanceInvoice(uuid, "rejected");

        }

        private async void btnSavePdfAr_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count == 0) return;
            var rowItem = dataGridView1.CurrentRow.DataBoundItem as RecentDocument;
            await ApiServices.DownloadPdf(rowItem?.uuid, false, true, Language.Arabic);
        }
        private async void btnSavePdfEn_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count == 0) return;
            var rowItem = dataGridView1.CurrentRow.DataBoundItem as RecentDocument;
            await ApiServices.DownloadPdf(rowItem?.uuid, false, true, Language.English);
        }

        private async void btnUpdateStatus_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count == 0) return;
            var rowItem = dataGridView1.CurrentRow.DataBoundItem as RecentDocument;
            this.Cursor = Cursors.WaitCursor;
            await SyncToLoaclDb(rowItem);
            Msg.Alart(AlartType.Update);
            this.Cursor = Cursors.Default;
        }

        private async void btnCheck_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count == 0) return;
            var uuid = dataGridView1.CurrentRow.Cells["uuid"].Value?.ToString();
            await ApiServices.ShowStatus(uuid);
        }





        private async void btnDeclineCancel_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count == 0) return;
            var rowItem = dataGridView1.CurrentRow.DataBoundItem as RecentDocument;
            this.Cursor = Cursors.WaitCursor;
            API api = new API();
            var isAccept = await api.DeclineCancel(rowItem.uuid);
            if (isAccept)
            {
                Msg.Alart(AlartType.Save, "تم اعتراض الالغاء");
            }
            this.Cursor = Cursors.Default;
        }

        private async void btnDeclineRejection_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count == 0) return;
            var rowItem = dataGridView1.CurrentRow.DataBoundItem as RecentDocument;
            this.Cursor = Cursors.WaitCursor;
            API api = new API();
            var isAccept = await api.DeclineRejection(rowItem.uuid);
            if (isAccept)
            {
                Msg.Alart(AlartType.Save, "تم اعتراض الالغاء");
            }
            this.Cursor = Cursors.Default;
        }

    }
}
