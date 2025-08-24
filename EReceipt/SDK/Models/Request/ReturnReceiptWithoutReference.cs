using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EReceipt.SDK.Models.Request
{
   
        public class ReturnWithoutReferenceHeader : Header
        {

            //public string referenceUUID { get; set; }
            public string salesIssuedDateTime { get; set; }
            public string documentUseReason { get; set; }

        }

        public class ReturnReceiptWithoutReference
    {
            public ReturnWithoutReferenceHeader header { get; set; }
            public DocumentType documentType { get; set; }
            public Seller seller { get; set; }
            public Buyer buyer { get; set; }
            public List<ItemDatum> itemData { get; set; }
            public decimal totalSales { get; set; }
            public decimal totalCommercialDiscount { get; set; }
            public decimal totalItemsDiscount { get; set; }
            public List<ExtraReceiptDiscountDatum> extraReceiptDiscountData { get; set; }
            public decimal netAmount { get; set; }
            public decimal feesAmount { get; set; }
            public decimal totalAmount { get; set; }
            public List<TaxTotal> taxTotals { get; set; }
            public string paymentMethod { get; set; }
            public decimal adjustment { get; set; }
            public Contractor contractor { get; set; }
            public Beneficiary beneficiary { get; set; }
        }

        public class ReturnReceiptWithoutReferenceList
    {
            public List<ReturnReceiptWithoutReference> receipts { get; set; } = new List<ReturnReceiptWithoutReference>();
        }
    
}
