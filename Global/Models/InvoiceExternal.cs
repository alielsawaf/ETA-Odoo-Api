using InternalDatabase.Models;
using OfficeOpenXml.Packaging.Ionic.Zlib;
using System;
using System.Collections.Generic;

namespace Global.Models
{
    public class InvoiceExternal
    {

        private decimal discountPercent = 0;
        private decimal diccountAmount = 0;

        public string InvoiceId { get; set; }
        public string Customer { get; set; }
        public string CustomerTaxRegistration { get; set; }
        public string CustomerPhone { get; set; } = "";
        public string CustomerCountry { get; set; } = "EG"; //"EG";
        public string CustomerGovernate { get; set; } = "";  //Cairo";
        public string CustomerRegionCity { get; set; } = "";//Dokki";
        public string CustomerStreet { get; set; } = "";
        public string CustomerBuildingNumber { get; set; } = ".";
        public DateTime Date { get; set; }
        public string Currency { get; set; }
        public decimal ExchangeRate { get; set; } = 0;
        public string BranchId { get; set; }
        public string ItemName { get; set; }
        public string ItemCode { get; set; }
        public decimal Qty { get; set; }
        public decimal SalesPrice { get; set; }
        public decimal ExtraInvoiceDiscount { get; set; }
        public decimal DiscountPercent
        {
            get => discountPercent; set
            {
                if (value == 0 && DiscountAmount == 0)
                {
                    DiscountAmount = 0;
                }
                else if (Qty > 0 && DiscountAmount == 0)
                {

                    //discountPercent = value;
                    discountPercent = Math.Round(value, 2);
                    diccountAmount = Qty * SalesPrice * discountPercent / 100;
                }

            }
        }
        public decimal DiscountAmount
        {
            get => diccountAmount; set
            {

                diccountAmount = value;
                if (value == 0)
                {
                    discountPercent = 0;
                }
                else if (Qty > 0)
                    discountPercent = Math.Round(value / (SalesPrice * Qty) * 100, 2);
            }
        }
        public decimal ItemsDiscountAfterTax { get; set; }
        public string BankName { get; set; } = "";
        public string BankAddress { get; set; } = "";
        public string BankAccountNo { get; set; } = "";
        public string BankAccountIBAN { get; set; } = "";
        public string SwiftCode { get; set; } = "";
        public string PaymentTerms { get; set; } = "";

        public decimal T1 { get; set; }
        public decimal T2 { get; set; }
        public decimal T4 { get; set; }
        public decimal T5 { get; set; }
        public decimal T6 { get; set; }
        public decimal T8 { get; set; }
        public decimal T9 { get; set; }
        public string T4SubType { get; set; } = "W002";
        public string T1SubType { get; set; } = "V009";
        public string T9SubType { get; set; } = "SC01";

        public InvoiceType InvoiceType { get; set; }
        public PaymentMethod PaymentMethod { get; set; }

        public string ItemId { get; set; } = "";

        public string PurchaseOrderReference { get; set; } = "";
        public string PurchaseOrderDescription { get; set; } = "";
        public string SalesOrderReference { get; set; } = "";
        public string SalesOrderDescription { get; set; } = "";
        public string ReferenceOldUUID { get; set; } = "";
        public List<TaxLine> TaxsLine { get; set; }
        public Product Product { get; set; }

        public string ProformaInvoiceNumber { get; set; }
        public string Approach { get; set; } = "";
        public string Packaging { get; set; } = "";
        public string DateValidity { get; set; } = "";
        public string ExportPort { get; set; } = "";
        public string CountryOfOrigin { get; set; } = "EG";
        public decimal GrossWeight { get; set; } = 0;
        public decimal NetWeight { get; set; } = 0;
        public string Terms { get; set; } = "";
    }

}