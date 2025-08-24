using InternalDatabase.Models;
using QRCoder;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;

namespace E_Invoice_System.Reports
{
  public  class repReceipt : repBase
    {
        public repReceipt()
        {
            PageType = PageType.Receipt;
        }

        public int CountRowAtOnePage { get; set; } = 15;
        int TakeRow = 16;
        Color color1 = Color.FromArgb(72, 199, 240);
        Color color2 = Color.FromArgb(28, 176, 222);
        protected override async void Draw(PrintPageEventArgs e)
        {
            base.Draw(e);
            Pen pen = new Pen(Color.Black, 0.6f);
            CurrentRow = new RectangleF(0, 0, Width, 10);
            this.Font = new Font(this.Font.Name, 7);
            var orderId = _Id.ToInt();
            var order = await Session.UnitOfWork.Order.GetFirst(x => x.Id == orderId, "Orderdetails", "Customer", "Orderdetails.Product", "Orderdetails.TaxableItems");
            var orderDetails = order.Orderdetails;
            var client = order.Customer;
            PageCount = Math.Ceiling(orderDetails.Count().To<decimal>() / TakeRow).ToInt();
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
          
            rows = CreateRow(RowAlianment.Left, 8, GetPersentge(30));
            CurrentRow = new RectangleF(0, 0, Width, 10);
            HeightRow = 40;
            if (Session.Branch.Logo != null)
                e.Graphics.DrawImage(Session.Branch.Logo.ArrByteToImage(), rows.First());
            CurrentRow = new RectangleF(0, 45, Width, 10);
            
            rows = DrawCorparations(e, pen, order);
            rows = DrawClient(e, pen, client);

            HeightRow = 10;
            pen.Color = Color.FromArgb(80, 80, 80);
            pen.Width = 0.4f;
            HeightRow = 8;
            pen.Color = color2;
            rows = CreateRow(RowAlianment.Center, 0, GetPersentge(17f), GetPersentge(17f), GetPersentge(17f), GetPersentge(10f), GetPersentge(35));
            DrawRow(e.Graphics, rows.ToArray(), pen, color2, Color.White, new StringFormat() { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center },
                "الصافي", "الضريبة", "السعر", "كمية", "الصنف");
            e.HasMorePages = false;
            pen.Color = Color.FromArgb(80, 80, 80);
            pen.Width = 0.4f;
            foreach (var item in orderDetails.Skip(TakeRow * PageNumber).Take(TakeRow).ToList())
            {

                HeightRow = 8;
                DrawRow(e.Graphics, rows.ToArray(), pen, Color.Gainsboro, Color.Black, new StringFormat(StringFormatFlags.DirectionRightToLeft) { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center },
               item.Net.ToCurncey(), item.TaxableItems.Sum(x=>x.amount).ToCurncey(), item.Price.ToCurncey(), item.Qty.ToString(), $"{item.Product.Name} - {item.Product.InternalId}");


            }
            PageNumber++;
            if (orderDetails.Count() > TakeRow * (PageNumber))
            {
                if (PageType != PageType.Receipt)
                {
                    e.HasMorePages = true;
                    goto Sh;
                }
            }
            pen.Color = color1;
            //HeightRow = 5;
            HeightRow = 0.5f;
            HeightRow = 8;
            //rows = CreateRow(RowAlianment.Center, 0, GetPersentge(25).ToInt(), GetPersentge(25).ToInt());
            DrawRow(e.Graphics, rows.Take(2).ToArray(), pen, color1, Color.White, new StringFormat(StringFormatFlags.DirectionRightToLeft) { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center },
             order.NetTotal.ToCurncey(), "الصافي");


            if (orderDetails.Sum(x=>x.DiscountAmount) != 0)
            {

                HeightRow = 8;
                DrawRow(e.Graphics, rows.Take(2).ToArray(), pen, color1, Color.White, new StringFormat(StringFormatFlags.DirectionRightToLeft) { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center },
                 orderDetails.Sum(x => x.DiscountAmount).ToCurncey(), "الخصم");
               
            }

            HeightRow = 8;
            DrawRow(e.Graphics, rows.Take(2).ToArray(), pen, color1, Color.White, new StringFormat(StringFormatFlags.DirectionRightToLeft) { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center },
             orderDetails.Sum(x => x.TaxableItems.Sum(d=>d.amount)).ToCurncey(), "الضريبة");
            pen.Color = color2;
            HeightRow = 0.5f;
            HeightRow = 8;
            DrawRow(e.Graphics, rows.Take(2).ToArray(), pen, color2, Color.White, new StringFormat(StringFormatFlags.DirectionRightToLeft) { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center },
                      order.Total.ToCurncey(), "الاجمالي");
            pen.Color = Color.White;
            rows = CreateRow(RowAlianment.Center, 0, GetPersentge(50));
           HeightRow = 4;
            HeightRow = 40;
            var generator = new QRCodeGenerator();
            var dateTimeIssued = Convert.ToDateTime(order.Date).ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ssZ");
            var qrCode = QrCode(order.UUId, dateTimeIssued);
            qrCode += $"#Total:{order.Total},IssuerRIN:{StaticData.Configuration.IssuerId}";
            var qrCodeData = generator.CreateQrCode(qrCode, QRCodeGenerator.ECCLevel.Q);
            var code = new QRCode(qrCodeData);
            e.Graphics.DrawImage(code.GetGraphic(20), rows.First());
            HeightRow = -10;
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

        private IEnumerable<RectangleF> DrawClient(PrintPageEventArgs e, Pen pen, Customer client)
        {
            IEnumerable<RectangleF> rows = CreateRow(RowAlianment.Center, 0, GetPersentge(80));
            pen.Color = color2;
            HeightRow = 10;
            DrawRow(e.Graphics, rows.ToArray(), pen, color2, Color.White, new StringFormat(StringFormatFlags.MeasureTrailingSpaces) { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center }, "المشتري");
            rows = CreateRow(RowAlianment.Center, 0, GetPersentge(30f), GetPersentge(25f), GetPersentge(25f));
            pen.Color = Color.DarkGray;
            pen.Width = 0.4f;
            HeightRow = 10;
            DrawRow(e.Graphics, rows.ToArray(), pen, Color.Gainsboro, Color.FromArgb(80, 80, 80), new StringFormat() { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Near }
       , ""/*"Name"*/, "Tax.NO", "Tel");
           
            DrawRow(e.Graphics, rows.ToArray(), new Font(this.Font.Name, 6, FontStyle.Bold, GraphicsUnit.Point), pen, Color.Transparent, Color.Black, new StringFormat( StringFormatFlags.FitBlackBox) { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Far }
            , client.Name, client.RegistrationNumber, client.Phone);
            rows = CreateRow(RowAlianment.Center, 0, GetPersentge(80));
            pen.Color = Color.DarkGray;
            pen.Width = 0.4f;
            HeightRow = 10;
            DrawRow(e.Graphics, rows.ToArray(), pen, Color.Gainsboro, Color.Black, new StringFormat(StringFormatFlags.MeasureTrailingSpaces) { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center },
                $"{client.Governate } - {client.RegionCity} - {client.Street}");
            return rows;
        }

        private IEnumerable<RectangleF> DrawCorparations(PrintPageEventArgs e, Pen pen, Order order)
        {
            IEnumerable<RectangleF> rows = CreateRow(RowAlianment.Center, 0, GetPersentge(80));
            pen.Color = color2;
            HeightRow = 10;
            DrawRow(e.Graphics, rows.ToArray(), pen, color2, Color.White, new StringFormat(StringFormatFlags.MeasureTrailingSpaces) { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center }, order.InvoiceType.ToEnumDescription());
            rows = CreateRow(RowAlianment.Center, 0, GetPersentge(40f), GetPersentge(40f));
            pen.Color = Color.DarkGray;
            pen.Width = 0.4f;
            HeightRow = 10;

            DrawRow(e.Graphics, rows.ToArray(), pen, Color.Gainsboro, Color.FromArgb(80, 80, 80), new StringFormat() { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Near }
        , "Date", "Invoice No");

            DrawRow(e.Graphics, rows.ToArray(), new Font(this.Font.Name, 8, FontStyle.Bold, GraphicsUnit.Point), pen, Color.Transparent, Color.Black, new StringFormat() { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Far }
            , order.Date.ToDateFormate(), order.InvoiceId);
            rows = CreateRow(RowAlianment.Center, 0, GetPersentge(80));
            pen.Color = Color.DarkGray;
            pen.Width = 0.4f;
           
            return rows;
        }

        private string QrCode(string uuid, string ReceiptDateAndTime)
        {
            return $"{StaticData.Host}/receipts/search/{uuid}/share/{ReceiptDateAndTime}".Replace("api.", "");
        }
    }
}
