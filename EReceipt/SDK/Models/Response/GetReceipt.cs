using EReceipt.SDK.Models.Request;
using System;

namespace EReceipt.SDK.Model.Response
{
    public class GetReceipt
    {
        private string rawDocument1;

        public string rawDocument { get => rawDocument1; 
            set 
            { rawDocument1 = value;

                ReceiptSended = FileJson.ReadJsonToClass<Receipt>(value);
            } }

        public Receipt ReceiptSended { get; set; }
        public string submissionUuid { get; set; }
        public string dateTimeIssued { get; set; }
        public string dateTimeReceived { get; set; }
        public string submissionChannel { get; set; }
        public decimal maxPrecision { get; set; }
        public ReceiptResponse receipt { get; set; }

        public string correlationId { get; set; }
        public string target { get; set; }
        public string code { get; set; }
        public string message { get; set; }



    }

}
