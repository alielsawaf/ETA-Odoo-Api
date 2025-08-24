using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Global.Helper
{
    public class EPPlusExcelManger
    {
        public static async Task<bool> ExportExcel<T>(string SheetName, List<T> lst)
        {
            int Count = lst.Count();
            if (lst.Count == 0) return false;
            SaveFileDialog open = new SaveFileDialog();
            open.FileName = SheetName;
            open.Filter = $"{SheetName} Doc (*.xlsx)|*.xlsx";
            //  open.Filter = "*.InfoDev";
            if (open.ShowDialog() == DialogResult.OK)
            {
                ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;
                FileInfo file = new FileInfo(open.FileName);
                if (file.Exists)
                {
                    file.IsReadOnly = false;
                    file.Delete();
                }
                using (ExcelPackage ep = new ExcelPackage(file))
                {
                    var ws = ep.Workbook.Worksheets.Add($"List Of {SheetName}");

                    var range = ws.Cells["A1"].LoadFromCollection(lst, true);
                    var columnId = ws.Cells["1:1"].FirstOrDefault(c => c.Value.ToString() == "Id");
                    if (columnId != null)
                        ws.DeleteColumn(columnId.Start.Column);

                    var RowStatus = ws.Cells["1:1"].FirstOrDefault(c => c.Value.ToString() == "RowStatus");
                    if (RowStatus != null)
                        ws.DeleteColumn(RowStatus.Start.Column);

                    //ws.DeleteColumn(ws.Cells["1:1"].First(c => c.Value.ToString() == "UserCreatedId").Start.Column);

                    range.AutoFitColumns();

                    await ep.SaveAsync();
                }
                return true;
            }
                return false;
        }
        public static async Task<List<T>> EmportExcel<T>(string SheetName)
        {
            OpenFileDialog open = new OpenFileDialog();
            open.Filter = $"List Of {SheetName} Doc (*.xlsx)|*.xlsx";
            if (open.ShowDialog() == DialogResult.OK)
            {
                if (!Msg.MsgBoxResult("هل تريد بالفعل الاستراجاع"))
                {
                    return new List<T>();
                }
                ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;
                FileInfo file = new FileInfo(open.FileName);

                using (var package = new ExcelPackage(file))
                {
                    var workbook = package.Workbook;

                    var lstOfRows = workbook.Worksheets[0].ConvertSheetToObjects<T>().ToList();
                    await Task.CompletedTask;
                    return lstOfRows;
                }
            }
            return new List<T>();
        }
    }
}
