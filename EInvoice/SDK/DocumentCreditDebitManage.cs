using EInvoice.SDK;
using EInvoice.SDK.Model.Request;
using Global.Models;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;


namespace EInvoice.Manager
{
    public class DocumentCreditDebitManage : IDocumentManager<DocumentCreditDebit>
    {
       
        public override DocumentCreditDebit CreateDocument(List<InvoiceExternal> InvoiceInternals)
        {
            var dm =new DocumentManager();
            var header = InvoiceInternals.FirstOrDefault();
            var doc = dm.CreateDocument(InvoiceInternals.ToList());
            var json = JsonConvert.SerializeObject(doc);
            DocumentCreditDebit docR = JsonConvert.DeserializeObject<DocumentCreditDebit>(json);
            docR.references = new List<string> { header.ReferenceOldUUID ?? "" };
            return docR;

        }

       
       
    }
}
