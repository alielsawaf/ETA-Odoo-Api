using Global.Helper;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Global.BaseForms
{
    public partial class frmSummaryAfterSand : frmMaster
    {
        public frmSummaryAfterSand()
        {
            InitializeComponent();
        }



        private void dgvAccept_DataSourceChanged(object sender, EventArgs e)
        {
            if (dgvAccept.DataSource == null) return;
            var lst = dgvAccept.RowCount;
            lbAcceptCount.Text = lst.ToString();
        }

        private void dgvRejected_DataSourceChanged(object sender, EventArgs e)
        {
            if (dgvRejected.DataSource == null) return;
            var lst = dgvRejected.RowCount;
            lbRejectCount.Text = lst.ToString();
        }


        private void frmSummaryAfterSand_Load(object sender, EventArgs e)
        {
            DataGridDesign.FormetCellStatus(dgvAccept);
            DataGridDesign.DesignDataGridView(dgvAccept);
            DataGridDesign.RightClickSelected(dgvAccept);
            DataGridDesign.DesignDataGridView(dgvRejected);
            dgvAccept.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRejected.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private async void btnExportExcelAccept_Click(object sender, EventArgs e)
        {
            if (dgvAccept.RowCount == 0) return;
            var isExport = await EPPlusExcelManger.ExportExcel("الفواتير المقبلة", dgvAccept.DataSource as List<DocumentSummaryModel>);
            if (isExport)
                Msg.Alart(AlartType.Save, "تم التصدير بنجاح");
        }

        private async void btnExportExceRejected_Click(object sender, EventArgs e)
        {
            if (dgvRejected.RowCount == 0) return;
            var isExport = await EPPlusExcelManger.ExportExcel("الفواتير المرفوضة", dgvRejected.DataSource as List<DocumentSummaryModel>);
            if (isExport)
                Msg.Alart(AlartType.Save, "تم التصدير بنجاح");
        }
    }
    public class DocumentSummaryModel
    {
        public string InvoiceId { get; set; }
        public string UUID { get; set; }
        public string SubmissionUUID { get; set; }
        public string PublicUrl { get; set; } = "";
        public InvoiceStatus Status { get; set; } = InvoiceStatus.Submitted;
        public string DateTimeIssued { get; set; }
        public string Errors { get; set; }
    }
}
