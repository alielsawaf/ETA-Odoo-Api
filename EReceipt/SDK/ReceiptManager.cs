using EReceipt.SDK.Models.Request;
using Global.Helper;
using Global.Models;
using Global.USBToken;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace EReceipt.Manager
{
    public class ReceiptManager
    {
        static decimal DefalutZero = 0;
        public Receipt SetReceipt(List<InvoiceExternal> InvoiceInternals, string previousUUID)
        {
            Receipt receipt = ProcessReceipt(InvoiceInternals);

            return receipt;
        }
        public Receipt ProcessReceipt(List<InvoiceExternal> InvoiceInternals)
        {

            var commercialDiscount = new List<decimal>();
            var itemDiscount = new List<decimal>();
            var Header = InvoiceInternals.FirstOrDefault();

            List<ItemDatum> lstReceiptLine = CreatEReceiptLines(InvoiceInternals).ToList();

            var TotalItemDiscountData = lstReceiptLine.Sum(x => x.itemDiscountData.Sum(d => d.amount)).Round();
            var TotalCommercialDiscount = lstReceiptLine.Sum(x => x.commercialDiscountData.Sum(d => d.amount)).Round();
            var TotalSalesAmount = lstReceiptLine.Sum(x => x.totalSale).Round();
            var TotalNetTotalAmount = lstReceiptLine.Sum(x => x.netSale).Round();
            var TotalTax = lstReceiptLine.Sum(x => x.taxableItems.Sum(d => d.amount)).Round();

            var totalAmount = lstReceiptLine.Sum(x => x.total).Round() - Header.ExtraInvoiceDiscount;
            List<TaxTotal> lstTaxTotal = new List<TaxTotal>();
            var lst = lstReceiptLine.SelectMany(x => x.taxableItems).GroupBy(x => x.taxType).Where(x => x.Sum(d => d.amount) > 0).Select(x => new TaxTotal
            {
                taxType = x.First().taxType,
                amount = x.Sum(d => d.amount).Round()
            }).ToList();
            lstTaxTotal.AddRange(lst);
            var ExtraReceiptDiscountDatum = new List<ExtraReceiptDiscountDatum>();
            if (Header.ExtraInvoiceDiscount > 0)
            {
                ExtraReceiptDiscountDatum.Add(new ExtraReceiptDiscountDatum { amount = Header.ExtraInvoiceDiscount, description = "خصم اضافي علي الايصال" });
            }
            Receipt receipt = new Receipt
            {
                header = GetHeader(Header),
                documentType = GetDocumentType(Header.InvoiceType.ToEnumDisplay()),
                seller = GetSeller(Header),
                buyer = GetBuyer(totalAmount, Header),
                itemData = lstReceiptLine,
                taxTotals = lstTaxTotal,
                totalAmount = totalAmount,// sum all salesTotal +Tax 
                totalSales = TotalSalesAmount,
                totalCommercialDiscount = TotalCommercialDiscount,
                totalItemsDiscount = TotalItemDiscountData,
                feesAmount = DefalutZero,
                netAmount = TotalNetTotalAmount,
                paymentMethod = Header.PaymentMethod.ToString(),
                adjustment = DefalutZero,
                beneficiary = new Beneficiary() { rate = DefalutZero, amount = DefalutZero },
                extraReceiptDiscountData = ExtraReceiptDiscountDatum,

            };

            return receipt;
        }



        private IEnumerable<ItemDatum> CreatEReceiptLines(List<InvoiceExternal> InvoiceInternals)
        {
            foreach (var item in InvoiceInternals)
            {
                decimal ExchangeRate = 1, SalesPrice = item.SalesPrice.Round(), Qty = item.Qty.Round(), TaxRate = item.T1;// , AmountSold = 0.00
                string CT = item.Currency;// "EGP";

                //decimal SalesTotal = (SalesPrice * Qty * ExchangeRate).Round();

                SalesPrice = (SalesPrice * ExchangeRate).Round();
                decimal SalesTotal = (SalesPrice * Qty).Round();


                decimal DiscountAmount = (item.DiscountAmount * ExchangeRate).Round();// قيمة خصم الصنف على مستوى الصف

                decimal DiscountRate = (DiscountAmount / SalesTotal * 100).Round();//نسبه خصم الصنف  على مستوى الصف


                var CommercialDiscountDatum = new List<CommercialDiscountDatum>();
                if (DiscountAmount > 0)
                {
                    CommercialDiscountDatum.Add(new SDK.Models.Request.CommercialDiscountDatum { amount = DiscountAmount, description = "خصم قبل الضريبة" });
                }

                decimal netTotal = (SalesTotal - CommercialDiscountDatum.Sum(x => x.amount)).Round();



                List<TaxableItem> lsttaxableItems = GetTaxs(netTotal, item);

                var T4 = lsttaxableItems.Where(c => c.taxType == "T4").Sum(c => c.amount);
                var AllTax = lsttaxableItems.Where(c => c.taxType != "T4").Sum(c => c.amount);

                decimal total = (netTotal + AllTax - T4).Round();
                var itemType = item.ItemCode.StartsWith("EG") ? "EGS" : "GS1";
                string UnitCode = "EA";
                if (item.Product != null)
                {
                    UnitCode = Validations.CheckUnitType(item.Product.UnitCode);
                }

                yield return new ItemDatum
                {
                    description = item.ItemName,
                    internalCode = string.IsNullOrWhiteSpace(item.ItemId) ? "1" : item.ItemId,
                    itemCode = item.ItemCode.Trim(),
                    itemType = itemType,
                    unitType = UnitCode,
                    taxableItems = lsttaxableItems,
                    quantity = Qty,
                    unitPrice = SalesPrice,
                    totalSale = SalesTotal,
                    netSale = netTotal,
                    total = (total),//SalesTotal +Tax
                    commercialDiscountData = CommercialDiscountDatum,
                    valueDifference = DefalutZero,
                    itemDiscountData = new List<ItemDiscountDatum>(),

                };

            }
        }

        private static Buyer GetBuyer(decimal totalAmount, InvoiceExternal Header)
        {

            Buyer buyer = new Buyer
            {

                name = Header.Customer ?? "",
                type = Validations.GetCustomerType(Header.CustomerTaxRegistration).ToEnumDisplay(),
                id = Header.CustomerTaxRegistration ?? "",
                mobileNumber = Header.CustomerPhone ?? "",
                paymentNumber = "",

            };

            return buyer;


        }
        private static Seller GetSeller(InvoiceExternal header)
        {
            var branch = Session.Branches.FirstOrDefault(x => x.BranchID == header.BranchId);
            if (branch == null)
            {
                branch = Session.Branches.FirstOrDefault();
            }
            var seller = new Seller()
            {
                activityCode = StaticData.Configuration.ActivityCode,
                deviceSerialNumber = StaticData.Configuration.PosSerial,
                branchCode = Session.Branch == null ? "0" : string.IsNullOrWhiteSpace(Session.Branch.BranchID) ? "0" : Session.Branch.BranchID,
                companyTradeName = branch.Name?? StaticData.Configuration.IssuerName,
                rin = StaticData.Configuration.IssuerId,
                syndicateLicenseNumber = "",

                branchAddress = new BranchAddress
                {
                    country = "EG",
                    governate = string.IsNullOrWhiteSpace(Session.Branch.Governate) ? "القاهرة" : Session.Branch.Governate,
                    street = string.IsNullOrWhiteSpace(Session.Branch.Street) ? "الشارع" : Session.Branch.Street,
                    regionCity = string.IsNullOrWhiteSpace(Session.Branch.RegionCity) ? "المدينة" : Session.Branch.RegionCity,
                    additionalInformation = string.IsNullOrWhiteSpace(Session.Branch.Address) ? "E" : Session.Branch.Address,
                    buildingNumber = "0",
                    floor = "0",
                    landmark = "0",
                    postalCode = "0",
                    room = "0",

                }
            };

            return seller;

        }
        private static Header GetHeader(InvoiceExternal Header)
        {
            //var receiptdate = new DateTime(Header.Date.Year, Header.Date.Month, Header.Date.Day, Header.Date.Hour, Header.Date.Minute , Header.Date.Second- 10);
            Header header = new Header();
            header.dateTimeIssued = Header.Date.AddSeconds(-10).ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ssZ");
            header.receiptNumber = Header.InvoiceId;
            header.uuid = "";
            header.previousUUID = "";
            //header.referenceUUID = String.IsNullOrWhiteSpace(Header.ReferenceOldUUID) ? "" : Header.ReferenceOldUUID;
            header.referenceOldUUID = "";
            header.currency = Validations.CheckCurrency(Header.Currency);
            if (header.currency == "EGP")
                header.exchangeRate = 0;
            else
                header.exchangeRate = Header.ExchangeRate;
            header.sOrderNameCode = "";
            header.orderdeliveryMode = "";
            header.grossWeight = DefalutZero;
            header.netWeight = DefalutZero;
            return header;


        }
        private List<TaxableItem> GetTaxs(decimal netTotal, InvoiceExternal item)
        {
            var taxs = ApiGlobleServices.CreateTaxableItem(netTotal, item);
            var lstOfTaxableItem = taxs.Select(x => new TaxableItem { amount = x.amount, rate = x.rate, subType = x.subType, taxType = x.taxType }).ToList();
            return lstOfTaxableItem;

        }
        private static DocumentType GetDocumentType(string myreceiptType)
        {
            DocumentType documentType = new DocumentType();

            documentType.receiptType = myreceiptType;
            documentType.typeVersion = StaticData.Configuration.PosDocumentVersion;// "1.2";
            return documentType;
        }
        public string GetNewReceiptUUID(object receipt)
        {

            string json = new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(receipt);


            JObject request = JsonConvert.DeserializeObject<JObject>(json, new JsonSerializerSettings()
            {
                FloatParseHandling = FloatParseHandling.Decimal,
                DateParseHandling = DateParseHandling.None
            });
            Serializer serializer = new Serializer();
            var SerializeJson = serializer.Serialize(request);
            byte[] byteData = sha256_hash(SerializeJson);
            return ByteArrayToString(byteData);


        }

        public static Byte[] sha256_hash(string value)
        {
            Byte[] result;

            using (SHA256 hash = SHA256Managed.Create())
            {
                Encoding enc = Encoding.UTF8;
                result = hash.ComputeHash(enc.GetBytes(value));


            }

            return result;
        }
        public static string ByteArrayToString(byte[] ba)
        {
            StringBuilder hex = new StringBuilder(ba.Length * 2);
            foreach (byte b in ba)
                hex.AppendFormat("{0:x2}", b);
            return hex.ToString();
        }

    }
}
