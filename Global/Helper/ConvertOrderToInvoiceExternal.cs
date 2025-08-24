using Global.Models;
using InternalDatabase.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Global.Helper
{
    public class ConvertOrderToInvoiceExternal
    {

        public static List<InvoiceExternal> Convert(Order order)
        {
            var lst = new List<InvoiceExternal>();

            foreach (var line in order.Orderdetails)
            {

                var invoice = new InvoiceExternal
                {
                    Currency = order.Currency,
                    Approach = order.Approach,
                    BankAccountIBAN = order.BankAccountIBAN,
                    BankAccountNo = order.BankAccountNo,
                    BankAddress = order.BankAddress,
                    BankName = order.BankName,
                    BranchId = order.StoreId,
                    CountryOfOrigin = order.CountryOfOrigin,
                    Customer = order.Customer?.Name,
                    CustomerBuildingNumber = order.Customer?.BuildingNumber,
                    CustomerCountry = order.Customer?.Country,
                    CustomerGovernate = order.Customer?.Governate,
                    CustomerPhone = order.Customer?.Phone,
                    CustomerRegionCity = order.Customer?.RegionCity,
                    CustomerStreet = order.Customer?.Street,
                    CustomerTaxRegistration = order.Customer?.RegistrationNumber,
                    Date = order.Date,
                    DateValidity = order.DateValidity,
                    DiscountAmount = line.DiscountAmount,
                    DiscountPercent = line.DiscountPercentage,
                    ExchangeRate = order.ExchangeRate,
                    InvoiceId = order.InvoiceId,
                    ExportPort = order.ExportPort,
                    ExtraInvoiceDiscount = order.ExtraInvoiceDiscount,
                    GrossWeight = order.GrossWeight,
                    InvoiceType = order.InvoiceType,
                    ItemCode = line.Product.ItemCode,
                    ItemName = line.ProductName,
                    ItemId = line.ProductId.ToString(),
                    Qty = line.Qty,
                    SalesPrice = line.Price,
                    ItemsDiscountAfterTax = line.DiscountAfterTax,
                    NetWeight = 1.2M,
                    Packaging = "",
                    PaymentMethod = PaymentMethod.C,
                    Terms = order.PaymentTerms,
                    PaymentTerms = order.PaymentTerms,
                    Product = line.Product,
                    ProformaInvoiceNumber = order.ProformaInvoiceNumber,
                    PurchaseOrderDescription = order.PurchaseOrderDescription,
                    PurchaseOrderReference = order.PurchaseOrderReference,
                    SalesOrderDescription = order.SalesOrderDescription,
                    SalesOrderReference = order.SalesOrderReference,
                    SwiftCode = order.SwiftCode,

                    TaxsLine = taxLines(line.TaxableItems).ToList(),
                     
                };

                lst.Add(invoice);
            }

            return lst;
        }


        private static IEnumerable<TaxLine> taxLines(List<InternalDatabase.Models.TaxableItem> taxable)
        {
            foreach (var item in taxable)
            {
                yield return new TaxLine
                {
                    TaxSubType = item.subType,
                    TaxType = item.taxType,
                    Value = item.amount,
                };
            }
        }
    }
}
