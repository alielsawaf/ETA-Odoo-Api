using System;
using System.Collections.Generic;

namespace InternalDatabase.Models
{
    public class Order : Base
    {

       
        public string InvoiceId { get; set; }
        public string UUId { get; set; }
        public string SubmissionUUID { get; set; }
        public DateTime Date { get; set; }
        public DateTime CreationDate { get; set; }
        public decimal Total { get; set; }
        public decimal NetTotal { get; set; }
        public decimal TotalTax { get; set; }
        public decimal ExtraInvoiceDiscount { get; set; }
        public decimal TotalDiscount { get; set; }
        public string StoreId { get; set; }
        public string DateTimeIssued { get; set; }
       
        public InvoiceStatus Status { get; set; }
        public InvoiceType InvoiceType { get; set; }
        public OrderType OrderType { get; set; } = OrderType.Sale;
        public OrderSanded OrderSanded  { get; set; }
        public virtual ICollection<OrderDetail> Orderdetails { get; set; }
        public Customer  Customer { get; set; }
        public string  Currency { get; set; }
        public decimal ExchangeRate { get; set; }
        public string PurchaseOrderDescription { get; set; }
        public string PurchaseOrderReference { get; set; }
        public string SalesOrderDescription { get; set; }
        public string SalesOrderReference { get; set; }
        public string PaymentMethod { get; set; }

        public string BankName { get; set; }
        public string BankAddress { get; set; }
        public string BankAccountNo { get; set; }
        public string BankAccountIBAN { get; set; }
        public string SwiftCode { get; set; }
        public string PaymentTerms { get; set; }

        public string ProformaInvoiceNumber { get; set; }
        public string Approach { get; set; } = "";
        public string Packaging { get; set; } = "";
        public string DateValidity { get; set; } = "";
        public string ExportPort { get; set; } = "";
        public string CountryOfOrigin { get; set; } = "EG";
        public decimal GrossWeight { get; set; } = 0;
        public decimal NetWeight { get; set; } = 0;
        public string DeliveryTerms { get; set; } = "";
    }


}
public enum OrderSanded
{
    Sanded,
    NotSent
}
public enum OrderType
{
    Sale,
    Purchase
}
