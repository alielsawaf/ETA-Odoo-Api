using EInvoice.SDK.Model.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EInvoice.SDK.Models.Response
{
    public class GetCodeDetailsByItemCode
    {
        public int codeID { get; set; }
        public int codTypeID { get; set; }
        public int codeTypeLevelID { get; set; }
        public string codeTypeName { get; set; }
        public object linkedCode { get; set; }
        public string itemCode { get; set; }
        public string codeName { get; set; }
        public string codeNameAr { get; set; }
        public string description { get; set; }
        public string descriptionAr { get; set; }
        public DateTime activeFrom { get; set; }
        public DateTime activeTo { get; set; }
        public bool active { get; set; }
        public Taxpayer taxpayer { get; set; }
        public string parentItemCode { get; set; }
        public string parentCodeName { get; set; }
        public string parentCodeNameAr { get; set; }
        public string parentDescription { get; set; }
        public string parentDescriptionAr { get; set; }
        public object parentActiveTo { get; set; }
        public DateTime parentActiveFrom { get; set; }
        public bool parentActive { get; set; }
        public DateTime creationDateTimeUTC { get; set; }
        public object lastModificationDateTimeUTC { get; set; }
        public bool hasUsageRegistered { get; set; }
    }
    public class Taxpayer
    {
        public string rin { get; set; }
        public string name { get; set; }
        public string nameAr { get; set; }
    }

}
