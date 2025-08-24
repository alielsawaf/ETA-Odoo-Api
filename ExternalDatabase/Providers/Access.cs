using ExternalDatabase.DataAcces;
using Global.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Linq;

namespace ExternalDatabase.Providers
{
    public class Access : IConverterData, IDatabaseFromServer
    {

        //string constring = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=D:\CustomerBackup\7-9-2021_be.mdb ;Persist Security Info=False;";
        public OleDbConnection con;
        public string ConnectionString { get; set; }

        public Access(string ConnectionString)
        {
            this.ConnectionString = ConnectionString;
            con = new OleDbConnection(ConnectionString);
        }
        public void ConClose()
        {
            if (con.State == ConnectionState.Open) con.Close();
        }
        public void ConOpen()
        {
        Sh:
            try
            {

                if (con.State == ConnectionState.Closed) con.Open();
            }
            catch (Exception)
            {
                if (ConnectionString.Contains("Provider=Microsoft.Jet.OLEDB.4.0"))
                {
                    ConnectionString = ConnectionString.Replace("Provider=Microsoft.Jet.OLEDB.4.0", "Provider=Microsoft.ACE.OLEDB.12.0");
                    con.ConnectionString = ConnectionString;
                    goto Sh;
                }
            }
        }

        public List<InvoiceExternal> GetInvoicesByDate(DateTime from, DateTime To)
        {
            var dt = GetData(@"InvoiceTax", CommandType.StoredProcedure, SqlParameter("@DateFrom", OleDbType.Date, from.Date), SqlParameter("@DateTo", OleDbType.Date, To));
            var lst = ConvertDataTable(dt);
            return lst.ToList();
        }
        public DataTable GetData(string sql, CommandType commandType, params OleDbParameter[] sqlParameter)
        {
            try
            {
                using (DataTable dt = new DataTable())
                {

                    con.ConnectionString = ConnectionString;

                    ConOpen();
                    using (var cmd = new OleDbCommand(sql, con))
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

        public OleDbParameter SqlParameter(string ParameterName, OleDbType type, object Value)
        {
            return new OleDbParameter(ParameterName, type) { Value = Value };
        }


    }
}
