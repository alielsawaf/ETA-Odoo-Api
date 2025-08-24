using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EInvoice.SDK.Models.Request
{
    public class SearchDocumentsModel
    {

        public string submissionDateFrom { get; set; }
        public string submissionDateTo { get; set; }
        public string issueDateFrom { get; set; } = null;
        public string issueDateTo { get; set; } = null;

        public string continuationToken { get; set; }
        public int pageSize { get; set; }
        public string documentType { get; set; }
        public string direction { get; set; }
        public string status { get; set; }
        public string receiverType { get; set; }
        public string receiverId { get; set; }
        public string issuerType { get; set; }
        public string issuerId { get; set; }
    }
}
