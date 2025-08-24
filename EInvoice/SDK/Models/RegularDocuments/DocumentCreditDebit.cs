using System;
using System.Collections.Generic;

namespace EInvoice.SDK.Model.Request
{
    public class DocumentCreditDebit : Document
    {
        public List<string> references { get; set; }

    }
    public class DocumentCreditDebitList
    {
        public List<DocumentCreditDebit> documents { get; set; } = new List<DocumentCreditDebit>();
    }
   
}
