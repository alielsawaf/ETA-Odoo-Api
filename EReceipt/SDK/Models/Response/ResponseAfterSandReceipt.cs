using EReceipt.SDK.Models.Request;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace EReceipt.SDK.Model.Response
{
    // Root myDeserializedClass = JsonConvert.DeserializeObject<ResponseAfterSand>(myJsonResponse);
    public class ResponseAfterSandReceipt
    {

        public class Detail
        {
            public string message { get; set; }
            public string target { get; set; }
        }
        public string error
        {
            get => Errors; set
            {
                try
                {

                    var e = FileJson.ReadJsonToClass<Error>(value);
                    if (e == null)
                    {
                        Errors = value;
                    }
                    else
                    {
                        Errors = e.ToString();

                    }
                }
                catch (System.Exception)
                {

                }
            }
        }
        public class Error
        {
            public string message { get; set; }
            public string target { get; set; }
            public List<Detail> details { get; set; }
            public override string ToString()
            {
                var DetailsMsg = "";
                foreach (var item in details)
                {
                    DetailsMsg += $"Target:{item.target} Message:{item.message}";
                }
                return DetailsMsg;
            }
        }

        public class Header
        {
            public string statusCode { get; set; }
            public string code { get; set; }
            public List<ReceiptResponse> details { get; set; }
            public string correlationId { get; set; }
            public DateTime requestTime { get; set; }
            public decimal responseProcessingTimeInTicks { get; set; }
        }

        public class RejectedDocument
        {
            public string receiptNumber { get; set; }
            public string uuid { get; set; }
            public Error error { get; set; }
        }
        public class AcceptedDocument
        {
            public string uuid { get; set; }
            public string longId { get; set; }
            public string receiptNumber { get; set; }
            public string hashKey { get; set; }
        }

        private List<RejectedDocument> rejectedDocuments1;

        public string Errors { get; set; }
        public string submissionId { get; set; }
        public List<AcceptedDocument> acceptedDocuments { get; set; }
        public List<RejectedDocument> rejectedDocuments
        {
            get => rejectedDocuments1; set
            {
                rejectedDocuments1 = value;
                if (value == null || rejectedDocuments1.Count == 0) return;
                string message = "";
                foreach (var item in rejectedDocuments)
                {
                    if (item?.error != null)
                        message += $"{item.error.ToString()}\n";
                }
                Errors = message;
            }
        }
        public Header header { get; set; }
    }


}
