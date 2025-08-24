using EInvoice.SDK;
using EInvoice.SDK.Models.Response;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Threading;
using System.Windows.Forms;
namespace EInvoice.Forms
{
    public partial class frmStatistics : Form
    {
        private List<RecentDocument> lstResults = new List<RecentDocument>();

        public frmStatistics()
        {
            InitializeComponent();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadData();
        }
        private void LoadData()
        {


            new Thread(new ThreadStart(async () =>
            {
                this.Invoke(new Action(() =>
                {

                    this.Enabled = false;
                }));
                    lstResults = new List<RecentDocument>();
                API aPI = new API();
                int pages = Math.Ceiling(txtCount.Value / 100).ToInt();
                Sh:

                for (int i = 1; i <= pages; i++)
                {

                    var getRecentDocuments = await aPI.GetRecentDocuments(i.ToString());
                    if (getRecentDocuments == null)
                    {
                        goto Sh;
                        
                    }
                    try
                    {

                        lstResults.AddRange(getRecentDocuments.result);

                    }
                    catch
                    {

                        break;
                    }

                }


                int take = txtCount.Value.ToInt();
                this.Invoke(new Action(() =>
                {
                    var IssuerId = StaticData.Configuration.IssuerId;
                    lbValid.Text = lstResults.Take(take).Where(x => x.status == "Valid").Count().ToString();
                    lbInvalid.Text = lstResults.Take(take).Where(x => x.status == "Invalid").Count().ToString();
                    lbCancelled.Text = lstResults.Take(take).Where(x => x.cancelRequestDate!=null).Count().ToString();
                    lbRejected.Text = lstResults.Take(take).Where(x => x.rejectRequestDate != null).Count().ToString();
                    lbSubmitted.Text = lstResults.Take(take).Where(x => x.status == "Submitted").Count().ToString();

                    //
                    lbValidTotal.Text = lstResults.Take(take).Where(x => x.status == "Valid").Sum(x => x.netAmount).ToCurrency2();
                    lbValidVat.Text = lstResults.Take(take).Where(x => x.status == "Valid").Sum(x => x.total - x.netAmount).ToCurrency2();
                    lbInvalidTotal.Text = lstResults.Take(take).Where(x => x.status == "Invalid").Sum(x => x.netAmount).ToCurrency2();
                    lbInvalidVat.Text = lstResults.Take(take).Where(x => x.status == "Invalid").Sum(x => x.total - x.netAmount).ToCurrency2();
                    lbCancelledTotal.Text = lstResults.Take(take).Where(x => x.cancelRequestDate != null).Sum(x => x.netAmount).ToCurrency2();
                    lbCancelledVat.Text = lstResults.Take(take).Where(x => x.cancelRequestDate != null).Sum(x => x.total - x.netAmount).ToCurrency2();
                    lbRejectedTotal.Text = lstResults.Take(take).Where(x => x.rejectRequestDate != null).Sum(x => x.netAmount).ToCurrency2();
                    lbRejectedVat.Text = lstResults.Take(take).Where(x => x.rejectRequestDate != null).Sum(x => x.total - x.netAmount).ToCurrency2();
                    lbSubmittedTotal.Text = lstResults.Take(take).Where(x => x.status == "Submitted").Sum(x => x.netAmount).ToCurrency2();
                    lbSubmittedVat.Text = lstResults.Take(take).Where(x => x.status == "Submitted").Sum(x => x.total - x.netAmount).ToCurrency2();

                    var lst = lstResults.Take(take).Where(x => x.status == "Valid" && x.receiverId != IssuerId && x.cancelRequestDate == null).ToList();
                    lbIssuerInvoiceTotal.Text = lst.Sum(x => x.netAmount).ToCurrency2();
                    lbIssuerInvoiceVat.Text = lst.Sum(x => x.total - x.netAmount).ToCurrency2();
                    lbIssuerDTotal.Text = lst.Where(x => x.documentTypeNameSecondaryLang == "اشعار مدين").Sum(x => x.netAmount).ToCurrency2();
                    lbIssuerDVat.Text = lst.Where(x => x.documentTypeNameSecondaryLang == "اشعار مدين").Sum(x => x.total - x.netAmount).ToCurrency2();
                    lbIssuerCTotal.Text = lst.Where(x => x.documentTypeNameSecondaryLang == "اشعار دائن").Sum(x => x.netAmount).ToCurrency2();
                    lbIssuerCVat.Text = lst.Where(x => x.documentTypeNameSecondaryLang == "اشعار دائن").Sum(x => x.total - x.netAmount).ToCurrency2();



                    lst = lstResults.Take(take).Where(x => x.status == "Valid" && x.receiverId == IssuerId && x.rejectRequestDate == null).ToList();
                    lbReciverInvoiceTotal.Text = lst.Sum(x => x.netAmount).ToCurrency2();
                    lbReciverInvoiceVat.Text = lst.Sum(x => x.total - x.netAmount).ToCurrency2();
                    lbReciverDTotal.Text = lst.Where(x => x.documentTypeNameSecondaryLang == "اشعار مدين").Sum(x => x.netAmount).ToCurrency2();
                    lbReciverDVat.Text = lst.Where(x => x.documentTypeNameSecondaryLang == "اشعار مدين").Sum(x => x.total - x.netAmount).ToCurrency2();
                    lbReciverCTotal.Text = lst.Where(x => x.documentTypeNameSecondaryLang == "اشعار دائن").Sum(x => x.netAmount).ToCurrency2();
                    lbReciverCVat.Text = lst.Where(x => x.documentTypeNameSecondaryLang == "اشعار دائن").Sum(x => x.total - x.netAmount).ToCurrency2();
                    this.Enabled = true;
                    this.Refresh();
                }));

            })).Start();
        }



        private void frmStatistics_Shown(object sender, EventArgs e)
        {
            LoadData();
        }

        private void tableLayoutPanel3_CellPaint(object sender, TableLayoutCellPaintEventArgs e)
        {
            if (e.Row == 0)
                using (SolidBrush brush = new SolidBrush(Color.Gainsboro))
                    e.Graphics.FillRectangle(brush, e.CellBounds);

            //using (var pen =new Pen(Color.Gainsboro,1f))
            //{
            //    e.Graphics.DrawLine(pen,e.CellBounds.X,e.CellBounds.Bottom,e.ClipRectangle.Width,e.CellBounds.Bottom);
            //}
        }

        private void tableLayoutPanel2_CellPaint(object sender, TableLayoutCellPaintEventArgs e)
        {
            if (e.Row == 0)
                using (SolidBrush brush = new SolidBrush(Color.Gainsboro))
                    e.Graphics.FillRectangle(brush, e.CellBounds);
        }

        private void tableLayoutPanel4_CellPaint(object sender, TableLayoutCellPaintEventArgs e)
        {
            if (e.Row == 0)
                using (SolidBrush brush = new SolidBrush(Color.Gainsboro))
                    e.Graphics.FillRectangle(brush, e.CellBounds);
        }
    }
}
