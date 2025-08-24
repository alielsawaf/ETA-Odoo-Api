using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EInvoice.SDK.Models.Request
{
    public class RecentDocument
    {
        public string Check { get; set; } = "...";

        public string status { get; set; }
        public string uuid { get; set; }
        public string submissionUUID { get; set; }
        public string internalId { get; set; }
        public string documentTypeNameSecondaryLang { get; set; }
        public decimal totalSales { get; set; }
        public decimal totalDiscount { get; set; }
        public decimal netAmount { get; set; }
        public decimal total { get; set; }
        public string publicUrl { get; set; }
        public string typeName { get; set; }
        public string documentTypeNamePrimaryLang { get; set; }
        public string typeVersionName { get; set; }
        public string issuerId { get; set; }
        public string issuerName { get; set; }
        public string receiverId { get; set; }
        public string receiverName { get; set; }
        public string dateTimeIssued { get; set; }
        public string dateTimeReceived { get; set; }
        public int maxPercision { get; set; }
        public string longId { get; set; }
        public object invoiceLineItemCodes { get; set; }
        public object cancelRequestDate { get; set; }
        public object rejectRequestDate { get; set; }
        public object cancelRequestDelayedDate { get; set; }
        public object rejectRequestDelayedDate { get; set; }
        public object declineCancelRequestDate { get; set; }
        public object declineRejectRequestDate { get; set; }
        public string documentStatusReason { get; set; }

        public string createdByUserId { get; set; }
    }

    public class Metadata
    {
        public int totalPages { get; set; }
        public int totalCount { get; set; }
    }

    public class GetRecentDocuments
    {
        public List<RecentDocument> result { get; set; }
        public Metadata metadata { get; set; }
    }
}
