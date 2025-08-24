using EInvoice.SDK.Model.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EInvoice.SDK.Models.Response
{
    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    public class RecentDocument
    {

        public string status { get; set; }
        public string internalId { get; set; }
        public string uuid { get; set; }
        public string submissionUUID { get; set; }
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
        //public string longId { get; set; }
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
    public class GetRecentDocumentsModel
    {
        public string Error { get; set; }
        public List<RecentDocument> result { get; set; }
        public Metadata metadata { get; set; }
    }





}
