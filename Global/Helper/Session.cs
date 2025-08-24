using Global.CodeTypesModel;
using Global.Models;
using InternalDatabase.DataAccess;
using InternalDatabase.Models;
using License.Core.Helper;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
using System.Linq;
using System.Reflection;
using Global.BaseForms;
using System.Data;

public class Session
{
    public static Branch Branch { get; set; }
    public static List<Branch> Branches { get; set; }
    public static SendSetting SendSetting { get; set; }

    public static List<Product> Products { get; set; }
    public static List<Customer> Customers { get; set; }

    public static UnitOfWork UnitOfWork { get; set; } = new UnitOfWork();

    public static List<ModelType> Countries { get => FileJson.ConvertEmbaddedFileToList<ModelType>("Global.EmbeddedFiles.JsonFiles.CountryCodes.json"); }

    public static List<ModelType> UnitTypes { get => FileJson.ConvertEmbaddedFileToList<ModelType>("Global.EmbeddedFiles.JsonFiles.UnitTypes.json"); }

    public static List<ModelType> TaxTypes { get => FileJson.ConvertEmbaddedFileToList<ModelType>("Global.EmbeddedFiles.JsonFiles.TaxTypes.json"); }

    public static List<ModelType> Currencies { get => FileJson.ConvertEmbaddedFileToList<ModelType>("Global.EmbeddedFiles.JsonFiles.CurrencyCodes.json"); }

    public static List<TaxSubTypeMolel> TaxSubtypes { get => FileJson.ConvertEmbaddedFileToList<TaxSubTypeMolel>("Global.EmbeddedFiles.JsonFiles.TaxSubtypes.json"); }
    public static List<TaxSubTypeMolel> WeightUnitTypes { get => FileJson.ConvertEmbaddedFileToList<TaxSubTypeMolel>("Global.EmbeddedFiles.JsonFiles.WeightUnitTypes.json"); }
    public static KeyInfo KeyInfo { get; set; }

    public static void ExportTemplateExcel(InvoiceType invoiceType)
    {
        SaveFileDialog open = new SaveFileDialog();
        open.FileName = "Templeats Excel Invoice";
        open.Filter = $"Invoice Doc (*.xlsx)|*.xlsx";
        var product = Session.Products.FirstOrDefault();
        if (product == null)
        {
            product = new Product { Name = "Product Name", ItemCode = "10002215" };
        }
        var one = new InvoiceExternal
        {
            InvoiceId = "15",
            Currency = "EGP",
            Customer = "عميل افتراضي",
            CustomerTaxRegistration = "",
            CustomerCountry = "EG",
            CustomerBuildingNumber = "0",
            CustomerGovernate = "Cairo",
            CustomerRegionCity = "Dokki",
            CustomerPhone = "",
            CustomerStreet = "",

            Date = DateTime.Now,
            Qty = 1,
            SalesPrice = 50,
            DiscountAmount = 0,
            DiscountPercent = 0,
            ExchangeRate = 0,
            ItemCode = product.ItemCode,
            ItemName = product.Name,
            T8 = 0,
            T6 = 0,
            T2 = 0,
            T1 = 14,
            T9=12,
            T4 = 0,
            T4SubType = "W004",
            T1SubType = "V009",
            T9SubType= "SC01",
            InvoiceType = invoiceType,
            BranchId = Session.Branch.BranchID,
              
        };
        var lst = new List<InvoiceExternal>();
        lst.Add(one);

        if (open.ShowDialog() == DialogResult.OK)
        {
            ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;
            FileInfo file = new FileInfo(open.FileName);
            if (file.Exists)
            {
                file.IsReadOnly = false;
                try
                {
                    file.Delete();

                }
                catch (Exception ex)
                {

                    MessageBox.Show(ex.Message);
                    return;
                }
            }
            using (ExcelPackage ep = new ExcelPackage(file))
            {
                var ws = ep.Workbook.Worksheets.Add($"Invoice");

                //ws.Cells["D2"].Style.Numberformat.Format = "YYYY-MM-dd HH:mm";

              

                var range = ws.Cells["A1"].LoadFromCollection(lst, true);
                ws.DeleteColumn(ws.Cells["1:1"].First(c => c.Value.ToString() == nameof(one.TaxsLine)).Start.Column);
                ws.DeleteColumn(ws.Cells["1:1"].First(c => c.Value.ToString() == nameof(one.Product)).Start.Column);

                var columnId = ws.GetColumnByName("Date");
                var addreess = ws.Cells[2, 10].Address;
                ws.Cells[addreess].Style.Numberformat.Format = "YYYY-MM-dd HH:mm";

                ws.Cells["1:1"].First(c => c.Value.ToString() == nameof(one.InvoiceId)).Value = Session.SendSetting.InvoiceId;
                if (!Session.SendSetting.CurrencyFixed)
                    ws.Cells["1:1"].First(c => c.Value.ToString() == nameof(one.Currency)).Value = Session.SendSetting.Currency;
                if (!Session.SendSetting.CustomerFixed)
                    ws.Cells["1:1"].First(c => c.Value.ToString() == nameof(one.Customer)).Value = Session.SendSetting.Customer;
                if (!Session.SendSetting.CustomerTaxRegistrationFixed)
                    ws.Cells["1:1"].First(c => c.Value.ToString() == nameof(one.CustomerTaxRegistration)).Value = Session.SendSetting.CustomerTaxRegistration;
                ws.Cells["1:1"].First(c => c.Value.ToString() == nameof(one.Date)).Value = Session.SendSetting.Date;
                if (!Session.SendSetting.DiscountAmountFixed)
                    ws.Cells["1:1"].First(c => c.Value.ToString() == nameof(one.DiscountAmount)).Value = Session.SendSetting.DiscountAmount;
                if (!Session.SendSetting.DiscountPercentFixed)
                    ws.Cells["1:1"].First(c => c.Value.ToString() == nameof(one.DiscountPercent)).Value = Session.SendSetting.DiscountPercent;
                if (!Session.SendSetting.ExchangeRateFixed)
                    ws.Cells["1:1"].First(c => c.Value.ToString() == nameof(one.ExchangeRate)).Value = Session.SendSetting.ExchangeRate;
                if (!Session.SendSetting.ExtraInvoiceDiscountFixed)
                    ws.Cells["1:1"].First(c => c.Value.ToString() == nameof(one.ExtraInvoiceDiscount)).Value = Session.SendSetting.ExtraInvoiceDiscount;
                if (!Session.SendSetting.InvoiceTypeFixed)
                    ws.Cells["1:1"].First(c => c.Value.ToString() == nameof(one.InvoiceType)).Value = Session.SendSetting.InvoiceType;
                if (!Session.SendSetting.ItemCodeFixed)
                    ws.Cells["1:1"].First(c => c.Value.ToString() == nameof(one.ItemCode)).Value = Session.SendSetting.ItemCode;
                if (!Session.SendSetting.ItemIdFixed)
                    ws.Cells["1:1"].First(c => c.Value.ToString() == nameof(one.ItemId)).Value = Session.SendSetting.ItemId;
                if (!Session.SendSetting.ItemNameFixed)
                    ws.Cells["1:1"].First(c => c.Value.ToString() == nameof(one.ItemName)).Value = Session.SendSetting.ItemName;
                if (!Session.SendSetting.PaymentMethodFixed)
                    ws.Cells["1:1"].First(c => c.Value.ToString() == nameof(one.PaymentMethod)).Value = Session.SendSetting.PaymentMethod;
                if (!Session.SendSetting.PurchaseOrderDescriptionFixed)
                    ws.Cells["1:1"].First(c => c.Value.ToString() == nameof(one.PurchaseOrderDescription)).Value = Session.SendSetting.PurchaseOrderDescription;
                if (!Session.SendSetting.PurchaseOrderReferenceFixed)
                    ws.Cells["1:1"].First(c => c.Value.ToString() == nameof(one.PurchaseOrderReference)).Value = Session.SendSetting.PurchaseOrderReference;
                if (!Session.SendSetting.SalesOrderDescriptionFixed)
                    ws.Cells["1:1"].First(c => c.Value.ToString() == nameof(one.SalesOrderDescription)).Value = Session.SendSetting.SalesOrderDescription;
                if (!Session.SendSetting.SalesOrderReferenceFixed)
                    ws.Cells["1:1"].First(c => c.Value.ToString() == nameof(one.SalesOrderReference)).Value = Session.SendSetting.SalesOrderReference;
                if (!Session.SendSetting.SalesPriceFixed)
                    ws.Cells["1:1"].First(c => c.Value.ToString() == nameof(one.SalesPrice)).Value = Session.SendSetting.SalesPrice;
                if (!Session.SendSetting.QtyFixed)
                    ws.Cells["1:1"].First(c => c.Value.ToString() == nameof(one.Qty)).Value = Session.SendSetting.Qty;
                if (!Session.SendSetting.ReferenceOldUUIDFixed)
                    ws.Cells["1:1"].First(c => c.Value.ToString() == nameof(one.ReferenceOldUUID)).Value = Session.SendSetting.ReferenceOldUUID;
                if (!Session.SendSetting.T1Fixed)
                    ws.Cells["1:1"].First(c => c.Value.ToString() == nameof(one.T1)).Value = Session.SendSetting.T1;
                if (!Session.SendSetting.T2Fixed)
                    ws.Cells["1:1"].First(c => c.Value.ToString() == nameof(one.T2)).Value = Session.SendSetting.T2;
                if (!Session.SendSetting.T4Fixed)
                    ws.Cells["1:1"].First(c => c.Value.ToString() == nameof(one.T4)).Value = Session.SendSetting.T4;
                if (!Session.SendSetting.T5Fixed)
                    ws.Cells["1:1"].First(c => c.Value.ToString() == nameof(one.T5)).Value = Session.SendSetting.T5;
                if (!Session.SendSetting.T6Fixed)
                    ws.Cells["1:1"].First(c => c.Value.ToString() == nameof(one.T6)).Value = Session.SendSetting.T6;
                if (!Session.SendSetting.T8Fixed)
                    ws.Cells["1:1"].First(c => c.Value.ToString() == nameof(one.T8)).Value = Session.SendSetting.T8;
                if (!Session.SendSetting.T9Fixed)
                    ws.Cells["1:1"].First(c => c.Value.ToString() == nameof(one.T9)).Value = Session.SendSetting.T9;
                if (!Session.SendSetting.T4SubTypeFixed)
                    ws.Cells["1:1"].First(c => c.Value.ToString() == nameof(one.T4SubType)).Value = Session.SendSetting.T4SubType;
                if (!Session.SendSetting.T9SubTypeFixed)
                    ws.Cells["1:1"].First(c => c.Value.ToString() == nameof(one.T9SubType)).Value = Session.SendSetting.T9SubType;

                for (int rowNum = 2; rowNum <= ws.Dimension.End.Row; rowNum++)
                {

                    int InvoiceTypecolumnId = ws.GetColumnByName(Session.SendSetting.InvoiceType);
                    var addInvoiceType = ws.Cells[rowNum, InvoiceTypecolumnId].Address;
                    var unitmeasure = ws.DataValidations.AddListValidation(addInvoiceType);

                    foreach (var item in (InvoiceType[])Enum.GetValues(typeof(InvoiceType)))
                    {

                        unitmeasure.Formula.Values.Add(item.ToString());
                    }
                    InvoiceTypecolumnId = ws.GetColumnByName(Session.SendSetting.PaymentMethod);
                    addInvoiceType = ws.Cells[rowNum, InvoiceTypecolumnId].Address;
                    unitmeasure = ws.DataValidations.AddListValidation(addInvoiceType);
                    foreach (var item in (PaymentMethod[])Enum.GetValues(typeof(PaymentMethod)))
                    {

                        unitmeasure.Formula.Values.Add(item.ToString());
                    }
                    InvoiceTypecolumnId = ws.GetColumnByName("T1SubType");
                    addInvoiceType = ws.Cells[rowNum, InvoiceTypecolumnId].Address;
                    unitmeasure = ws.DataValidations.AddListValidation(addInvoiceType);
                    foreach (var item in Session.TaxSubtypes.Where(x => x.TaxtypeReference == "T1").ToList())
                    {

                        unitmeasure.Formula.Values.Add(item.Code.ToString());
                    }
                    InvoiceTypecolumnId = ws.GetColumnByName("T9SubType");
                    addInvoiceType = ws.Cells[rowNum, InvoiceTypecolumnId].Address;
                    unitmeasure = ws.DataValidations.AddListValidation(addInvoiceType);
                    foreach (var item in Session.TaxSubtypes.Where(x => x.TaxtypeReference == "T9").ToList())
                    {

                        unitmeasure.Formula.Values.Add(item.Code.ToString());
                    }
                    InvoiceTypecolumnId = ws.GetColumnByName("T4SubType");
                    addInvoiceType = ws.Cells[rowNum, InvoiceTypecolumnId].Address;
                    unitmeasure = ws.DataValidations.AddListValidation(addInvoiceType);
                    foreach (var item in Session.TaxSubtypes.Where(x => x.TaxtypeReference == "T4").ToList())
                    {

                        unitmeasure.Formula.Values.Add(item.Code.ToString());
                    }


                }


                range.AutoFitColumns();

                ep.Save();
            }
            Msg.Alart(AlartType.Save, "تم التصدير بنجاح");
        }
    }
    public static List<FormModel> AllFormsModels { get; set; } = new List<FormModel>();
    public static List<FormModel> GetAllForms()
    {
        var EInvoicea = Assembly.Load("EInvoice").GetTypes().Where(x => typeof(frmMaster).IsAssignableFrom(x)).Where(x => x.Name != "frmOpenFileDocument").ToList();
        var EReceipta = Assembly.Load("EReceipt").GetTypes().Where(x => typeof(frmMaster).IsAssignableFrom(x)).ToList();
        EInvoicea.AddRange(EReceipta);
        var list = new List<FormModel>();
        foreach (var item in EInvoicea)
        {
            var formInst = Assembly.Load("EInvoice").GetTypes().FirstOrDefault(x => x.Name == item.Name);
            if (formInst == null)
            {
                formInst = Assembly.Load("EReceipt").GetTypes().FirstOrDefault(x => x.Name == item.Name);
            }
            var frm = Activator.CreateInstance(formInst) as Form;

            list.Add(new FormModel { FormText = frm.Text, FromName = frm.Name, FormFullName = item.FullName });
            frm.Dispose();
        }
        AllFormsModels = list.ToList();
        return list;
    }
    public class FormModel
    {
        public string FormText { get; set; }
        public string FromName { get; set; }
        public string FormFullName { get; set; }
    }
}
