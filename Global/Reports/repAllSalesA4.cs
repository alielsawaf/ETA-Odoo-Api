using InternalDatabase.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace E_Invoice_System.Reports
{
    class repAllSalesA4 : repBase
    {
        public repAllSalesA4()
        {
            //PageType = Info.Setting.PageType;
        }

        public int CountRowAtOnePage { get; set; } = 15;
        int TakeRow = 22;
        Color color1 = Color.FromArgb(72, 199, 240);
        Color color2 = Color.FromArgb(28, 176, 222);
        protected override  void Draw(PrintPageEventArgs e)
        {
            base.Draw(e);
            Pen pen = new Pen(Color.Black, 0.6f);
            CurrentRow = new RectangleF(0, 0, Width, 10);
            this.Font = new Font(this.Font.Name, 7);

            var lst1 = orders.Select(x =>
             new { Id = x.Id, ClientName = x.Client.Name, Total = x.Total, Vat = x.Vat, Date = x.Date.ToDateFormate(), Net = x.Net, Amount=x.Amount }).ToList();
            PageCount = Math.Ceiling(lst1.Count().To<decimal>() / TakeRow).ToInt();

            HeightRow = 40;
            var rows = CreateRow(RowAlianment.Left, 8, 40f);

            //e.Graphics.DrawImage(Properties.Resources.Presentation1, CurrentRow);

            CurrentRow = new RectangleF(0, 0, Width, 10);
            HeightRow = 10;
            rows = CreateRow(RowAlianment.Right, 8, GetPersentge(75));
            DrawString(e.Graphics, Session.Branch.Name, 10, rows.First(), Color.Black, StringAlignment.Near, StringAlignment.Center);
            HeightRow = 2;
            HeightRow = 30;
            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.AppendLine($"Adderss:{Session.Branch.Address}");
            stringBuilder.AppendLine($"Tel:{Session.Branch.Phone1}-{Session.Branch.Phone2}-{Session.Branch.Phone3} Fax:{Session.Branch.Fax}");
            stringBuilder.AppendLine($"Email:{Session.Branch.Email}");
            stringBuilder.AppendLine($"CR Number:{Session.Branch.RegistrationNumber}-VAT:{Session.Branch.TaxNumber}");

            e.Graphics.DrawString(stringBuilder.ToString(),
               new Font(this.Font.Name, 8), Brushes.Black, rows.First(),
                new StringFormat() { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Near });

            CurrentRow = new RectangleF(0, 45, Width, 10);
            //rows = DrawCorparations(e, pen, order);
            //CurrentRow = new RectangleF(0, 45, Width, 10);
            //rows = DrawClient(e, pen, client);

            HeightRow = 10;
            pen.Color = Color.FromArgb(80, 80, 80);
            pen.Width = 0.4f;
            pen.Color = color2;
            rows = CreateRow(RowAlianment.Center, 0, GetPersentge(15f), GetPersentge(15f), GetPersentge(15f), GetPersentge(30f), GetPersentge(15f));
            DrawRow(e.Graphics, rows.ToArray(), pen, color2, Color.White, new StringFormat() { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center },
                "الصافي", "الضريبة", "الاجمالي", "الحساب", "التاريخ");
            e.HasMorePages = false;
            pen.Color = Color.FromArgb(80, 80, 80);
            pen.Width = 0.4f;
            foreach (var item in lst1.Skip(TakeRow * PageNumber).Take(TakeRow).ToList())
            {

                HeightRow = 8;
                DrawRow(e.Graphics, rows.ToArray(), pen, Color.Gainsboro, Color.Black, new StringFormat(StringFormatFlags.DirectionRightToLeft) { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center },
               item.Net.ToCurncey2(), item.Vat.ToCurncey2(), item.Total.ToCurncey2(), item.ClientName, item.Date);


            }
            PageNumber++;
            if (lst1.Count() > TakeRow * (PageNumber))
            {
                if (PageType != PageType.Reciept)
                {
                    e.HasMorePages = true;
                    goto Sh;
                }
            }
            pen.Color = color1;
            //HeightRow = 5;
            HeightRow = 0.5f;
            HeightRow = 8;
           
            DrawRow(e.Graphics, rows.Take(2).ToArray(), pen, color1, Color.White, new StringFormat(StringFormatFlags.DirectionRightToLeft) { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center },
             orders.Sum(x=>x.Vat).ToCurncey2(), "الضريبة");
            pen.Color = color2;
            HeightRow = 0.5f;
            HeightRow = 8;
            DrawRow(e.Graphics, rows.Take(2).ToArray(), pen, color2, Color.White, new StringFormat(StringFormatFlags.DirectionRightToLeft) { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center },
                      orders.Sum(x => x.Total).ToCurncey2(), "الاجمالي");

        //HeightRow = 10;
        //HeightRow = -(HeightRow * 3);

        Sh:
            if (PageType == PageType.A4)
            {
                FooterA4(e);

            }
            else
            {
                FooterReciept(e);
            }
            if (PageNumber == PageCount)
            {
                PageNumber = 0;
            }
        }
       List<Order > orders = new List<Order>();
        public void Preview(List<Order> orders)
        {
            this.orders = orders;

            var frm = new frmReportViewer();
            frm.WindowState = FormWindowState.Maximized;
            frm.StartPosition = FormStartPosition.CenterScreen;
            frm.Owner = Application.OpenForms[0];
            frm.Document = pd;
            frm.Show();
        }
    }
}
