using EInvoice.SDK.Model.Request;
using Global.Helper;
using Global.Models;
using Global.USBToken;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace EInvoice.SDK
{
    public abstract class IDocumentManager<T>
    {
        protected readonly decimal DefalutZero = 0;

        public abstract T CreateDocument(List<InvoiceExternal> InvoiceInternals);

        public T DocumentWithSign(List<InvoiceExternal> InvoiceInternals)
        {
            dynamic doc = CreateDocument(InvoiceInternals);
            var sign = SignDocument(doc);
            doc.signatures = new List<Signature> { new Signature { signatureType = "I", value = sign } };
            return doc;
        }

        public string SignDocument(object document)
        {
            if (!StaticData.Configuration.IsSign)
            {
                return "";

            }

            string json = new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(document);

            var replacejson = json.Replace(",\"signatures\":[]", "");

            JObject request = JsonConvert.DeserializeObject<JObject>(replacejson, new JsonSerializerSettings()
            {
                FloatParseHandling = FloatParseHandling.Decimal,
                DateParseHandling = DateParseHandling.None,

            });

            Serializer serializer = new Serializer();
            var SerializeJson = serializer.Serialize(request);
            File.WriteAllText("DocumentSerialize.txt", SerializeJson);

            byte[] byteData = Encoding.UTF8.GetBytes(SerializeJson);

            var sing = SignFromToken.Sign(byteData, StaticData.Configuration.TokenPin);
            return sing;


        }

        public List<TaxableItem> GetTaxs(decimal netTotal, InvoiceExternal item)
        {
            var taxs = ApiGlobleServices.CreateTaxableItem(netTotal, item);
            var lstOfTaxableItem = taxs.Select(x => new TaxableItem { amount = x.amount, rate = x.rate, subType = x.subType, taxType = x.taxType }).ToList();
            return lstOfTaxableItem;
        }


        public Issuer GetIssuer(InvoiceExternal Header)
        {
            var branch = Session.Branches.FirstOrDefault(x => x.BranchID == Header.BranchId);
            if (branch == null)
            {
                branch = Session.Branches.FirstOrDefault();
            }
            var issuer = new Issuer()
            {
                type = "B",
                id = StaticData.Configuration.IssuerId,
                name = branch.Name?? StaticData.Configuration.IssuerName,
                address = new Address
                {
                    branchID = Session.Branch == null ? "0" : string.IsNullOrWhiteSpace(branch.BranchID) ? "0" : branch.BranchID,
                    country = "EG",
                    governate = string.IsNullOrWhiteSpace(branch.Governate) ? "القاهرة" : branch.Governate,
                    street = string.IsNullOrWhiteSpace(branch.Street) ? "-" : branch.Street,
                    regionCity = string.IsNullOrWhiteSpace(branch.RegionCity) ? "." : branch.RegionCity,
                    additionalInformation = string.IsNullOrWhiteSpace(branch.Address) ? "" : branch.Address,
                    buildingNumber = string.IsNullOrWhiteSpace(branch.BuildingNumber) ? "0" : branch.BuildingNumber,
                    floor = "",
                    landmark = "",
                    postalCode = "",
                    room = "",
                }
            };
            return issuer;
        }

        public static Receiver GetReceiver(decimal totalAmount, InvoiceExternal Header)
        {

            Receiver reciver;

            reciver = new Receiver();
            var ad = new Address2
            {
                country = Validations.CheckCountry(Header.CustomerCountry),
                governate =string.IsNullOrWhiteSpace( Header.CustomerGovernate ) ?"Cairo": Header.CustomerGovernate,
                regionCity = string.IsNullOrWhiteSpace(Header.CustomerRegionCity)? "Cairo": Header.CustomerRegionCity,
                buildingNumber = string.IsNullOrWhiteSpace(Header.CustomerBuildingNumber) ? "." : Header.CustomerBuildingNumber,
                street = string.IsNullOrWhiteSpace(Header.CustomerStreet)? ".":Header.CustomerStreet,
                additionalInformation = "",
                room = "",
                floor = "",
                landmark = "",
                postalCode = "",
            };
            reciver.address = ad;
            reciver.name = Header.Customer ?? "";

            reciver.type = Validations.GetCustomerType(Header.CustomerTaxRegistration).ToEnumDisplay();
            reciver.id = Header.CustomerTaxRegistration ?? "";
            if (!Validations.CheckCustomerLimet(totalAmount, Header.CustomerTaxRegistration, Header.ExchangeRate, Header.InvoiceId))
            {
                return null;
            }



            return reciver;
        }

        public UnitValue GetCurrancy(decimal amountEGP, decimal AmountSold, string currncyType, decimal currencyExchangeRate)
        {

            var Currancy = Session.Currencies.FirstOrDefault(x => x.Code == currncyType || x.Desc_ar == currncyType || x.Desc_en == currncyType);
            if (Currancy != null)
            {
                switch (Currancy.Code)
                {
                    case "EGP":
                        return new UnitValue() { amountEGP = amountEGP, currencySold = "EGP", currencyExchangeRate = DefalutZero, amountSold = DefalutZero };

                    default:

                        return new UnitValue() { amountEGP = amountEGP, currencySold = currncyType.ToUpper(), currencyExchangeRate = currencyExchangeRate, amountSold = AmountSold }; ;

                }
            }
            else
            {
                return new UnitValue() { amountEGP = amountEGP, currencySold = "EGP", currencyExchangeRate = DefalutZero, amountSold = DefalutZero };

            }

        }

    }
}
