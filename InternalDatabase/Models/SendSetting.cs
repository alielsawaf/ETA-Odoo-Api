namespace InternalDatabase.Models
{
    public class SendSetting:Base
    {
        public bool AutoSendExcel { get; set; }
        public string FoledPathExcel { get; set; }

        public bool AutoSendERP { get; set; }
        public AutoSendType  AutoSendType { get; set; }
        public int EachTimeForSendERP { get; set; }
        public TokenSignatureType TokenSignatureType { get; set; }
        public string TokenSerialNumber { get; set; }
        public int CountOfSendOneRequst { get; set; }
        public bool SaveAfterSend { get; set; } = true;
        public bool ShowResultAfterSend { get; set; } = true;

        public decimal MaximumCustomerPerson { get; set; }
        public string InvoiceId { get; set; }
        public string Customer { get; set; }
        public bool CustomerFixed { get; set; }
        public string CustomerTaxRegistration { get; set; }
        public bool CustomerTaxRegistrationFixed { get; set; }
        public string Date { get; set; }
        public string Currency { get; set; }
        public bool CurrencyFixed { get; set; }
        public string ExchangeRate { get; set; } 
        public bool ExchangeRateFixed { get; set; } 

        public string ItemName { get; set; }
        public bool ItemNameFixed { get; set; }
        public string ItemCode { get; set; }
        public bool ItemCodeFixed { get; set; }
        public string Qty { get; set; }
        public bool QtyFixed { get; set; }
        public string SalesPrice { get; set; }
        public bool SalesPriceFixed { get; set; }
        public string ExtraInvoiceDiscount { get; set; }
        public bool ExtraInvoiceDiscountFixed { get; set; }
        public string DiscountPercent{ get; set; }
        public bool DiscountPercentFixed { get; set; }
       
        public string DiscountAmount{ get; set; }
        public bool DiscountAmountFixed { get; set; }
        
        public string PaymentMethod { get; set; }
        public bool PaymentMethodFixed { get; set; }

        public string T1 { get; set; }
        public bool T1Fixed { get; set; }
        public string T2 { get; set; }
        public bool T2Fixed { get; set; }
        public string T4 { get; set; }
        public bool T4Fixed { get; set; }
        public string T5 { get; set; }
        public bool T5Fixed { get; set; }
        public string T6 { get; set; }
        public bool T6Fixed { get; set; }
        public string T8 { get; set; }
        public bool T8Fixed { get; set; }
        public string T9{ get; set; }
        public bool T9Fixed { get; set; }
        public string T4SubType { get; set; }
        public bool T4SubTypeFixed { get; set; }
       public string T9SubType { get; set; }
        public bool T9SubTypeFixed { get; set; }


        public string InvoiceType { get; set; }
        public bool InvoiceTypeFixed { get; set; }
        public string ItemId { get; set; }
        public bool ItemIdFixed { get; set; }

        public string PurchaseOrderReference { get; set; }
        public bool PurchaseOrderReferenceFixed { get; set; }
        public string PurchaseOrderDescription { get; set; }
        public bool PurchaseOrderDescriptionFixed { get; set; }
        public string SalesOrderReference { get; set; }
        public bool SalesOrderReferenceFixed { get; set; }
        public string SalesOrderDescription { get; set; }
        public bool SalesOrderDescriptionFixed { get; set; }
        public string ReferenceOldUUID { get; set; }
        public bool ReferenceOldUUIDFixed { get; set; }
    }
}
