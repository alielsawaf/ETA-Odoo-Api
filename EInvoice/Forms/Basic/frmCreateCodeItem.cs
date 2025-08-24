using EInvoice.SDK;
using EInvoice.SDK.Model.Request;
using EInvoice.SDK.Models.Response;
using Global.BaseForms;
using Green;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace EInvoice.Forms.Basic
{
    public partial class frmCreateCodeItem : frmMaster
    {
        public frmCreateCodeItem()
        {
            InitializeComponent();
        }

        public void btnAddRow_Click(object sender, EventArgs e)
        {
            try
            {
                txtParentCode.IsEmpty();
                txtItemNameA.IsEmpty();
                txtItemCode.IsEmpty();
                dgv.Rows.Add();
                int row = dgv.RowCount - 1;
                Delete.Get(row).Style.Font = new Font(FontAwesomeStyle.Solid.ToEnumDisplay(), 12f);
                Delete.Get(row).Value = "f056".UnicodeToChar();
                string code = rbEGS.Checked ? "EGS" : "GS1";
                codeType.Get(row).Value = code;
                parentCode.Get(row).Value = txtParentCode.Text;
                itemCode.Get(row).Value = txtItemCode.Text;
                codeName.Get(row).Value = txtItemNameE.Text;
                codeNameA.Get(row).Value = txtItemNameA.Text;
                description.Get(row).Value = txtDescriptionE.Text;
                descriptionA.Get(row).Value = txtDescriptionA.Text;
                txtParentCode.Text = "";
                txtItemCode.Text = "";
                txtItemNameE.Text = "";
                txtItemNameA.Text = "";
                txtDescriptionE.Text = "";
                txtDescriptionA.Text = "";
            }
            catch (Exception)
            {


            }

        }

        private void dgv_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgv.Rows.Count == 0) return;
            if (e.ColumnIndex == dgv.CurrentRow.Cells[nameof(Delete)].ColumnIndex)
            {
                dgv.Rows.RemoveAt(Delete.Get().RowIndex);

            }
        }

        private async void btnSubmit_Click(object sender, EventArgs e)
        {
            var lst = new List<Item>();

            foreach (DataGridViewRow x in dgv.Rows)
            {
                var row = x.Index;
                var item = new Item
                {
                    activeFrom = DateTime.Now.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ssZ"),
                    codeName = codeName.Get(row).Value.ToString(),
                    parentCode = parentCode.Get(row).Value.ToString(),
                    codeNameAr = codeNameA.Get(row).Value.ToString(),
                    codeType = codeType.Get(row).Value.ToString(),
                    description = description.Get(row).Value.ToString(),
                    descriptionAr = descriptionA.Get(row).Value.ToString(),
                    itemCode = itemCode.Get(row).Value.ToString(),

                };
                lst.Add(item);
            }
            var lstItemsn = new ListItems();
            lstItemsn.items = lst;
            API api = new API();
            var respo = await api.CreateEGS(lstItemsn);
            if (respo.StatusCode == System.Net.HttpStatusCode.OK)
            {
                var s = FileJson.ReadJsonToClass<RespCreateEGS>(respo.Content);
                if (s.passedItemsCount > 0)
                {
                    Msg.Alart(AlartType.Save, $"عدد الاصناف المرسلة {s.passedItemsCount} \n تم الارسال بنجاح");

                }
                else
                {
                    MessageBox.Show(respo.Content);
                }
            }
            else
            {
                MessageBox.Show(respo.Content);
            }
        }

        private void dgv_DoubleClick(object sender, EventArgs e)
        {
            if (dgv.Rows.Count == 0) return;
            int row = dgv.CurrentRow.Index;
            txtDescriptionA.Text = descriptionA.Get(row).Value.ToString();
            txtDescriptionE.Text = description.Get(row).Value.ToString();
            txtItemCode.Text = itemCode.Get(row).Value.ToString();
            txtItemNameA.Text = codeNameA.Get(row).Value.ToString();
            txtItemNameE.Text = codeName.Get(row).Value.ToString();
            txtParentCode.Text = parentCode.Get(row).Value.ToString();


        }

        private void frmCreateCodeItem_Shown(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(StaticData.Token))
                btnSatuts.Invoke((MethodInvoker)delegate () { btnSatuts.BackgroundColor = Color.Green; });
        }

        private void frmCreateCodeItem_Load(object sender, EventArgs e)
        {

        }
    }
}
