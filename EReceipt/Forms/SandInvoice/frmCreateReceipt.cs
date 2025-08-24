using E_Invoice_System.Reports;
using EInvoice.Forms.Basic;
using EReceipt.Forms.ShowInvoice;
using EReceipt.Manager;
using EReceipt.SDK.Models.Request;
using EReceipt.Services;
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
using System.Windows.Forms;

namespace EReceipt.SandInvoice
{
    public partial class frmCreateReceipt : frmMaster
    {

        public frmCreateReceipt()
        {
            InitializeComponent();
            this.Load += FrmBaseSand_Load;
        }
        BindingList<InvoiceExternal> Invoices = new BindingList<InvoiceExternal>();

        private Order current;

        public Order Current
        {
            get { return current; }
            set
            {
                current = value;

            }
        }
        private void GetData()
        {
            foreach (var item in Current.Orderdetails)
            {
                var productId = item.ProductId;
                var products = Session.Products.FirstOrDefault(x => x.Id == productId);
                if (products == null) return;
                var T4 = item.TaxableItems.FirstOrDefault(x => x.taxType == "T4");
                decimal WithholdingTax = 0;
                string WithholdingTaxSubType = "";
                if (T4 != null)
                {
                    WithholdingTax = T4.rate;
                    WithholdingTaxSubType = T4.subType;
                }
                Invoices.Add(new InvoiceExternal
                {
                    SalesPrice = item.Price,
                    Qty = item.Qty,
                    InvoiceId = Current.InvoiceId,
                    Currency = Current.Currency,
                    ExchangeRate = Current.ExchangeRate,
                    Customer = Current.Customer.Name,
                    CustomerTaxRegistration = Current.Customer.RegistrationNumber,
                    CustomerBuildingNumber = Current.Customer.BuildingNumber,
                    CustomerCountry = Current.Customer.Country,
                    CustomerGovernate = Current.Customer.Governate,
                    CustomerPhone = Current.Customer.Phone,
                    CustomerRegionCity = Current.Customer.RegionCity,
                    CustomerStreet = Current.Customer.Street,
                    PaymentMethod = (PaymentMethod)Enum.Parse(typeof(PaymentMethod), Current.PaymentMethod),
                    Date = Current.Date,
                    InvoiceType = Current.InvoiceType,
                    ItemCode = products.ItemCode,
                    ItemId = products.InternalId,
                    ExtraInvoiceDiscount = Current.ExtraInvoiceDiscount,

                    ItemName = string.IsNullOrWhiteSpace(item.ProductName) ? products.Name : item.ProductName,
                    PurchaseOrderDescription = Current.PurchaseOrderDescription,
                    PurchaseOrderReference = Current.PurchaseOrderReference,
                    SalesOrderDescription = Current.SalesOrderDescription,
                    SalesOrderReference = Current.SalesOrderReference,
                    TaxsLine = item.TaxableItems.ToList().Select(x => new TaxLine { TaxType = x.taxType, TaxSubType = x.subType, Value = x.rate > 0 ? x.rate : x.amount }).ToList(),

                    DiscountAmount = item.DiscountAmount,
                    DiscountPercent = item.DiscountPercentage,


                });
            }
            txtInvoiceId.Text = Current.InvoiceId;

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
            LoadData();
            if (Current != null)
            {
                GetData();
            }
        }

        public virtual void LoadData()
        {
            cbTaxType.DataSource = Session.TaxTypes;
            cbTaxType.DisplayMember = "Desc_ar";
            cbTaxType.ValueMember = "Code";
            cbTaxSubType.DisplayMember = "Desc_ar";
            cbTaxSubType.ValueMember = "Code";
            cbBranches.DataSource = Session.Branches.ToList();
            cbBranches.DisplayMember = "Name";
            cbBranches.ValueMember = "Id";
            cbBranches.SelectedItem = Session.Branch;

            cbCustomerType.FillCompoBoxFromEunm<CustomerType>(false);
            cbPaymentMethod.FillCompoBoxFromEunm<PaymentMethod>();
            txtProduct.DataSource = Session.Products.ToList();
            txtCustomer.DataSource = Session.Customers.ToList();
            txtCustomer.SelectedItem = Session.Customers.FirstOrDefault();

            txtCurrencies.DataSource = Session.Currencies.ToList();
            txtCurrencies.SelectedItem = Session.Currencies.FirstOrDefault(x => x.Desc_en == "Egyptian Pound");

            //cbInvoiceType.FillCompoBoxFromEunm<InvoiceType>(false);
            cbInvoiceType.Items.Clear();
            foreach (var item in (InvoiceType[])Enum.GetValues(typeof(InvoiceType)))
            {

                if (item.ToEnumDisplay() == "S" || item.ToEnumDisplay() == "R" ||item.ToEnumDisplay()== "RWR")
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
            //dgvRow.Columns[nameof(invoiceExternal.ExtraInvoiceDiscount)].Visible = false;
            //dgvRow.Columns[nameof(invoiceExternal.Product)].Visible = false;
            dgvTax.AutoGenerateColumns = false;
            btnGenaratEReceiptId.PerformClick();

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

            //var net = ((txtPrice.Text.ToDouble() * txtQty.Text.ToDouble()) * txtExchangeRate.Text.ToDouble());
            var currency = txtCurrencies.SelectedItem as ModelType;
            if (currency == null)
            {
                Msg.Alart(AlartType.Error, "من فضلك اختار العملة");
                return;
            }
            var CurrencyCode = currency.Code;
            var s = cbInvoiceType.SelectedItem;

            var services = txtServices.Text.ToDecimal();
            decimal price = 0;
            if (services > 0)
            {
                product.Price = txtPrice.Text.ToDecimal() * services / 100; ;
                price = product.Price;
            }
            lastServices = services;
            Invoices.Add(new InvoiceExternal
            {
                SalesPrice = txtPrice.Text.ToDecimal() + price,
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
                PaymentMethod = cbPaymentMethod.GetValueEunm<PaymentMethod>(),
                Date = dtDate.Value,
                InvoiceType = cbInvoiceType.Text.GetEnumValueFromDescription<InvoiceType>(),
                ItemName = product.Name,
                ItemCode = product.ItemCode,
                ItemId = product.Id.ToString(),
                PurchaseOrderDescription = txtPurchaseOrderDescription.Text,
                PurchaseOrderReference = txtPurchaseOrderReference.Text,
                SalesOrderDescription = txtSalesOrderDescription.Text,
                SalesOrderReference = txtSalesOrderReference.Text,
                ReferenceOldUUID = txtOldUUid.Text,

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

            }
            catch (Exception)
            {

            }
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
            if (txtTaxValue.Value <= 0)
            {
                Msg.Alart(AlartType.Error, "من فضلك ادخل قيمة الضريبة");
                return;
            }
            if (taxlien.TaxsLine.Any(x => x.TaxType == cbTaxType.SelectedValue.ToString()))
            {
                Msg.Alart(AlartType.Error, "هذه الضريبة مضافا مسبقا");
                return;
            }
            taxlien.TaxsLine.Add(new TaxLine { Value = txtTaxValue.Value.ToDecimal(), TaxType = cbTaxType.SelectedValue.ToString(), TaxSubType = cbTaxSubType.SelectedValue.ToString() });

            var invoice = dgvRow.CurrentRow.DataBoundItem as InvoiceExternal;
            var oldinvoice = Invoices.FirstOrDefault(x => x == invoice);
            oldinvoice.TaxsLine = taxlien.TaxsLine;
            GetTaxFromRow(taxlien.TaxsLine);
            Sum();
        }
        private async void btnSand_Click(object sender, EventArgs e)
        {
            if (Invoices.Count == 0) return;
            btnSand.Enabled = false;
            ApiServices apiServices = new ApiServices();
            await apiServices.SendReceipt(Invoices.ToList());
            var header = Invoices.FirstOrDefault();
            var order = await Session.UnitOfWork.Order.GetFirst(x => x.InvoiceId == header.InvoiceId && x.InvoiceType == header.InvoiceType && x.Date.Date == header.Date.Date);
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
            btnGenaratEReceiptId.PerformClick();
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (Invoices.Count == 0) return;
            ReceiptManager dm = new ReceiptManager();
            ReceiptList receiptList = new ReceiptList();
            string previousUUID = await ApiServices.GetPerviousUUid();
            var docBeforeSign = dm.SetReceipt(Invoices.ToList(), previousUUID);
            receiptList.receipts.Add(docBeforeSign);
            await OrderServices.SaveOrder(receiptList.receipts, "");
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

        private async void btnGenaratEReceiptId_Click(object sender, EventArgs e)
        {
            var Last = await Session.UnitOfWork.Order.GetLast(x => x.InvoiceType == InvoiceType.Receipt || x.InvoiceType == InvoiceType.ReturnReceipt);
            string internalId = "Rece-1";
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

                internalId = "Rece-1";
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
            ReceiptManager dm = new ReceiptManager();
            ReceiptList ReceiptList = new ReceiptList();

            var receipt = dm.ProcessReceipt(Invoices.ToList());
            lbCustomerName.Text = receipt.buyer.name;
            lbNetAmount.Text = receipt.netAmount.ToCurncey();
            lbTotal.Text = receipt.totalAmount.ToCurncey();
            lbTaxTotal.Text = (receipt.taxTotals.Where(x => x.taxType != "T4").Sum(x => x.amount) - receipt.taxTotals.Where(x => x.taxType == "T4").Sum(x => x.amount)).ToCurncey();
            lbCurrency.Text = receipt.header.currency;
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

        private void btnGetOldUUId_Click(object sender, EventArgs e)
        {
            var frm = new frmPostedReceipt();
            frm.IsOpenSearch = true;
            frm.ShowDialog();
            txtOldUUid.Text = frm.UUid;
        }

        DateTime _lastKeystroke = new DateTime(0);
        List<char> _barcode = new List<char>();

        private void frmCreateReceipt_KeyPress(object sender, KeyPressEventArgs e)
        {
            // check timing (keystrokes within 100 ms)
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

        private void frmCreateReceipt_KeyDown(object sender, KeyEventArgs e)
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

        private void dgvTax_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                var hti = dgvTax.HitTest(e.X, e.Y);
                dgvTax.ClearSelection();
                dgvTax.Rows[hti.RowIndex].Selected = true;
            }
        }
        private void dgvRow_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                var hti = dgvRow.HitTest(e.X, e.Y);
                dgvRow.ClearSelection();
                dgvRow.Rows[hti.RowIndex].Selected = true;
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
            if (dgvTax.RowCount == 0) return;
            var row = dgvRow.CurrentRow.DataBoundItem as InvoiceExternal;
            var taxLine = dgvTax.CurrentRow.DataBoundItem as TaxLine;
            var taxtype = TaxType.Get(dgvTax.CurrentRow.Index).Value;
            var one = row.TaxsLine.FirstOrDefault(x => x.TaxType == taxtype.ToString());
            row.TaxsLine.Remove(one);
            dgvTax.Rows.Clear();
            GetTaxFromRow(row.TaxsLine);
            Sum();
        }

        private void frmCreateReceipt_Shown(object sender, EventArgs e)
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
            if (dgvRow.DataSource == null) return;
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
            var CurrencyCode = currency.Code;
            var headerInvoice = Invoices.FirstOrDefault(x => x.InvoiceId == row.InvoiceId);
            headerInvoice.ExtraInvoiceDiscount = txtExtraInvoiceDiscount.Text.ToDecimal();
            headerInvoice.PurchaseOrderDescription = txtPurchaseOrderDescription.Text;
            headerInvoice.PurchaseOrderReference = txtPurchaseOrderReference.Text;
            headerInvoice.SalesOrderDescription = txtSalesOrderDescription.Text;
            headerInvoice.SalesOrderReference = txtSalesOrderReference.Text;
            headerInvoice.Date = dtDate.Value;
            headerInvoice.ExchangeRate = txtExchangeRate.Text.ToDecimal();
            headerInvoice.Customer = customer?.Name ?? "";
            headerInvoice.CustomerTaxRegistration = customer?.RegistrationNumber ?? "";
            headerInvoice.CustomerBuildingNumber = customer?.BuildingNumber;
            headerInvoice.CustomerCountry = customer?.Country;
            headerInvoice.CustomerGovernate = customer?.Governate;
            headerInvoice.CustomerRegionCity = customer?.RegionCity;
            headerInvoice.CustomerPhone = customer?.Phone;
            headerInvoice.CustomerStreet = customer?.Street;
            headerInvoice.Currency = CurrencyCode;
            headerInvoice.ReferenceOldUUID = txtOldUUid.Text;
            headerInvoice.InvoiceType = cbInvoiceType.Text.GetEnumValueFromDescription<InvoiceType>();
            headerInvoice.BranchId = Session.Branch.BranchID;
            Invoices.ResetBindings();
        }
        private void dgvRow_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            if (e.Exception is Exception)
            {
                e.ThrowException = false;
            }
        }

        private void dtDate_ValueChanged(object sender, EventArgs e)
        {
            SetOtherDetails();
        }


        private void txtOldUUid_TextChanged(object sender, EventArgs e)
        {
            SetOtherDetails();
        }

        private void cbPaymentMethod_SelectedIndexChanged(object sender, EventArgs e)
        {
            SetOtherDetails();
        }

        private void txtExchangeRate_TextChanged(object sender, EventArgs e)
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
        decimal lastServices = 0;
        private void btnAddServicesToAllProducts_Click(object sender, EventArgs e)
        {
            if (dgvRow.Rows.Count == 0) return;
            var header = dgvRow.CurrentRow.DataBoundItem as InvoiceExternal;

            var lstinvoice = Invoices.Where(x => x.InvoiceId == header.InvoiceId).ToList();
            var services = txtServices.Text.ToDecimal();
            foreach (var line in lstinvoice)
            {

                line.SalesPrice = (line.SalesPrice / (lastServices + 100)) * 100;
            }

            foreach (var line in lstinvoice)
            {

                var s = (line.SalesPrice * services / 100).Round();

                line.SalesPrice = line.SalesPrice + s;

            }
            lastServices = services;
            Sum();
            Invoices.ResetBindings();
        }

        private void txtServices_TextChanged(object sender, EventArgs e)
        {
            btnAddServicesToAllProducts.PerformClick();
        }

        private async void cbBranches_SelectedIndexChanged(object sender, EventArgs e)
        {
            var one = cbBranches.SelectedItem as Branch;
            if (one == null) { return; }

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
            SetOtherDetails();
        }
    }
}
