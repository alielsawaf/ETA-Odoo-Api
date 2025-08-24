using CoolPrintPreview;
using Green;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace E_Invoice_System.Reports
{
    public partial class frmReportViewer : Form
    {
        public frmReportViewer()
        {
            InitializeComponent();
        }
        private PrintDocument document;

        public PrintDocument Document
        {
            get => document; set
            {
                document = value;
                printPreviewControl1.Document = value;
                printPreviewControl1.Zoom = 1.0;

            }
        }
        private void btnPrint_Click(object sender, EventArgs e)
        {
            printPreviewControl1.Document.Print();
        }

        private void frmReport_Load(object sender, EventArgs e)
        {
            //printPreviewControl1.UseAntiAlias=true;
            this.Icon = "f659".ToIcon(new Size(20, 20), Color.Red, FontAwesomeStyle.Solid);
            this.Update();
            Application.DoEvents();
            _lblPageCount.Text = string.Format("of {0}", printPreviewControl1.PageCount);
        }


        public static int GetPageCount(PrintDocument pd)
        {
            int count = 0;
            PrintController original = pd.PrintController;
            pd.PrintController = new PreviewPrintController();
            pd.PrintPage += (sender, e) => count++;
            pd.Print();
            pd.PrintController = original;
            return count;
        }
        void CommitPageNumber()
        {
            int page;
            if (int.TryParse(_txtStartPage.Text, out page))
            {
                printPreviewControl1.StartPage = page - 1;
            }
        }

        private void _btnZoom_DropDownItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
            if (e.ClickedItem == _itemActualSize)
            {
                printPreviewControl1.ZoomMode = ZoomMode.ActualSize;
            }
            else if (e.ClickedItem == _itemFullPage)
            {
                printPreviewControl1.ZoomMode = ZoomMode.FullPage;
            }
            else if (e.ClickedItem == _itemPageWidth)
            {
                printPreviewControl1.ZoomMode = ZoomMode.PageWidth;
            }
            else if (e.ClickedItem == _itemTwoPages)
            {
                printPreviewControl1.ZoomMode = ZoomMode.TwoPages;
            }
            if (e.ClickedItem == _item10)
            {
                printPreviewControl1.Zoom = .1;
            }
            else if (e.ClickedItem == _item100)
            {
                printPreviewControl1.Zoom = 1;
            }
            else if (e.ClickedItem == _item150)
            {
                printPreviewControl1.Zoom = 1.5;
            }
            else if (e.ClickedItem == _item200)
            {
                printPreviewControl1.Zoom = 2;
            }
            else if (e.ClickedItem == _item25)
            {
                printPreviewControl1.Zoom = .25;
            }
            else if (e.ClickedItem == _item50)
            {
                printPreviewControl1.Zoom = .5;
            }
            else if (e.ClickedItem == _item500)
            {
                printPreviewControl1.Zoom = 5;
            }
            else if (e.ClickedItem == _item75)
            {
                printPreviewControl1.Zoom = .75;
            }
        }

        private void btnPrinterSetup_Click(object sender, EventArgs e)
        {
            using (var dlg = new PageSetupDialog())
            {
                dlg.Document = Document;
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    // to show new page layout
                    printPreviewControl1.RefreshPreview();
                }
            }
        }

        private void _btnFirst_Click(object sender, EventArgs e)
        {
            printPreviewControl1.StartPage = 0;
        }

        private void _btnPrev_Click(object sender, EventArgs e)
        {
            printPreviewControl1.StartPage--;
        }

        private void _btnNext_Click(object sender, EventArgs e)
        {
            printPreviewControl1.StartPage++;
        }

        private void _btnLast_Click(object sender, EventArgs e)
        {
            printPreviewControl1.StartPage = printPreviewControl1.PageCount - 1;
        }

        private void _txtStartPage_Validating(object sender, CancelEventArgs e)
        {
            CommitPageNumber();
        }

        private void printPreviewControl1_StartPageChanged(object sender, EventArgs e)
        {
            var page = printPreviewControl1.StartPage + 1;
            _txtStartPage.Text = page.ToString();
        }

        #region FormMove
        bool drag;
        int mousex, mousey;


        private void panel3_MouseDown(object sender, MouseEventArgs e)
        {
            drag = true;// 'Sets the variable drag to true.

            mousex = Cursor.Position.X - this.Left; //'Sets variable mousex

            mousey = Cursor.Position.Y - this.Top; //'Sets variable mousey
        }

        private void panel3_MouseMove(object sender, MouseEventArgs e)
        {
            if (drag)
            {
                this.Top = Cursor.Position.Y - mousey;
                this.Left = Cursor.Position.X - mousex;
            }
        }

        private void btnSavePdf_Click(object sender, EventArgs e)
        {
            PrintController printController = new StandardPrintController();
            Document.PrintController = printController;
            Document.PrinterSettings.PrintToFile = true;
            Document.PrinterSettings.PrinterName = "Microsoft Print to PDF";
            Document.Print();
        }

        private void panel3_MouseUp(object sender, MouseEventArgs e)
        {
            drag = false;
        }


        #endregion

    }
}
