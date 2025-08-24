using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EReceipt.SDK.Models.Request
{
   
    public class QueryParameters
    {
        public string represntedTaxpayerTypeId { get; set; }
        public string dateFrom { get; set; }
        public string dateTo { get; set; }
        public string posSerial { get; set; }
        public string receiptUUID { get; set; }
        public string submissionUUID { get; set; }
        public string receiverSenderId { get; set; }
        public string receiverSenderType { get; set; }
        public List<string> documentTypeNames { get; set; }
        public object branchNumber { get; set; }
        public object itemCodes { get; set; }
    }

    public class RequestReceiptPackageModel
    {
        public string type { get; set; }
        public string format { get; set; }
        public QueryParameters queryParameters { get; set; }
    }

}
