using ExternalDatabase.DataAcces;
using Global.Models;
using RestSharp;
using System;
using System.Collections.Generic;

namespace ExternalDatabase.Providers
{
    public class FromAPI : IConverterData, IDatabaseFromServer
    {
        public string ConnectionString { get; set; }

        public FromAPI( string url)
        {
            ConnectionString = url;
        }
        public List<InvoiceExternal> GetInvoicesByDate(DateTime from, DateTime To)
        {
            
            var client = new RestClient(ConnectionString);
            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            CheckParameter("DateFrom", from.Date, request);
            CheckParameter("DateTo", To, request);
            var response = client.Execute(request);
            return FileJson.ReadJsonToList<InvoiceExternal>(response.Content);
        }

        private static void CheckParameter(string ParameterName, object value, RestRequest request)
        {
            if (value == null)
            {
                value = "";
            }
            if (!string.IsNullOrWhiteSpace(value.ToString()))
                request.AddQueryParameter(ParameterName, value.ToString());
        }

        public void ConOpen()
        {
            throw new NotImplementedException();
        }

        public void ConClose()
        {
            throw new NotImplementedException();
        }
    }
}
