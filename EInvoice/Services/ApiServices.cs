using EInvoice.Manager;
using EInvoice.SDK;
using EInvoice.SDK.Model.Request;
using EInvoice.SDK.Model.Response;
using Global.BaseForms;
using Global.Helper;
using Global.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EInvoice.Services
{
    public class ApiServices
    {
        List<DocumentSummaryModel> accept = new List<DocumentSummaryModel>();
        List<DocumentSummaryModel> reject = new List<DocumentSummaryModel>();
        public async Task SendDocmument(List<InvoiceExternal> invoices)
        {
            if (invoices.Count == 0) return;
            var lstOfInvoice = invoices.GroupBy(x => x.InvoiceId).ToList();

            ResponseAfterSend submitDocument = null;
            accept = new List<DocumentSummaryModel>();
            reject = new List<DocumentSummaryModel>();
            decimal TotalPage = lstOfInvoice.Count;
            int CountSend = Session.SendSetting.CountOfSendOneRequst;
            int Pages = Math.Ceiling(TotalPage / CountSend).ToInt();
            for (int i = 0; i < Pages; i++)
            {
                DocumentList documentList = new DocumentList();
                DocumentCreditDebitList documentCreditDebitList = new DocumentCreditDebitList();
                DocumentExportList documentExportList = new DocumentExportList();
                DocumentExportCreditDebitList documentExportCreditDebitList = new DocumentExportCreditDebitList();

                foreach (var item in lstOfInvoice.Skip(i * CountSend).Take(CountSend).ToList())
                {
                    var header = invoices.FirstOrDefault(x => x.InvoiceId == item.Key);
                    if (header.InvoiceType == InvoiceType.Invoice)
                    {
                        var dm = new DocumentManager();
                        var doc = dm.DocumentWithSign(invoices.Where(x => x.InvoiceId == item.Key).ToList());
                        documentList.documents.Add(doc);
                    }
                    else if (header.InvoiceType == InvoiceType.CreditNote || header.InvoiceType == InvoiceType.DebitNote)
                    {
                        var dm = new DocumentCreditDebitManage();
                        var doc = dm.DocumentWithSign(invoices.Where(x => x.InvoiceId == item.Key).ToList());
                        documentCreditDebitList.documents.Add(doc);

                    }
                    else if (header.InvoiceType == InvoiceType.ExportInvoice)
                    {
                        var dm = new DocumentExportManager();
                        var doc = dm.DocumentWithSign(invoices.Where(x => x.InvoiceId == item.Key).ToList());
                        documentExportList.documents.Add(doc);

                    }
                    else if (header.InvoiceType == InvoiceType.ExportCreditNote || header.InvoiceType == InvoiceType.ExportDebitNote)
                    {
                        var dm = new DocumentExportCreditDebitManage();
                        var doc = dm.DocumentWithSign(invoices.Where(x => x.InvoiceId == item.Key).ToList());
                        documentExportCreditDebitList.documents.Add(doc);

                    }

                }

                submitDocument = await SubmitDocumentsAndSave(documentList);
                submitDocument = await SubmitDocumentsAndSave(documentCreditDebitList);
                submitDocument = await SubmitDocumentsAndSave(documentExportList);
                submitDocument = await SubmitDocumentsAndSave(documentExportCreditDebitList);

            }
            if (!Session.SendSetting.ShowResultAfterSend)
            {
                await BackgroundWorkerStatusDocuments.GetInvoiceNotAsyncAuto();
                return;
            }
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
                var uuid = frm.dgvAccept.CurrentRow.Cells["UUID"].Value?.ToString();
                if (string.IsNullOrWhiteSpace(uuid))
                {
                    Msg.Alart(AlartType.help, "برجاء الضغط علي زر تحديث الحالة لمعرفة حالة الفواتير");
                    return;
                }

                var status = await ShowStatus(uuid);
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
                    var orders = await OrderGlobleServices.CreateOrderFormDocumentSummary(lstAfterSubmission.ToArray());
                    await OrderGlobleServices.UpdateOrders(orders.ToArray());
                });

            };
            frm.btnGetSubmission.PerformClick();

            frm.ShowDialog();

            await BackgroundWorkerStatusDocuments.GetInvoiceNotAsyncAuto();

        }

        private async Task<ResponseAfterSend> SubmitDocumentsAndSave(dynamic documents)
        {
            if (documents.documents.Count == 0) return null;

            API api = new API();
            FileJson.WriteFileJson(documents, "Document");
            ResponseAfterSend submitDocument = await api.SubmitDocuments(documents);
            if (submitDocument == null)
            {
                System.Windows.Forms.MessageBox.Show("غير قادر علي الاتصال بمصلحة الضرائب قد يكون السبب انقطاع الانترنيت ");
                return null;
            }
            else if (submitDocument != null && !string.IsNullOrWhiteSpace(submitDocument.submissionId))
            {
                var json = JsonConvert.SerializeObject(documents.documents);
                var docs = JsonConvert.DeserializeObject<List<Document>>(json);
                if (Session.SendSetting.SaveAfterSend)
                    await OrderServices.SaveOrder(docs, submitDocument.submissionId, "", "", submitDocument.acceptedDocuments);
                accept.AddRange(InvoiceSubmitedAccepted(submitDocument));
                reject.AddRange(InvoiceSubmitedRejected(submitDocument));
                return submitDocument;
            }
            else
            {
                accept.AddRange(InvoiceSubmitedAccepted(submitDocument));
                reject.AddRange(InvoiceSubmitedRejected(submitDocument));
                return null;
            }
        }

        private static List<DocumentSummaryModel> InvoiceSubmitedAccepted(ResponseAfterSend submitDocument)
        {
            var accept = new List<DocumentSummaryModel>();
            if (submitDocument == null) return accept;
            if (submitDocument.acceptedDocuments != null && submitDocument.acceptedDocuments.Count > 0)
            {

                accept.AddRange(submitDocument?.acceptedDocuments?.
                                            Select(x => new DocumentSummaryModel
                                            {
                                                InvoiceId = x.internalId,
                                                UUID = x.uuid,
                                                SubmissionUUID = submitDocument.submissionId,
                                                Status = InvoiceStatus.Submitted,
                                                DateTimeIssued = "null",


                                            }).ToList());
            }

            return accept;
        }
        private static List<DocumentSummaryModel> InvoiceSubmitedRejected(ResponseAfterSend submitDocument)
        {
            var accept = new List<DocumentSummaryModel>();
            if (submitDocument == null) return accept;
            if (submitDocument.rejectedDocuments != null && submitDocument.rejectedDocuments.Count > 0)
            {

                accept.AddRange(submitDocument?.rejectedDocuments?.
                                            Select(x => new DocumentSummaryModel
                                            {
                                                InvoiceId = x.internalId,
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
            GetSubmission getSubmission = null;
            var grouptSubmition = documentSummaries.GroupBy(x => x.SubmissionUUID).Select(x => x.Key).ToList();

            foreach (var SubmitionUUID in grouptSubmition)
            {
                getSubmission = await api.GetSubmission(SubmitionUUID);

                if (getSubmission == null || getSubmission?.documentSummary == null || getSubmission.documentCount == 0)
                {
                    continue;
                }
                foreach (var oneSubmission in getSubmission.documentSummary)
                {
                    var DocumentSummaryModel = documentSummaries.FirstOrDefault(x => x.InvoiceId == oneSubmission.internalId && x.UUID == oneSubmission.uuid && x.SubmissionUUID == oneSubmission.submissionUUID);
                    if (DocumentSummaryModel != null)
                    {
                        DocumentSummaryModel.PublicUrl = oneSubmission.publicUrl;
                        DocumentSummaryModel.DateTimeIssued = oneSubmission.dateTimeIssued.ToString();
                        DocumentSummaryModel.SubmissionUUID = oneSubmission.submissionUUID;
                        DocumentSummaryModel.UUID = oneSubmission.uuid;
                        DocumentSummaryModel.InvoiceId = oneSubmission.internalId;
                        DocumentSummaryModel.Status = OrderGlobleServices.GetInvoicePostedStaus(oneSubmission.status);
                    }
                }


            }
            return documentSummaries;
        }

        public async static Task DownloadPdf(string UUID, bool ShowDialogSave, bool ShowFileAfterSave = true, Language language = Language.Arabic, string fileName = "Invoice.pdf")
        {
            if (string.IsNullOrWhiteSpace(UUID)) return;
            string FileName = $"{fileName}";
            var pdf = await API.Pdf(UUID, language);
            if (pdf == null)
            {
                Msg.Alart(AlartType.Error, "الملف غير موجود");
                return;
            }
            if (ShowDialogSave)
            {
                FolderBrowserDialog sfd = new FolderBrowserDialog();
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    FileName = Path.Combine(sfd.SelectedPath, FileName);
                }
            }
           
            File.WriteAllBytes(FileName, pdf);
            if (ShowFileAfterSave)
                Process.Start(FileName);
        }

        public async static Task<InvoiceStatus> ShowStatus(string uuid, bool ShowMessage = true)
        {
            API api = new API();
            var doc = await api.GetDocuments(uuid);
            if (doc == null) return InvoiceStatus.Submitted;
            var lstOfDocument = new List<Document>();
            lstOfDocument.Add(doc.DocumentSanded);
            await OrderServices.SaveOrder(lstOfDocument, doc.submissionUUID, doc.uuid, doc.status);

            if (ShowMessage)
                System.Windows.Forms.MessageBox.Show(doc.Validation, "Egyptian Tax Authority");
            return OrderServices.GetInvoicePostedStaus(doc.status);
        }

        public async static Task CancelDocument(string uuid)
        {
            if (Msg.MsgBoxResult("هل تريد الحذف ؟"))
            {

                API api = new API();
                var respos = await api.CanceInvoice(uuid);
                if (bool.TryParse(respos, out bool result))
                {
                    Msg.Alart(AlartType.Save, "تم الالغاء بنجاح");
                    var one = await Session.UnitOfWork.Order.GetFirst(x => x.UUId == uuid);
                    if (one == null) return;
                    await Session.UnitOfWork.Order.Delete(one);
                }
                else
                {
                    MessageBox.Show(respos);

                }
            }
        }
    }


}

