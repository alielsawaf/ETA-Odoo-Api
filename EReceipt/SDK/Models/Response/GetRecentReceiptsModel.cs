using System;
using System.Collections.Generic;

namespace EReceipt.SDK.Models.Response
{
  


    public class Highlight
    {
    }

    public class Metadata
    {
        public int totalPages { get; set; }
        public int totalCount { get; set; }
        public int currentPageNo { get; set; }
        public DateTime firstReceiptDateTimeReceived { get; set; }
        public DateTime lastReceiptDateTimeReceived { get; set; }
        public int maxRecordsCount { get; set; }
        public int showReceiptsReceivedSinceMonthCount { get; set; }
    }

    public class ReceiptRecent
    {
        public string status { get; set; }
        public string receiptNumber { get; set; }
        public decimal totalAmount { get; set; }
        public string uuid { get; set; }
        public string submissionUuid { get; set; }
        public DateTime dateTimeIssued { get; set; }
        public DateTime dateTimeReceived { get; set; }
        public string direction { get; set; }
        public string posSerialNumber { get; set; }
        public string paymentMethod { get; set; }
        public string submitterName { get; set; }
        public string submissionChannel { get; set; }
        public string issuerId { get; set; }
        public string issuerName { get; set; }
        public string typeName { get; set; }
        public string documentTypeNamePrimaryLang { get; set; }
        public string documentTypeNameSecondaryLang { get; set; }
        public string documentTypeBase { get; set; }
        public string typeVersionName { get; set; }
        public string currency { get; set; }
        public string currencyNamePrimaryLang { get; set; }
        public string currencyNameSecondaryLang { get; set; }
        //public Highlight highlight { get; set; }
    }

    public class GetRecentReceiptsModel
    {
        public List<ReceiptRecent> receipts { get; set; }
        public Metadata metadata { get; set; }
    }
}
