using Green;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace E_Invoice_System.Reports
{

    public enum RowAlianment
    {
        Right,
        Left,
        Center
    }
    public enum PageType
    {
        A4,
        Receipt
    }
    public class repBase
    {

        private PageType pageType = PageType.A4;
        //public int FontSize { get; set; }
        public PageType PageType
        {
            get { return pageType; }
            set
            {
                pageType = value;
                pd = new PrintDocument();


                if (value == PageType.A4)
                {
                    Width = 210;
                    Height = 297;
                    int peperWidth = (Width / 25.4 * 100).ToInt();
                    int peperHeight = (Height / 25.4 * 100).ToInt();
                    WidthRow = Width;
                    PaperSize = new System.Drawing.Printing.PaperSize("A4", peperWidth, peperHeight);
                    FontSize = 10;
                    pd.DefaultPageSettings.PaperSize.RawKind = (int)PaperKind.A4;
                    this.Font = new Font("Cairo", FontSize);
                    //pd.DefaultPageSettings.PrinterResolution = new PrinterResolution { Kind = PrinterResolutionKind.High, X = 1200, Y = 1200 };
                }
                else
                {

                    Width = 80;
                    Height = 300;
                    int peperWidth = (Width / 25.4 * 100).ToInt();
                    int peperHeight = (Height / 25.4 * 100).ToInt();
                    PaperSize = new System.Drawing.Printing.PaperSize("Reciept", peperWidth, peperHeight);
                    CurrentRow = new System.Drawing.RectangleF(0, 0, 70, 15);
                    FontSize = 8;
                    pd.DefaultPageSettings.PaperSize.RawKind = (int)PaperKind.Custom;
                    this.Font = new Font("Cairo", FontSize);
                }
                PageNumber = 0;
                pd.PrinterSettings.DefaultPageSettings.PrinterResolution.Kind = PrinterResolutionKind.High;
                pd.PrintPage += Pd_PrintPage;
                pd.DefaultPageSettings.Margins = new System.Drawing.Printing.Margins(0, 0, 0, 0);
                //pd.PrinterSettings.PrinterName = Info.Setting.PrinterName;
                pd.DefaultPageSettings.PaperSize = PaperSize;


            }
        }
        public string _Id;
        public PrintDocument pd = new PrintDocument();

        public PaperSize PaperSize = new PaperSize();
        public int Width = 210, Height = 297;
        public int PageNumber
        {
            get => pageNumber;
            set
            {
                pageNumber = value;
            }
        }
        public int PageCount { get; set; } = 1;
        public int CurrentPage { get; set; } = 1;
        public float x, y;

        public int FontSize = 10;
        public Font Font = new Font("Cairo", 10);
        public RectangleF CurrentRow { get; set; }



        public float HeightRow { get => heightRow; set { heightRow = value; AddNewRow(); } }


        public float WidthRow { get => widthRow; set { widthRow = value; AddNewRow(); } }

        private float widthRow = 75;
        private float heightRow = 15;
        private int pageNumber = 0;

        public virtual void Print(string Id)
        {
            _Id = Id;

            //PageType = Info.Setting.PageType;
            //pd.PrintPage += Pd_PrintPage;
            //PrintController printController = new StandardPrintController();
            //pd.PrintController = printController;

            Task.Run(() =>
            {


                try
                {
                    pd.Print();
                }
                catch (InvalidPrinterException)
                {
                    MessageBox.Show("من فضلك ادخل الي الاعدادات العامة واختار اسم طابعة الفاتورة");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }

            });

        }


        public virtual void Preview(string Id)
        {
            _Id = Id;
           

            try
            {
          

                var frm = new frmReportViewer();
                frm.WindowState = FormWindowState.Maximized;
                frm.StartPosition = FormStartPosition.CenterScreen;
                frm.Owner = Application.OpenForms[0];
                frm.Document = pd;
                frm.Show();
            }
            catch (Exception)
            {

            }
        }

        public virtual void Save(string Id)
        {
            _Id = Id;
            PageNumber = 0;
            pd.PrintPage += Pd_PrintPage;
            //PrintController printController = new StandardPrintController();
            //pd.PrintController = printController;


            pd.PrinterSettings.PrintToFile = true;
            //pd.PrinterSettings.PrinterName = Info.Setting.PrinterName;
            //pd.PrinterSettings.PrintFileName = "invoice.pdf";
            try
            {
                pd.Print();
            }
            catch (Exception)
            {

            }
        }
        protected void Pd_PrintPage(object sender, PrintPageEventArgs e)
        {

            e.Graphics.PageUnit = GraphicsUnit.Millimeter;

            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            e.Graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBilinear;
            e.Graphics.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
            e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
            e.Graphics.PageUnit = GraphicsUnit.Millimeter;
            //if ( PageNumber == 0)
            //PageNumber = 0;
            Draw(e);

        }
        protected virtual void FooterA4(PrintPageEventArgs e)
        {
            //AddSepalterA4(e);
            //HeightRow = 2;
            //HeightRow = 8;
            var rec = new RectangleF(10, Height - 40, Width - 20, 30);
            e.Graphics.DrawLine(new Pen(Color.Black, 0.5f), rec.X, rec.Y, rec.Width, rec.Y);
            //e.Graphics.DrawLine(new Pen(Color.Black, 1.0f), rec.X, rec.Y - 1, rec.Width, rec.Y - 1);

            StringBuilder stringBuilder = new StringBuilder();
            //stringBuilder.AppendLine($"Page Number:{(PageNumber)} OF {PageCount} - Date:{DateTime.Now.ToString("yyyy/MM/dd hh:mm tt")} ");
            stringBuilder.AppendLine($"Bank Account Details");
            stringBuilder.AppendLine($"Bank Name: {Session.Branch.BankName}");
            stringBuilder.AppendLine($"Bank Address: {Session.Branch.BankAddress}");
            stringBuilder.Append($"AccountNo: {Session.Branch.AccountNo}");
            stringBuilder.Append($" - IBAN Number: {Session.Branch.IBANNumber}");

            e.Graphics.DrawString(stringBuilder.ToString(),
               new Font(this.Font.Name,8), Brushes.Black, rec,
                new StringFormat() { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Center });

            //var rec1 = new RectangleF(Width - 40, Height - 40, 30, 30);
            //if (Info.Corpartion.Logo != null)
            //    e.Graphics.DrawImage(Info.Corpartion.Logo.ArrByteToImage(), rec1);
        }
        protected virtual void HeaderA4(PrintPageEventArgs e, string ReportName)
        {
            int margin = 0;
            RowAlianment rowAlianment;
            if (PageType == PageType.A4)
            {
                HeightRow = 40;
                margin = 10;
                rowAlianment = RowAlianment.Right;

            }
            else
            {
                margin = 0;
                HeightRow = 20;
                rowAlianment = RowAlianment.Center;
            }

            var rows = CreateRow(rowAlianment, margin, HeightRow.ToInt());

            if (Session.Branch.Logo != null)
                e.Graphics.DrawImage(Session.Branch.Logo.ArrByteToImage(), rows.First());

            if (PageType == PageType.A4)
            {
                CurrentRow = new RectangleF(0, 20, Width - 10, 10);
                HeightRow = 20;
            }
            else
            {
                CurrentRow = new RectangleF(0, 20, Width, 10);
                HeightRow = 20;
            }
            //margin = 0;
            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.AppendLine($"{Session.Branch.Name}");
            stringBuilder.AppendLine(ReportName);
            var rec = CreateRow(RowAlianment.Center, margin, GetPersentge(50));
            e.Graphics.DrawString(stringBuilder.ToString(),
                this.Font, Brushes.Black, rec.First(),
                new StringFormat(StringFormatFlags.MeasureTrailingSpaces) { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center });
            //HeightRow = 5;
            //e.Graphics.DrawString(ReportName,
            //    this.Font, Brushes.Black, rec.First(),
            //    new StringFormat(StringFormatFlags.MeasureTrailingSpaces) { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center });


        }
        protected virtual void FooterReciept(PrintPageEventArgs e)
        {
            //AddSepalterA4(e);
            HeightRow = 6;
            HeightRow = 8;
            var rec = new RectangleF(5, CurrentRow.Y, Width - 10, 25);
            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.AppendLine($"Page Number:{(CurrentPage)} - Date:{DateTime.Now.ToString("yyyy/MM/dd")} - Time:{DateTime.Now.ToString("hh:mm tt")}");
            stringBuilder.AppendLine($"Adderss:{Session.Branch.Address}");
            stringBuilder.AppendLine($"Tel:{Session.Branch.Phone1}-{Session.Branch.Phone2}-{Session.Branch.Phone3} Fax:{Session.Branch.Fax}");
            stringBuilder.AppendLine($"Email:{Session.Branch.Email}");

            e.Graphics.DrawString(stringBuilder.ToString(),
                this.Font, Brushes.Black, rec,
                new StringFormat(StringFormatFlags.MeasureTrailingSpaces) { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center });


        }
        protected virtual void Draw(PrintPageEventArgs e)
        {

        }
        public float GetPersentge(float num)
        {
            return Width * num / 100;
        }
        protected virtual void AddNewRow()
        {

            CurrentRow = new RectangleF(x, CurrentRow.Bottom + y, WidthRow, HeightRow);
        }


        protected void AddSepalter(PrintPageEventArgs e)
        {

            HeightRow = 5;
            e.Graphics.DrawLine(new Pen(Color.Black, 0.3f), GetPersentge(5), CurrentRow.Y, GetPersentge(90), CurrentRow.Y);
            e.Graphics.DrawLine(new Pen(Color.Black, 1.5f), GetPersentge(5), CurrentRow.Y + 2, GetPersentge(90), CurrentRow.Y + 2);
        }
        protected void AddSepalterA4(PrintPageEventArgs e)
        {

            HeightRow = 4;
            e.Graphics.DrawLine(new Pen(Color.Black, 0.3f), GetPersentge(5), CurrentRow.Y, GetPersentge(90), CurrentRow.Y);
            e.Graphics.DrawLine(new Pen(Color.Black, 1.5f), GetPersentge(5), CurrentRow.Y + 2, GetPersentge(90), CurrentRow.Y + 2);
        }


        protected IEnumerable<Rectangle> CreateRow(params int[] width)
        {

            float w = (Width / 2) - (width.Sum() / 2);
            foreach (var item in width)
            {
                yield return new Rectangle(w.ToInt(), CurrentRow.Y.ToInt(), item, HeightRow.ToInt());

                w += item.ToInt();

            }


        }
        protected IEnumerable<Rectangle> CreateRow(RowAlianment rowAlianment, int PaddingLeft = 0, params int[] width)
        {

            int x = PaddingLeft;
            int w = 0;
            switch (rowAlianment)
            {
                case RowAlianment.Right:
                    x = Width - PaddingLeft;
                    foreach (var item in width)
                    {
                        w += item.ToInt();
                        yield return new Rectangle(x - w, CurrentRow.Y.ToInt(), item, HeightRow.ToInt());


                    }
                    break;
                case RowAlianment.Left:
                    x = PaddingLeft;
                    foreach (var item in width)
                    {
                        yield return new Rectangle(x + w, CurrentRow.Y.ToInt(), item, HeightRow.ToInt());

                        w += item.ToInt();

                    }
                    break;
                case RowAlianment.Center:
                    x = ((Width / 2) - (width.Sum() / 2)) + PaddingLeft;
                    foreach (var item in width)
                    {
                        yield return new Rectangle(x + w, CurrentRow.Y.ToInt(), item, HeightRow.ToInt());

                        w += item.ToInt();

                    }
                    break;

            }




        }
        protected IEnumerable<RectangleF> CreateRow(RowAlianment rowAlianment, int PaddingLeft = 0, params float[] width)
        {

            float x = PaddingLeft;
            float w = 0;
            switch (rowAlianment)
            {
                case RowAlianment.Right:
                    x = Width - PaddingLeft;
                    foreach (var item in width)
                    {
                        w += item;
                        yield return new RectangleF(x - w, CurrentRow.Y, item, HeightRow);


                    }
                    break;
                case RowAlianment.Left:
                    x = PaddingLeft;
                    foreach (var item in width)
                    {
                        yield return new RectangleF(x + w, CurrentRow.Y, item, HeightRow);

                        w += item;

                    }
                    break;
                case RowAlianment.Center:
                    x = ((Width / 2) - (width.Sum() / 2)) + PaddingLeft;
                    foreach (var item in width)
                    {
                        yield return new RectangleF(x + w, CurrentRow.Y, item, HeightRow);

                        w += item;

                    }
                    break;

            }




        }

        public void DrawTable(IEnumerable<RectangleF> recArr, int rows, Graphics g, dynamic s, Pen pen, Color stringColor, StringFormat stringFormat, params string[] vs)
        {
            //g.DrawRectangle(p, x, y, width, height);
            RectangleF[][] cells = new RectangleF[rows][];
            HeightRow = 10;
            for (int i = 0; i < rows; i++)
            {
                HeightRow = 10;
                //var arr = recArr; 

                cells[i] = recArr.ToArray();
            }
            if (cells != null)
            {
                for (int yy = 0; yy < cells.Length; yy++)
                {
                    if (cells[yy] != null)
                    {
                        RectangleF[] r = cells[yy];
                        for (int xx = 0; xx < r.Length; xx++)
                        {
                            var rec = new RectangleF(r[xx].X, r[xx].Y, r[xx].Width, r[xx].Height);
                            g.DrawRectangle(pen, r[xx].X, r[xx].Y, r[xx].Width, r[xx].Height);

                            g.DrawString(s[yy].GetType().GetProperty(vs[xx]).GetValue(s[yy], null).ToString(), this.Font, new SolidBrush(stringColor), rec, stringFormat);
                        }
                    }
                }
            }
        }

        public void DrawRow(Graphics g, RectangleF[] recs, Pen pen, Color BackColor, Color ForeColor, StringFormat stringFormat, params string[] arrStrings)
        {

            for (int i = 0; i < recs.Length; i++)
            {
                g.DrawRectangle(pen, recs[i].X, recs[i].Y, recs[i].Width, recs[i].Height);
                g.FillRectangle(new SolidBrush(BackColor), recs[i]);
                g.DrawString(arrStrings[i], this.Font, new SolidBrush(ForeColor), recs[i], stringFormat);
            }

        }
        public void DrawRow(Graphics g, RectangleF[] recs, Font font, Pen pen, Color BackColor, Color ForeColor, StringFormat stringFormat, params string[] arrStrings)
        {

            for (int i = 0; i < recs.Length; i++)
            {
                g.DrawRectangle(pen, recs[i].X, recs[i].Y, recs[i].Width, recs[i].Height);
                g.FillRectangle(new SolidBrush(BackColor), recs[i]);
                g.DrawString(arrStrings[i], font, new SolidBrush(ForeColor), recs[i], stringFormat);
            }

        }
        public void DrawRow(Graphics g, Rectangle[] recs, Pen pen, Color BackColor, Color ForeColor, StringFormat stringFormat, params string[] arrStrings)
        {

            for (int i = 0; i < recs.Length; i++)
            {
                g.DrawRectangle(pen, recs[i].X, recs[i].Y, recs[i].Width, recs[i].Height);
                g.FillRectangle(new SolidBrush(BackColor), recs[i]);
                g.DrawString(arrStrings[i], this.Font, new SolidBrush(ForeColor), recs[i], stringFormat);
            }

        }
        protected void DrawString(Graphics g, string text, int FontSize, RectangleF rectangle, Color color11, StringAlignment alignment = StringAlignment.Center, StringAlignment LineAlignment = StringAlignment.Center)
        {
            g.DrawString(text, new Font(Font.Name, FontSize), new SolidBrush(color11), rectangle,
                                   new StringFormat(StringFormatFlags.DirectionRightToLeft) { Alignment = alignment, LineAlignment = LineAlignment });

        }

    }

}
