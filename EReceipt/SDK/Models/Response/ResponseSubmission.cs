using EReceipt.SDK.Models.Request;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace EReceipt.SDK.Models.Response
{
    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    public class Error
    {
        public string stepId { get; set; }
        public string stepName { get; set; }
        public string stepNameAr { get; set; }
        public Error2 error { get; set; }

    }

    public class Error2
    {
        public string errorCode { get; set; }
        public string error { get; set; }
        public string errorAr { get; set; }
        public List<InnerError> innerError { get; set; }

    }

    public class InnerError
    {
        public string propertyPath { get; set; }
        public string errorCode { get; set; }
        public string error { get; set; }
        public string errorAr { get; set; }
        public string metadata { get; set; }
    }


    public class ReceiptSubmission
    {
        private List<Error> errors1;

        public string uuid { get; set; }
        public string receiptNumber { get; set; }
        public DateTime dateTimeIssued { get; set; }
        public DateTime dateTimeReceived { get; set; }
        public string documentType { get; set; }
        public string documentTypeNamePrimaryLang { get; set; }
        public string documentTypeNameSecondaryLang { get; set; }
        public string currency { get; set; }
        public string currencyNamePrimaryLang { get; set; }
        public string currencyNameSecondaryLang { get; set; }
        public string documentTypeVersion { get; set; }
        public double totalAmount { get; set; }
        public double exchangeRate { get; set; }
        public string sellerID { get; set; }
        public string sellerName { get; set; }
        public string buyerId { get; set; }
        public string buyerName { get; set; }
        public string buyerType { get; set; }
        public string status { get; set; }
        public string longId { get; set; }
        public string deviceSerialNumber { get; set; }
        public bool hasReturnReceipts { get; set; }
        public List<Error> errors
        {
            get => errors1; set
            {
                errors1 = value;
                if (value == null) return;
                if (value.Count == 0) return;
                if (value.FirstOrDefault().error == null) return;
                Errors = $"Status : {status}\n\n";

                foreach (var item in value)
                {
                    if (item.error.innerError != null && item.error.innerError.Count > 0)
                    {
                        foreach (var inne in item.error.innerError)
                        {
                            Errors += $"Property Path: {inne.propertyPath}\n";
                            Errors += $"ErrorAr: {inne.errorAr}\n";
                        }


                    }

                }

            }
        }
        public string Errors { get; set; }

    }

    public class ResponseSubmission
    {

        public string submissionUuid { get; set; }
        public string sellerId { get; set; }
        public DateTime dateTimeReceived { get; set; }
        public string submitterName { get; set; }
        public string deviceSerialNumber { get; set; }
        public string submissionChannel { get; set; }
        public int receiptsCount { get; set; }
        public int invalidReceiptsCount { get; set; }
        public string status { get; set; }
        public List<ReceiptSubmission> receipts { get; set; }
       
        public Metadata metadata { get; set; }

        public string correlationId { get; set; }
        public string target { get; set; }
        public string code { get; set; }
        public string message { get; set; }
    }


}
