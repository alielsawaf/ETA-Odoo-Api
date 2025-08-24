using EInvoice.SDK;
using EInvoice.SDK.Model.Request;
using EInvoice.SDK.Models.Request;
using EInvoice.Services;
using Global.BaseForms;
using Global.Helper;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EInvoice.Forms.ShowInvoice
{
    public partial class frmSearchDocuments : frmMaster
    {

        public frmSearchDocuments()
        {
            InitializeComponent();
        }

        public async Task LoadData()
        {
            try
            {
               
                var StartDate = monthCalendar2.SelectionStart.Date;
                var EndDate = monthCalendar2.SelectionEnd;
                StartDate = new DateTime(StartDate.Year, StartDate.Month, StartDate.Day, 0, 0, 0).ToUniversalTime();
                EndDate = new DateTime(EndDate.Year, EndDate.Month, EndDate.Day, 23, 59, 59).AddSeconds(1).ToUniversalTime();
                var totalDays = (StartDate.Date - EndDate.Date).TotalDays;
                if (totalDays > 31)
                {
                    Msg.Alart(AlartType.help, "يجب ان لا يزيد التاريخ عن 31 يوم  ");
                    return;
                }
                var status = cbStatus.GetValueEunm<InvoiceStatus>();
                var receivertype = cbReceverType.GetValueEunm<CustomerType>();
                var issuertype = cbIssuerType.GetValueEunm<CustomerType>();
                var documentType = cbDocumentType.GetValueEunm<InvoiceType>();
                List<SDK.Models.Response.RecentDocument> lst = new List<SDK.Models.Response.RecentDocument>();

                API aPI = new API();
                string continuationToken = "";
                var model = new SearchDocumentsModel()
                {
                    receiverId = cbRecevier.Checked ? txtRecevierId.Text : "",
                    receiverType = cbRecevier.Checked ? receivertype.ToEnumDisplay() : "",
                    issuerId = chSupplier.Checked ? txtIssuerId.Text : "",
                    issuerType = chSupplier.Checked ? issuertype.ToEnumDisplay() : "",
                    direction = chDirection.Checked ? cbInvoiceType.Text : "",
                    continuationToken = continuationToken,
                    pageSize = 1000,
                    documentType = chDocumentType.Checked ? documentType.ToEnumDisplay() : "",
                    status = chStatus.Checked ? status.ToString() : "",
                    submissionDateFrom = "",
                    submissionDateTo ="",
                    issueDateFrom = StartDate.ToString("yyyy-MM-ddTHH:mm:ssZ"),
                    issueDateTo = EndDate.ToString("yyyy-MM-ddTHH:mm:ssZ") ,


                };
                this.Cursor = Cursors.Hand;
                btnSearch.Enabled = false;
                while (continuationToken != "EndofResultSet")
                {

                    model.continuationToken = continuationToken;

                    var response = await aPI.SearchDocuments(model);
                    if (response == null) break;
                    continuationToken = response.metadata.continuationToken;
                    if (continuationToken != "EndofResultSet")
                    {
                        Thread.Sleep(2000);

                    }
                    lst.AddRange(response.result);
                }
                btnSearch.Enabled = true;

                this.Cursor = Cursors.Default;
                dataGridView1.DataSource = lst;
                if (lst == null)
                {

                    return;
                }
                dataGridView1.Columns["publicUrl"].Visible = false;
                dataGridView1.Columns["createdByUserId"].Visible = false;

                lblCount.Text = lst.Count.ToString();

            }
            catch
            {

            }


        }



        private async void frmGetRecentDocuments_Load(object sender, EventArgs e)
        {
            DataGridDesign.FormetCellStatus(dataGridView1);
            DataGridDesign.RightClickSelected(dataGridView1);
            DataGridDesign.DesignDataGridView(dataGridView1);
            cbReceverType.FillCompoBoxFromEunm<CustomerType>(false);
            cbIssuerType.FillCompoBoxFromEunm<CustomerType>();
            cbStatus.FillCompoBoxFromEunm<InvoiceStatus>();

            cbDocumentType.Items.Clear();
            foreach (var item in (InvoiceType[])Enum.GetValues(typeof(InvoiceType)))
            {

                if (item.ToEnumDisplay() == "I" || item.ToEnumDisplay() == "C" || item.ToEnumDisplay() == "D")
                    cbDocumentType.Items.Add(item);

            }
            cbDocumentType.SelectedIndex = 0;
            await LoadData();
        }

        private async void greenButton1_Click(object sender, EventArgs e)
        {
            await LoadData();
        }

        private async void txtCount_ValueChanged(object sender, EventArgs e)
        {

            await LoadData();
        }




        private async void btnAsyncLoaclDB_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count == 0) return;
            this.Cursor = Cursors.WaitCursor;
            var lst = dataGridView1.DataSource as List<EInvoice.SDK.Models.Response.RecentDocument>;
            var count = lblCount.Text.ToInt();
            ProgressBar1.Maximum = count;
            ProgressBar1.Value = 0;
            txtpg.Text = "";
            foreach (var item in lst)
            {
                await SyncToLoaclDb(item);
                try
                {
                    ProgressBar1.Value += 1;
                    //Thread.Sleep(100);
                    txtpg.Text = $"{ProgressBar1.Value}";
                }
                catch (Exception)
                {
                    continue;
                }


            }
            //txtpg.Text = "";
            await Task.Delay(500);
            Msg.Alart(AlartType.Save);
            this.Cursor = Cursors.Default;

        }

        private async Task SyncToLoaclDb(EInvoice.SDK.Models.Response.RecentDocument item)
        {
            try
            {

                API api = new API();
                var DocumentModel = await api.GetDocuments(item.uuid);
                var lstOfDocument = new List<Document>();
                if (DocumentModel.DocumentSanded == null)
                {
                    //var getSubmission = await api.GetSubmission(item.submissionUUID);
                    return;
                }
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
                var lst = dataGridView1.DataSource as List<EInvoice.SDK.Models.Response.RecentDocument>;
                var count = lblCount.Text.ToInt();
                ProgressBar1.Maximum = count;
                ProgressBar1.Value = 0;
                txtpg.Text = "";
                foreach (var item in lst)
                {

                    try
                    {

                        await Task.Delay(5000);
                        string fileName = $@"{sfd.SelectedPath}\\{item.internalId}.pdf";
                        await ApiServices.DownloadPdf(item.uuid, false, false, Language.Arabic, fileName);
                        ProgressBar1.Value += 1;
                        txtpg.Text = $"{ProgressBar1.Value}";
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
            var rowItem = dataGridView1.CurrentRow.DataBoundItem as EInvoice.SDK.Models.Response.RecentDocument;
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
            var rowItem = dataGridView1.CurrentRow.DataBoundItem as EInvoice.SDK.Models.Response.RecentDocument;
            await ApiServices.DownloadPdf(rowItem?.uuid, false, true, Language.Arabic);
        }
        private async void btnSavePdfEn_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count == 0) return;
            var rowItem = dataGridView1.CurrentRow.DataBoundItem as EInvoice.SDK.Models.Response.RecentDocument;
            await ApiServices.DownloadPdf(rowItem?.uuid, false, true, Language.English);
        }

        private async void btnUpdateStatus_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count == 0) return;
            var rowItem = dataGridView1.CurrentRow.DataBoundItem as EInvoice.SDK.Models.Response.RecentDocument;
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
            var rowItem = dataGridView1.CurrentRow.DataBoundItem as EInvoice.SDK.Models.Response.RecentDocument;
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
            var rowItem = dataGridView1.CurrentRow.DataBoundItem as EInvoice.SDK.Models.Response.RecentDocument;
            this.Cursor = Cursors.WaitCursor;
            API api = new API();
            var isAccept = await api.DeclineRejection(rowItem.uuid);
            if (isAccept)
            {
                Msg.Alart(AlartType.Save, "تم اعتراض الالغاء");
            }
            this.Cursor = Cursors.Default;
        }

        private void btnExportExcel_Click(object sender, EventArgs e)
        {

            try
            {


                if (dataGridView1.RowCount == 0) return;
                SaveFileDialog open = new SaveFileDialog();
                var StartDate = monthCalendar2.SelectionStart.ToDateFormate();
                var EndDate = monthCalendar2.SelectionEnd.ToDateFormate();
                open.FileName = $"{StartDate} To {EndDate}";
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
                        var lst = dataGridView1.DataSource as List<EInvoice.SDK.Models.Response.RecentDocument>;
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

        private void button1_Click(object sender, EventArgs e)
        {
          
            //var culture = new CultureInfo("ar-AE").DateTimeFormat;
            //var d = Enumerable.Range(2020, DateTime.Now.Year - 2020 + 1).
            //    Select(y=>  Enumerable.Range(1, 12).Select(x => culture.GetMonthName(x) + " " + y)).SelectMany(x=>x).ToList();
            //comboBox1.DataSource = d;

            //var item = culture.GetMonthName(DateTime.Now.Month) + " " + DateTime.Now.Year;
            //comboBox1 .SelectedItem = item;

            //var split = comboBox1.Text.Split(' ');
            //var year = split[1].ToInt();
            //var month = culture.MonthNames.ToList().IndexOf(split[0]) + 1;
            //var date = new DateTime(year, month, 1);
            //int days = DateTime.DaysInMonth(year, month);
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            //var culture = new CultureInfo("ar-AE").DateTimeFormat;
            //var split = comboBox1.Text.Split(' ');
            //var year = split[1].ToInt();
            //var month = culture.MonthNames.ToList().IndexOf(split[0]) + 1;
            //var date = new DateTime(year, month, 1);
            //int days = DateTime.DaysInMonth(year, month);
        }
    }
}
