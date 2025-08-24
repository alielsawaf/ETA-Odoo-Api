
using EInvoice.Forms.Basic;
using EInvoice.SDK.Models.Response;
using EReceipt.SDK;
using EReceipt.SDK.Models.Request;
using EReceipt.SDK.Models.Response;
using EReceipt.Services;
using Global.BaseForms;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace EReceipt.Forms.ShowInvoice
{
    public partial class frmRequestReceiptPackage : frmMaster
    {
        public frmRequestReceiptPackage()
        {
            InitializeComponent();
        }

        private async void btnShow_Click(object sender, EventArgs e)
        {
            var StartDate = monthCalendar2.SelectionStart.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ssZ");
            var EndDate = monthCalendar2.SelectionEnd.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ssZ");

            string PackageType = rbFull.Checked ? rbFull.Tag.ToString() : rbSummary.Tag.ToString();
            string Packageformat = pFileFormat.Controls.OfType<Green.GreenRadioButton>().First(x => x.Checked).Text;//
            string branchNumber = "";
            string posSerial = "";
            string receiverSenderId = "";
            string submissionUUID = "";
            if (chBranches.Checked)
            {
                branchNumber = string.IsNullOrWhiteSpace(txtBranch.Text) ? "" : txtBranch.Text;
            }
            if (chPosSerial.Checked)
            {
                posSerial = string.IsNullOrWhiteSpace(txtPosSerial.Text) ? "" : txtPosSerial.Text;
            }
            if (chCustomer.Checked)
            {
                receiverSenderId = string.IsNullOrWhiteSpace(txtCustomer.Text) ? "" : txtCustomer.Text;
            } 
            if (chSubmissionUUID.Checked)
            {
                submissionUUID = string.IsNullOrWhiteSpace(txtSubmissionUUID.Text) ? "" : txtSubmissionUUID.Text;
            }
            RequestReceiptPackageModel packageModel = new RequestReceiptPackageModel
            {
                type = PackageType,
                format = Packageformat,
                queryParameters = new QueryParameters
                { 
                    branchNumber = branchNumber,
                     represntedTaxpayerTypeId= "Both",
                    posSerial = posSerial,
                     submissionUUID=submissionUUID,
                    itemCodes = null,
                    dateFrom = StartDate,
                    dateTo = EndDate,
                    documentTypeNames = GetChecked(pDocumentTypeNames).ToList(),
                    receiverSenderType = "",
                    receiverSenderId = receiverSenderId,
                }
            };

            API aPI = new API();
            var response1 = await aPI.RequestReceiptPackage(packageModel);

            if (response1.StatusCode == System.Net.HttpStatusCode.OK)
            {
                
                await LoadData();

                MessageBox.Show("تم اضافة الملف بنجاح");

            }
            else
            {
                MessageBox.Show(response1.Content);
            }
        }
        public class ResponseRequestDocumentPackage
        {
            public string requestId { get; set; }
        }
        private IEnumerable<string> GetChecked(Green.GreenPanelHeader panelHeader)
        {
            var lst = panelHeader.Controls.OfType<Green.GreenCheckBox>().Where(x => x.Tag.ToString() != "Active").ToList();
            foreach (var item in lst)
            {
                if (item.Checked)
                {
                    yield return item.Tag.ToString();
                }
            }
        }

        private void frmRequestDocumentPackage_Shown(object sender, EventArgs e)
        {
            Task.Run(() =>
            {

                if (!string.IsNullOrWhiteSpace(StaticData.TokenPos))
                    btnSatuts.Invoke((MethodInvoker)delegate () { btnSatuts.BackgroundColor = Color.Green; });



            });
        }

        private void rbSummary_CheckedChanged(object sender, EventArgs e)
        {
            if (rbSummary.Checked)
            {
                rbCSV.Visible = true;
            }
        }

        private void rbFull_CheckedChanged(object sender, EventArgs e)
        {
            if (rbFull.Checked)
            {
                rbCSV.Visible = false;
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private async void OpenFile(string requestId, string fileName)
        {
            var formate = Format.Get().Value.ToString();
            var type = Types.Get().Value.ToString();
            string internalFile = $"{requestId}_1.{formate}";
            string DocumnetPath = $"{Application.StartupPath}\\{internalFile}";
            using (ZipArchive zip = ZipFile.OpenRead(fileName))
            {

                if (type == "Full")
                {
                    DocumnetPath = $"{Application.StartupPath}\\{requestId}";
                    Directory.CreateDirectory(DocumnetPath);
                    try
                    {
                        zip.ExtractToDirectory(DocumnetPath);

                    }
                    catch (Exception)
                    {

                    }
                    if (Msg.MsgBoxResult("هل تريد حفظ هذه الفواتير في قاعدة البيانات الداخلية"))
                    {

                        await UpdateAllInvoice(DocumnetPath);
                        Msg.Alart(AlartType.Save, $"تم حفظ عدد {lstOfDocument.Count} فاتورة");
                        lstOfDocument.Clear();
                        try
                        {
                            Directory.Delete(DocumnetPath, true);
                        }
                        catch (IOException)
                        {
                            Thread.Sleep(0);
                            Directory.Delete(DocumnetPath, true);
                        }
                    }
                    else
                    {
                        Process.Start(DocumnetPath);

                    }
                    return;
                }
                else if (type == "Summary")
                {


                    foreach (ZipArchiveEntry entry in zip.Entries)
                    {
                        if (entry.Name.ToUpper() == internalFile.ToUpper())
                        {
                            //entry.FullName
                            entry.ExtractToFile(DocumnetPath, true);
                            List<FileDownloaded> lst = new List<FileDownloaded>();

                            if (formate.ToUpper() == "JSON")
                            {
                                var openFile = File.ReadLines(DocumnetPath).ToList();
                                foreach (var item in openFile)
                                {

                                    var myDeserializedClass = JsonConvert.DeserializeObject<List<FileDownloaded>>(item);
                                    lst.Add(myDeserializedClass.First());
                                }
                                var frm = new frmOpenFileDocument();
                                frm.dataGridView1.DataSource = lst;
                                frm.ShowDialog();
                                break;
                            }
                            //else if (formate.ToUpper() == "XML" && type == "Summary")
                            //{

                            //    //XmlSerializer serializer = new XmlSerializer(typeof(Data));
                            //    //Data resultingMessage = (Data)serializer.Deserialize(new XmlTextReader(DocumnetPath));
                            //}
                            Process.Start(DocumnetPath);

                        }
                    }
                }

            }


        }
        List<Receipt> lstOfDocument = new List<Receipt>();
        private async Task UpdateAllInvoice(string documnetPath)
        {
            var subdirs = Directory.GetDirectories(documnetPath)
                             .Select(p => new
                             {
                                 Path = p,
                                 Name = Path.GetFileName(p)
                             })
                             .ToList();

            foreach (var item in subdirs)
            {

                DirectoryInfo di = new DirectoryInfo(item.Path);
                foreach (FileInfo fi in di.GetFiles("*.json"))
                {
                    if (fi.FullName.Contains("_metadata"))
                    {
                        var txt = File.ReadAllText(fi.FullName);

                        var d = FileJson.ReadJsonToClass<_metadata>(txt);
                        txt = File.ReadAllText(fi.FullName.Replace("_metadata", ""));
                        Receipt doc = FileJson.ReadJsonToClass<Receipt>(txt);
                        var Status = "Valid";
                        var SubmissionUUID = "";
                        var UUID = "";
                        lstOfDocument.Add(doc);
                        if (doc.header.receiptNumber == d.InternalID)
                        {
                            Status = d.DocumentValidationResultStatus;
                            SubmissionUUID = d.DocumentSubmissionUUID;
                            UUID = d.DocumentUUID;
                        }
                        await OrderServices.SaveOrder(new List<Receipt> { doc }, SubmissionUUID, UUID, Status);


                    }
                    else
                    {

                    }
                }

                await UpdateAllInvoice(item.Path);

            }

        }
        public class _metadata
        {
            public string DocumentUUID { get; set; }
            public string DocumentSubmissionUUID { get; set; }
            public string DocumentType { get; set; }
            public string DocumentTypeVersion { get; set; }
            public string InternalID { get; set; }
            public string TaxpayerActivityCode { get; set; }
            public string IssuerType { get; set; }
            public string IssuerId { get; set; }
            public string RecevierId { get; set; }
            public string IssuerName { get; set; }
            public string RecevierName { get; set; }
            public string ReceiverType { get; set; }
            public DateTime IssuanceDatetime { get; set; }
            public DateTime RegistrationDate { get; set; }
            public string InvoiceStatus { get; set; }
            public string DocumentValidationResultStatus { get; set; }
        }
        private async void frmRequestDocumentPackage_Load(object sender, EventArgs e)
        {
            await LoadData();


        }

        private async Task LoadData()
        {
            try
            {
                dataGridView1.Rows.Clear();
                API aPI = new API();
                var response1 = await aPI.GetPackageRequests(txtCount.Value.ToString());
                var ResponseGetPackageRequestsModel = JsonConvert.DeserializeObject<RespPackageRequests>(response1.Content);

                if (ResponseGetPackageRequestsModel.result.Count == 0) return;
                foreach (var item in ResponseGetPackageRequestsModel.result)
                {
                    int row = dataGridView1.Rows.Add();
                    RequestId.Get(row).Value = item.packageId;
                    Status.Get(row).Value = item.status ;
                    Format.Get(row).Value = item.queryParams.documentFormat;

                    //Download.Get(row).Value = item.status == 2 ? "اضغط هنا" : "";
                    Types.Get(row).Value = item.type ;
                    DateFrom.Get(row).Value = item.queryParams.dateFrom.ToDateFormate();
                    DateTo.Get(row).Value = item.queryParams.dateTo.ToDateFormate();
                    SubmissionDate.Get(row).Value = item.submissionDate.ToDateFormate();
                    ExpireDate1.Get(row).Value = item.deletionDate.ToDateFormate();
                    TypeOfDocument.Get(row).Value = item.queryParams.documentTypeName;
                    DocumentStatus.Get(row).Value = item.status;
                    //Download.ToColumnIcon("f019", row, false, color: Color.SpringGreen);
                }
                txtTotalCount.Text = ResponseGetPackageRequestsModel.metadata.totalCount.ToString();
                txtTotalPages.Text = ResponseGetPackageRequestsModel.metadata.totalPages.ToString();
                if (ResponseGetPackageRequestsModel.metadata.totalPages.ToInt() > 0)
                {

                    txtCount.Maximum = ResponseGetPackageRequestsModel.metadata.totalPages.ToInt();
                }
            }
            catch (Exception)
            {


            }

        }



        private async void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == Download.Get().ColumnIndex)
            {
                if (Status.Get().Value.ToString() == "Done")
                {
                    API aPI = new API();
                    var requestId = RequestId.Get().Value.ToString();
                    var response2 = await aPI.GetReceiptPackage(requestId);
                    if (response2.StatusCode == System.Net.HttpStatusCode.BadRequest)
                    {
                        MessageBox.Show("هذا الملف غير صالح");
                        return;
                    }
                    var file = response2.RawBytes;
                    var fileName = $"{requestId}.zip";
                    File.WriteAllBytes(fileName, file);
                    try
                    {

                        OpenFile(requestId, fileName);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }


                }
                else
                {
                    MessageBox.Show("هذا الملف غير جاهز حاليا");
                }
            }
        }

        private void dataGridView1_CellMouseMove(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (dataGridView1.Rows.Count == 0) return;
            if (e.ColumnIndex == dataGridView1.CurrentRow.Cells[nameof(Download)].ColumnIndex)
            {
                Cursor = Cursors.Hand;
            }
            else
            {
                Cursor = Cursors.Default;
            }
        }

        private async void txtCount_ValueChanged(object sender, EventArgs e)
        {
            await LoadData();
        }
    }
}
