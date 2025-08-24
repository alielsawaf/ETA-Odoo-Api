using EReceipt.SDK.Models.Request;
using System;
using System.Collections.Generic;

namespace EReceipt.SDK.Model.Response
{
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
        public string countryName { get; set; }
        public string countryNameAr { get; set; }
    }

    public class Buyer
    {
        public string buyerId { get; set; }
        public string buyerName { get; set; }
        public string type { get; set; }
        public string mobileNumber { get; set; }
        public string paymentNumber { get; set; }
    }

    public class Contractor
    {
        public string name { get; set; }
        public decimal amount { get; set; }
        public decimal rate { get; set; }
    }

    public class DocumentType
    {
        public string receiptTypeCategory { get; set; }
        public string receiptTypeBase { get; set; }
        public string receiptType { get; set; }
        public string receiptTypeName { get; set; }
        public string receiptTypeNameAr { get; set; }
        public string typeVersion { get; set; }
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
        public decimal valueDifference { get; set; }
        public List<decimal> commercialDiscount { get; set; }
        public List<decimal> itemDiscount { get; set; }
        public List<TaxableItem> taxableItems { get; set; }
        public string itemCodeName { get; set; }
        public string itemCodeNameAr { get; set; }
        public string unitTypeName { get; set; }
        public string unitTypeNameAr { get; set; }
    }

    public class ReceiptResponse
    {
        public string uuid { get; set; }
        public string longId { get; set; }
        public string previousUUID { get; set; }
        public string referenceOldUUID { get; set; }
        public DateTime dateTimeIssued { get; set; }
        public DateTime dateTimeReceived { get; set; }
        public string receiptNumber { get; set; }
        public string currency { get; set; }
        public decimal exchangeRate { get; set; }
        public string sOrderNameCode { get; set; }
        public string orderDeliveryMode { get; set; }
        public decimal grossWeight { get; set; }
        public decimal netWeight { get; set; }
        public DocumentType documentType { get; set; }
        public decimal totalSales { get; set; }
        public decimal totalAmount { get; set; }
        public decimal totalCommercialDiscount { get; set; }
        public decimal totalItemsDiscount { get; set; }
        public decimal netAmount { get; set; }
        public decimal feesAmount { get; set; }
        public string paymentMethod { get; set; }
        public decimal adjustment { get; set; }
        public Seller seller { get; set; }
        public Buyer buyer { get; set; }
        public List<ItemDatum> itemData { get; set; }
        public List<decimal> extraReceiptDiscount { get; set; }
        public List<TaxableItem> taxTotals { get; set; }
        public Contractor contractor { get; set; }
        public Beneficiary beneficiary { get; set; }
        public string status { get; set; }
    }

    public class GetReceiptDetails
    {
        public string submissionUuid { get; set; }
        public DateTime dateTimeReceived { get; set; }
        public DateTime dateTimeIssued { get; set; }
        public string submissionChannel { get; set; }
        public int maxPrecision { get; set; }
        public ReceiptResponse receipt { get; set; }
    }

    public class Seller
    {
        public string sellerId { get; set; }
        public string sellerName { get; set; }
        public string branchCode { get; set; }
        public string deviceSerialNumber { get; set; }
        public string syndicateLicenseNumber { get; set; }
        public string activityCode { get; set; }
        public BranchAddress branchAddress { get; set; }
    }

    public class TaxableItem
    {
        public string taxType { get; set; }
        public string subType { get; set; }
        public decimal amount { get; set; }
        public decimal rate { get; set; }
        public string taxTypeName { get; set; }
        public string taxTypeNameAr { get; set; }
        public int sign { get; set; }
    }



}
