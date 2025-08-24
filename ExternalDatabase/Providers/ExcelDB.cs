using ExternalDatabase.DataAcces;
using Global.Models;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;

namespace ExternalDatabase.Providers
{
    public class ExcelDB : IDatabaseFomFile
    {

        public  List<InvoiceExternal> GetInvoicesFormFile(string FilePath)
        {
            try
            {

                ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;
                FileInfo file = new FileInfo(FilePath);

                using (var package = new ExcelPackage(file))
                {
                    var workbook = package.Workbook;

                    workbook.Worksheets[0].Cells["D2"].Style.Numberformat.Format = "YYYY-MM-dd HH:mm";
                    var ws = workbook.Worksheets.First();
                    while (ws.IsLastRowEmpty())
                    {
                        ws.DeleteRow(ws.Dimension.End.Row);
                    }
                  
                    DataTable dt = new DataTable();
                    foreach (var firstRowCell in ws.Cells[1, 1, 1, ws.Dimension.End.Column])
                    {
                        
                        dt.Columns.Add(true ? firstRowCell.Text.Trim() : string.Format("Column {0}", firstRowCell.Start.Column));
                    }

                    var startRow = true ? 2 : 1;
                    for (int rowNum = startRow; rowNum <= ws.Dimension.End.Row; rowNum++)
                    {
                        var wsRow = ws.Cells[rowNum, 1, rowNum, ws.Dimension.End.Column];
                        DataRow row = dt.Rows.Add();
                        foreach (var cell in wsRow)
                        {
                            row[cell.Start.Column - 1] = cell.Value?.ToString();
                        }
                    }
                    var lst = IConverterData.ConvertDataTable(dt);
                    return lst;
                }

            }
            catch (Exception ex)
            {
               throw new Exception(ex.Message);
            }
        }
       
       
    }
}
