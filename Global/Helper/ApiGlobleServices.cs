using Global.Models;
using System.Collections.Generic;
using System.Linq;

namespace Global.Helper
{
    public class ApiGlobleServices
    {

        public static List<TaxableItem> CreateTaxableItem(decimal netTotal, InvoiceExternal invoiceExternal)
        {
            var lsttaxableItems = new List<TaxableItem>();
            if (invoiceExternal.TaxsLine == null || invoiceExternal.TaxsLine.Count == 0)
            {
                return lsttaxableItems;
            }
            foreach (var tax in invoiceExternal.TaxsLine.OrderByDescending(x => x.TaxType.Split('T')[1].ToInt()))
            {
                if (tax.TaxType == "T2")
                {
                    //var tempsum =  netTotal;
                    var TableAmount = ((netTotal * tax.Value) / 100).Round();

                    lsttaxableItems.Add(new TaxableItem { amount = TableAmount, rate = tax.Value, taxType = tax.TaxType, subType = tax.TaxSubType });
                }
                if (tax.TaxType == "T3")
                {
                    //var temp = netTotal * tax.Value / 100;
                    lsttaxableItems.Add(new TaxableItem { amount = tax.Value.Round(), rate = 0, taxType = tax.TaxType, subType = tax.TaxSubType });
                }
                if (tax.TaxType == "T4")
                {
                    var temp = netTotal * tax.Value / 100;
                    lsttaxableItems.Add(new TaxableItem { amount = temp.Round(), rate = tax.Value, taxType = tax.TaxType, subType = tax.TaxSubType });
                }
                if (tax.TaxType == "T5")
                {
                    var temp = netTotal * tax.Value / 100;
                    lsttaxableItems.Add(new TaxableItem { amount = temp.Round(), rate = tax.Value, taxType = tax.TaxType, subType = tax.TaxSubType });
                }
                if (tax.TaxType == "T6")
                {
                    lsttaxableItems.Add(new TaxableItem { amount = tax.Value.Round(), rate = tax.Value, taxType = tax.TaxType, subType = tax.TaxSubType });
                }
                if (tax.TaxType == "T7" && tax.TaxSubType == "Ent01")
                {
                    var temp = netTotal * tax.Value / 100;
                    lsttaxableItems.Add(new TaxableItem { amount = temp.Round(), rate = tax.Value, taxType = tax.TaxType, subType = tax.TaxSubType });
                }
                if (tax.TaxType == "T7" && tax.TaxSubType == "Ent02")
                {
                    //var temp = netTotal * tax.Value / 100;
                    lsttaxableItems.Add(new TaxableItem { amount = tax.Value.Round(), rate = 0, taxType = tax.TaxType, subType = tax.TaxSubType });
                }
                if (tax.TaxType == "T8" && tax.TaxSubType == "RD01")
                {
                    var temp = netTotal * tax.Value / 100;
                    lsttaxableItems.Add(new TaxableItem { amount = temp.Round(), rate = tax.Value, taxType = tax.TaxType, subType = tax.TaxSubType });
                }
                if (tax.TaxType == "T8" && tax.TaxSubType == "RD02")
                {
                    //var temp = netTotal * tax.Value / 100;
                    lsttaxableItems.Add(new TaxableItem { amount = tax.Value.Round(), rate = 0, taxType = tax.TaxType, subType = tax.TaxSubType });
                }
                if (tax.TaxType == "T9" && tax.TaxSubType == "SC01")
                {
                    var temp = netTotal * tax.Value / 100;
                    lsttaxableItems.Add(new TaxableItem { amount = temp.Round(), rate = tax.Value, taxType = tax.TaxType, subType = tax.TaxSubType });
                }
                if (tax.TaxType == "T9" && tax.TaxSubType == "SC02")
                {
                    //var temp = netTotal * tax.Value / 100;
                    lsttaxableItems.Add(new TaxableItem { amount = tax.Value.Round(), rate = 0, taxType = tax.TaxType, subType = tax.TaxSubType });
                }
                if (tax.TaxType == "T10" && tax.TaxSubType == "Mn01")
                {
                    var temp = netTotal * tax.Value / 100;
                    lsttaxableItems.Add(new TaxableItem { amount = temp.Round(), rate = tax.Value, taxType = tax.TaxType, subType = tax.TaxSubType });
                }
                if (tax.TaxType == "T10" && tax.TaxSubType == "Mn02")
                {
                    //var temp = netTotal * tax.Value / 100;
                    lsttaxableItems.Add(new TaxableItem { amount = tax.Value.Round(), rate = 0, taxType = tax.TaxType, subType = tax.TaxSubType });
                }
                if (tax.TaxType == "T11" && tax.TaxSubType == "MI01")
                {
                    var temp = netTotal * tax.Value / 100;
                    lsttaxableItems.Add(new TaxableItem { amount = temp.Round(), rate = tax.Value, taxType = tax.TaxType, subType = tax.TaxSubType });
                }
                if (tax.TaxType == "T11" && tax.TaxSubType == "MI02")
                {
                    //var temp = netTotal * tax.Value / 100;
                    lsttaxableItems.Add(new TaxableItem { amount = tax.Value.Round(), rate = 0, taxType = tax.TaxType, subType = tax.TaxSubType });
                }
                if (tax.TaxType == "T12" && tax.TaxSubType == "OF01")
                {
                    var temp = netTotal * tax.Value / 100;
                    lsttaxableItems.Add(new TaxableItem { amount = temp.Round(), rate = tax.Value, taxType = tax.TaxType, subType = tax.TaxSubType });
                }
                if (tax.TaxType == "T12" && tax.TaxSubType == "OF02")
                {
                    //var temp = netTotal * tax.Value / 100;
                    lsttaxableItems.Add(new TaxableItem { amount = tax.Value.Round(), rate = 0, taxType = tax.TaxType, subType = tax.TaxSubType });
                }

                if (tax.TaxType == "T13")
                {
                    var temp = netTotal * tax.Value / 100;
                    lsttaxableItems.Add(new TaxableItem { amount = temp.Round(), rate = tax.Value, taxType = tax.TaxType, subType = tax.TaxSubType });
                }
                if (tax.TaxType == "T14")
                {
                    //var temp = netTotal * tax.Value / 100;
                    lsttaxableItems.Add(new TaxableItem { amount = tax.Value.Round(), rate = 0, taxType = tax.TaxType, subType = tax.TaxSubType });
                }
                if (tax.TaxType == "T15" && tax.TaxSubType == "Ent03")
                {
                    var temp = netTotal * tax.Value / 100;
                    lsttaxableItems.Add(new TaxableItem { amount = temp.Round(), rate = tax.Value, taxType = tax.TaxType, subType = tax.TaxSubType });
                }
                if (tax.TaxType == "T15" && tax.TaxSubType == "Ent04")
                {
                    //var temp = netTotal * tax.Value / 100;
                    lsttaxableItems.Add(new TaxableItem { amount = tax.Value.Round(), rate = 0, taxType = tax.TaxType, subType = tax.TaxSubType });
                }
                if (tax.TaxType == "T16" && tax.TaxSubType == "RD03")
                {
                    var temp = netTotal * tax.Value / 100;
                    lsttaxableItems.Add(new TaxableItem { amount = temp.Round(), rate = tax.Value, taxType = tax.TaxType, subType = tax.TaxSubType });
                }
                if (tax.TaxType == "T16" && tax.TaxSubType == "RD04")
                {
                    //var temp = netTotal * tax.Value / 100;
                    lsttaxableItems.Add(new TaxableItem { amount = tax.Value.Round(), rate = 0, taxType = tax.TaxType, subType = tax.TaxSubType });
                }

                if (tax.TaxType == "T17" && tax.TaxSubType == "SC03")
                {
                    var temp = netTotal * tax.Value / 100;
                    lsttaxableItems.Add(new TaxableItem { amount = temp.Round(), rate = tax.Value, taxType = tax.TaxType, subType = tax.TaxSubType });
                }
                if (tax.TaxType == "T17" && tax.TaxSubType == "SC04")
                {
                    //var temp = netTotal * tax.Value / 100;
                    lsttaxableItems.Add(new TaxableItem { amount = tax.Value.Round(), rate = 0, taxType = tax.TaxType, subType = tax.TaxSubType });
                }
                if (tax.TaxType == "T18" && tax.TaxSubType == "Mn03")
                {
                    var temp = netTotal * tax.Value / 100;
                    lsttaxableItems.Add(new TaxableItem { amount = temp.Round(), rate = tax.Value, taxType = tax.TaxType, subType = tax.TaxSubType });
                }
                if (tax.TaxType == "T18" && tax.TaxSubType == "Mn04")
                {
                    //var temp = netTotal * tax.Value / 100;
                    lsttaxableItems.Add(new TaxableItem { amount = tax.Value.Round(), rate = 0, taxType = tax.TaxType, subType = tax.TaxSubType });
                }
                if (tax.TaxType == "T19" && tax.TaxSubType == "MI03")
                {

                    var temp = (netTotal) * tax.Value / 100;
                    lsttaxableItems.Add(new TaxableItem { amount = temp.Round(), rate = tax.Value, taxType = tax.TaxType, subType = tax.TaxSubType });
                }
                if (tax.TaxType == "T19" && tax.TaxSubType == "MI04")
                {
                    //var temp = netTotal * tax.Value / 100;
                    lsttaxableItems.Add(new TaxableItem { amount = tax.Value.Round(), rate = 0, taxType = tax.TaxType, subType = tax.TaxSubType });
                }
                if (tax.TaxType == "T20" && tax.TaxSubType == "OF03")
                {
                    var temp = netTotal * tax.Value / 100;
                    lsttaxableItems.Add(new TaxableItem { amount = temp.Round(), rate = tax.Value, taxType = tax.TaxType, subType = tax.TaxSubType });
                }
                if (tax.TaxType == "T20" && tax.TaxSubType == "OF04")
                {
                    //var temp = netTotal * tax.Value / 100;
                    lsttaxableItems.Add(new TaxableItem { amount = tax.Value.Round(), rate = 0, taxType = tax.TaxType, subType = tax.TaxSubType });
                }

                if (tax.TaxType == "T1")
                {
                    if (tax.Value == 0)
                    {
                        lsttaxableItems.Add(new TaxableItem { amount = tax.Value, rate = tax.Value, taxType = tax.TaxType, subType = tax.TaxSubType });
                    }
                    else
                    {
                        decimal TaxBeforeVAT = lsttaxableItems.Where(c => c.taxType != "T4").ToList().Where(c => c.taxType.Split('T')[1].ToInt() <= 12).ToList().Sum(c => c.amount);
                        decimal T1 = ((netTotal + TaxBeforeVAT) * (tax.Value / 100)).Round() ;
                        lsttaxableItems.Add(new TaxableItem { amount = T1, rate = tax.Value, taxType = tax.TaxType, subType = tax.TaxSubType });
                    }

                }
            }
            

              return  lsttaxableItems;

        }

      public  class TaxableItem
        {
            public string taxType { get; set; } = "T1";
            public decimal amount { get; set; } = 0;
            public string subType { get; set; } = "No Sub";
            public decimal rate { get; set; } = 0;
        }
    }
}
