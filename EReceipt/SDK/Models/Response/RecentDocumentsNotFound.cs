using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EReceipt.SDK.Models.Response
{
    public class RecentDocumentsNotFound
    {
        public string correlationId { get; set; }
        public string target { get; set; }
        public string code { get; set; }
        public string message { get; set; }
    }

}
