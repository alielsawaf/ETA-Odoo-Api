using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace EReceipt.SDK.Models.Request
{
    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    public class Beneficiary
    {
        public decimal amount { get; set; }
        public decimal rate { get; set; }
    }

    public class BranchAddress
    {
        public string country { get; set; }
        public string governate { get; set; }
        public string regionCity { get; set; }
        public string street { get; set; }
        public string buildingNumber { get; set; }
        public string postalCode { get; set; }
        public string floor { get; set; }
        public string room { get; set; }
        public string landmark { get; set; }
        public string additionalInformation { get; set; }
    }

    public class Buyer
    {
        public string type { get; set; }
        public string id { get; set; }
        public string name { get; set; }
        public string mobileNumber { get; set; }
        public string paymentNumber { get; set; }
    }

    public class CommercialDiscountDatum
    {
        public decimal amount { get; set; }
        public string description { get; set; }
    }

    public class Contractor
    {
        public string name { get; set; }
        public decimal amount { get; set; }
        public decimal rate { get; set; }
    }

    public class DocumentType
    {
        public string receiptType { get; set; }
        public string typeVersion { get; set; }
    }

    public class ExtraReceiptDiscountDatum
    {
        public decimal amount { get; set; }
        public string description { get; set; }
    }

    public class Header
    {
        public string dateTimeIssued { get; set; }
        public string receiptNumber { get; set; }
        public string uuid { get; set; }
        public string previousUUID { get; set; }
        public string referenceOldUUID { get; set; }
        public string currency { get; set; }
        public decimal exchangeRate { get; set; }
        public string sOrderNameCode { get; set; }
        public string orderdeliveryMode { get; set; }
        public decimal grossWeight { get; set; }
        public decimal netWeight { get; set; }
    }
   

    public class ItemDatum
    {
        public string internalCode { get; set; }
        public string description { get; set; }
        public string itemType { get; set; }
        public string itemCode { get; set; }
        public string unitType { get; set; }
        public decimal quantity { get; set; }
        public decimal unitPrice { get; set; }
        public decimal netSale { get; set; }
        public decimal totalSale { get; set; }
        public decimal total { get; set; }
        public List<CommercialDiscountDatum> commercialDiscountData { get; set; }
        public List<ItemDiscountDatum> itemDiscountData { get; set; }
        public decimal valueDifference { get; set; }
        public List<TaxableItem> taxableItems { get; set; }
    }

    public class ItemDiscountDatum
    {
        public decimal amount { get; set; }
        public string description { get; set; }
    }

    public class Receipt
    {
        public Header header { get; set; }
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
        public Contractor contractor { get; set; } =
        new Contractor() { amount = 0, name =  $"v{UpdatesNewVersions.Updates.TargetDatabaseVersion}", rate = 0 };
        public Beneficiary beneficiary { get; set; }
    }

    public class ReceiptList
    {
        public List<Receipt> receipts { get; set; } = new List<Receipt>();
    }

    public class Seller
    {
        public string rin { get; set; }
        public string companyTradeName { get; set; }
        public string branchCode { get; set; }
        public BranchAddress branchAddress { get; set; }
        public string deviceSerialNumber { get; set; }
        public string syndicateLicenseNumber { get; set; }
        public string activityCode { get; set; }
    }

    public class TaxableItem
    {
        public string taxType { get; set; }
        public decimal amount { get; set; }
        public string subType { get; set; }
        public decimal rate { get; set; }
    }

    public class TaxTotal
    {
        public string taxType { get; set; }
        public decimal amount { get; set; }
    }



}
