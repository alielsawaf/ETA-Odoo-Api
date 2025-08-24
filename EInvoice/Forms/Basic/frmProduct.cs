using EInvoice.SDK;
using EInvoice.SDK.Model.Response;
using EInvoice.SDK.Models.Request;
using Global.BaseForms;
using Global.Helper;
using InternalDatabase.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EInvoice.Forms.Basic
{
    public partial class frmProduct : frmBaseAdd<Product>
    {
        public frmProduct()
        {
            InitializeComponent();
        }
        public override async Task Save()
        {


            var entity = new Product
            {
                InternalId = txtInternalid.Text,
                DescaraptionEnglish = txtDescaraptionEnglish.Text,
                ItemCode = txtItemCode.Text,
                UnitCode = cbUnitCodes.SelectedValue.ToString(),
                Price = txtPrice.Text.ToDecimal(),
                Name = txtName.Text,
                Barcode = txtBarcode.Text,
            };
            await Session.UnitOfWork.Product.Add(entity);
            await base.Save();
        }
        public override async Task Update()
        {

            Current.InternalId = txtInternalid.Text;
            Current.DescaraptionEnglish = txtDescaraptionEnglish.Text;
            Current.ItemCode = txtItemCode.Text;
            Current.UnitCode = cbUnitCodes.SelectedValue.ToString();
            Current.Price = txtPrice.Text.ToDecimal();
            Current.Name = txtName.Text;
            Current.Barcode = txtBarcode.Text;

            await Session.UnitOfWork.Product.Update(Current);
            await base.Update();
        }
        public override async Task LoadData()
        {
            await base.LoadData();

            cbUnitCodes.DataSource = Session.UnitTypes;
            cbUnitCodes.DisplayMember = "Desc_en";
            cbUnitCodes.ValueMember = "Code";

            var lst = await Session.UnitOfWork.Product.GetAll();
            lstOfEntity = new BindingList<Product>(lst.Where(x => !string.IsNullOrWhiteSpace(x.Name) && !string.IsNullOrWhiteSpace(x.ItemCode)).ToList());
            Session.Products = lst.ToList();
            dgv.DataSource = lstOfEntity;
            dgv.Columns.Add(new DataGridViewColumn { CellTemplate = new DataGridViewTextBoxCell(), DataPropertyName = nameof(Current.Name), HeaderText = "الاسم" });
            dgv.Columns.Add(new DataGridViewColumn { CellTemplate = new DataGridViewTextBoxCell(), DataPropertyName = nameof(Current.ItemCode), HeaderText = "كود الصنف" });

            txtName.Focus();
        }
        public override void GetData()
        {
            base.GetData();
            txtName.Text = Current.Name;
            txtInternalid.Text = Current.InternalId;
            txtPrice.Text = Current.Price.ToString();
            cbUnitCodes.SelectedValue = Current.UnitCode;
            txtDescaraptionEnglish.Text = Current.DescaraptionEnglish;
            txtItemCode.Text = Current.ItemCode;
            txtBarcode.Text = Current.Barcode;
        }
        public override void Validation()
        {

            txtName.IsEmpty();
            cbUnitCodes.IsEmpty();
            txtItemCode.IsEmpty();
            txtInternalid.IsEmpty();

            base.Validation();
        }
        public override void New()
        {
            base.New();
            var last = Session.Products.LastOrDefault();
            int internaid = 1;
            if (last != null)
                internaid = last.Id + 1;

            txtInternalid.Text = internaid.ToString();

            txtName.Focus();
        }
        public override void Search()
        {
            dgv.DataSource = lstOfEntity.Where(x => x.Name.ToLower().Contains(txtSearch.Text.ToLower()) || x.ItemCode.ToLower().Contains(txtSearch.Text.ToLower())).ToList();
            base.Search();
        }
        public override async Task ImportFromTaxAuthority()
        {
            API aPI = new API();
            string codetype = "EGS";
            int count = 0;
        SH:
            var SearchPublishedCodes = await aPI.SearchPublishedCodes("1", codetype);
            if (SearchPublishedCodes == null)
            {
                Msg.Alart(AlartType.help, "حاول بعد قليل هناك تاخير من مصلحة الضرائب");
                return;
            }

            count += await AddListFromProducts(SearchPublishedCodes);
            var pageCount = SearchPublishedCodes.metadata.totalPages;
            if (pageCount > 1)
                for (int i = 2; i <= pageCount; i++)
                {
                    SearchPublishedCodes = await aPI.SearchPublishedCodes(i.ToString(), codetype);
                    count += await AddListFromProducts(SearchPublishedCodes);
                }


            if (codetype == "EGS")
            {
                codetype = "GS1";
                goto SH;
            }


            await LoadData();
            Msg.Alart(AlartType.Save, $"تم اضافة عدد {count} صنف");
            //base.ImportFromTaxAuthority();
        }
        private async Task<int> AddListFromProducts(SDK.Model.Response.SearchPublishedCodes SearchPublishedCodes)
        {
            if (SearchPublishedCodes != null)
            {

                var newlstProducts = SearchPublishedCodes.result.Select(MappingProducts()).ToList();
                var lst = newlstProducts.Where(x => !Session.Products.Any(d => d.Name == x.Name && x.ItemCode == d.ItemCode )).ToList();
                if (lst.Count == 0) return 0;
                await Session.UnitOfWork.Product.Add(lst);

                return lst.Count;
            }
            else
            {
                return 0;
            }
        }

        private static Func<Result, Product> MappingProducts()
        {
            return x => new Product
            {
                Name = Validations.HasArabicCharacters(x.codeNameSecondaryLang) ? x.codeNameSecondaryLang : x.codeNamePrimaryLang,
                InternalId = x.codeID.ToString(),
                ItemCode = string.IsNullOrWhiteSpace(x.codeLookupValue) ? x.itemCode : x.codeLookupValue,
                DescaraptionEnglish = x.codeDescriptionPrimaryLang,
                UnitCode = Validations.CheckUnitType(x.codeTypeName)
            };
        }

       
    }
}
