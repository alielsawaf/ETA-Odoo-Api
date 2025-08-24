using EInvoice.Services;
using EReceipt.Manager;
using EReceipt.SDK;
using EReceipt.SDK.Model.Response;
using EReceipt.SDK.Models.Request;
using EReceipt.SDK.Models.Response;
using Global.BaseForms;
using Global.Helper;
using Global.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EReceipt.Services
{
    public class ApiServices
    {
        public async Task SendReceipt(List<InvoiceExternal> invoices)
        {
            if (invoices.Count == 0) return;
            var lstOfInvoice = invoices.GroupBy(x => x.InvoiceId).ToList();
            ReceiptManager receiptManager = new ReceiptManager();

            ReceiptList receiptList = new ReceiptList();
            ReturnReceiptList returnReceiptList = new ReturnReceiptList();
            ReturnReceiptWithoutReferenceList returnReceiptWithoutReferenceList = new ReturnReceiptWithoutReferenceList();
            string previousUUID = await GetPerviousUUid();
            foreach (var item in lstOfInvoice)
            {
                var receipt = receiptManager.SetReceipt(invoices.Where(x => x.InvoiceId == item.Key).ToList(), previousUUID);
                receipt.header.previousUUID = previousUUID;



                if (receipt.documentType.receiptType == "R")
                {
                    var ret = JsonConvert.SerializeObject(receipt);
                    var r = JsonConvert.DeserializeObject<ReturnReceipt>(ret);
                    r.header.referenceUUID = invoices.FirstOrDefault(x => x.InvoiceId == item.Key).ReferenceOldUUID;
                    r.header.uuid = receiptManager.GetNewReceiptUUID(r);
                    previousUUID = r.header.uuid;
                    returnReceiptList.receipts.Add(r);
                }
                else if (receipt.documentType.receiptType == "RWR")
                {
                    string salesIssuedDateTime = DateTime.Now.AddDays(-15).ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ssZ");
                    var refernceDate = invoices.FirstOrDefault(x => x.InvoiceId == item.Key).ReferenceOldUUID;
                    if (!string.IsNullOrWhiteSpace(refernceDate))
                    {
                        if (DateTime.TryParse(refernceDate, out DateTime result))
                        {
                            salesIssuedDateTime = result.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ssZ");
                        }
                    }

                    var ret = JsonConvert.SerializeObject(receipt);
                    var r = JsonConvert.DeserializeObject<ReturnReceiptWithoutReference>(ret);
                    r.header.documentUseReason = "I";
                    r.header.salesIssuedDateTime = salesIssuedDateTime;
                    r.header.uuid = receiptManager.GetNewReceiptUUID(r);
                    previousUUID = r.header.uuid;
                    returnReceiptWithoutReferenceList.receipts.Add(r);
                }
                else
                {
                    receipt.header.uuid = receiptManager.GetNewReceiptUUID(receipt);
                    previousUUID = receipt.header.uuid;
                    receiptList.receipts.Add(receipt);

                }
            }
            if (receiptList.receipts.Count > 0)
            {

                await SandReceipt(receiptList);
            }
            if (returnReceiptList.receipts.Count > 0)
            {

                await SandReceipt(returnReceiptList);
            }
            if (returnReceiptWithoutReferenceList.receipts.Count > 0)
            {

                await SandReceipt(returnReceiptWithoutReferenceList);
            }
        }

        private static async Task SandReceipt(object receiptList)
        {
            FileJson.WriteFileJson(receiptList, "Receipt");
            string SubmissionId = "";
            string error = "";
            API api = new API();
            List<DocumentSummaryModel> accept = new List<DocumentSummaryModel>();
            List<DocumentSummaryModel> reject = new List<DocumentSummaryModel>();
            var submitDocument = await api.SubmitReceipts(receiptList);
            if (submitDocument != null)
            {
                error = submitDocument.Errors;

            }
            if (submitDocument != null && !string.IsNullOrWhiteSpace(submitDocument.submissionId))
            {
                accept.AddRange(InvoiceSubmitedAccepted(submitDocument));
                reject.AddRange(InvoiceSubmitedRejected(submitDocument));
                SubmissionId = submitDocument.submissionId;

                var lst = JsonConvert.SerializeObject(receiptList);
                var receiptList1 = JsonConvert.DeserializeObject<ReceiptList>(lst);
                if (Session.SendSetting.SaveAfterSend)
                    await OrderServices.SaveOrder(receiptList1.receipts, SubmissionId, "", "", submitDocument.acceptedDocuments);

            }
            if (!Session.SendSetting.ShowResultAfterSend)
            {
                await BackgroundWorkerStatusReceipts.GetReceiptNotAsyncAuto();
                return;
            }
            if (!string.IsNullOrWhiteSpace(submitDocument.submissionId))
            {
                //System.Windows.Forms.MessageBox.Show($"تـــــم الارسال بنجـــــــــــــاح \n\nSubmission ID :{submitDocument.submissionId}", "", MessageBoxButtons.OK, MessageBoxIcon.None, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading);
                frmSummaryAfterSand frm = new frmSummaryAfterSand();
                frm.dgvAccept.AutoGenerateColumns = false;
                frm.dgvRejected.AutoGenerateColumns = false;
                frm.dgvRejected.DataSource = reject;
                frm.dgvAccept.DataSource = accept;
                frm.btnOpenUrl.Click += (o, e) =>
                {
                    var uuid = frm.dgvAccept.CurrentRow.Cells["PublicUrl"].Value?.ToString();
                    if (string.IsNullOrWhiteSpace(uuid))
                    {
                        Msg.Alart(AlartType.help, "برجاء الضغط علي زر تحديث الحالة لمعرفة حالة الفواتير");
                        return;
                    }
                    Process.Start(uuid);
                };
                frm.btnCheckStauts.Click += async (o, e) =>
                {
                    if (frm.dgvAccept.RowCount == 0) return;
                    var documentSummary = frm.dgvAccept.CurrentRow.DataBoundItem as DocumentSummaryModel;
                    if (string.IsNullOrWhiteSpace(documentSummary.UUID))
                    {
                        Msg.Alart(AlartType.help, "برجاء الضغط علي زر تحديث الحالة لمعرفة حالة الفواتير");
                        return;
                    }

                    var status = await ShowStatus(documentSummary);
                    frm.dgvAccept.CurrentRow.Cells["Status"].Value = status;

                };
                frm.btnGetSubmission.Click += async (dd, ss) =>
                {
                    var lstAccept = frm.dgvAccept.DataSource as List<DocumentSummaryModel>;
                    var lstAfterSubmission = await GetSubmission(lstAccept);
                    frm.dgvAccept.DataSource = lstAfterSubmission.ToList();
                    frm.dgvAccept.Refresh();
                    _ = Task.Factory.StartNew(async () =>
                    {
                        var orders = await OrderServices.CreateOrderFormDocumentSummary(lstAfterSubmission.ToArray());
                        await OrderGlobleServices.UpdateOrders(orders.ToArray());
                    });

                };
                frm.btnGetSubmission.PerformClick();
                frm.ShowDialog();
                await BackgroundWorkerStatusReceipts.GetReceiptNotAsyncAuto();
            }
            else
            {
                System.Windows.Forms.MessageBox.Show($"فشـــــل في الارسال\n{error}", "", MessageBoxButtons.OK, MessageBoxIcon.None, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading);
            }
        }

        public static async Task<string> GetPerviousUUid()
        {
            API api = new API();
            var s = await api.GetRecentReceipts(new ModelGetRecentReceipt { PageNo = 1, PageSize = 1, Direction = "submitted", SortBy = "DateTimeIssued", SortDir = "Desc", Status = "valid" });
            if (s == null)
            {
                return "";
            }
            else
            {
                return s.receipts.FirstOrDefault().uuid;
            }

        }


        private static List<DocumentSummaryModel> InvoiceSubmitedAccepted(ResponseAfterSandReceipt submitDocument)
        {
            var accept = new List<DocumentSummaryModel>();
            if (submitDocument == null) return accept;
            if (submitDocument.acceptedDocuments != null && submitDocument.acceptedDocuments.Count > 0)
            {

                accept.AddRange(submitDocument?.acceptedDocuments?.
                                            Select(x => new DocumentSummaryModel
                                            {
                                                InvoiceId = x.receiptNumber,
                                                UUID = x.uuid,
                                                SubmissionUUID = submitDocument.submissionId,
                                                Status = InvoiceStatus.Submitted,
                                                DateTimeIssued = "null",
                                                Errors = InvoiceStatus.Submitted.ToString(),

                                            }).ToList());
            }

            return accept;
        }
        private static List<DocumentSummaryModel> InvoiceSubmitedRejected(ResponseAfterSandReceipt submitDocument)
        {
            var accept = new List<DocumentSummaryModel>();
            if (submitDocument == null) return accept;
            if (submitDocument.rejectedDocuments != null && submitDocument.rejectedDocuments.Count > 0)
            {

                accept.AddRange(submitDocument?.rejectedDocuments?.
                                            Select(x => new DocumentSummaryModel
                                            {
                                                InvoiceId = x.receiptNumber,
                                                UUID = x.error?.ToString(),
                                                Status = InvoiceStatus.Invalid,
                                                DateTimeIssued = "null",


                                            }).ToList());
            }
            if (!string.IsNullOrWhiteSpace(submitDocument.Errors))
            {
                accept.Add(new DocumentSummaryModel { UUID = submitDocument.Errors });
            }
            return accept;
        }

        public async static Task<List<DocumentSummaryModel>> GetSubmission(List<DocumentSummaryModel> documentSummaries)
        {

            var api = new API();
            ResponseSubmission getSubmission = null;
            var grouptSubmition = documentSummaries.GroupBy(x => x.SubmissionUUID).Select(x => x.Key).ToList();

            foreach (var SubmitionUUID in grouptSubmition)
            {

                foreach (DocumentSummaryModel DocumentSummaryModel in documentSummaries.Where(x => x.SubmissionUUID == SubmitionUUID))
                {
                    getSubmission = await api.GetSubmission(new ModelGetSubmission { SubmissionUuid = SubmitionUUID, ReceiptNumber = DocumentSummaryModel.InvoiceId, PageNo = 1, PageSize = 1 });
                    if (getSubmission == null || getSubmission?.receipts == null || getSubmission.receiptsCount == 0)
                    {
                        continue;
                    }
                    var one = getSubmission.receipts.FirstOrDefault(x => x.uuid == DocumentSummaryModel.UUID && x.receiptNumber == DocumentSummaryModel.InvoiceId);
                    if (one == null)
                    {
                        continue;
                    }

                    DocumentSummaryModel.PublicUrl = api.QrCode(DocumentSummaryModel.UUID, (one.dateTimeIssued).ToString("yyyy-MM-ddTHH:mm:ssZ"));
                    DocumentSummaryModel.DateTimeIssued = one.dateTimeIssued.ToString("yyyy-MM-ddTHH:mm:ssZ");
                    DocumentSummaryModel.SubmissionUUID = SubmitionUUID;
                    DocumentSummaryModel.UUID = one.uuid;
                    DocumentSummaryModel.InvoiceId = one.receiptNumber;
                    DocumentSummaryModel.Status = OrderGlobleServices.GetInvoicePostedStaus(one.status);
                    if (DocumentSummaryModel.Status == InvoiceStatus.Valid)
                        DocumentSummaryModel.Errors = one.status;
                    else
                        DocumentSummaryModel.Errors = one.Errors;
                }

            }
            return documentSummaries;
        }

        public async static Task<InvoiceStatus> ShowStatus(DocumentSummaryModel DocumentSummaryModel, bool ShowMessage = true)
        {
            var getSubmission = await GetSubmission(new List<DocumentSummaryModel> { DocumentSummaryModel });
            var one = getSubmission.FirstOrDefault();
            if (one == null) { return InvoiceStatus.Submitted; }
            if (ShowMessage)
                System.Windows.Forms.MessageBox.Show(one.Errors, "Egyptian Tax Authority");

            var orders = await OrderGlobleServices.CreateOrderFormDocumentSummary(getSubmission.ToArray());
            await OrderGlobleServices.UpdateOrders(orders.ToArray());
            return one.Status;
        }
    }
}
