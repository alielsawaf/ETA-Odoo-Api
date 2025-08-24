using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EInvoice.SDK.Models.Request
{
    public class ReqSearchMyEGSCodeUsageRequests
    {
        public string ItemCode { get; internal set; }
        public string CodeName { get; internal set; }
        public string Status { get; internal set; }
        public bool Active { get; internal set; }
        public string OrderDirections { get; internal set; }
        public string Pn { get; internal set; }

    }
}
