using System.Collections.Generic;
using System.Xml.Serialization;

namespace EInvoice.SDK.Models.Response
{
    public class DocumentXML
    {

        [XmlRoot(ElementName = "address")]
        public class Address
        {

            [XmlElement(ElementName = "buildingNumber")]
            public string buildingNumber { get; set; }

            [XmlElement(ElementName = "street")]
            public string street { get; set; }

            [XmlElement(ElementName = "governate")]
            public string governate { get; set; }

            [XmlElement(ElementName = "regionCity")]
            public string regionCity { get; set; }

            [XmlElement(ElementName = "postalCode")]
            public string postalCode { get; set; }

            [XmlElement(ElementName = "country")]
            public string country { get; set; }

            [XmlElement(ElementName = "branchID")]
            public string branchID { get; set; }
        }

        [XmlRoot(ElementName = "issuer")]
        public class Issuer
        {

            [XmlElement(ElementName = "type")]
            public string type { get; set; }

            [XmlElement(ElementName = "id")]
            public string id { get; set; }

            [XmlElement(ElementName = "name")]
            public string name { get; set; }

            [XmlElement(ElementName = "address")]
            public Address address { get; set; }
        }

        [XmlRoot(ElementName = "receiver")]
        public class Receiver
        {

            [XmlElement(ElementName = "type")]
            public string type { get; set; }

            [XmlElement(ElementName = "id")]
            public string id { get; set; }

            [XmlElement(ElementName = "name")]
            public string name { get; set; }

            [XmlElement(ElementName = "address")]
            public Address address { get; set; }
        }

        [XmlRoot(ElementName = "unitValue")]
        public class UnitValue
        {

            [XmlElement(ElementName = "currencySold")]
            public string currencySold { get; set; }

            [XmlElement(ElementName = "amountEGP")]
            public decimal amountEGP { get; set; }
        }

        [XmlRoot(ElementName = "discount")]
        public class Discount
        {

            [XmlElement(ElementName = "rate")]
            public decimal rate { get; set; }

            [XmlElement(ElementName = "amount")]
            public decimal amount { get; set; }
        }

        [XmlRoot(ElementName = "taxableItem")]
        public class TaxableItem
        {

            [XmlElement(ElementName = "taxType")]
            public string taxType { get; set; }

            [XmlElement(ElementName = "amount")]
            public decimal amount { get; set; }

            [XmlElement(ElementName = "subType")]
            public string subType { get; set; }

            [XmlElement(ElementName = "rate")]
            public decimal rate { get; set; }
        }

        [XmlRoot(ElementName = "taxableItems")]
        public class TaxableItems
        {

            [XmlElement(ElementName = "taxableItem")]
            public List<TaxableItem> taxableItem { get; set; }
        }

        [XmlRoot(ElementName = "invoiceLine")]
        public class InvoiceLine
        {

            [XmlElement(ElementName = "description")]
            public string description { get; set; }

            [XmlElement(ElementName = "itemType")]
            public string itemType { get; set; }

            [XmlElement(ElementName = "itemCode")]
            public string itemCode { get; set; }

            [XmlElement(ElementName = "unitType")]
            public string unitType { get; set; }

            [XmlElement(ElementName = "quantity")]
            public decimal quantity { get; set; }

            [XmlElement(ElementName = "unitValue")]
            public UnitValue unitValue { get; set; }

            [XmlElement(ElementName = "salesTotal")]
            public decimal salesTotal { get; set; }

            [XmlElement(ElementName = "discount")]
            public Discount discount { get; set; }

            [XmlElement(ElementName = "taxableItems")]
            public TaxableItems taxableItems { get; set; }

            [XmlElement(ElementName = "itemsDiscount")]
            public decimal itemsDiscount { get; set; }

            [XmlElement(ElementName = "netTotal")]
            public decimal netTotal { get; set; }

            [XmlElement(ElementName = "totalTaxableFees")]
            public decimal totalTaxableFees { get; set; }

            [XmlElement(ElementName = "valueDifference")]
            public decimal valueDifference { get; set; }

            [XmlElement(ElementName = "total")]
            public decimal total { get; set; }
        }

        [XmlRoot(ElementName = "invoiceLines")]
        public class InvoiceLines
        {

            [XmlElement(ElementName = "invoiceLine")]
            public List<InvoiceLine> invoiceLine { get; set; }
        }

        [XmlRoot(ElementName = "taxTotal")]
        public class TaxTotal
        {

            [XmlElement(ElementName = "taxType")]
            public string taxType { get; set; }

            [XmlElement(ElementName = "amount")]
            public decimal amount { get; set; }
        }

        [XmlRoot(ElementName = "taxTotals")]
        public class TaxTotals
        {

            [XmlElement(ElementName = "taxTotal")]
            public List<TaxTotal> taxTotal { get; set; }
        }



        [XmlRoot(ElementName = "document")]
        public class Document
        {

            [XmlElement(ElementName = "issuer")]
            public Issuer issuer { get; set; }

            [XmlElement(ElementName = "receiver")]
            public Receiver receiver { get; set; }

            [XmlElement(ElementName = "documentType")]
            public string documentType { get; set; }

            [XmlElement(ElementName = "documentTypeVersion")]
            public string documentTypeVersion { get; set; }

            [XmlElement(ElementName = "dateTimeIssued")]
            public string dateTimeIssued { get; set; }

            [XmlElement(ElementName = "taxpayerActivityCode")]
            public string taxpayerActivityCode { get; set; }

            [XmlElement(ElementName = "internalID")]
            public string internalID { get; set; }

            [XmlElement(ElementName = "invoiceLines")]
            public InvoiceLines invoiceLines { get; set; }

            [XmlElement(ElementName = "totalSalesAmount")]
            public decimal totalSalesAmount { get; set; }

            [XmlElement(ElementName = "totalDiscountAmount")]
            public decimal totalDiscountAmount { get; set; }

            [XmlElement(ElementName = "netAmount")]
            public decimal netAmount { get; set; }

            [XmlElement(ElementName = "taxTotals")]
            public TaxTotals taxTotals { get; set; }

            [XmlElement(ElementName = "totalAmount")]
            public decimal totalAmount { get; set; }

            [XmlElement(ElementName = "totalItemsDiscountAmount")]
            public decimal totalItemsDiscountAmount { get; set; }

            [XmlElement(ElementName = "extraDiscountAmount")]
            public decimal extraDiscountAmount { get; set; }


        }
    }
}
