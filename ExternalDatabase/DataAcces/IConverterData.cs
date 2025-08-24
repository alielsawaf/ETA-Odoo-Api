using Global.Helper;
using Global.Models;
using InternalDatabase.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace ExternalDatabase.DataAcces
{
    public class IConverterData
    {

        public static List<InvoiceExternal> ConvertDataTable(DataTable dt)
        {
            SendSetting d = Session.SendSetting;
            if (dt == null) return new List<InvoiceExternal>();
            List<InvoiceExternal> datarows = new List<InvoiceExternal>(dt.Rows.Count);
            foreach (DataRow row in dt.Rows)
            {
                var invoice = new InvoiceExternal
                {

                    InvoiceId = CheckIfExist<string>(row, d.InvoiceId),
                    Currency = d.CurrencyFixed ? Validations.CheckCurrency(d.Currency) : Validations.CheckCurrency(CheckIfExist<string>(row, d.Currency)),
                    Customer = d.CustomerFixed ? d.Customer ?? "" : CheckIfExist<string>(row, d.Customer),
                    CustomerTaxRegistration = d.CustomerTaxRegistrationFixed ? d.CustomerTaxRegistration ?? "" : CheckIfExist<string>(row, d.CustomerTaxRegistration),
                    CustomerCountry = Validations.CheckCountry(CheckIfExist<string>(row, "CustomerCountry")),
                    CustomerBuildingNumber = CheckIfExist<string>(row, "CustomerBuildingNumber"),
                    CustomerGovernate = CheckIfExist<string>(row, "CustomerGovernate"),
                    CustomerRegionCity = CheckIfExist<string>(row, "CustomerRegionCity"),
                    CustomerPhone = CheckIfExist<string>(row, "CustomerPhone"),
                    CustomerStreet = CheckIfExist<string>(row, "CustomerStreet"),
                    Date = CheckIfExist<DateTime>(row, d.Date),
                    Qty = d.QtyFixed ? d.Qty.ToDecimal() : CheckIfExist<decimal>(row, d.Qty),
                    SalesPrice = d.SalesPriceFixed ? d.SalesPrice.ToDecimal() : CheckIfExist<decimal>(row, d.SalesPrice),
                    DiscountAmount = d.DiscountAmountFixed ? d.DiscountAmount.ToDecimal() : CheckIfExist<decimal>(row, d.DiscountAmount),
                    DiscountPercent = d.DiscountPercentFixed ? d.DiscountPercent.ToDecimal() : CheckIfExist<decimal>(row, d.DiscountPercent),
                    ExtraInvoiceDiscount = d.ExtraInvoiceDiscountFixed ? d.ExtraInvoiceDiscount.ToDecimal() : CheckIfExist<decimal>(row, d.ExtraInvoiceDiscount),
                    ItemsDiscountAfterTax = CheckIfExist<decimal>(row, "ItemsDiscountAfterTax"),
                    ExchangeRate = d.ExchangeRateFixed ? d.ExchangeRate.ToDecimal() : CheckIfExist<decimal>(row, d.ExchangeRate),
                    ItemCode = d.ItemCodeFixed ? d.ItemCode : CheckIfExist<string>(row, d.ItemCode),
                    ItemName = d.ItemNameFixed ? d.ItemName ?? "" : CheckIfExist<string>(row, d.ItemName),
                    T1 = d.T1Fixed ? d.T1.ToDecimal() : CheckIfExist<decimal>(row, d.T1),
                    T8 = d.T8Fixed ? d.T8.ToDecimal() : CheckIfExist<decimal>(row, d.T8),
                    T6 = d.T6Fixed ? d.T6.ToDecimal() : CheckIfExist<decimal>(row, d.T6),
                    T2 = d.T2Fixed ? d.T2.ToDecimal() : CheckIfExist<decimal>(row, d.T2),
                    T4 = d.T4Fixed ? d.T4.ToDecimal() : CheckIfExist<decimal>(row, d.T4),
                    T5 = d.T5Fixed ? d.T5.ToDecimal() : CheckIfExist<decimal>(row, d.T5),
                    T4SubType = d.T4SubTypeFixed ? d.T4SubType ?? "W002" : Validations.CheckTaxSubType("T4", CheckIfExist<string>(row, d.T4SubType)),
                    T1SubType = Validations.CheckTaxSubType("T1", CheckIfExist<string>(row, "T1SubType")) ?? "V009",
                    ReferenceOldUUID = d.ReferenceOldUUIDFixed ? d.ReferenceOldUUID ?? "" : CheckIfExist<string>(row, d.ReferenceOldUUID),
                    InvoiceType = d.InvoiceTypeFixed ? (InvoiceType)Enum.Parse(typeof(InvoiceType), d.InvoiceType) : CheckIfExist<InvoiceType>(row, d.InvoiceType),
                    PurchaseOrderDescription = d.PurchaseOrderDescriptionFixed ? d.PurchaseOrderDescription ?? "" : CheckIfExist<string>(row, d.PurchaseOrderDescription),
                    PurchaseOrderReference = d.PurchaseOrderReferenceFixed ? d.PurchaseOrderReference ?? "" : CheckIfExist<string>(row, d.PurchaseOrderReference),
                    SalesOrderDescription = d.SalesOrderDescriptionFixed ? d.SalesOrderDescription ?? "" : CheckIfExist<string>(row, d.SalesOrderDescription),
                    SalesOrderReference = d.SalesOrderReferenceFixed ? d.SalesOrderReference ?? "" : CheckIfExist<string>(row, d.SalesOrderReference),
                    BankAccountIBAN = CheckIfExist<string>(row, "BankAccountIBAN"),
                    BankAccountNo = CheckIfExist<string>(row, "BankAccountNo"),
                    BankAddress = CheckIfExist<string>(row, "BankAddress"),
                    BankName = CheckIfExist<string>(row, "BankName"),
                    SwiftCode = CheckIfExist<string>(row, "SwiftCode"),
                    PaymentTerms = CheckIfExist<string>(row, "PaymentTerms"),
                    ItemId = d.ItemIdFixed ? d.ItemId : CheckIfExist<string>(row, d.ItemId),
                    BranchId = CheckIfExist<string>(row, "BranchId") ?? "0",
                    PaymentMethod = d.PaymentMethodFixed ? (PaymentMethod)Enum.Parse(typeof(PaymentMethod), d.InvoiceType) : CheckIfExist<PaymentMethod>(row, d.PaymentMethod),
                    Approach = CheckIfExist<string>(row, "Approach"),
                    DateValidity = CheckIfExist<string>(row, "Approach"),
                    ExportPort = CheckIfExist<string>(row, "ExportPort"),
                    GrossWeight = CheckIfExist<decimal>(row, "GrossWeight"),
                    NetWeight = CheckIfExist<decimal>(row, "NetWeight"),
                    Packaging = CheckIfExist<string>(row, "Packaging"),
                    Terms = CheckIfExist<string>(row, "Terms"),
                    CountryOfOrigin = Validations.CheckCountry(CheckIfExist<string>(row, "CountryOfOrigin"))
                };
                if (!string.IsNullOrWhiteSpace(invoice.ItemCode))
                {
                    var product = Session.Products.FirstOrDefault(x => x.Name == invoice.ItemName);
                    if (product == null)
                    {
                        product = Session.Products.Where(x => !string.IsNullOrWhiteSpace(x.InternalId)).FirstOrDefault(x => x.InternalId == invoice.ItemId);
                    }
                    if (product == null)
                    {
                        product = Session.Products.Where(x => !string.IsNullOrWhiteSpace(x.InternalId)).FirstOrDefault(x => x.ItemCode == invoice.ItemCode);
                    }
                    invoice.Product = product;
                }
                List<TaxLine> taxLine = CreateTaxLIne(invoice);
                invoice.TaxsLine = taxLine;
                datarows.Add(invoice);
            }

            return datarows;
        }

        private static List<TaxLine> CreateTaxLIne(InvoiceExternal invoice)
        {
            List<TaxLine> taxLine = new List<TaxLine>();
            foreach (var item in invoice.GetType().GetProperties())
            {
                if (item.Name == nameof(invoice.T1) && invoice.T1 > 0 && invoice.T1SubType == "V009" || item.Name == nameof(invoice.T1) && invoice.T1SubType != "V009")
                {
                    taxLine.Add(new TaxLine { TaxType = nameof(invoice.T1), Value = invoice.T1, TaxSubType = invoice.T1SubType });
                }
                if (item.Name == nameof(invoice.T2) && invoice.T2 > 0)
                {
                    taxLine.Add(new TaxLine { TaxType = nameof(invoice.T2), Value = invoice.T2, TaxSubType = "Tbl01" });
                }
                if (item.Name == nameof(invoice.T6) && invoice.T6 > 0)
                {
                    taxLine.Add(new TaxLine { TaxType = nameof(invoice.T6), Value = invoice.T6, TaxSubType = "ST02" });
                }
                if (item.Name == nameof(invoice.T8) && invoice.T8 > 0)
                {
                    taxLine.Add(new TaxLine { TaxType = nameof(invoice.T8), Value = invoice.T8, TaxSubType = "RD02" });
                }
                if (item.Name == nameof(invoice.T4) && invoice.T4 > 0)
                {
                    taxLine.Add(new TaxLine { TaxType = nameof(invoice.T4), Value = invoice.T4, TaxSubType = invoice.T4SubType });
                }
                if (item.Name == nameof(invoice.T5) && invoice.T5 > 0)
                {
                    taxLine.Add(new TaxLine { TaxType = nameof(invoice.T5), Value = invoice.T5, TaxSubType = "ST01" });
                }
            }

            return taxLine;
        }

        private static T CheckIfExist<T>(DataRow row, string ColumnName)
        {
            try
            {
                if (row.Table.Columns.Contains(ColumnName))
                {
                    Type listType = typeof(T);
                    if (listType == typeof(InvoiceType))
                    {
                        dynamic myEnum = (InvoiceType)Enum.Parse(typeof(InvoiceType), row[ColumnName].ToString());
                        return (T)myEnum;
                    }
                    if (listType == typeof(PaymentMethod))
                    {
                        dynamic myEnum = (PaymentMethod)Enum.Parse(typeof(PaymentMethod), row[ColumnName].ToString());
                        return (T)myEnum;
                    }
                    if (typeof(T) == typeof(DateTime))
                    {
                        if (double.TryParse(row[ColumnName].ToString(), out double x))
                        {
                            dynamic date = DateTime.FromOADate(x);
                            return (T)date;
                        }
                        else if (DateTime.TryParse(row[ColumnName].ToString(), out DateTime d))
                        {
                            dynamic date = d;
                            return (T)date;
                        }
                        dynamic date1 = DateTime.Now;
                        return date1;

                    }

                    return row[ColumnName].To<T>();
                }
                else
                {
                    return default(T);
                }
            }
            catch (Exception ex)
            {
                if (ex is System.FormatException)
                {
                    var date = row[ColumnName].ToString();

                    DateTime dateValue;
                    if (DateTime.TryParseExact(date, "o", CultureInfo.InvariantCulture, DateTimeStyles.None, out dateValue))
                    {
                        dynamic date1 = dateValue;
                        return (T)date1;
                    }

                    dynamic d = DateTime.Now.AddMinutes(-2);
                    return (T)d;
                }
                return default(T);
            }
        }
    }


}
