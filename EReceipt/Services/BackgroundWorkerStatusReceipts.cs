using EReceipt.SDK;
using Global.Helper;
using InternalDatabase.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EReceipt.Services
{
    public class BackgroundWorkerStatusReceipts
    {

        public static async Task GetReceiptNotAsyncAuto()
        {
            try
            {

                var orders = await Session.UnitOfWork.Order.GetBy(x => x.OrderSanded == OrderSanded.Sanded && (x.Status == InvoiceStatus.NotAsync || x.Status == InvoiceStatus.Submitted) && (x.InvoiceType == InvoiceType.Receipt || x.InvoiceType == InvoiceType.ReturnReceipt));
                if (orders.Count() > 0)
                {
                    var lostOrOrder = new List<Order>();
                    foreach (var item in orders)
                    {

                        var order = await UpdateStatusForOrder(item);
                        lostOrOrder.Add(order);
                    }
                    await OrderGlobleServices.UpdateOrders(lostOrOrder.ToArray());
                }
            }
            catch (Exception)
            {

            }
        }
        public async static Task<Order> UpdateStatusForOrder(Order order)
        {

            var api = new API();
            var receipt = await api.GetReceipt(order.UUId);
            if (receipt == null || receipt.ReceiptSended == null)
            {
                var getSubmission = await ApiServices.GetSubmission(new List<Global.BaseForms.DocumentSummaryModel> { new Global.BaseForms.DocumentSummaryModel { UUID = order.UUId, InvoiceId = order.InvoiceId, SubmissionUUID = order.SubmissionUUID } });
                if (getSubmission == null && getSubmission.Count == 0) return order;
                var one = getSubmission.FirstOrDefault(x => x.InvoiceId == order.InvoiceId && x.UUID == order.UUId && x.SubmissionUUID == order.SubmissionUUID);
                order.OrderSanded = OrderSanded.Sanded;
                order.Status = one.Status;
                order.DateTimeIssued = one.DateTimeIssued;
            }
            else
            {
                order.OrderSanded = OrderSanded.Sanded;
                order.Status = OrderGlobleServices.GetInvoicePostedStaus(receipt.receipt.status);
                order.DateTimeIssued = receipt.receipt.dateTimeIssued.ToString();
            }

            return order;


        }
    }
}
