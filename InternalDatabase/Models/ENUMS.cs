using System;
using System.ComponentModel.DataAnnotations;

public enum InvoiceStatus
{
    [Display(Name = "صحيحة")]
    Valid,
    [Display(Name = "جديدة")]
    Submitted,
    [Display(Name = "غير صحيحة")]
    Invalid,
    [Display(Name = "ملغية")]
    Cancelled,
    [Display(Name = "مرفوضة")]
    Rejected,
    NotAsync,
    NotContent
}

public enum InvoiceType
{
    [Description(Name: "فاتورة بيع")]
    [Display(Name = "I")]
    Invoice,
    [Description(Name: "اشعار خصم")]
    [Display(Name = "C")]
    CreditNote,
    [Description(Name: "اشعار اضافة")]
    [Display(Name = "D")]
    DebitNote,
    [Description(Name: "ايصال بيع")]
    [Display(Name = "S")]
    Receipt,
    [Description(Name: "ايصال مرتجع بيع")]
    [Display(Name = "R")]
    ReturnReceipt,
    [Description(Name: "فاتورة تصدير")]
    [Display(Name = "EI")]
    ExportInvoice,
    [Description(Name: "اشعار خصم تصدير")]
    [Display(Name = "EC")]
    ExportCreditNote,
    [Description(Name: "اشعار اضافة تصدير")]
    [Display(Name = "ED")]
    ExportDebitNote,
     [Description(Name: "ايصال مرتجع بدون مرجع")]
    [Display(Name = "RWR")]
    ReturnReceiptWithoutReference,


}
public enum CustomerType
{
    [Display(Name = "P")]
    Person,
    [Display(Name = "B")]
    Business,
    [Display(Name = "F")]
    Foreigner,
}
public enum PaymentMethod
{
    [Display(Name = "Cash")]
    C,
    [Display(Name = "Visa")]
    V,
    [Display(Name = "Cash with contractor")]
    CC,
    [Display(Name = "Visa with contractor")]
    VC,
    [Display(Name = "Vouchers")]
    VO,
    [Display(Name = "Promotion")]
    PR,
    [Display(Name = "Gift Card")]
    GC,
    [Display(Name = "Points")]
    P,
    [Display(Name = "Others")]
    O

}
public enum AutoSendType
{
    Min,
    Hour,
    Day,

}

public enum TokenSignatureType
{ 
    EPass2003,
    WatchData,
   

}
public enum Language
{
    [Display(Name = "ar")]
    Arabic,
    [Display(Name = "en")]
    English
}
//public enum DataBaseType
//{
//    SqlServer,
//    Oracle,
//    Acess,
//    None
//}
public enum RowStatus
{
    Active,
    Delete

}

[AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
public class Description : Attribute
{
    public Description()
    {

    }
    public Description(string Name)
    {
        this.Name = Name;
    }
    public string Name { get; }
}