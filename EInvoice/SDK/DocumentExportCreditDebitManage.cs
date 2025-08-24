using EInvoice.SDK;
using EInvoice.SDK.Model.Request;
using Global.Helper;
using Global.Models;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;


namespace EInvoice.Manager
{
    public class DocumentExportCreditDebitManage : IDocumentManager<DocumentExportCreditDebit>
    {
       
        public override DocumentExportCreditDebit CreateDocument(List<InvoiceExternal> InvoiceInternals)
        {
            var dm =new DocumentExportManager();
            var header = InvoiceInternals.FirstOrDefault();
            var doc = dm.CreateDocument(InvoiceInternals.ToList());
            var json = JsonConvert.SerializeObject(doc);
            DocumentExportCreditDebit docR = JsonConvert.DeserializeObject<DocumentExportCreditDebit>(json);
            docR.references = new List<string> { header.ReferenceOldUUID ?? "" };
            return docR;

        }

       
       
    }
}
