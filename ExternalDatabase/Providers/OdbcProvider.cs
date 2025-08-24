using ExternalDatabase.DataAcces;
using Global.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Odbc;
using System.IO;
using System.Linq;

namespace ExternalDatabase.Providers
{
    public class OdbcProvider : IConverterData, IDatabaseFromServer
    {

        public OdbcConnection con;
        public string ConnectionString { get; set; }
        public OdbcProvider(string ConnectionString)
        {
            this.ConnectionString = ConnectionString;
            con = new OdbcConnection(ConnectionString);
        }
        public void ConClose()
        {
            if (con.State == ConnectionState.Open) con.Close();
        }

        public void ConOpen()
        {
            if (con.State == ConnectionState.Closed) con.Open();

        }

        public DataTable GetData(string Sql, CommandType commandType, params OdbcParameter[] OdbcParameter)
        {
            try
            {
                using (DataTable dt = new DataTable())
                {


                    ConOpen();
                    using (OdbcCommand cmd = new OdbcCommand(Sql, con))
                    {

                        if (OdbcParameter != null && OdbcParameter.Length > 0)
                        {

                            cmd.CommandType = commandType;
                            cmd.Parameters.AddRange(OdbcParameter);
                        }
                        dt.Load(cmd.ExecuteReader());
                        return dt;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {

                ConClose();
            }
        }

        public List<InvoiceExternal> GetInvoicesByDate(DateTime from, DateTime To)
        {
            if (StaticData.Configuration.DataBaseType == License.Core.Helper.DataBaseType.None)
            {
                return new List<InvoiceExternal>();
            }
            try
            {
                var f = from.Date.ToString("yyyy-MM-dd");
                var t = To.Date.ToString("yyyy-MM-dd");
                var sql = $@"SELECT 
	 INVT04 as InvoiceId
	,INVT05 as Customer
	,INVT06 as CustomerTaxRegistration
	,INVT07 as Date
	,INVT01 
	,INVT02
	,INVT08
	,INVT09 as BranchId
	,INVT10 as ItemName
	,INVT11 as ItemCode
	,INVT12 as Qty
	,INVT13 as SalesPrice
	,INVT14 as ExtraInvoiceDiscount
	,INVT15 as DiscountPercent
	,INVT16 as DiscountAmount
	,INVT17 as ItemsDiscountAfterTax
	,INVT18 as T1
	,INVT19 as T2
	,INVT20 as T3
	,INVT21 as T4
	,INVT22 as T5
	,INVT23 as T6
	,INVT24 as T7
	,INVT25 as T8
	,INVT26 as ItemId
	,INVT27 as PaymentMethod
	,INVT28 as PurchaseOrderReference
	,INVT29 as PurchaseOrderDescription
	,INVT30 as SalesOrderReference
	,INVT31 as SalesOrderDescription
	,INVT32 as ReferenceOldUUID
	,INVT33 as CustomerPhone
	,INVT34 as CustomerCountry
	,INVT35 as CustomerGovernate
	,INVT36 as CustomerRegionCity
	,INVT37 as CustomerStreet
	,INVT38 as CustomerBuildingNumber
FROM TRSLIB.INVTPF 
where  INVT01='{StaticData.Configuration.IssuerId}' and  cast(INVT07 as Date)>='{f}' and cast(INVT07 as Date)<='{t}'
";
                //File.WriteAllText("Sql.txt",sql);
                var dt = GetData(sql, CommandType.Text);
                var lst = ConvertDataTable(dt);
                return lst.ToList();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

        }
        public OdbcParameter OdbcParameter(string ParameterName, OdbcType type, object Value)
        {
            return new OdbcParameter(ParameterName, type) { Value = Value };
        }

    }
}
