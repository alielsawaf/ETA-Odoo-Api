using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EReceipt.SDK.Models.Response
{
    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    public class Header
    {
        public string statusCode { get; set; }
        public string code { get; set; }
        public List<object> details { get; set; }
    }


    public class QueryParams
    {
        public DateTime dateFrom { get; set; }
        public DateTime dateTo { get; set; }
        public string receiverSenderType { get; set; }
        public string documentTypeName { get; set; }
        public string documentFormat { get; set; }
    }

    public class Result
    {
        public string packageId { get; set; }
        public DateTime submissionDate { get; set; }
        public DateTime deletionDate { get; set; }
        public string status { get; set; }
        public string type { get; set; }
        public string format { get; set; }
        public string requestorUserId { get; set; }
        public string requestorTaxpayerRIN { get; set; }
        public string requestorTaxpayerId { get; set; }
        public string represntedTaxpayerTypeId { get; set; }
        public string requestorTypeId { get; set; }
        public string requestorTaxpayerName { get; set; }
        public QueryParams queryParams { get; set; }
        public bool isExpired { get; set; }
    }

    public class RespPackageRequests
    {
        public List<Result> result { get; set; }
        public Metadata metadata { get; set; }
        public Header header { get; set; }
    }


}
