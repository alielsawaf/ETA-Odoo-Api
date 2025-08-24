using ExternalDatabase.Providers;
using Global.Helper;
using Global.Models;
using License.Core.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
namespace ExternalDatabase.DataAcces
{
    public class DataAccess
    {
        IDatabaseFromServer databaseFromServer;
        IDatabaseFomFile databaseFomFile;
        public DataAccess(DataBaseType dataBaseType, string ConnectionString)
        {
            switch (dataBaseType)
            {
                case DataBaseType.SqlServer:
                    databaseFromServer = new SqlServer(ConnectionString);
                    break;
                case DataBaseType.Acess:
                    databaseFromServer = new Access(ConnectionString);
                    break;
                case DataBaseType.MySql:
                    databaseFromServer = new ExternalDatabase.Providers.MySql(ConnectionString);
                    break;
                case DataBaseType.Oracle:
                    break;
                case DataBaseType.Excel:
                    databaseFomFile = new ExcelDB();
                    break;
                case DataBaseType.FromAPI:
                    databaseFromServer = new FromAPI(ConnectionString);
                    break;
                case DataBaseType.Odbc:
                    databaseFromServer = new OdbcProvider(ConnectionString);
                    break;

                default:
                    break;
            }
            DataBaseType = dataBaseType;
        }

        public DataBaseType DataBaseType { get; }

        public async Task<List<InvoiceExternal>> GetListOfInvoiceByDate(DateTime DateFrom, DateTime DateTo)
        {
            //#warning كود للتجربة
            // return GetInvoicesTest();
            try
            {
                var lst = await OrderGlobleServices.GetOrdersByDate(DateFrom, DateTo);

                if (DataBaseType == DataBaseType.None) return new List<InvoiceExternal>();
                var ListNotSended = databaseFromServer.GetInvoicesByDate(DateFrom, DateTo)
                    .Where(x => lst != null ? !lst.Any(d => d.InvoiceId == x.InvoiceId) : true).ToList();

                return ListNotSended;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
                //return new List<InvoiceExternal>();
            }

        }

        public List<InvoiceExternal> GetInvoicesFormExcel(string FilePath)
        {
            try
            {
                if (databaseFomFile == null)
                {
                    databaseFomFile = new ExcelDB();
                }
                var lst = databaseFomFile.GetInvoicesFormFile(FilePath);

                return lst?.ToList();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
                //return new List<InvoiceExternal>();
            }
        }
        public List<InvoiceExternal> GetInvoicesFormFile(string FilePath)
        {
            try
            {
                if (databaseFomFile == null)
                {
                    throw new Exception("برجاء اختار نوع الملف من الترخيص");
                }
                var lst = databaseFomFile.GetInvoicesFormFile(FilePath);

                return lst?.ToList();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
                //return new List<InvoiceExternal>();
            }
        }
        public static List<InvoiceExternal> GetInvoicesTest() => new List<InvoiceExternal>
        {
            new InvoiceExternal{InvoiceId =$"{Guid.NewGuid()}", Currency="EGP", Customer="احمد", CustomerTaxRegistration="", Date=DateTime.Now.AddMinutes(-2), ItemCode="Product 1", ItemName="EG-100000053-10015", T1=14, Qty=1.365M,SalesPrice=25.65482M },
            //new InvoiceExternal{InvoiceId ="510111", Currency="EGP", Customer="طارق", CustomerTaxRegistration="", Date=DateTime.Now, ItemCode="Product 2", ItemName="6224011207096", T1=14, Qty=5,SalesPrice=20 },
            //new InvoiceExternal{InvoiceId ="510112", Currency="EGP", Customer="الشناوي", CustomerTaxRegistration="", Date=DateTime.Now, ItemCode="Product 1", ItemName="6224011207096", T1=14, Qty=8.5M,SalesPrice=20 },
            //new InvoiceExternal{InvoiceId ="510113", Currency="EGP", Customer="مصلحة التموين", CustomerTaxRegistration="", Date=DateTime.Now, ItemCode="Product 1", ItemName="6224011207096", T1=14, Qty=3,SalesPrice=20 },
            //new InvoiceExternal{InvoiceId ="510113", Currency="EGP", Customer="الهيئة العامة", CustomerTaxRegistration="", Date=DateTime.Now, ItemCode="Product 2", ItemName="6224011207096", T1=14, Qty=2,SalesPrice=20 },
            //new InvoiceExternal{InvoiceId ="510113", Currency="EGP", Customer="صني ستي", CustomerTaxRegistration="", Date=DateTime.Now, ItemCode="Product 3", ItemName="6224011207096", T1=14, Qty=7.89M,SalesPrice=20 },
            //new InvoiceExternal{InvoiceId ="510113", Currency="EGP", Customer="كريم مهاب", CustomerTaxRegistration="", Date=DateTime.Now, ItemCode="Product 4", ItemName="6224011207096", T1=14, Qty=4,SalesPrice=20 },
            //new InvoiceExternal{InvoiceId ="510114", Currency="EGP", Customer="احمد سيد", CustomerTaxRegistration="", Date=DateTime.Now, ItemCode="Product 1", ItemName="6224011207096", T1=14, Qty=3,SalesPrice=20 },
            //new InvoiceExternal{InvoiceId ="510114", Currency="EGP", Customer="سعد سمير", CustomerTaxRegistration="", Date=DateTime.Now, ItemCode="Product 2", ItemName="6224011207096", T1=14, Qty=1,SalesPrice=20 },
        };
    }
}
