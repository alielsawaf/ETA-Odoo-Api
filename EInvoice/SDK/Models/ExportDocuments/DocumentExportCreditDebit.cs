using System.Collections.Generic;

namespace EInvoice.SDK.Model.Request
{
    public class DocumentExportCreditDebit : DocumentExport
    {
        public List<string> references { get; set; }

    }

    public class DocumentExportCreditDebitList
    {
        public List<DocumentExportCreditDebit> documents { get; set; } = new List<DocumentExportCreditDebit>();
    }
}
