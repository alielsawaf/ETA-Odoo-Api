using System;
using System.Collections.Generic;

namespace EInvoice.SDK.Model.Response
{
    public class GetSubmission
    {


        public DateTime dateTimeReceived { get; set; }

        public int documentCount { get; set; }

        public List<DocumentSummary> documentSummary { get; set; }


        public string overallStatus { get; set; }

        public string submissionid { get; set; }
    }
}
