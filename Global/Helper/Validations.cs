using Global.Models;
using InternalDatabase.Models;
using System;
using System.Linq;
using System.Text.RegularExpressions;

namespace Global.Helper
{
    public class Validations
    {
        public static string CheckCurrency(string currency)
        {
            if (string.IsNullOrEmpty(currency)) return "EGP";

            var Currancy = Session.Currencies.FirstOrDefault(x => x.Code == currency || x.Desc_ar == currency || x.Desc_en == currency);
            if (Currancy != null)
            {
                return Currancy.Code;
            }
            else
            {
                return "EGP";
            }
        }
        public static string CheckCountry(string Country)
        {
            var Currancy = Session.Countries.FirstOrDefault(x => x.Code == Country || x.Desc_ar == Country || x.Desc_en == Country);
            if (Currancy != null)
            {
                return Currancy.Code;
            }
            else
            {
                return "EG";
            }
        }
        public static string CheckTaxType(string TaxType)
        {
            var Currancy = Session.TaxTypes.FirstOrDefault(x => x.Code == TaxType || x.Desc_ar == TaxType || x.Desc_en == TaxType);
            if (Currancy != null)
            {
                return Currancy.Code;
            }
            else
            {
                return "T1";
            }
        }
        public static string CheckTaxSubType(string TaxType, string SubType)
        {
            var Currancy = Session.TaxSubtypes.FirstOrDefault(x => x.TaxtypeReference == TaxType && x.Code == SubType);
            if (Currancy != null)
            {
                return Currancy.Code;
            }
            else
            {
                return Session.TaxSubtypes.FirstOrDefault(x => x.TaxtypeReference == TaxType).Code;
            }
        }
        public static string CheckUnitType(string UnitType)
        {
            var Currancy = Session.UnitTypes.FirstOrDefault(x => x.Code == UnitType || x.Desc_en == UnitType);
            if (Currancy != null)
            {
                return Currancy.Code;
            }
            else
            {
                return "EA";
            }
        }

      
        public static CustomerType GetCustomerType(string id)
        {
            CustomerType customerType = CustomerType.Person;
            if (string.IsNullOrWhiteSpace(id))
            {
                return CustomerType.Person;
            }
            if (long.TryParse(id, out long n))
            {

                var d = n.ToString();
                if (d.Length == 9)
                {

                    return CustomerType.Business;
                }
                else if (d.Length == 14)
                {
                    return CustomerType.Person;
                }
                else if (id.Length == 12)
                {

                    return CustomerType.Foreigner;

                }
            }
            return customerType;
        }
        public static bool CheckCustomerLimet(decimal Total, string CustomerTaxRegistration, decimal exchangeRate, string InvoiceId)
        {
            if (Total >= Session.SendSetting.MaximumCustomerPerson)
            {
                if (string.IsNullOrWhiteSpace(CustomerTaxRegistration))
                {
                    System.Windows.Forms.MessageBox.Show($@"رقم الفاتورة : {InvoiceId}{Environment.NewLine}
                            لم يتم ارسالها لانها اكبر من 50 الف ولا يوجد رقم ضريبي او رقم بطاقة للعميل");
                    return false;
                }
                else if (CustomerTaxRegistration.Length > 14)
                {
                    return false;
                }
                else if (CustomerTaxRegistration.Length < 9)
                {
                    return false;
                }
                else
                {
                    return true;
                }
            }
            else
            {
                return true;
            }
        }
        public static bool HasArabicCharacters(string text)
        {
            if (string.IsNullOrEmpty(text))
                text = "";

            return Regex.IsMatch(text, @"\p{IsArabic}");
        }
    }
}
