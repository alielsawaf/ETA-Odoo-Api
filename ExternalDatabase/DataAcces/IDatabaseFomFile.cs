using Global.Models;
using System.Collections.Generic;

namespace ExternalDatabase.DataAcces
{
    public interface IDatabaseFomFile
    {
        List<InvoiceExternal> GetInvoicesFormFile(string FilePath);
    }
}
