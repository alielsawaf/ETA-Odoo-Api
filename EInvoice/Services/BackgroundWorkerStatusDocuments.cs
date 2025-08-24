using EInvoice.SDK;
using Global.Helper;
using InternalDatabase.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EInvoice.Services
{
    public class BackgroundWorkerStatusDocuments
    {
        public static async Task GetInvoiceNotAsyncAuto()
        {
            try
            {

                var orders = await Session.UnitOfWork.Order.GetBy(x => x.OrderSanded == OrderSanded.Sanded && !string.IsNullOrWhiteSpace(x.UUId) &&
                (x.Status == InvoiceStatus.NotAsync || x.Status == InvoiceStatus.Submitted) &&
                (x.InvoiceType == InvoiceType.Invoice || x.InvoiceType == InvoiceType.CreditNote || x.InvoiceType == InvoiceType.DebitNote || x.InvoiceType == InvoiceType.ExportInvoice|| x.InvoiceType == InvoiceType.ExportDebitNote|| x.InvoiceType == InvoiceType.ExportCreditNote));
                if (orders.Count() > 0)
                {
                    var lostOrOrder = new List<Order>();
                    foreach (var item in orders)
                    {

                        var order = await UpdateStatusForOrder(item);
                        if (order == null) continue;
                        lostOrOrder.Add(order);
                    }
                    await Session.UnitOfWork.Order.Update(lostOrOrder);
                }
            }
            catch (Exception)
            {

            }
        }
        private async static Task<Order> UpdateStatusForOrder(Order order)
        {
            //try
            //{
            var api = new API();
            var document = await api.GetDocuments(order.UUId);
            if (document == null || document.DocumentSanded == null)
            {
                var getSubmission = await api.GetSubmission(order.SubmissionUUID);
                if (getSubmission == null || getSubmission?.documentSummary == null || getSubmission.documentCount == 0)
                {
                    return null;
                }
                var one = getSubmission.documentSummary.FirstOrDefault(x => x.uuid == order.UUId || x.internalId == order.InvoiceId);
                if (one == null) return null;
                var status = one.status;
                order.SubmissionUUID = one.submissionUUID;
                order.DateTimeIssued = one.dateTimeIssued.ToString();
                order.Status = OrderGlobleServices.GetInvoicePostedStaus(status);
                return order;
            }
            if (!string.IsNullOrWhiteSpace(document.message) && document.message == "لم يتم العثور على إيصال بهذه المعايير" && order.Date.AddDays(3) < DateTime.Now.Date)
            {
                order.Status = InvoiceStatus.NotContent;
                return order;
            }
            else if (document.DocumentSanded != null)
            {
                order.SubmissionUUID = document.submissionUUID;
                order.DateTimeIssued = document.DocumentSanded.dateTimeIssued;
                order.Status = OrderGlobleServices.GetInvoicePostedStaus(document.status);
            }
            return order;


        }

    }
}
