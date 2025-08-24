using EReceipt.SDK.Model.Response;
using EReceipt.SDK.Models.Request;
using EReceipt.SDK.Models.Response;
using Newtonsoft.Json;
using RestSharp;
using System;
using System.Net;
using System.Threading.Tasks;
using System.Web.WebSockets;

namespace EReceipt.SDK
{
    public class API
    {
      
       
        static System.Timers.Timer aTimer = null;
        public static string AuthenticatePOS()
        {
            var client = new RestClient($"{StaticData.TokenUrl}");
            client.Timeout = -1;
            var request = new RestRequest(Method.POST);

            request.AddHeader("posserial", StaticData.Configuration.PosSerial);
            request.AddHeader("pososversion", StaticData.Configuration.PosVersion);
            request.AddParameter("application/x-www-form-urlencoded", $"grant_type=client_credentials&client_id={StaticData.Configuration.PosClientId}&client_secret={StaticData.Configuration.PosClientSecret}", ParameterType.RequestBody);
            IRestResponse response = client.Execute(request);
            if (response.StatusCode == HttpStatusCode.OK)
            {
                if (aTimer == null)
                {

                    aTimer = new System.Timers.Timer(60 * 60 * 1000); //every 60 * 60 * 1000 hour
                    aTimer.Elapsed += UpdateTokenEachOneHour;
                    aTimer.Start();
                }

                var s = JsonConvert.DeserializeObject<AccessTokenResposnse>(response.Content);
                StaticData.TokenPos = s.access_token;
                if (StaticData.Configuration.InvoiceLicenseType == License.Core.Helper.InvoiceLicenseType.ERecepit)
                {
                    StaticData.Token = StaticData.TokenPos;
                }
            }
            if (!string.IsNullOrWhiteSpace(StaticData.TokenPos))
            {
                return StaticData.TokenPos;
            }
            else
            {
            //Msg.Alart(AlartType.Error, "لا يمكن ارسال اي ايصال هناك خلال بالاتصال بموقع الضرائب");

            }

            return "";


        }

        private static void UpdateTokenEachOneHour(object sender, System.Timers.ElapsedEventArgs e)
        {
            AuthenticatePOS();

        }



        public async Task<ResponseAfterSandReceipt> SubmitReceipts(object Receipts)
        {
            if (string.IsNullOrWhiteSpace(StaticData.TokenPos)) AuthenticatePOS();
            var url = $"{StaticData.Host}/api/v1/receiptsubmissions";
            var client = new RestClient(url);
            client.Timeout = -1;

            var request = new RestRequest(Method.POST);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Authorization", $"Bearer {StaticData.TokenPos}");
            request.AddJsonBody(Receipts);
            IRestResponse response = await client.ExecuteAsync(request);

            var s = JsonConvert.DeserializeObject<ResponseAfterSandReceipt>(response.Content);
            if (s == null)
            {
                if (string.IsNullOrEmpty(StaticData.TokenPos))
                {
                    s= new ResponseAfterSandReceipt() { Errors="لا يوجد ربط مع مصحلة الضرائب ربما يكون المشكلة في الانترنت "};
                }
            }
            return s;
        }
        public async Task<GetReceiptDetails> GetReceiptDetails(string uuid)
        {
            var client = new RestClient($"{StaticData.Host}/api/v1/receipts/{uuid}/details");
            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            request.AddHeader("Authorization", $"Bearer {StaticData.TokenPos}");
            request.AddHeader("Content-Type", "application/json");
            IRestResponse response = await client.ExecuteAsync(request);

            var s = JsonConvert.DeserializeObject<GetReceiptDetails>(response.Content);
            return s;
        }

        public async Task<GetReceipt> GetReceipt(string uuid)
        {
            var url =$"{StaticData.Host}/api/v1/receipts/{uuid}/raw";
            var client = new RestClient(url);
            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            request.AddHeader("Authorization", $"Bearer {StaticData.TokenPos}");
            request.AddHeader("Content-Type", "application/json");
            IRestResponse response = await client.ExecuteAsync(request);

            //var s = FileJson.ReadJsonToClass<GetReceipt>(response.Content);
            var s = JsonConvert.DeserializeObject<GetReceipt>(response.Content);
            return s;
        }
        public async Task<GetReceiptDetails> GetReceiptDetailsAnonymously(string uuid, string dateTimeIssued)
        {
            var client = new RestClient($"{StaticData.Host}/api/v1/receipts/:{uuid}/share");
            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            request.AddHeader("Authorization", $"Bearer {StaticData.TokenPos}");
            request.AddHeader("Content-Type", "application/json");
            IRestResponse response = await client.ExecuteAsync(request);

            var s = JsonConvert.DeserializeObject<GetReceiptDetails>(response.Content);
            return s;
        }

        public async Task<ResponseSubmission> GetSubmission(string submissionUuid, int pageNo = 1)
        {
            var client = new RestClient($"{StaticData.Host}/api/v1/receiptsubmissions/:{submissionUuid}/details?pageNo={pageNo}&pageSize=100");
            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            request.AddHeader("Authorization", $"Bearer {StaticData.TokenPos}");
            request.AddHeader("Content-Type", "application/json");
            IRestResponse response = await client.ExecuteAsync(request);

            var s = JsonConvert.DeserializeObject<ResponseSubmission>(response.Content);
            return s;
        } 
        public async Task<ResponseSubmission> GetSubmission(ModelGetSubmission model)
        {
            var client = new RestClient($"{StaticData.Host}/api/v1/receiptsubmissions/:{model.SubmissionUuid}/details");
            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            request.AddHeader("Authorization", $"Bearer {StaticData.TokenPos}");
            request.AddHeader("Content-Type", "application/json");
            CheckParameter(nameof(model.ReceiptNumber), model.ReceiptNumber, request);
            CheckParameter(nameof(model.ReceiverName), model.ReceiverName, request);
            CheckParameter(nameof(model.ReceiverId), model.ReceiverId, request);
            CheckParameter(nameof(model.PageNo), model.PageNo, request);
            CheckParameter(nameof(model.PageSize), model.PageSize, request);
            CheckParameter(nameof(model.DocumentTypeCode), model.DocumentTypeCode, request);
            CheckParameter(nameof(model.SortDir), model.SortDir, request);
            CheckParameter(nameof(model.SortBy), model.SortBy, request);

            IRestResponse response = await client.ExecuteAsync(request);

            var s = JsonConvert.DeserializeObject<ResponseSubmission>(response.Content);
            return s;
        }
       
        public async Task<GetRecentReceiptsModel> SearchReceipts(ModelGetSearchReceipt model)
        {
            if (string.IsNullOrWhiteSpace(StaticData.TokenPos)) AuthenticatePOS();
            var s = $"{StaticData.Host}/api/v1/receipts/search";
            var client = new RestClient(s);
            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            CheckParameter(nameof(model.FreeText), model.FreeText, request);
            CheckParameter(nameof(model.Direction), model.Direction, request);
            if (model.DateTimeIssuedFrom.HasValue)
            {
                request.AddQueryParameter("DateTimeIssuedFrom", model.DateTimeIssuedFrom.Value.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ssZ"));
                request.AddQueryParameter("DateTimeIssuedTo", model.DateTimeIssuedTo.Value.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ssZ"));
            }
            CheckParameter(nameof(model.DocumentTypeCode), model.DocumentTypeCode, request);

            CheckParameter(nameof(model.ReceiverName), model.ReceiverName, request);
            CheckParameter(nameof(model.ReceiverRegisterationNumber), model.ReceiverRegisterationNumber, request);
            CheckParameter(nameof(model.Direction), model.Direction, request);
            request.AddQueryParameter("PosSerialNumber", StaticData.Configuration.PosSerial);
            CheckParameter(nameof(model.SortBy), model.SortBy, request);
            CheckParameter(nameof(model.SortDir), model.SortDir, request);

            request.AddQueryParameter("SubmissionChannel", "POS");
            request.AddQueryParameter("PageNo", model.PageNo.ToString());
            request.AddQueryParameter("PageSize", model.PageSize.ToString());
            request.AddHeader("Authorization", $"Bearer {StaticData.TokenPos}");
            request.AddHeader("Content-Type", "application/json");
            IRestResponse response = await client.ExecuteAsync(request);
            if (response.StatusCode == HttpStatusCode.OK)
            {
                return JsonConvert.DeserializeObject<GetRecentReceiptsModel>(response.Content);
            }
            else
            {
                return null;
            }

        }
       
        public async Task<GetRecentReceiptsModel> GetRecentReceipts(ModelGetRecentReceipt model)
        {
            if (string.IsNullOrWhiteSpace(StaticData.TokenPos)) AuthenticatePOS();
            var url = $"{StaticData.Host}/api/v1/receipts/recent";
            var client = new RestClient(url);
            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            request.AddHeader("Authorization", $"Bearer {StaticData.TokenPos}");
            request.AddHeader("Content-Type", "application/json");
            CheckParameter(nameof(model.Uuid),model.Uuid, request);
            CheckParameter(nameof(model.SubmissionUuid),model.SubmissionUuid, request);
            CheckParameter(nameof(model.ReceiptNumber),model.ReceiptNumber ,request);
            CheckParameter(nameof(model.DocumentTypeCode),model.DocumentTypeCode ,request);
            CheckParameter(nameof(model.ReceiverName), model.ReceiverName,request);
            CheckParameter(nameof(model.ReceiverRegisterationNumber), model.ReceiverRegisterationNumber,request);
            CheckParameter(nameof(model.Status),model.Status ,request);
            CheckParameter(nameof(model.Direction),model.Direction ,request);
            CheckParameter(nameof(model.SortBy),model.SortBy, request);
            CheckParameter(nameof(model.SortDir),model.SortDir, request);
            
            request.AddQueryParameter("PosSerialNumber", StaticData.Configuration.PosSerial);
            request.AddQueryParameter("SubmissionChannel", "POS");
            request.AddQueryParameter("PageNo", model.PageNo.ToString());
            request.AddQueryParameter("PageSize", model.PageSize.ToString());



            var response = await client.ExecuteAsync(request);
            if (response.StatusCode == HttpStatusCode.OK)
            {
                return JsonConvert.DeserializeObject<GetRecentReceiptsModel>(response.Content);
            }
            else
            {
                return null;
            }
        }

        private static void CheckParameter(string ParameterName, object value, RestRequest request)
        {
            if(value == null)
            {
                value = "";
            }
            if (!string.IsNullOrWhiteSpace(value.ToString()))
                request.AddQueryParameter(ParameterName, value.ToString());
        }

        public async Task<GetRecentReceiptsModel> GetLastUUId()
        {
            string url = $"{StaticData.Host}/api/v1/receipts/recent?Status=Valid&PageNo=1&PageSize=1";
            var client = new RestClient(url);
            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            request.AddHeader("Authorization", $"Bearer {StaticData.TokenPos}");
            request.AddHeader("Content-Type", "application/json");
            var response = await client.ExecuteAsync(request);
            if (response.StatusCode == HttpStatusCode.OK)
            {
                return JsonConvert.DeserializeObject<GetRecentReceiptsModel>(response.Content);
            }
            else
            {
                return null;
            }
        }
        public string QrCode(string uuid, string ReceiptDateAndTime)
        {
            return $"{StaticData.Host}/receipts/search/{uuid}/share/{ReceiptDateAndTime}".Replace("api.", "");
        } 
        public string Print(string uuid, string ReceiptDateAndTime)
        {
            return $"{StaticData.Host}/receipts/details/print/{uuid}/share/{ReceiptDateAndTime}".Replace("api.", "");
        }

        public async Task<IRestResponse> RequestReceiptPackage(RequestReceiptPackageModel packageModel)
        {
            string url = $"{StaticData.Host}/api/v1/receiptPackages/requests";
            var client = new RestClient(url);
            client.Timeout = -1;
            var request = new RestRequest(Method.POST);
            request.AddHeader("Authorization", $"Bearer {StaticData.TokenPos}");
            request.AddHeader("Content-Type", "application/json");
            request.AddJsonBody(packageModel);
            return await client.ExecuteAsync(request);
           
        }

        public async Task<IRestResponse> GetPackageRequests(string pageNo)
        {
            if (pageNo == "0")
            {
                pageNo = "1";
            }
            string url = $"{StaticData.Host}/api/v1/receiptPackages/requests?pageSize=100&pageNo={pageNo}";
            var client = new RestClient(url);
            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            request.AddHeader("Authorization", $"Bearer {StaticData.TokenPos}");
            request.AddHeader("Content-Type", "application/json");
            return await client.ExecuteAsync(request);
        }

        public async Task<IRestResponse> GetReceiptPackage(string requestId)
        {
           
            string url = $"{StaticData.Host}/api/v1/receiptPackages/{requestId}";
            var client = new RestClient(url);
            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            request.AddHeader("Authorization", $"Bearer {StaticData.TokenPos}");
            request.AddHeader("Content-Type", "application/json");
            return await client.ExecuteAsync(request);
        }
    }
}
