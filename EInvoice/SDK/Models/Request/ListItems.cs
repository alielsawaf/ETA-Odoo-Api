using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EInvoice.SDK.Model.Request
{
    public class Item
    {
        public string codeType { get; set; } = "EGS";
        public string parentCode { get; set; }
        public string itemCode { get; set; } = "EG-674859545-123456784"; // "EG-TAX Reg (9 digs)-internal Item Id"
        public string codeName { get; set; }
        public string codeNameAr { get; set; }
        public string activeFrom { get; set; }
        public DateTime? activeTo { get; set; } = null; //Optional
        public string description { get; set; }
        public string descriptionAr { get; set; }
        public string requestReason { get; set; } = "for test";//Optional




    }

    public class ListItems
    {
        public List<Item> items { get; set; }
    }
}
