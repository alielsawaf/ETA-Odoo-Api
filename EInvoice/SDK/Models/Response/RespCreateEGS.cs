using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EInvoice.SDK.Models.Response
{
    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    public class PassedItem
    {
        public string itemCode { get; set; }
        public int codeUsageRequestId { get; set; }
    }
    public class FailedItem
    {
        public int index { get; set; }
        public List<string> errors { get; set; }
    }
    public class RespCreateEGS
    {
        public int passedItemsCount { get; set; }
        public List<FailedItem> failedItems { get; set; }
        public List<PassedItem> passedItems { get; set; }
    }


}
