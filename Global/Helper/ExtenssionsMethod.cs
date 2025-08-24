using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;


public static class ExtenssionsMethod
{

    public static T To<T>(this object x)
    {
        if (x is T) return (T)x;

        try
        {
            return (T)Convert.ChangeType(x, typeof(T));
        }
        catch (InvalidCastException)
        {
            return default(T);
        }
    }
    public static float ToFloat(this object x)
    {
        if (x == null)
        {
            return 0;
        }
        var d = Convert.ToDouble(x);
        return float.Parse(Math.Round(d, 5).ToString());
    }
    public static decimal ToDecimal(this object x)
    {
        if (x == null)
        {
            return 0;
        }
        else if (string.IsNullOrWhiteSpace(x.ToString()))
        {
            return 0;
        }

        var d = decimal.TryParse(x.ToString(), out decimal result);
        if (d)
        {
            return result;
        }
        return decimal.Parse(x.ToString());

    }
    public static int ToInt(this object x)
    {
        if (x == null)
        {
            return 0;
        }

        return Convert.ToInt32(x);
    }
    public static DateTime ToDateTime(this object x)
    {
        if (x == null)
        {
            return DateTime.Now;
        }
        return Convert.ToDateTime(x);
    }
    public static decimal Round(this object x, int num = 5)
    {
        if (x == null) return 0;
        var d = Convert.ToDecimal(x);
        var lastvalue = Math.Round(d, num);
        if (lastvalue == 0) return 0;
        else return lastvalue;

    }
    //public static string ReplceUniqueChar(this string s)
    //{
    //    if (string.IsNullOrWhiteSpace(s)) return "";
    //    s = s.Replace("\\", " ").Replace("/", " ").Replace("\"", " ").Replace("\'", " ").Replace("*", " ").Replace("#", " ").Replace("\n", "").Replace("\r", "").Replace("\t", "").TrimEnd().TrimStart();
    //    return s;
    //}
    //public static decimal ToCurrency(this object me, int num = 5)
    //{
    //    var s = me.ToDecimal();
    //    decimal mult = System.Math.Pow(10.0, s.To<double>()).ToDecimal();
    //    return (System.Math.Truncate(s * mult) / mult);

    //}
    public static string ToCurrency2(this object me, int num = 2)
    {
        var s = me.To<decimal>();
        //decimal mult = System.Math.Pow(10.0,s.ToDecimal()).ToDecimal();
        return Math.Round(s, 2).ToString();

    }


    public static DataGridViewCell Get(this DataGridViewColumn column, int Row = -1)
    {
        try
        {
            if (Row == -1)

                return column.DataGridView.CurrentRow.Cells[column.Name];

            else
                return column.DataGridView.Rows[Row].Cells[column.Name];
        }
        catch (Exception)
        {

            throw;
        }



    }
    public static IEnumerable<TSource> DistinctBy<TSource, TKey>
               (this IEnumerable<TSource> source, Func<TSource, TKey> keySelector)
    {
        HashSet<TKey> seenKeys = new HashSet<TKey>();
        foreach (TSource element in source)
        {
            if (seenKeys.Add(keySelector(element)))
            {
                yield return element;
            }
        }
    }
    public static List<T> ToList<T>(this DataTable table) where T : class, new()
    {
        try
        {
            List<T> list = new List<T>();

            foreach (var row in table.AsEnumerable())
            {
                T obj = new T();

                foreach (var prop in obj.GetType().GetProperties())
                {
                    try
                    {
                        PropertyInfo propertyInfo = obj.GetType().GetProperty(prop.Name);

                        propertyInfo.SetValue(obj, Convert.ChangeType(row[prop.Name], propertyInfo.PropertyType), null);

                    }
                    catch
                    {
                        continue;
                    }
                }

                list.Add(obj);
            }

            return list;
        }
        catch
        {
            return null;
        }
    }

    public static void ClearText(this Control x)
    {
        foreach (Control item in x.Controls)
        {
            if (item is TextBox)
                item.Text = String.Empty;
            if (item is ComboBox)
            {
                ((ComboBox)item).SelectedIndex = 0;
            }
            if (item.HasChildren)
            {
                ClearText(item);
            }
        }

    }
    public static void IsEmpty(this Control x)
    {
        if (string.IsNullOrWhiteSpace(x.Text))
        {
            x.Focus();
            throw new ArgumentNullException("هناك بعض الحقول فارغة");
        }
    }

    public static string hash
    {
        get
        {

            return License.Core.Helper.ExtentionMethod.hash;
        }
    }



    public static string Encrypt(this string Data)
    {
        byte[] data = UnicodeEncoding.UTF8.GetBytes(Data);
        using (MD5CryptoServiceProvider md5 = new MD5CryptoServiceProvider())
        {
            byte[] keys = md5.ComputeHash(UnicodeEncoding.UTF8.GetBytes(hash));
            using (TripleDESCryptoServiceProvider triple = new TripleDESCryptoServiceProvider() { Key = keys, Mode = CipherMode.ECB, Padding = PaddingMode.PKCS7 })
            {

                ICryptoTransform transform = triple.CreateEncryptor();
                byte[] result = transform.TransformFinalBlock(data, 0, data.Length);

                return Convert.ToBase64String(result, 0, result.Length);
            }
        }
    }

    public static string Decrypt(this string Data)
    {
        byte[] data = Convert.FromBase64String(Data);
        using (MD5CryptoServiceProvider md5 = new MD5CryptoServiceProvider())
        {
            byte[] keys = md5.ComputeHash(UnicodeEncoding.UTF8.GetBytes(hash));
            using (TripleDESCryptoServiceProvider triple = new TripleDESCryptoServiceProvider() { Key = keys, Mode = CipherMode.ECB, Padding = PaddingMode.PKCS7 })
            {

                ICryptoTransform transform = triple.CreateDecryptor();
                byte[] result = transform.TransformFinalBlock(data, 0, data.Length);
                return UnicodeEncoding.UTF8.GetString(result);
            }
        }
    }
    public static string ToEnumDescription(this Enum x)
    {
        var c = x.GetType().GetMember(x.ToString()).First();
        return c.GetCustomAttribute<Description>() != null ? c.GetCustomAttribute<Description>().Name : c.Name;

    }
    public static string ToEnumDisplay(this Enum x)
    {
        var c = x.GetType().GetMember(x.ToString()).First();
        return c.GetCustomAttribute<DisplayAttribute>() != null ? c.GetCustomAttribute<DisplayAttribute>().Name : c.Name;

    }


    public static int GetColumnByName(this ExcelWorksheet ws, string columnName)
    {
        if (ws == null) throw new ArgumentNullException(nameof(ws));
        return ws.Cells["1:1"].First(c => c.Value.ToString() == columnName).Start.Column;
    }

    public static void FillCompoBoxFromEunm<T>(this ComboBox x, bool IsShowDisplay = true) where T : Enum
    {
        x.Items.Clear();
        foreach (var item in (T[])Enum.GetValues(typeof(T)))
        {

            if (IsShowDisplay)
                x.Items.Add(item.ToEnumDisplay());
            else
                x.Items.Add(item.ToString());
        }
        x.SelectedIndex = 0;
        x.DropDownStyle = ComboBoxStyle.DropDownList;
    }
    public static T GetValueEunm<T>(this ComboBox x)
    {

        return (T)(Enum.GetValues(typeof(T)).GetValue(x.SelectedIndex));
    }
    public static Image ArrByteToImage(this byte[] bytes)
    {
        if (bytes == null)
        {
            return null;
        }
        var bytess = bytes;
        using (var stream = new MemoryStream(bytess))
        {
            return Image.FromStream(stream);
        }

    }

    public static byte[] ImageToArrByte(this Image image)
    {
        if (image == null)
        {
            return null;
        }
        using (var stream = new MemoryStream())
        {
            image.ResizeImage(300, 300).Save(stream, System.Drawing.Imaging.ImageFormat.Png);

            return stream.GetBuffer();
        }

    }
    public static Bitmap ResizeImage(this Image image, int width, int height)
    {
        var destRect = new Rectangle(0, 0, width, height);
        var destImage = new Bitmap(width, height);

        destImage.SetResolution(image.HorizontalResolution, image.VerticalResolution);

        using (var graphics = Graphics.FromImage(destImage))
        {
            graphics.CompositingMode = CompositingMode.SourceCopy;
            graphics.CompositingQuality = CompositingQuality.HighQuality;
            graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
            graphics.SmoothingMode = SmoothingMode.HighQuality;
            graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

            using (var wrapMode = new ImageAttributes())
            {
                wrapMode.SetWrapMode(WrapMode.TileFlipXY);
                graphics.DrawImage(image, destRect, 0, 0, image.Width, image.Height, GraphicsUnit.Pixel, wrapMode);
            }
        }

        return destImage;
    }
    public static string ToDateFormate(this object x)
    {
        if (x == null) return "";
        return Convert.ToDateTime(x).ToString("yyyy-MM-dd");
    }

    public static string ToCurncey(this object x)
    {
        decimal s = x.ToDecimal();
        return Math.Round(s, 2).ToString("F");
    }
    public static string ToCurncey2(this object x)
    {
        decimal s = x.ToDecimal();
        return s.ToString("C");
    }
    public static List<T> ConvertSheetToObjects<T>(this ExcelWorksheet sheet)
    {
        List<T> list = new List<T>();
        //first row is for knowing the properties of object
        var columnInfo = Enumerable.Range(1, sheet.Dimension.Columns).ToList().Select(n =>

            new { Index = n, ColumnName = sheet.Cells[1, n].Value ?? "Null" }
        ).Where(x => x.ColumnName != null).Where(x => x.ColumnName.ToString() != "Null").ToList();
        object valueException = null;
        foreach (var item in Enumerable.Range(1, sheet.Dimension.Rows).Skip(1).ToList())
        {
            T obj = (T)Activator.CreateInstance(typeof(T));//generic object
            foreach (var prop in typeof(T).GetProperties())
            {
                try
                {
                    var col = columnInfo.FirstOrDefault(c => c.ColumnName.ToString() == prop.Name);
                    if (col == null) continue;
                    var val = sheet.Cells[item, col.Index].Value;
                    var propType = prop.PropertyType;
                    if (propType == typeof(DateTime))
                    {
                        valueException = val;
                        prop.SetValue(obj, Convert.ToDateTime(val));
                    }
                    else if (propType == typeof(decimal))
                    {
                        prop.SetValue(obj, val.ToDecimal());
                    }
                    else if (propType == typeof(bool))
                    {
                        prop.SetValue(obj, Convert.ToBoolean(val.ToString()));
                    }
                    else if (propType == typeof(RowStatus))
                    {
                        val = val == null ? "Active" : val.ToString();
                        RowStatus myEnum = (RowStatus)Enum.Parse(typeof(RowStatus), val.ToString());
                        prop.SetValue(obj, myEnum);
                    }
                    else if (propType == typeof(CustomerType))
                    {
                        val = val == null ? "Person" : val.ToString();
                        CustomerType myEnum = (CustomerType)Enum.Parse(typeof(CustomerType), val.ToString());
                        prop.SetValue(obj, myEnum);
                    }
                    else if (propType == typeof(InvoiceType))
                    {
                        val = val == null ? "Invoice" : val.ToString();
                        InvoiceType myEnum = (InvoiceType)Enum.Parse(typeof(InvoiceType), val.ToString());
                        prop.SetValue(obj, myEnum);
                    }
                    else if (propType == typeof(PaymentMethod))
                    {
                        val = val == null ? "C" : val.ToString().ToUpper();
                        PaymentMethod myEnum = (PaymentMethod)Enum.Parse(typeof(PaymentMethod), val.ToString());
                        prop.SetValue(obj, myEnum);
                    }


                    else if (propType == typeof(string))
                        prop.SetValue(obj, Convert.ChangeType(val, propType));
                    else if (propType == typeof(int))
                    {
                        prop.SetValue(obj, val.ToInt());
                    }
                }
                catch (Exception ex)
                {
                    if (ex is InvalidCastException)
                    {
                        prop.SetValue(obj, DateTime.FromOADate(valueException.To<double>()));
                    }
                    //continue;
                }

            }
            list.Add(obj);
        }


        return list;
    }
    public static bool IsLastRowEmpty(this ExcelWorksheet worksheet)
    {
        var empties = new List<bool>();

        for (int i = 1; i <= worksheet.Dimension.End.Column; i++)
        {
            var rowEmpty = worksheet.Cells[worksheet.Dimension.End.Row, i].Value == null ? true : false;
            empties.Add(rowEmpty);
        }

        return empties.All(e => e);
    }
}
