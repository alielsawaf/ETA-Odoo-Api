using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EInvoice.SDK.Model.Response
{
    public class AccessTokenResposnse
    {
        
            public string access_token { get; set; }
            public string expires_in { get; set; }
            public string token_type { get; set; }
            public string scope { get; set; }

    }
}
