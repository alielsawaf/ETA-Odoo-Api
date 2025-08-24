using EInvoice.SDK;
using EInvoice.SDK.Model.Request;
using Global.Helper;
using Global.Models;
using System.Collections.Generic;
using System.Linq;


namespace EInvoice.Manager
{
    public class DocumentManager : IDocumentManager<Document>
    {

        public override Document CreateDocument(List<InvoiceExternal> InvoiceInternals)
        {
            InvoiceExternal Header = InvoiceInternals.FirstOrDefault();


            List<InvoiceLine> lstInvoiceLine = CreateInvoiceLines(InvoiceInternals).ToList();


            var TotalDiscount = lstInvoiceLine.Sum(x => x.discount.amount).Round();
            var TotalSalesAmount = lstInvoiceLine.Sum(x => x.salesTotal).Round();
            var TotalNetTotalAmount = lstInvoiceLine.Sum(x => x.netTotal).Round();
            var TotalTax = lstInvoiceLine.Sum(x => x.taxableItems.Sum(d => d.amount)).Round();
            var totalItemsDiscountAmount = lstInvoiceLine.Sum(x => x.itemsDiscount).Round();

            var totalAmount = (lstInvoiceLine.Sum(x => x.total) - Header.ExtraInvoiceDiscount).Round();


            List<TaxTotal> lstTaxTotal = lstInvoiceLine.SelectMany(x => x.taxableItems).GroupBy(x => x.taxType).Where(x => x.Sum(d => d.amount) >= 0).Select(x => new TaxTotal
            {
                amount = x.Sum(dd => dd.amount).Round(),
                taxType = x.First().taxType,
            }).ToList();
            if (lstTaxTotal.Count == 0)
            {
                lstTaxTotal.Add(new TaxTotal { taxType = "T1", amount = DefalutZero });
            }
            int minutes = 0;
            if (StaticData.Configuration.EnvironmentPortal == License.Core.Helper.EnvironmentPortal.PerProduction)
            {
                minutes = -1;
            }
            var payment = new Payment
            {
                bankAccountIBAN = Header.BankAccountIBAN ?? "",
                bankName = Header.BankName ?? "",
                bankAccountNo = Header.BankAccountNo ?? "",
                bankAddress = Header.BankAddress ?? "",
                swiftCode = Header.SwiftCode ?? "",
                terms = Header.PaymentTerms ?? "",
            };
            Delivery delivery = new Delivery
            {
                approach = string.IsNullOrWhiteSpace(Header.Approach) ? "" : Header.Approach,
                countryOfOrigin = string.IsNullOrWhiteSpace(Header.CountryOfOrigin) ? "" : Header.CountryOfOrigin,
                dateValidity = string.IsNullOrWhiteSpace(Header.DateValidity) ? "" : Header.DateValidity,
                exportPort = string.IsNullOrWhiteSpace(Header.ExportPort) ? "" : Header.ExportPort,
                packaging = string.IsNullOrWhiteSpace(Header.Packaging) ? "" : Header.Packaging,
                terms = string.IsNullOrWhiteSpace(Header.Terms) ? "" : Header.Terms,
                grossWeight = Header.GrossWeight,
                netWeight = Header.NetWeight,

            };
            Document doc = new Document
            {

                receiver = GetReceiver(totalAmount, Header),
                issuer = GetIssuer(Header),
                documentType = Header.InvoiceType.ToEnumDisplay(),
                documentTypeVersion = StaticData.Configuration.DocumentTypeVersion,//"0.9",
                extraDiscountAmount = Header.ExtraInvoiceDiscount == 0 ? DefalutZero : Header.ExtraInvoiceDiscount,
                netAmount = TotalNetTotalAmount,
                purchaseOrderDescription = string.IsNullOrEmpty(Header.PurchaseOrderDescription) ? "" : Header.PurchaseOrderDescription,
                purchaseOrderReference = string.IsNullOrEmpty(Header.PurchaseOrderReference) ? "" : Header.PurchaseOrderReference,
                salesOrderDescription = string.IsNullOrEmpty(Header.SalesOrderDescription) ? "" : Header.SalesOrderDescription,
                salesOrderReference = string.IsNullOrEmpty(Header.SalesOrderReference) ? "" : Header.SalesOrderReference,
                proformaInvoiceNumber = string.IsNullOrEmpty(Header.ProformaInvoiceNumber) ? "" : Header.ProformaInvoiceNumber,
                taxpayerActivityCode = StaticData.Configuration.ActivityCode,
                dateTimeIssued = Header.Date.AddMinutes(minutes).ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ssZ"),
                internalID = Header.InvoiceId,
                delivery = delivery,
                taxTotals = lstTaxTotal,
                payment = payment,
                totalAmount = totalAmount,// sum all salesTotal +Tax 
                totalSalesAmount = TotalSalesAmount,
                totalDiscountAmount = TotalDiscount,
                totalItemsDiscountAmount = totalItemsDiscountAmount,
                invoiceLines = lstInvoiceLine,
                signatures = new List<Signature>(),

            };
            if (doc.receiver == null)
            {
                return null;
            }

            return doc;

        }



        private IEnumerable<InvoiceLine> CreateInvoiceLines(List<InvoiceExternal> InvoiceInternals)
        {
            foreach (var item in InvoiceInternals)
            {
                decimal ExchangeRate = item.ExchangeRate == DefalutZero ? 1 : item.ExchangeRate, SalesPrice = item.SalesPrice.Round(), Qty = item.Qty.Round(), ItemsDiscountAfterTax = item.ItemsDiscountAfterTax.Round();// , AmountSold = 0.00

                SalesPrice = (SalesPrice * ExchangeRate).Round();
                decimal SalesTotal = (SalesPrice * Qty).Round();


                decimal DiscountAmount = (item.DiscountAmount * ExchangeRate).Round();// قيمة خصم الصنف على مستوى الصف

                decimal DiscountRate = (DiscountAmount / SalesTotal * 100).Round();//نسبه خصم الصنف  على مستوى الصف
                if (DiscountAmount == 0)
                {
                    DiscountAmount = DefalutZero;
                    DiscountRate = DefalutZero;
                }

                decimal netTotal = (SalesTotal - DiscountAmount).Round();

                decimal netRate = (SalesTotal - (SalesTotal * DiscountRate / 100)).Round();
                if (netTotal != netRate)
                {
                    DiscountRate = DefalutZero;
                }
                List<TaxableItem> lsttaxableItems = GetTaxs(netTotal, item);
                var T4 = lsttaxableItems.Where(c => c.taxType == "T4").Sum(c => c.amount);
                var AllTax = lsttaxableItems.Where(c => c.taxType != "T4").Sum(c => c.amount);

                decimal total = (netTotal + AllTax - T4 - ItemsDiscountAfterTax).Round();
                var itemType = item.ItemCode.StartsWith("EG") ? "EGS" : "GS1";
                string UnitCode = "EA";
                if (item.Product != null)
                {
                    UnitCode = Validations.CheckUnitType(item.Product.UnitCode);
                }
                var totalTaxableFees = lsttaxableItems.Where(c => c.taxType.Split('T')[1].ToInt() >= 5 && c.taxType.Split('T')[1].ToInt() <= 12).Sum(c => c.amount).Round();
                totalTaxableFees = totalTaxableFees == 0 ? DefalutZero : totalTaxableFees;
                yield return new InvoiceLine
                {
                    description = item.ItemName ?? "",

                    discount = new Discount { amount = DiscountAmount, rate = DiscountRate },
                    internalCode = string.IsNullOrWhiteSpace(item.ItemId) ? "1" : item.ItemId,
                    itemCode = item.ItemCode,
                    unitType = UnitCode,
                    taxableItems = lsttaxableItems,
                    quantity = Qty,
                    //     

                    unitValue = GetCurrancy(SalesPrice, item.SalesPrice.Round(), item.Currency, ExchangeRate),
                    salesTotal = SalesTotal,
                    total = (total),//SalesTotal +Tax


                    totalTaxableFees = totalTaxableFees,

                    itemType = itemType,
                    netTotal = netTotal,
                    valueDifference = DefalutZero,
                    itemsDiscount = ItemsDiscountAfterTax,


                };
            }
        }


    }
}
