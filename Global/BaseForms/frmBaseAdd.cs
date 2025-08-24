using InternalDatabase.DataAccess;
using OfficeOpenXml;
using System;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Global.BaseForms
{

    public partial class frmBaseAdd<T> : frmMaster where T : class, new()
    {
        private T current;

        public frmBaseAdd()
        {
            InitializeComponent();
            //this.Load += FrmBaseForm_Load;
        }

        private async void FrmBaseForm_Load(object sender, EventArgs e)
        {
            if (!DesignMode)
            {
                //dgv.AutoGenerateColumns = false;
                if (Current == null)
                {
                    await LoadData();
                    Current = null;
                }
                  

            }
        }



        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public T Current
        {
            get => current;
            set
            {
                current = value;

                if (value != null)
                {

                    btnSave.Text = "تعديل";
                    GetData();

                }
                else
                {

                    New();
                }
            }
        }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public BindingList<T> lstOfEntity { get; set; }
        public virtual Task Save()
        {
            return Task.CompletedTask;
        }
        public new virtual Task Update()
        {
            return Task.CompletedTask;

        }
        public virtual void GetData()
        {
        }
        public virtual void Validation()
        {

        }
        public virtual Task LoadData()
        {
            //dgv.DataSource = Modles;
            dgv.AutoGenerateColumns = false;
            if (dgv.DataSource == null)
            {
                return Task.CompletedTask;
            }
            else
            {

                dgv.Columns.Clear();
                return Task.CompletedTask;
            }
        }




        public override string Text { get => base.Text; set { base.Text = value; } }

        public virtual void New()
        {
            splitContainer1.Panel2.ClearText();
            btnSave.Text = "حفظ";
            current = null;
        }
        public virtual void Search()
        {
            //lstOfEntity.ResetBindings();
        }

        protected override async void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.KeyCode == Keys.F2) btnSave.PerformClick();
            if (e.Control && e.KeyCode == Keys.N) btnNew.PerformClick();
            if (e.Control && e.KeyCode == Keys.S) txtSearch.Focus();
            if (dgv.Rows.Count == 0) return;
            if (e.KeyCode == Keys.F3)
            {
                try
                {

                    SelectItemToUpdate();
                }
                catch (Exception)
                {

                }
            }
            if (e.KeyCode == Keys.Delete) await DeleteOne();
        }
        private void SelectItemToUpdate()
        {
            if (dgv.RowCount == 0 && btnUpdate.Enabled) return;
            var one = dgv.CurrentRow.DataBoundItem as T;
            Current = one;

        }
        private async Task DeleteOne()
        {
            if (dgv.RowCount == 0) return;
            if (Msg.MsgBoxResult("هل تريد الحذف بالفعل"))
            {
                var one = dgv.CurrentRow.DataBoundItem as T;
                ((dynamic)one).RowStatus = RowStatus.Delete;
                UnitOfWork.db.Set<T>().Update(one);
                await UnitOfWork.db.SaveChangesAsync();

                lstOfEntity.Remove(one);
                lstOfEntity.ResetBindings();
                Search();
            }
        }
        private int splitContainer1Panel1 { get; set; }
        private int splitContainer1Panel2 { get; set; }
        private void toolStripGreenToggleCustom1_Click(object sender, EventArgs e)
        {
            if (!toolStripGreenToggleCustom1.Checked)
            {

                splitContainer1.Width = splitContainer1Panel1 + splitContainer1Panel2;
                splitContainer1.Panel1Collapsed = false;
                splitContainer1.Panel1.Show();
            }
            else
            {

                splitContainer1Panel1 = splitContainer1.Panel1.Width;
                splitContainer1Panel2 = splitContainer1.Panel2.Width;
                splitContainer1.Panel1Collapsed = true;
                splitContainer1.Panel1.Hide();
            }

        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            Search();
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                Validation();
                if (Current == null)
                {
                    await Save();
                    Msg.Alart(AlartType.Save);
                }
                else
                {
                    await Update();
                    Msg.Alart(AlartType.Update);
                }
                await LoadData();
                New();
            }
            catch (Exception ex)
            {

                Msg.Alart(AlartType.Error, ex.Message);
            }
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            New();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            SelectItemToUpdate();
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            await DeleteOne();
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            try
            {


                if (lstOfEntity.Count == 0) return;
                SaveFileDialog open = new SaveFileDialog();
                open.FileName = Text;
                open.Filter = $"{Text} Doc (*.xlsx)|*.xlsx";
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
                        var ws = ep.Workbook.Worksheets.Add($"List Of {Text}");

                        var range = ws.Cells["A1"].LoadFromCollection(lstOfEntity.ToList(), true);
                        ws.DeleteColumn(ws.Cells["1:1"].First(c => c.Value.ToString() == "Id").Start.Column);
                        ws.DeleteColumn(ws.Cells["1:1"].First(c => c.Value.ToString() == "RowStatus").Start.Column);
                        ws.DeleteColumn(ws.Cells["1:1"].First(c => c.Value.ToString() == "UserId").Start.Column);
                        ws.DeleteColumn(ws.Cells["1:1"].First(c => c.Value.ToString() == "RegistrationTaxFlag").Start.Column);

                        range.AutoFitColumns();

                        ep.Save();
                    }
                    Msg.Alart(AlartType.Save, "تم التصدير بنجاح");
                }
            }
            catch (Exception ex)
            {

                Msg.Alart(AlartType.Error, ex.Message);

            }
        }

        private async void btnImport_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog open = new OpenFileDialog();
                open.Filter = $"List Of {Text} Doc (*.xlsx)|*.xlsx";
                if (open.ShowDialog() == DialogResult.OK)
                {
                    if (!Msg.MsgBoxResult("هل تريد بالفعل الاستراجاع"))
                    {
                        return;
                    }
                    ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;
                    FileInfo file = new FileInfo(open.FileName);

                    using (var package = new ExcelPackage(file))
                    {
                        var workbook = package.Workbook;

                        var lst = workbook.Worksheets[0].ConvertSheetToObjects<T>().ToList();
                        UnitOfWork.db.Set<T>().AddRange(lst);
                        await UnitOfWork.db.SaveChangesAsync();
                        Msg.Alart(AlartType.Save, "تم الاسترجاع بنجاح");

                    }
                    await LoadData();
                }
            }
            catch (Exception ex)
            {

                Msg.Alart(AlartType.Error, ex.Message);
            }
        }

        public virtual async Task ImportFromTaxAuthority()
        {
            await LoadData();
            Msg.Alart(AlartType.Save, "تمت الاضافة بنجاح");
        }
        private async void btnImportFromTaxAuthority_Click(object sender, EventArgs e)
        {
            try
            {
                btnImportFromTaxAuthority.Enabled = false;
                await ImportFromTaxAuthority();
                btnImportFromTaxAuthority.Enabled = true;
            }
            catch 
            {

            }
            btnImportFromTaxAuthority.Enabled = true;
        }

        private void dgv_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            SelectItemToUpdate();
        }

        private void dgv_DataSourceChanged(object sender, EventArgs e)
        {
            if (dgv.DataSource != null)
            {
                txtCount.Text = lstOfEntity.Count.ToString();
            }
        }

    }
}
