using EInvoice.Forms.Basic;
using EInvoice.Forms.ShowInvoice;
using EInvoice.Manager;
using EInvoice.SDK.Model.Request;
using EInvoice.Services;
using Global.BaseForms;
using Global.CodeTypesModel;
using Global.Helper;
using Global.Models;
using InternalDatabase.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EInvoice.SandInvoice
{
    public partial class frmCreateInvoice : frmMaster
    {

        public frmCreateInvoice()
        {
            InitializeComponent();
            this.Load += FrmBaseSand_Load;

        }
        BindingList<InvoiceExternal> Invoices = new BindingList<InvoiceExternal>();

        private Order current = null;

        public Order Current
        {
            get { return current; }
            set
            {
                current = value;

            }
        }
        private void GetData(Order order, InvoiceType invoiceType)
        {

            foreach (var item in order.Orderdetails)
            {
                var productId = item.ProductId;
                var products = Session.Products.FirstOrDefault(x => x.Id == productId);
                if (products == null) return;

                Invoices.Add(new InvoiceExternal
                {
                    SalesPrice = item.Price,
                    Qty = item.Qty,
                    InvoiceId = order.InvoiceId,
                    Currency = order.Currency,
                    ExchangeRate = order.ExchangeRate,
                    Customer = order.Customer.Name,
                    CustomerTaxRegistration = order.Customer.RegistrationNumber,
                    CustomerBuildingNumber = order.Customer.BuildingNumber,
                    CustomerCountry = order.Customer.Country,
                    CustomerGovernate = order.Customer.Governate,
                    CustomerPhone = order.Customer.Phone,
                    CustomerRegionCity = order.Customer.RegionCity,
                    CustomerStreet = order.Customer.Street,
                    Date = order.Date,
                    InvoiceType = order.InvoiceType,
                    ItemCode = products.ItemCode,
                    ItemId = products.InternalId,
                    ExtraInvoiceDiscount = order.ExtraInvoiceDiscount,
                    ItemName = string.IsNullOrWhiteSpace(item.ProductName) ? products.Name : item.ProductName,
                    PurchaseOrderDescription = order.PurchaseOrderDescription,
                    PurchaseOrderReference = order.PurchaseOrderReference,
                    SalesOrderDescription = order.SalesOrderDescription,
                    SalesOrderReference = order.SalesOrderReference,
                    TaxsLine = item.TaxableItems.ToList().Select(x => new TaxLine { TaxType = x.taxType, TaxSubType = x.subType, Value = x.rate > 0 ? x.rate : x.amount }).ToList(),
                    DiscountAmount = item.DiscountAmount,
                    DiscountPercent = item.DiscountPercentage,
                    ItemsDiscountAfterTax = item.DiscountAfterTax,
                   
                });
            }
            txtInvoiceId.Text = order.InvoiceId;
            txtBankAccountIBAN.Text = order.BankAccountIBAN;
            txtBankAccountNo.Text = order.BankAccountNo;
            txtBankName.Text = order.BankName;
            txtBankAddress.Text = order.BankAddress;
            txtSwiftCode.Text = order.SwiftCode;
            txtPaymentTerms.Text = order.PaymentTerms;

            txtPurchaseOrderDescription.Text = order.PurchaseOrderDescription;
            txtPurchaseOrderReference.Text = order.PurchaseOrderReference;
            txtSalesOrderDescription.Text = order.SalesOrderDescription;
            txtSalesOrderReference.Text = order.SalesOrderReference;
            txtProformaInvoiceNumber.Text = order.  ProformaInvoiceNumber;

            txtApproach.Text= order.Approach;   
            txtGrossWeight.Text=order.GrossWeight.ToString();
            txtNetWeight.Text= order.NetWeight.ToString();  
            txtPackaging.Text=order.Packaging;
            txtDeliveryTerms.Text = order.DeliveryTerms;
            txtExportPort.Text = order.ExportPort;
            if (DateTime.TryParse( order.DateValidity, out DateTime date))
            {
            txtDateValidity.Value= date;   

            }
            cbcountryOfOrigin.SelectedValue = order.CountryOfOrigin;

            txtCustomer.SelectedItem = order.Customer;
            cbInvoiceType.SelectedIndex = invoiceType.ToInt();
            var branch = Session.Branches.FirstOrDefault(x => x.BranchID == order.StoreId);
            if (branch != null)
                cbBranches.SelectedItem = branch;
            Invoices.ResetBindings();
            Sum();

        }

        private void FrmBaseSand_Load(object sender, EventArgs e)
        {
            DataGridDesign.DesignDataGridView(dgvRow);
            DataGridDesign.RightClickSelected(dgvRow);
            DataGridDesign.DesignDataGridView(dgvTax);
            DataGridDesign.RightClickSelected(dgvTax);
            dgvRow.AutoGenerateColumns = false; 
            if (Current == null)
            {

                LoadData();
                btnGenarateInvoiceId.PerformClick();

            }
            else if (Current != null)
            {
                GetData(Current, Current.InvoiceType);
            }
        }

        public virtual void LoadData()
        {
            cbTaxType.DataSource = Session.TaxTypes;
            cbTaxType.DisplayMember = "Desc_ar";
            cbTaxType.ValueMember = "Code";
            cbTaxSubType.DisplayMember = "Desc_ar";
            cbTaxSubType.ValueMember = "Code";
            cbCustomerType.FillCompoBoxFromEunm<CustomerType>(false);

            cbBranches.DataSource = Session.Branches.ToList();
            cbBranches.DisplayMember = "Name";
            cbBranches.ValueMember = "Id";
            cbBranches.SelectedItem = Session.Branch;

            txtProduct.DataSource = Session.Products.ToList();
            txtCustomer.DataSource = Session.Customers;
            txtCustomer.SelectedItem = Session.Customers.FirstOrDefault();

            cbcountryOfOrigin.DataSource=Session.Countries.ToList();    
            cbcountryOfOrigin.DisplayMember = "Desc_ar";
            cbcountryOfOrigin.ValueMember = "Code";
            cbcountryOfOrigin.SelectedValue = "EG";


            txtCurrencies.DataSource = Session.Currencies.ToList();
            txtCurrencies.SelectedItem = Session.Currencies.FirstOrDefault(x => x.Desc_en == "Egyptian Pound");
            cbInvoiceType.Items.Clear();
            foreach (var item in (InvoiceType[])Enum.GetValues(typeof(InvoiceType)))
            {

                if (item.ToEnumDisplay() != "R" && item.ToEnumDisplay() != "S")
                    cbInvoiceType.Items.Add(item.ToEnumDescription());
            }

            cbInvoiceType.SelectedIndex = 0;
            dgvRow.DataSource = Invoices;
            //InvoiceExternal invoiceExternal;
            //dgvRow.Columns[nameof(invoiceExternal.CustomerTaxRegistration)].Visible = false;
            //dgvRow.Columns[nameof(invoiceExternal.PurchaseOrderDescription)].Visible = false;
            //dgvRow.Columns[nameof(invoiceExternal.PurchaseOrderReference)].Visible = false;
            //dgvRow.Columns[nameof(invoiceExternal.SalesOrderDescription)].Visible = false;
            //dgvRow.Columns[nameof(invoiceExternal.SalesOrderReference)].Visible = false;
            //dgvRow.Columns[nameof(invoiceExternal.T1)].Visible = false;
            //dgvRow.Columns[nameof(invoiceExternal.T2)].Visible = false;
            //dgvRow.Columns[nameof(invoiceExternal.T6)].Visible = false;
            //dgvRow.Columns[nameof(invoiceExternal.T8)].Visible = false;
            //dgvRow.Columns[nameof(invoiceExternal.T4)].Visible = false;
            //dgvRow.Columns[nameof(invoiceExternal.T4SubType)].Visible = false;
            //dgvRow.Columns[nameof(invoiceExternal.ItemId)].Visible = false;
            //dgvRow.Columns[nameof(invoiceExternal.ExchangeRate)].Visible = false;
            //dgvRow.Columns[nameof(invoiceExternal.Product)].Visible = false;
            //dgvRow.Columns[nameof(invoiceExternal.PaymentMethod)].Visible = false;
            //dgvRow.Columns[nameof(invoiceExternal.ReferenceOldUUID)].Visible = false;
            //dgvRow.Columns[nameof(invoiceExternal.Customer)].Visible = false;
            //dgvRow.Columns[nameof(invoiceExternal.ExtraInvoiceDiscount)].Visible = false;
            dgvTax.AutoGenerateColumns = false;
        }

        private void cbUnitType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbTaxType.DataSource != null && cbTaxType.SelectedItem != null)
            {
                var taxType = cbTaxType.SelectedItem as ModelType;
                cbTaxSubType.DataSource = Session.TaxSubtypes.Where(x => x.TaxtypeReference == taxType.Code).ToList();
                if (taxType.Code == "T1")
                {
                    cbTaxSubType.SelectedIndex = 8;
                    txtTaxValue.Value = 14;
                }
            }
            else
            {
                cbTaxSubType.DataSource = null;

            }
        }



        private void cbUnitSubType_Format(object sender, ListControlConvertEventArgs e)
        {
            string Desc_ar = ((TaxSubTypeMolel)e.ListItem).Desc_ar;
            string Code = ((TaxSubTypeMolel)e.ListItem).Code;
            e.Value = Desc_ar + "   (" + Code + ")";
        }

        private void cbUnitType_Format(object sender, ListControlConvertEventArgs e)
        {
            string Desc_ar = ((ModelType)e.ListItem).Desc_ar;
            string Code = ((ModelType)e.ListItem).Code;
            e.Value = Desc_ar + "   (" + Code + ")";
        }


        private void txtProduct_Search(object sender, EventArgs e)
        {
            var txt = txtProduct.Text.TrimStart().ToLower();
            txtProduct.DataSource = Session.Products.Where(x => x.Name.ToLower().Contains(txt) || x.ItemCode.ToLower().Contains(txt) || x.Barcode == txtProduct.Text.TrimStart()).ToList();
        }

        private void txtProduct_SelectRow(object sender, Management_Seles.Tools.SelectRowChangeEventArgs e)
        {
            if (e.SelectedItem == null) return;

            var produt = e.SelectedItem as Product;
            if (produt == null) return;
            txtProduct.Text = produt.Name;
            txtQty.Text = "1";
            if (produt.Price == 0)
                txtPrice.Clear();
            else
                txtPrice.Text = produt.Price.ToString();
            txtQty.Focus();
        }

        private void txtQty_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtPrice.Focus();
            }
        }

        private void txtPrice_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {

                btnAddRow.PerformClick();

            }
        }

        private void btnAddRow_Click(object sender, EventArgs e)
        {
            AddRow();
        }

        private void AddRow()
        {
            if (txtPrice.Text.ToDecimal() == 0)
            {
                Msg.Alart(AlartType.Error, "من فضلك ادخل السعر بشكل صحيح");
                return;
            }
            if (txtCustomer.SelectedItem == null)
            {

                Msg.Alart(AlartType.Error, "من فضلك ادخل اسم العميل");
                return;
            }
            if (txtQty.Text.ToDecimal() <= 0)
            {
                txtQty.Text = "1";
            }
            if (string.IsNullOrWhiteSpace(txtInvoiceId.Text))
            {
                Msg.Alart(AlartType.Error, "من فضلك ادخل رقم الفاتورة");
                return;
            }
            if (txtProduct.SelectedItem == null)
            {
                Msg.Alart(AlartType.Error, "من فضلك اختار الصنف");
                return;
            }
            var product = txtProduct.SelectedItem as Product;

            if (product == null)
            {
                Msg.Alart(AlartType.Error, "لا يوجد صنف باهذا الاصنف");

                return;
            }
            var customer = txtCustomer.SelectedItem as Customer;

            if (customer == null)
            {
                Msg.Alart(AlartType.Error, "لا يوجد عميل باهذا الاصنف");

                return;
            }

            var currency = txtCurrencies.SelectedItem as ModelType;
            if (currency == null)
            {
                Msg.Alart(AlartType.Error, "من فضلك اختار العملة");
                return;
            }
            var CurrencyCode = currency.Code;
            Invoices.Add(new InvoiceExternal
            {
                SalesPrice = txtPrice.Text.ToDecimal(),
                Qty = txtQty.Text.ToDecimal(),
                InvoiceId = txtInvoiceId.Text,
                Currency = CurrencyCode,
                ExchangeRate = txtExchangeRate.Text.ToDecimal(),
                Customer = customer.Name,
                CustomerGovernate = customer.Governate,
                CustomerStreet = customer.Street,
                CustomerCountry = customer.Country,
                CustomerPhone = customer.Phone,
                CustomerRegionCity = customer.RegionCity,
                CustomerBuildingNumber = customer.BuildingNumber,
                CustomerTaxRegistration = customer.RegistrationNumber,
                Date = dtDate.Value,
                InvoiceType = cbInvoiceType.Text.GetEnumValueFromDescription<InvoiceType>(),
                ItemName = product.Name,
                ReferenceOldUUID = txtOldUUid.Text,
                ItemCode = product.ItemCode,
                ItemId = product.Id.ToString(),
                PurchaseOrderDescription = txtPurchaseOrderDescription.Text,
                PurchaseOrderReference = txtPurchaseOrderReference.Text,
                SalesOrderDescription = txtSalesOrderDescription.Text,
                SalesOrderReference = txtSalesOrderReference.Text,
                 ProformaInvoiceNumber = txtProformaInvoiceNumber.Text,
                BankName = txtBankName.Text,
                BankAccountIBAN = txtBankAccountIBAN.Text,
                BankAccountNo = txtBankAccountNo.Text,
                BankAddress = txtBankAddress.Text,
                SwiftCode = txtSwiftCode.Text,
                PaymentTerms = txtPaymentTerms.Text,
                ExtraInvoiceDiscount = txtExtraInvoiceDiscount.Text.ToDecimal(),
                DiscountAmount = 0,
                DiscountPercent = 0,
                TaxsLine = new List<TaxLine>(),
                Product = product,
                BranchId = Session.Branch.BranchID,
            });

            txtProduct.Text = "";
            txtProduct.SelectedItem = null;
            txtProduct.Focus();
            Sum();
        }

        private void txtCustomer_Search(object sender, EventArgs e)
        {
            var txtSearch = txtCustomer.Text.ToLower();
            txtCustomer.DataSource = Session.Customers.Where(x => string.IsNullOrWhiteSpace(txtCustomer.Text) ||
            x.Name.ToLower().Contains(txtSearch) ||
            (string.IsNullOrWhiteSpace(x.InternalId) ? false : x.InternalId.Contains(txtSearch))).ToList();
        }

        private void txtCustomer_SelectRow(object sender, Management_Seles.Tools.SelectRowChangeEventArgs e)
        {
            if (e.SelectedItem == null) return;

            var one = e.SelectedItem as Customer;
            if (one == null) return;
            cbCustomerType.SelectedIndex = one.CustomerType.ToInt();
            //txtCustomer.Text = one.Name;
            cbCustomerType.Focus();
            SetOtherDetails();
            Sum();
        }





        private void dgvRow_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                if (dgvRow.RowCount == 0) return;
                var row = dgvRow.CurrentRow.DataBoundItem as InvoiceExternal;
                if (row == null) return;

                GetTaxFromRow(row.TaxsLine);

                GetOtherDetails();

            }
            catch (Exception)
            {

            }
        }

        private void GetOtherDetails()
        {
            if (dgvRow.RowCount == 0) return;
            var row = dgvRow.CurrentRow.DataBoundItem as InvoiceExternal;
            if (row == null) return;
            var headerInvoice = Invoices.FirstOrDefault(x => x.InvoiceId == row.InvoiceId);
            if (headerInvoice == null)
            {
                txtSalesOrderReference.Text = "";
                txtSalesOrderDescription.Text = "";
                txtPurchaseOrderReference.Text = "";
                txtPurchaseOrderDescription.Text = "";
                txtProformaInvoiceNumber.Text="";
                return;
            }
            txtPurchaseOrderDescription.Text = headerInvoice.PurchaseOrderDescription;
            txtPurchaseOrderReference.Text = headerInvoice.PurchaseOrderReference;
            txtSalesOrderDescription.Text = headerInvoice.SalesOrderDescription;
            txtSalesOrderReference.Text = headerInvoice.SalesOrderReference;
            txtProformaInvoiceNumber.Text = headerInvoice.ProformaInvoiceNumber;
        }
        public void SetOtherDetails()
        {
            if (dgvRow.RowCount == 0) return;
            var row = dgvRow.CurrentRow.DataBoundItem as InvoiceExternal;
            if (row == null) return;
            var currency = txtCurrencies.SelectedItem as ModelType;
            if (currency == null)
            {
                return;
            }

            Customer customer = null;
            if (txtCustomer.SelectedItem != null)
            {
                customer = txtCustomer.SelectedItem as Customer;
            }
            var branch = cbBranches.SelectedItem as Branch;

            ModelType country =cbcountryOfOrigin.SelectedItem as ModelType;
            if (country is null)
            {
                country = new ModelType { Code = "EG" };
            }
            var CurrencyCode = currency.Code;
            foreach (var headerInvoice in Invoices)
            {

                headerInvoice.ExtraInvoiceDiscount = txtExtraInvoiceDiscount.Text.ToDecimal();
                headerInvoice.PurchaseOrderDescription = txtPurchaseOrderDescription.Text;
                headerInvoice.PurchaseOrderReference = txtPurchaseOrderReference.Text;
                headerInvoice.SalesOrderDescription = txtSalesOrderDescription.Text;
                headerInvoice.SalesOrderReference = txtSalesOrderReference.Text;
                headerInvoice.ProformaInvoiceNumber = txtProformaInvoiceNumber.Text;
                headerInvoice.Date = dtDate.Value;
                headerInvoice.ExchangeRate = txtExchangeRate.Text.ToDecimal();
                headerInvoice.Currency = CurrencyCode;
                headerInvoice.Customer = customer?.Name ?? "";
                headerInvoice.CustomerTaxRegistration = customer?.RegistrationNumber ?? "";
                headerInvoice.CustomerBuildingNumber = customer?.BuildingNumber;
                headerInvoice.CustomerCountry = customer?.Country;
                headerInvoice.CustomerGovernate = customer?.Governate;
                headerInvoice.CustomerRegionCity = customer?.RegionCity;
                headerInvoice.CustomerPhone = customer?.Phone;
                headerInvoice.CustomerStreet = customer?.Street;
                headerInvoice.ReferenceOldUUID = txtOldUUid.Text;
                headerInvoice.InvoiceType = cbInvoiceType.Text.GetEnumValueFromDescription<InvoiceType>();
                headerInvoice.BankName = txtBankName.Text;
                headerInvoice.BankAccountIBAN = txtBankAccountIBAN.Text;
                headerInvoice.BankAccountNo = txtBankAccountNo.Text;
                headerInvoice.SwiftCode = txtSwiftCode.Text;
                headerInvoice.BankAddress = txtBankAddress.Text;
                headerInvoice.PaymentTerms = txtPaymentTerms.Text;
                headerInvoice.Terms=txtDeliveryTerms.Text;
                headerInvoice.Approach = txtApproach.Text;
                headerInvoice.Packaging = txtPackaging.Text;
                headerInvoice.NetWeight=txtNetWeight.Text.ToDecimal();
                headerInvoice.GrossWeight=txtGrossWeight.Text.ToDecimal();
                headerInvoice.ExportPort = txtExportPort.Text;
                headerInvoice.DateValidity = txtDateValidity.Text;
                headerInvoice.CountryOfOrigin = country.Code;
                if (branch != null)
                {
                    headerInvoice.BranchId = branch.BranchID;

                }
            }

            Invoices.ResetBindings();
        }
        private void GetTaxFromRow(List<TaxLine> taxsLine)
        {
            dgvTax.Rows.Clear();
            foreach (var item in taxsLine)
            {
                var row = dgvTax.Rows.Add();
                Value.Get(row).Value = item.Value;
                TaxType.Get(row).Value = item.TaxType;
                TaxSubType.Get(row).Value = item.TaxSubType;

            }

        }

        private void btnAddTaxToGrid_Click(object sender, EventArgs e)
        {
            if (dgvRow.Rows.Count == 0) return;
            var taxlien = dgvRow.CurrentRow.DataBoundItem as InvoiceExternal;
            if (txtTaxValue.Value < 0)
            {
                Msg.Alart(AlartType.Error, "من فضلك ادخل قيمة الضريبة");
                return;
            }
            if (taxlien.TaxsLine.Any(x => x.TaxType == cbTaxType.SelectedValue.ToString()))
            {
                Msg.Alart(AlartType.Error, "هذه الضريبة مضافا مسبقا");
                return;
            }
            #region alsaidy
            //if (cbTaxType.SelectedValue.ToString() == "T2")
            //{
            //    var total = (taxlien.Qty * taxlien.SalesPrice - taxlien.DiscountAmount);
            //    //MessageBox.Show($"total{total}");
            //    var value = total * txtTaxValue.Value.ToDecimal() / 100;
            //    taxlien.TaxsLine.Add(new TaxLine { Value = value, TaxType = "T3", TaxSubType = "Tbl02" });

            //}
            //else if (cbTaxType.SelectedValue.ToString() == "T19" && cbTaxSubType.SelectedValue.ToString() == "MI03")
            //{
            //    var d = taxlien.TaxsLine.Sum(x => x.Value);
            //    var total = ((taxlien.Qty * taxlien.SalesPrice - taxlien.DiscountAmount) + d);
            //    var value = total * txtTaxValue.Value.ToDecimal() / 100;
            //    taxlien.TaxsLine.Add(new TaxLine { Value = value, TaxType = "T19", TaxSubType = "MI04" });
            //}
            //else
            //{

            //    taxlien.TaxsLine.Add(new TaxLine { Value = txtTaxValue.Value.ToDecimal(), TaxType = cbTaxType.SelectedValue.ToString(), TaxSubType = cbTaxSubType.SelectedValue.ToString() });
            //}
            #endregion

            taxlien.TaxsLine.Add(new TaxLine { Value = txtTaxValue.Value.ToDecimal(), TaxType = cbTaxType.SelectedValue.ToString(), TaxSubType = cbTaxSubType.SelectedValue.ToString() });

            var invoice = dgvRow.CurrentRow.DataBoundItem as InvoiceExternal;
            var oldinvoice = Invoices.FirstOrDefault(x => x == invoice);
            oldinvoice.TaxsLine = taxlien.TaxsLine;
            GetTaxFromRow(taxlien.TaxsLine);
            Sum();

        }
        private async void btnSand_Click(object sender, EventArgs e)
        {
            SetOtherDetails();
            btnSand.Enabled = false;
            ApiServices apiServices = new ApiServices();
            await apiServices.SendDocmument(Invoices.ToList());
            btnSand.Enabled = true;
            NewInvoice();
        }

        private void NewInvoice()
        {
            Invoices.Clear();
            Invoices.ResetBindings();
            txtSalesOrderReference.Text = "";
            txtSalesOrderDescription.Text = "";
            txtPurchaseOrderReference.Text = "";
            txtPurchaseOrderDescription.Text = "";
            dtDate.Value = DateTime.Now;
            Sum();
            btnGenarateInvoiceId.PerformClick();
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (Invoices.Count == 0) return;
            await ChangeBranch();
            SetOtherDetails();
            DocumentManager dm = new DocumentManager();
            DocumentList documentList = new DocumentList();
            var docBeforeSign = dm.CreateDocument(Invoices.ToList());
            documentList.documents.Add(docBeforeSign);
            await OrderServices.SaveOrder(documentList.documents, "");
            Msg.Alart(AlartType.Save);
        }

        private void dgvTax_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            if (e.Exception != null)
            {
                e.Cancel = false;
            }
        }


        private void txtTaxValue_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {

                btnAddTaxToGrid.PerformClick();
            }
        }

        private async void btnGenarateInvoiceId_Click(object sender, EventArgs e)
        {
            var Last = await Session.UnitOfWork.Order.GetLast(x => x.OrderType == OrderType.Sale && (x.InvoiceType != InvoiceType.Receipt && x.InvoiceType != InvoiceType.ReturnReceipt));
            string internalId = "Inv-1";
            if (Last != null)
            {
                var s = Last.InvoiceId.Split('-');
                if (s.Length > 1)
                {
                    var isNumeric = int.TryParse(s[1], out int n);
                    if (isNumeric)
                    {
                        long num = s[1].To<long>() + 1;
                        internalId = $"{s[0]}-{num}";
                    }
                }
                else
                {
                    var isNumeric = long.TryParse(Last.InvoiceId, out long n);
                    if (isNumeric)
                        internalId = $"{n + 1}";
                    else
                        internalId = $"{Last.Id + 1}";
                }


            }
            else
            {

                internalId = "Inv-1";
            }
            txtInvoiceId.Text = internalId;
        }
        void Sum()
        {
            if (Invoices.Count == 0)
            {
                lbCustomerName.Text = "";
                lbTotal.Text = "0";
                lbNetAmount.Text = "0";
                lbTaxTotal.Text = "0";
                lbCurrency.Text = "";
                dgvTax.DataSource = null;
                dgvTax.Rows.Clear();
                dgvTax.Refresh();
                return;
            }
            DocumentManager dm = new DocumentManager();
            DocumentList documentList = new DocumentList();
            var Doc = dm.CreateDocument(Invoices.ToList());
            if (Doc is null)
            {
                MessageBox.Show("من فضلك راجع بيانات العميل");
                return;
            }
            lbCustomerName.Text = Doc.receiver.name;
            lbTotal.Text = Doc.totalAmount.ToCurncey();
            lbNetAmount.Text = Doc.netAmount.ToCurncey();
            lbTaxTotal.Text = (Doc.taxTotals.Where(x => x.taxType != "T4").Sum(x => x.amount) - Doc.taxTotals.Where(x => x.taxType == "T4").Sum(x => x.amount)).ToCurncey();

            lbCurrency.Text = Doc.invoiceLines.FirstOrDefault().unitValue.currencySold;
        }

        private void txtCurrencies_Search(object sender, EventArgs e)
        {
            txtCurrencies.DataSource = Session.Currencies.Where(x => x.Desc_en.ToLower().Contains(txtCurrencies.Text.ToLower())).ToList();
        }

        private void txtCurrencies_SelectRow(object sender, Management_Seles.Tools.SelectRowChangeEventArgs e)
        {

            txtExchangeRate.Focus();
            SetOtherDetails();
        }

        private void toolStripGreenButton1_Click(object sender, EventArgs e)
        {
            if (toolStripGreenButton1.Checked)
            {

                splitContainer2.Panel2Collapsed = true;
                splitContainer2.Panel2.Hide();
            }
            else
            {
                splitContainer2.Panel2Collapsed = false;
                splitContainer2.Panel2.Show();
            }
        }

        private void frmCreateInvoice_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F10)
            {
                btnSand.PerformClick();
            }
            else if (e.KeyCode == Keys.F2)
            {
                btnSave.PerformClick();
            }
            else if (e.KeyCode == Keys.Escape)
            {
                this.Close();
            }
        }
        DateTime _lastKeystroke = new DateTime(0);
        List<char> _barcode = new List<char>();
        private void frmCreateInvoice_KeyPress(object sender, KeyPressEventArgs e)
        {
            TimeSpan elapsed = (DateTime.Now - _lastKeystroke);
            if (elapsed.TotalMilliseconds > 100)
                _barcode.Clear();

            // record keystroke & timestamp
            _barcode.Add(e.KeyChar);
            _lastKeystroke = DateTime.Now;

            // process barcode
            if (e.KeyChar == 13 && _barcode.Count > 0)
            {
                string Barcode = new String(_barcode.ToArray());
                var prod = Session.Products.FirstOrDefault(x => x.Barcode == Barcode);
                if (prod == null) return;

                txtProduct.Text = prod.Name;
                txtProduct.SelectedItem = prod;
                txtProduct.DropDawnListOpen = false;
                txtQty.Focus();
                _barcode.Clear();
            }
        }


        private void btnRemoveRow_Click(object sender, EventArgs e)
        {
            if (dgvRow.RowCount == 0) return;
            var row = dgvRow.CurrentRow.DataBoundItem as InvoiceExternal;

            Invoices.Remove(row);


            Sum();
        }



        private void btnRemoveTax_Click(object sender, EventArgs e)
        {
            if (Invoices.Count == 0) return;
            var row = dgvRow.CurrentRow.DataBoundItem as InvoiceExternal;
            var taxLine = dgvTax.CurrentRow.DataBoundItem as TaxLine;
            var taxtype = TaxType.Get(dgvTax.CurrentRow.Index).Value;
            var one = row.TaxsLine.FirstOrDefault(x => x.TaxType == taxtype.ToString());
            row.TaxsLine.Remove(one);
            dgvTax.Rows.Clear();
            GetTaxFromRow(row.TaxsLine);
            Sum();

        }

        private void frmCreateInvoice_Shown(object sender, EventArgs e)
        {
            txtProduct.Focus();
        }

        private void txtExtraInvoiceDiscount_TextChanged(object sender, EventArgs e)
        {
            SetOtherDetails();

            Sum();
        }

        private void dgvRow_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvRow.RowCount == 0) return;
            var ont = dgvRow.CurrentRow.DataBoundItem as InvoiceExternal;
            ont.DiscountAmount = ont.DiscountAmount;
            ont.DiscountPercent = ont.DiscountPercent;
            Invoices.ResetBindings();
            Sum();
        }

        private void cbInvoiceType_SelectedIndexChanged(object sender, EventArgs e)
        {
            SetOtherDetails();
        }

        private void btnSaveDetails_Click(object sender, EventArgs e)
        {
            SetOtherDetails();
        }

        private void dgvRow_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            if (e.Exception is Exception)
            {
                e.ThrowException = false;
            }
        }

        private void btnGetOldUUId_Click(object sender, EventArgs e)
        {
            var frm = new frmPostedInvoice();
            frm.IsOpenSearch = true;
            frm.ShowDialog();
            var oldOrder = frm.Order;
            var invoiceType = (InvoiceType)Enum.GetValues(typeof(InvoiceType)).GetValue(cbInvoiceType.SelectedIndex);
            GetData(oldOrder, invoiceType);

        }


        private void txtOldUUid_TextChanged(object sender, EventArgs e)
        {
            SetOtherDetails();
        }

        private void dtDate_ValueChanged(object sender, EventArgs e)
        {
            SetOtherDetails();
        }

        private void txtExchangeRate_TextChanged(object sender, EventArgs e)
        {
            SetOtherDetails();
        }

        private void cbCustomerType_SelectedIndexChanged(object sender, EventArgs e)
        {
            SetOtherDetails();
        }

        private async void btnUpdateCustomer_Click(object sender, EventArgs e)
        {
            var customer = txtCustomer.SelectedItem as Customer;
            var frm = new frmCustomer();
            frm.IsUpdate = true;
            await frm.LoadData();
            frm.Current = customer;
            frm.ShowDialog();
            if (frm.Customer != null)
            {
                txtCustomer.DataSource = Session.Customers;
                txtCustomer.SelectedItem = frm.Customer;
            }

        }
        private void btnAddAllTax_Click(object sender, EventArgs e)
        {
            if (dgvRow.Rows.Count == 0) return;
            var header = dgvRow.CurrentRow.DataBoundItem as InvoiceExternal;
            if (txtTaxValue.Value <= 0)
            {
                Msg.Alart(AlartType.Error, "من فضلك ادخل قيمة الضريبة");
                return;
            }
            var lstinvoice = Invoices.Where(x => x.InvoiceId == header.InvoiceId).ToList();
            foreach (var line in lstinvoice)
            {
                if (line.TaxsLine.Any(x => x.TaxType == cbTaxType.SelectedValue.ToString()))
                {
                    continue;
                }
                line.TaxsLine.Add(new TaxLine
                {
                    TaxSubType = cbTaxSubType.SelectedValue.ToString(),
                    TaxType = cbTaxType.SelectedValue.ToString(),
                    Value = txtTaxValue.Value.ToDecimal(),
                });
                GetTaxFromRow(line.TaxsLine);

            }

            Sum();
        }

        private void btnNewInvoice_Click(object sender, EventArgs e)
        {
            NewInvoice();
        }

        private void cbBranches_SelectedIndexChanged(object sender, EventArgs e)
        {
            SetOtherDetails();

        }

        private async Task ChangeBranch()
        {
            var one = cbBranches.SelectedItem as Branch;
            if (one == null) { return; }
            if (one.Id == Session.Branch.Id) return;
            foreach (var item in Session.Branches)
            {
                if (item.Id == one.Id)
                {
                    item.Active = true;
                }
                else
                {
                    item.Active = false;

                }
            }
            await Session.UnitOfWork.Branch.Update(Session.Branches.ToList());
            one.Active = true;
            Session.Branch = one;
        }

      
    }
}
