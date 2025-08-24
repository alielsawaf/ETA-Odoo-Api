using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EInvoice.SDK.Models.Request
{
    public class ItemCode
    {
        public string codeValue { get; set; }
        public string codeType { get; set; }
    }

    public class QueryParameters
    {
        public string dateFrom { get; set; }
        public string dateTo { get; set; }
        public List<string> statuses { get; set; }
        public List<object> productsInternalCodes { get; set; }
        public string receiverSenderId { get; set; }
        public string receiverSenderType { get; set; }
        public string branchNumber { get; set; }
        public List<ItemCode> itemCodes { get; set; }
        public List<string> documentTypeNames { get; set; }
    }

    public class RequestDocumentPackageModel
    {
        public string type { get; set; }
        public string format { get; set; }
        public QueryParameters queryParameters { get; set; }
    }


}

public enum RequestDocumentPackageType
{
    Full,
    Summary
}
public enum RequestDocumentPackageFormatType
{
    JSON,
    XML,
    CSV
}
public enum RequestDocumentPackageDocumentType
{
    I,
    C,
    D
}
public enum RequestDocumentPackageStatuses
{
    Valid,
    Invalid,
    Rejected,
    Cancelled
}

