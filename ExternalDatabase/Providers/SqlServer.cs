using ExternalDatabase.DataAcces;
using Global.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;

namespace ExternalDatabase.Providers
{
    public class SqlServer : IConverterData, IDatabaseFromServer
    {

        public SqlConnection con;
        public string ConnectionString { get; set; }
        public SqlServer(string ConnectionString)
        {
            this.ConnectionString = ConnectionString;
            con = new SqlConnection(ConnectionString);
        }
        public void ConClose()
        {
            if (con.State == ConnectionState.Open) con.Close();
        }

        public void ConOpen()
        {
            if (con.State == ConnectionState.Closed) con.Open();

        }

        public DataTable GetData(string sql, CommandType commandType, params SqlParameter[] sqlParameter)
        {
            try
            {
                using (DataTable dt = new DataTable())
                {


                    ConOpen();
                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {

                        if (sqlParameter != null && sqlParameter.Length > 0)
                        {

                            cmd.CommandType = commandType;
                            cmd.Parameters.AddRange(sqlParameter);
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
               

                var dt = GetData("InvoiceTax", CommandType.StoredProcedure, SqlParameter("@DateFrom", SqlDbType.Date, from), SqlParameter("@DateTo", SqlDbType.Date, To));
                var lst = ConvertDataTable(dt);
                return lst.ToList();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

        }
        public SqlParameter SqlParameter(string ParameterName, SqlDbType type, object Value)
        {
            return new SqlParameter(ParameterName, type) { Value = Value };
        }

    }
}
