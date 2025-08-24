using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Global.Helper
{
    public partial class EunmsServices
    {
            public static IEnumerable<string> GetNameFromEnums<T>(bool ShowDispaly)
        {

            foreach (var item in (T[])Enum.GetValues(typeof(T)))
            {
                var s = item as Enum;
                if (ShowDispaly)
                {
                    yield return s.ToString();
                }
                else
                {
                    yield return s.ToEnumDisplay();

                }

            }
        }

        public static IEnumerable<string> GetInvoiceTypeForInvoice<T>(bool ShowDispaly)
        {

            foreach (var item in (T[])Enum.GetValues(typeof(T)))
            {
                var s = item as Enum;
                if (ShowDispaly)
                {
                    if (s.ToEnumDisplay() == "I" || s.ToEnumDisplay() == "C" || s.ToEnumDisplay() == "D")
                        yield return s.ToString();
                }
                else
                {
                    if (s.ToEnumDisplay() == "I" || s.ToEnumDisplay() == "C" || s.ToEnumDisplay() == "D")
                        yield return s.ToEnumDescription();

                }

            }
        }

        public static IEnumerable<string> GetInvoiceTypeForReceipt<T>(bool ShowDispaly)
        {

            foreach (var item in (T[])Enum.GetValues(typeof(T)))
            {
                var s = item as Enum;
                if (ShowDispaly)
                {
                    if (s.ToEnumDisplay() == "S" || s.ToEnumDisplay() == "S")
                        yield return s.ToString();
                }
                else
                {
                    if (s.ToEnumDisplay() == "S" || s.ToEnumDisplay() == "S")
                        yield return s.ToEnumDescription();

                }

            }
        }
    }
}
