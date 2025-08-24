using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static EInvoice.SDK.Model.Response.ResponseAfterSend;

namespace EInvoice.SDK.Models.Response
{
    public class DeclineCancel
    {
        public Error error { get; set; }
    }
}
