using Global.Models;
using System;
using System.Collections.Generic;

namespace ExternalDatabase.DataAcces
{
    public interface IDatabaseFromServer
    {
        string ConnectionString { get; set; }

        void ConOpen();
        void ConClose();
        List<InvoiceExternal> GetInvoicesByDate(DateTime from, DateTime To);
    }
}
