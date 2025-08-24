using EInvoice.SDK.Model.Request;
using EInvoice.SDK.Model.Response;
using EInvoice.SDK.Models.Request;
using EInvoice.SDK.Models.Response;
using Global.Helper;
using Newtonsoft.Json;
using RestSharp;
using System;
using System.IO;
using System.Net;
using System.Threading.Tasks;

namespace EInvoice.SDK
{
    public class API
    {
        static System.Timers.Timer aTimer = null;
        public static void GetToken()
        {

            var client = new RestClient($"{StaticData.TokenUrl}");
            client.Timeout = -1;
            var request = new RestRequest(Method.POST);
            System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12 | System.Net.SecurityProtocolType.Tls11 | System.Net.SecurityProtocolType.Tls11;
            request.AddHeader("content-type", "application/x-www-form-urlencoded");

            request.AddParameter("application/x-www-form-urlencoded", $"grant_type=client_credentials&client_id={StaticData.Configuration.ClientId}&client_secret={StaticData.Configuration.ClientSecret}&scope=InvoicingAPI", ParameterType.RequestBody);


            IRestResponse response1 = client.Execute(request);

            if (response1.StatusCode == System.Net.HttpStatusCode.OK)
            {
                if (aTimer == null)
                {
                    aTimer = new System.Timers.Timer(60 * 60 * 1000); //every 60 * 60 * 1000 hour
                    aTimer.Elapsed += UpdateTokenEachOneHour;
                    //aTimer.AutoReset = false;
                    aTimer.Start();
                }
                var s = JsonConvert.DeserializeObject<AccessTokenResposnse>(response1.Content);
                StaticData.Token = s.access_token;
            }



        }

        private static void UpdateTokenEachOneHour(object sender, System.Timers.ElapsedEventArgs e)
        {
            GetToken();

        }

        public async Task<SearchPublishedCodes> SearchPublishedCodes(string CodeName, string GPCItemCode, string CodeDescription, string PageNumber = "1", string ItemType = "GS1")
        {
            if (PageNumber == "0")
            {
                PageNumber = "1";
            }
            var client = new RestClient($"{StaticData.Host}/api/v1.0/codetypes/{ItemType}/codes?ParentCodeLookupValue={GPCItemCode}&CodeDescription={CodeName}&OnlyActive=true&Ps=100&Pn={PageNumber}&OrdDir=Descending");
            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            if (Validations.HasArabicCharacters(CodeName))
            {

                request.AddHeader("Accept-Language", "ar");
            }
            else
            {

                request.AddHeader("Accept-Language", "en");
            }
            request.AddHeader("Authorization", $"Bearer {StaticData.Token}");
            var response = await client.ExecuteAsync(request);
            if (response.StatusCode == HttpStatusCode.OK)
            {
                return FileJson.ReadJsonToClass<SearchPublishedCodes>(response.Content);
            }
            else
            {
                return null;
            }

        }
        public async Task<SearchPublishedCodes> SearchMyEGSCodeUsageRequests(ReqSearchMyEGSCodeUsageRequests model)
        {
            if (model.Pn == "0")
            {
                model.Pn = "1";
            }
            var client = new RestClient($"{StaticData.Host}/api/v1.0/codetypes/requests/my");
            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            request.AddHeader("Accept-Language", "ar");
            CheckParameter(nameof(model.Pn), model.Pn, request);
            request.AddQueryParameter("Ps", "100");
            CheckParameter(nameof(model.ItemCode), model.ItemCode, request);
            CheckParameter(nameof(model.CodeName), model.CodeName, request);
            CheckParameter(nameof(model.OrderDirections), model.OrderDirections, request);
            CheckParameter(nameof(model.Active), model.Active, request);
            CheckParameter(nameof(model.Status), model.Status, request);
            request.AddHeader("Authorization", $"Bearer {StaticData.Token}");
            var response = await client.ExecuteAsync(request);
            if (response.StatusCode == HttpStatusCode.OK)
            {
                return FileJson.ReadJsonToClass<SearchPublishedCodes>(response.Content);
            }
            else
            {
                return null;
            }

        }

        public async Task<SearchPublishedCodes> SearchPublishedCodes(string PageNumber, string ItemType = "GS1")
        {
            if (string.IsNullOrWhiteSpace(StaticData.Token))
            {
                StaticData.Token = StaticData.TokenPos;
            }
            var client = new RestClient($"{StaticData.Host}/api/v1.0/codetypes/{ItemType}/codes");
            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            request.AddQueryParameter("TaxpayerRIN", StaticData.Configuration.IssuerId);
            request.AddQueryParameter("OnlyActive", "true");
            request.AddQueryParameter("Ps", "100");
            request.AddQueryParameter("Pn", PageNumber);
            //request.AddQueryParameter("OrdDir", "Descending");
            request.AddHeader("Accept-Language", Language.Arabic.ToEnumDisplay());
            request.AddHeader("Authorization", $"Bearer {StaticData.Token}");
            var response = await client.ExecuteAsync(request);
            if (response.StatusCode == HttpStatusCode.OK)
            {
                return FileJson.ReadJsonToClass<SearchPublishedCodes>(response.Content);
            }
            else
            {
                return null;
            }

        }

        public async Task<GetCodeDetailsByItemCode> GetCodeDetailsByItemCode(string ItemType, string itemCode)
        {
            if (string.IsNullOrWhiteSpace(StaticData.Token))
            {
                StaticData.Token = StaticData.TokenPos;
            }
            var client = new RestClient($"{StaticData.Host}/api/v1.0/codetypes/{ItemType}/codes/{itemCode}");
            client.Timeout = -1;
            var request = new RestRequest(Method.GET);

            request.AddHeader("Accept-Language", Language.Arabic.ToEnumDisplay());
            request.AddHeader("Authorization", $"Bearer {StaticData.Token}");
            var response = await client.ExecuteAsync(request);
            if (response.StatusCode == HttpStatusCode.OK)
            {
                return FileJson.ReadJsonToClass<GetCodeDetailsByItemCode>(response.Content);
            }
            else
            {
                return null;
            }
        }

        public async Task<ResponseAfterSend> SubmitDocuments(object Documents)
        {
            var url = $"{StaticData.Host}/api/v1.0/documentsubmissions";
            var client = new RestClient(url);
            client.Timeout = -1;

            var request = new RestRequest(Method.POST);
            request.AddHeader("Content-Type", "application/json");
            //request.AddHeader("Content-Type", "application/json;charset=UTF-8");
            request.AddHeader("Authorization", $"Bearer {StaticData.Token}");
            request.AddJsonBody(Documents);
            IRestResponse response = await client.ExecuteAsync(request);
            if (response.Content.Contains("Request payload is identical to a previous payload sent in the last 10 Min"))
            {
                ResponseAfterSend d = new ResponseAfterSend();
                d.acceptedDocuments = new System.Collections.Generic.List<ResponseAfterSend.AcceptedDocument>();
                d.rejectedDocuments = new System.Collections.Generic.List<ResponseAfterSend.RejectedDocument>();
                d.Errors = "انت حاولت ارسال هذه الفاتورة اكتر من مرة في نفس الوقت برجاء انتظر عشرة دقائق او (غير رقمها) واراسالها مرة اخري";
                return d;
            }
            if (response.Content.Contains("Document issuance date time is in the future"))
            {
                ResponseAfterSend d = new ResponseAfterSend();
                d.acceptedDocuments = new System.Collections.Generic.List<ResponseAfterSend.AcceptedDocument>();
                d.rejectedDocuments = new System.Collections.Generic.List<ResponseAfterSend.RejectedDocument>();
                d.Errors = "ربما يكون الوقت في المستقبل برجاء تأخير الوقت ثلاثة دقائق وتغير رقم الفاتورة لو اردت عدم تغير رقم الفاتورة انتظر عشرة دقائق وآخر الوقت ثلاثة دقائق واعد المحاولة";
                return d;
            }
            var s = JsonConvert.DeserializeObject<ResponseAfterSend>(response.Content);

            return s;
        }
        public static async Task<byte[]> Pdf(string uuid, Language language = Language.Arabic)
        {
            var client = new RestClient($"{StaticData.Host}/api/v1.0/documents/{uuid}/pdf");
            client.Timeout = -1;

            var request = new RestRequest(Method.GET);
            request.AddHeader("Authorization", $"Bearer {StaticData.Token}");
            request.AddHeader("Accept-Language", language.ToEnumDisplay());
            request.AddHeader("Accept-Type", "application/json");
            request.AddHeader("Accept", "application/json");
            IRestResponse response = await client.ExecuteGetAsync(request);
           
            if (response.RawBytes == null) return null;
            return response.RawBytes;
        }

        public static async Task<byte[]> PdfDetails(string uuid, Language language = Language.Arabic)
        {
            var client = new RestClient($"{StaticData.Host}/api/v1/documents/{uuid}/pdf");
            client.Timeout = -1;

            var request = new RestRequest(Method.GET);
            request.AddHeader("Authorization", $"Bearer {StaticData.Token}");
            request.AddHeader("Accept-Language", language.ToEnumDisplay());
            IRestResponse response = await client.ExecuteAsync(request);
            if (response.RawBytes == null) return null;
            return response.RawBytes;
        }
        public async Task<GetSubmission> GetSubmission(string Submissionid, string pageNo = "1", string PageSize = "100")
        {

            if (string.IsNullOrWhiteSpace(Submissionid)) return null;

            string c = $"{StaticData.Host}/api/v1.0/documentSubmissions/{Submissionid}?PageSize={PageSize}&pageNo={pageNo}";
            var client = new RestClient(c);
            client.Timeout = -1;

            var request = new RestRequest(Method.GET);
            request.AddHeader("Accept-Language", "ar");
            request.AddHeader("Authorization", $"Bearer {StaticData.Token}");
            ServicePointManager.ServerCertificateValidationCallback += (sender, certificate, chain, sslPolicyErrors) => true;

            IRestResponse response = await client.ExecuteAsync(request);
            if (response.StatusCode == HttpStatusCode.OK)
            {
                var d = JsonConvert.DeserializeObject<GetSubmission>(response.Content);
                return d;
            }
            else
            {

                return null;
            }


        }

        public async Task<string> CanceInvoice(string uuid, string Status = "cancelled", string CacelReson = "some reason for cancelled document")
        {
            var url = $"{StaticData.Host}/api/v1.0/documents/state/{uuid}/state";
            var client = new RestClient(url);
            var request = new RestRequest(Method.PUT);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Authorization", $"Bearer {StaticData.Token}");
            //var body = @"{" + "\n" +
            //@"	""status"":" + "\"" + Status + "\"" + "," + "\n" +
            //@"	""reason"":" + "\"" + CacelReson + "\"" + "\n" +
            //@"}";
            //request.AddParameter("application/json", body, ParameterType.RequestBody);

            var bodyjson = new { status = Status, reason = CacelReson };
            request.AddJsonBody(bodyjson);
            IRestResponse response = await client.ExecuteAsync(request);

            if (response.StatusCode == HttpStatusCode.OK)
            {
                return response.Content;
            }
            else
            {
                return response.Content;
            }

        }
        public async Task<bool> DeclineCancel(string UUID)
        {
            var url = $"{StaticData.Host}/api/v1.0/documents/state/{UUID}/decline/cancelation";

            var client = new RestClient(url);
            client.Timeout = -1;
            var request = new RestRequest(Method.PUT);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Authorization", $"Bearer {StaticData.Token}");
            var body = @"";
            request.AddParameter("application/json", body, ParameterType.RequestBody);
            IRestResponse response = await client.ExecuteAsync(request);
            if (response.StatusCode == HttpStatusCode.OK)
            {
                return true;
            }
            else
            {
                var d = JsonConvert.DeserializeObject<DeclineCancel>(response.Content);
                System.Windows.Forms.MessageBox.Show(d.error.ToString());

                return false;

            }
        }
        public async Task<bool> DeclineRejection(string UUID)
        {
            var url = $"{StaticData.Host}/api/v1.0/documents/state/{UUID}/decline/rejection";

            var client = new RestClient(url);
            client.Timeout = -1;
            var request = new RestRequest(Method.PUT);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Authorization", $"Bearer {StaticData.Token}");
            var body = @"";
            request.AddParameter("application/json", body, ParameterType.RequestBody);
            IRestResponse response = await client.ExecuteAsync(request);
            if (response.StatusCode == HttpStatusCode.OK)
            {
                return true;
            }
            else
            {
                var d = JsonConvert.DeserializeObject<DeclineCancel>(response.Content);
                System.Windows.Forms.MessageBox.Show(d.error.ToString());

                return false;

            }
        }
        public async Task<IRestResponse> CreateEGS(ListItems listItem)
        {
            var client = new RestClient($"{StaticData.Host}/api/v1.0/codetypes/requests/codes");
            client.Timeout = -1;

            var request = new RestRequest(Method.POST);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Authorization", $"Bearer {StaticData.Token}");

            request.AddJsonBody(listItem);
            return await client.ExecuteAsync(request);
        }
        public async Task<IRestResponse> RequestDocumentPackage(object JsonFile)
        {
            var url = $"{StaticData.Host}/api/v1.0/documentPackages/requests";
            var client = new RestClient(url);
            client.Timeout = -1;

            var request = new RestRequest(Method.POST);
            request.AddHeader("Authorization", $"Bearer {StaticData.Token}");
            request.AddHeader("Content-Type", "application/json");


            request.AddJsonBody(JsonFile);
            return await client.ExecuteAsync(request);

        }
        public async Task<IRestResponse> GetPackageRequests(string pageNo)
        {
            var url = $"{StaticData.Host}/api/v1.0/documentPackages/requests?pageSize=100&pageNo={pageNo}";
            var client = new RestClient(url);
            client.Timeout = -1;

            var request = new RestRequest(Method.GET);
            request.AddHeader("Authorization", $"Bearer {StaticData.Token}");
            request.AddHeader("Content-Type", "application/json");

            return await client.ExecuteAsync(request);


        }
        public async Task<IRestResponse> GetDocumentPackage(string RequestId)
        {
            var url = $"{StaticData.Host}/api/v1.0/documentPackages/{RequestId}";
            var client = new RestClient(url);
            client.Timeout = -1;

            var request = new RestRequest(Method.GET);
            request.AddHeader("Authorization", $"Bearer {StaticData.Token}");
            request.AddHeader("Content-Type", "application/json");
            //request.AddHeader("PageSize", "1");
            //request.AddHeader("PageNo", "1");


            return await client.ExecuteAsync(request);


        }
        public async Task<GetRecentDocumentsModel> SearchDocuments(SearchDocumentsModel model)
        {
            var url = $"{StaticData.Host}/api/v1.0/documents/search";
            var client = new RestClient(url);
            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            request.AddHeader("Authorization", $"Bearer {StaticData.Token}");
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Accept-Language", "AR");
            CheckParameter(nameof(model.submissionDateFrom), model.submissionDateFrom, request);
            CheckParameter(nameof(model.submissionDateTo), model.submissionDateTo, request);
            CheckParameter(nameof(model.continuationToken), model.continuationToken, request);
            CheckParameter(nameof(model.pageSize), model.pageSize, request);
            CheckParameter(nameof(model.issueDateFrom), model.issueDateFrom, request);
            CheckParameter(nameof(model.issueDateTo), model.issueDateTo, request);
            CheckParameter(nameof(model.documentType), model.documentType.ToLower(), request);
            CheckParameter(nameof(model.direction), model.direction, request);
            CheckParameter(nameof(model.issuerId), model.issuerId, request);
            CheckParameter(nameof(model.issuerType), model.issuerType, request);
            CheckParameter(nameof(model.receiverId), model.receiverId, request);
            CheckParameter(nameof(model.receiverType), model.receiverType, request);
            CheckParameter(nameof(model.status), model.status, request);

            var response = await client.ExecuteAsync(request);

            if (response.StatusCode == System.Net.HttpStatusCode.GatewayTimeout)
            {
                return null;
            }
            else if (response.StatusCode == System.Net.HttpStatusCode.OK)
            {
                return JsonConvert.DeserializeObject<GetRecentDocumentsModel>(response.Content);
            }
            else
            {
                if (!string.IsNullOrWhiteSpace(response.Content))
                    System.Windows.Forms.MessageBox.Show(response.Content);
                return null;
            }
        }
        public async Task<GetRecentDocumentsModel> GetRecentDocuments(string Count)
        {

            var url = $"{StaticData.Host}/api/v1.0/documents/recent?pageSize=100&pageNo={Count}";
            var client = new RestClient(url);
            client.Timeout = -1;

            var request = new RestRequest(Method.GET);
            request.AddHeader("Authorization", $"Bearer {StaticData.Token}");
            request.AddHeader("Content-Type", "application/json");

            var response = await client.ExecuteAsync(request);

            if (response.StatusCode == System.Net.HttpStatusCode.GatewayTimeout)
            {
                return null;
            }
            else if (response.StatusCode == System.Net.HttpStatusCode.OK && !response.Content.Contains("<html><head>"))
            {
                return JsonConvert.DeserializeObject<GetRecentDocumentsModel>(response.Content);
            }
            else
            {
                return null;
            }
        }

        public async Task<GetDocumentModel> GetDocuments(string UUid)
        {
            //int pageSize = Count.ToInt() * 10;
            if (string.IsNullOrEmpty(StaticData.Token)) GetToken();
            var url = $"{StaticData.Host}/api/v1.0/documents/{UUid}/raw";
            var client = new RestClient(url);
            var request = new RestRequest(Method.GET);
            request.AddHeader("Accept-Language", "ar");
            request.AddHeader("Authorization", $"Bearer {StaticData.Token}");

            IRestResponse response = await client.ExecuteAsync(request);

            var s = JsonConvert.DeserializeObject<GetDocumentModel>(response.Content);

            return s;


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
    }
}
