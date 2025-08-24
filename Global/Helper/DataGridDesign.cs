using System;
using System.Drawing;
using System.Windows.Forms;

namespace Global.Helper
{
    public class DataGridDesign
    {
        public static void FormetCellStatus(DataGridView dgv, string cellName = "Status")
        {
            try
            {
                if (dgv == null) return;
                dgv.CellFormatting += (o, e) =>
                {
                    var cell = dgv.Rows[e.RowIndex].Cells[cellName];
                    var status = OrderGlobleServices.GetInvoicePostedStaus(cell.Value.ToString());
                    Color color = Color.Black;
                    switch (status)
                    {
                        case InvoiceStatus.Valid:
                            color = Color.LimeGreen;
                            break;
                        case InvoiceStatus.Submitted:
                            color = Color.Blue;
                            break;
                        case InvoiceStatus.Invalid:
                            color = Color.FromArgb(216, 59, 1);
                            break;
                        case InvoiceStatus.Cancelled:
                            color = Color.Gray;
                            break;
                        case InvoiceStatus.Rejected:
                            break;
                        case InvoiceStatus.NotAsync:
                            break;
                        case InvoiceStatus.NotContent:
                            break;
                        default:
                            break;
                    }
                    cell.Style.ForeColor = color;
                    cell.Style.SelectionForeColor = color;
                    cell.Style.SelectionBackColor = Color.White;
                };
            }
            catch (Exception)
            {

            }


        }

        public static void RightClickSelected(DataGridView dgv)
        {
            try
            {
                if (dgv == null) return;
                dgv.MouseDown += (o, e) =>
                {
                    if (e.Button == MouseButtons.Right)
                    {
                        var hti = dgv.HitTest(e.X, e.Y);
                        dgv.ClearSelection();
                        dgv.Rows[hti.RowIndex].Selected = true;
                        dgv.CurrentCell = dgv.Rows[hti.RowIndex].Cells[hti.ColumnIndex];
                        dgv.CurrentCell.Selected = true;
                    }
                };

            }
            catch (Exception)
            {

            }
        }

        public static void DesignDataGridView(DataGridView dgv)
        {
            var fontName = "Changa";
            dgv.BackgroundColor = Color.White;
            dgv.RowHeadersVisible = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dgv.AllowUserToResizeColumns = true;
            dgv.EnableHeadersVisualStyles = false;
            dgv.CellBorderStyle= DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.ColumnHeadersBorderStyle=  DataGridViewHeaderBorderStyle.None;
            dgv.RowHeadersBorderStyle=  DataGridViewHeaderBorderStyle.Single;
            dgv.GridColor = Color.FromArgb(28, 176, 222);
            var columnHeader = dgv.ColumnHeadersDefaultCellStyle;
            columnHeader.BackColor = Color.FromArgb(66, 113, 153);
            columnHeader.ForeColor = Color.White;
            columnHeader.SelectionForeColor = Color.White;
            columnHeader.SelectionBackColor = Color.FromArgb(66, 113, 153);
            columnHeader.Font = new Font(fontName, 10, FontStyle.Regular);
            columnHeader.Alignment = DataGridViewContentAlignment.MiddleCenter;
            columnHeader.Padding = new Padding(5, 0, 5, 5);
            dgv.ColumnHeadersHeight = 35;

            var RowsCellStyle = dgv.RowsDefaultCellStyle;
            RowsCellStyle.BackColor = Color.White;
            RowsCellStyle.ForeColor = Color.Black;
            RowsCellStyle.SelectionForeColor = Color.White;
            RowsCellStyle.SelectionBackColor = Color.FromArgb(28, 176, 222);
            RowsCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            RowsCellStyle.Font = new Font(fontName, 10, FontStyle.Regular);
            dgv.RowTemplate.MinimumHeight = 35;
            dgv.RowTemplate.Height = 40;

            var AlternatingRowsDefaultCellStyle = dgv.AlternatingRowsDefaultCellStyle;
            AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240);
            AlternatingRowsDefaultCellStyle.ForeColor = Color.Black;
            AlternatingRowsDefaultCellStyle.SelectionForeColor = Color.White;
            AlternatingRowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(28, 176, 222);
            AlternatingRowsDefaultCellStyle.Font = new Font(fontName, 10, FontStyle.Regular);
            AlternatingRowsDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        }



    }
}
