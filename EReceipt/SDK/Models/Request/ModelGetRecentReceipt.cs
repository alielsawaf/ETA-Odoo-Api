using System;

public class ModelGetRecentReceipt
{
    public string Uuid { get; set; }
    public string SubmissionUuid { get; set; }
    public string ReceiptNumber { get; set; }
    public string DocumentTypeCode { get; set; }
    public string ReceiverName { get; set; }
    public string ReceiverRegisterationNumber { get; set; }
    public string PaymentMethod { get; set; }
  
    public string Direction { get; set; }//received or submitted
    public string Status { get; set; }//in progress, valid, invalid
    public string SortBy { get; set; }//None, DateTimeIssued, DateTimeReceived
    public string SortDir { get; set; }//None, Asc, Desc
    public int PageNo { get; set; }
    public int PageSize { get; set; }
}

public class ModelGetSearchReceipt
{
    public string FreeText { get; set; }
    public string Direction { get; set; }//received or submitted
    public DateTime? DateTimeIssuedFrom { get; set; }
    public DateTime? DateTimeIssuedTo { get; set; }
    public string DocumentTypeCode { get; internal set; }
    public string ReceiverName { get; set; }
    public string ReceiverRegisterationNumber { get; set; }
    //public string PosSerialNumber { get; set; }

    public string SortBy { get; set; }//None, DateTimeIssued, DateTimeReceived
    public string SortDir { get; set; }//None, Asc, Desc
    public int PageNo { get; set; }
    public int PageSize { get; set; }
}

public class ModelGetSubmission
{
    public string SubmissionUuid { get; set; }
    public string ReceiptNumber { get; set; }
    public string DocumentTypeCode { get; set; }
    public string SortBy { get; set; }//None, DateTimeIssued, DateTimeReceived
    public string SortDir { get; set; }//None, Asc, Desc
    public string ReceiverName { get; set; }
    public string ReceiverId { get; set; }
    public int PageNo { get; set; }
    public int PageSize { get; set; }
}