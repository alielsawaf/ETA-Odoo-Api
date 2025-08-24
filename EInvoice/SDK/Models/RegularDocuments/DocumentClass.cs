using System.Collections.Generic;

namespace EInvoice.SDK.Model.Request
{
    public class Address
    {
        public string branchID { get; set; } = "0";
        public string country { get; set; } = "EG";
        public string governate { get; set; } = "القاهرة";

        public string regionCity { get; set; } = "مدينة ";
        public string street { get; set; } = "المنطقة";
        public string buildingNumber { get; set; } = "0";
        public string postalCode { get; set; } = "0";
        public string floor { get; set; } = "0";
        public string room { get; set; } = "0";
        public string landmark { get; set; } = "ا";
        public string additionalInformation { get; set; } = "E";
    }

    public class Issuer
    {

        public Address address { get; set; } = new Address();
        public string type { get; set; } = "B";
        public string id { get; set; } =StaticData. Configuration.IssuerId;// "100272606";
        public string name { get; set; } = StaticData.Configuration.IssuerName;//"الاهلية التجارية  للاعمال الزراعيةوالكيماوية ناسيتا";
    }

    public class Address2
    {
        public string country { get; set; } = "EG";
        public string governate { get; set; } = "Egypt";  //Egypt";
        public string regionCity { get; set; } = "City";
        public string street { get; set; } = "Street";
        public string buildingNumber { get; set; } = "";
        public string postalCode { get; set; } = "";
        public string floor { get; set; } = "";
        public string room { get; set; } = "";
        public string landmark { get; set; } = "";
        public string additionalInformation { get; set; } = "";
    }

    public class Receiver
    {
        public Address2 address { get; set; } = new Address2();
        public string type { get; set; } = "P";
        public string id { get; set; } = "";
        public string name { get; set; } = "";
    }

    public class Payment
    {
        public string bankName { get; set; } = "";
        public string bankAddress { get; set; } = "";
        public string bankAccountNo { get; set; } = "";
        public string bankAccountIBAN { get; set; } = "";
        public string swiftCode { get; set; } = "";
        public string terms { get; set; } = "";
    }

    public class Delivery
    {
        public string approach { get; set; } = "";
        public string packaging { get; set; } = "";
        public string dateValidity { get; set; } = "";
        public string exportPort { get; set; } = "";
        public string countryOfOrigin { get; set; } = "EG";
        public decimal grossWeight { get; set; } = 0;
        public decimal netWeight { get; set; } = 0;
        public string terms { get; set; } = "";
    }

    public class UnitValue
    {
        public string currencySold { get; set; } = "";
        public decimal amountEGP { get; set; }
        public decimal amountSold { get; set; } = 0;
        public decimal currencyExchangeRate { get; set; } = 1;
    }

    public class FactoryUnitValue
    {
        public string currencySold { get; set; } = "EGP";
        public decimal amountEGP { get; set; } = 0;
        public decimal amountSold { get; set; } = 0;
        public decimal currencyExchangeRate { get; set; } = 0;
    }

    public class Discount
    {
        public decimal rate { get; set; }
        public decimal amount { get; set; }
    }

    public class TaxableItem
    {
        public string taxType { get; set; } = "T1";
        public decimal amount { get; set; } = 0;
        public string subType { get; set; } = "No Sub";
        public decimal rate { get; set; } = 0;
    }

    public class InvoiceLine
    {


        public string description { get; set; } = "";
        public string itemType { get; set; } = "";
        public string itemCode { get; set; } = "";
        public string internalCode { get; set; } = "CL10GLE18302800K01";
        public decimal salesTotal { get; set; }
        public decimal total { get; set; }
        public string unitType { get; set; } = "MTK";
        public decimal quantity { get; set; }
        public UnitValue unitValue { get; set; } = new UnitValue();
        //public FactoryUnitValue factoryUnitValue { get; set; } = new FactoryUnitValue();
        public decimal valueDifference { get; set; }
        public decimal totalTaxableFees { get; set; }
        public decimal netTotal { get; set; }
        public decimal itemsDiscount { get; set; } //not taxable Discount
        public Discount discount { get; set; } = new Discount();
        //public TaxableItem taxableItem { get; set; } = new TaxableItem();
        public List<TaxableItem> taxableItems { get; set; }
    }

    public class TaxTotal
    {
        public string taxType { get; set; } = "T1";
        public decimal amount { get; set; } = 0;
    }

    public class Signature
    {
        public string signatureType { get; set; } = "I";
        public string value { get; set; } = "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";
    }

    public class Document
    {
        //taxpayeract
        public Issuer issuer { get; set; }
        public Receiver receiver { get; set; }
        public string documentType { get; set; } // for sale "I" for Resall "C"
        public string documentTypeVersion { get; set; } //V1.0 for live && v0.9 for Test 
        public string dateTimeIssued { get; set; } //yyyy-MM-ddTHH:mm:ssZ"  is Bill Date 
        public string taxpayerActivityCode { get; set; }
        public string internalID { get; set; } // Internal Invoice Id 
        public string purchaseOrderReference { get; set; }
        public string purchaseOrderDescription { get; set; }
        public string salesOrderReference { get; set; }
        public string salesOrderDescription { get; set; }
        public string proformaInvoiceNumber { get; set; } = $"v{UpdatesNewVersions.Updates.TargetDatabaseVersion}";
     
        public Payment payment { get; set; }
        public Delivery delivery { get; set; }
        public List<InvoiceLine> invoiceLines { get; set; }
        public decimal totalDiscountAmount { get; set; }
        public decimal totalSalesAmount { get; set; }
        public decimal netAmount { get; set; }
        public List<TaxTotal> taxTotals { get; set; }
        public decimal totalAmount { get; set; }
        public decimal extraDiscountAmount { get; set; }
        public decimal totalItemsDiscountAmount { get; set; }
        public List<Signature> signatures { get; set; }
    }

    public class DocumentList
    {
        public List<Document> documents { get; set; } = new List<Document>();
    }
   
}
