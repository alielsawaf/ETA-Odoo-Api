using EInvoice.Services;
using Global.BaseForms;
using InternalDatabase.Models;
using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EInvoice.Forms.Basic
{
    public partial class frmSendSetting : frmMaster
    {
        public frmSendSetting()
        {
            InitializeComponent();
        }

        private SendSetting current;

        public SendSetting Current
        {
            get { return current; }
            set
            {
                current = value;

                if (value == null) return;
                GetData();
            }
        }

        public async Task Save()
        {
            Current.AutoSendExcel = chAutoSendExcel.Checked;
            Current.AutoSendERP = chAutoSendERP.Checked;
            Current.AutoSendType = cbAutoSendType.GetValueEunm<AutoSendType>();
            Current.EachTimeForSendERP = txtEachTimeForSendERP.Value.ToInt();
            Current.FoledPathExcel = txtFoledPathExcel.Text;
            Current.TokenSignatureType = cbTokenSignatureType.GetValueEunm<TokenSignatureType>();
            Current.TokenSerialNumber = txtTokenSerialNumber.Text;
            Current.CountOfSendOneRequst = txtCountOfSendOneRequst.Value.ToInt();
            Current.InvoiceId = txtInvoiceId.Text;
            Current.Date = txtDate.Text;
            Current.SaveAfterSend = chSaveAfterSend.Checked;
            Current.ShowResultAfterSend = chShowResultAfterSend.Checked;
            Current.MaximumCustomerPerson = txtMaximumCustomerPerson.Value;


            Current.Customer = txtCustomer.Text;
            Current.CustomerFixed = chCustomerFixed.Checked;


            Current.CustomerTaxRegistration = txtCustomerTaxRegistration.Text;
            Current.CustomerTaxRegistrationFixed = chCustomerTaxRegistrationFixed.Checked;

            Current.Currency = txtCurrency.Text;
            Current.CurrencyFixed = chCurrencyFixed.Checked;

            Current.ExchangeRate = txtExchangeRate.Text;
            Current.ExchangeRateFixed = chExchangeRateFixed.Checked;

            Current.ItemName = txtItemName.Text;
            Current.ItemNameFixed = chItemNameFixed.Checked;

            Current.ItemCode = txtItemCode.Text;
            Current.ItemCodeFixed = chItemCodeFixed.Checked;

            Current.ItemId = txtItemId.Text;
            Current.ItemIdFixed = chItemIdFixed.Checked;

            Current.PurchaseOrderDescription = txtPurchaseOrderDescription.Text;
            Current.PurchaseOrderDescriptionFixed = chPurchaseOrderDescriptionFixed.Checked;

            Current.PurchaseOrderReference = txtPurchaseOrderReference.Text;
            Current.PurchaseOrderReferenceFixed = chPurchaseOrderReferenceFixed.Checked;

            Current.SalesOrderDescription = txtSalesOrderDescription.Text;
            Current.SalesOrderDescriptionFixed = chSalesOrderDescriptionFixed.Checked;

            Current.SalesOrderReference = txtSalesOrderReference.Text;
            Current.SalesOrderReferenceFixed = chSalesOrderReferenceFixed.Checked;

            Current.Qty = txtQty.Text;
            Current.QtyFixed = chQtyFixed.Checked;

            Current.SalesPrice = txtSalesPrice.Text;
            Current.SalesPriceFixed = chSalesPriceFixed.Checked;

            Current.ExtraInvoiceDiscount = txtExtraInvoiceDiscount.Text;
            Current.ExtraInvoiceDiscountFixed = chExtraInvoiceDiscountFixed.Checked;

            Current.DiscountPercent = txtDiscountPercent.Text;
            Current.DiscountPercentFixed = chDiscountPercentFixed.Checked;

            Current.DiscountAmount = txtDiscountAmount.Text;
            Current.DiscountAmountFixed = chDiscountAmountFixed.Checked;

            Current.PaymentMethod = txtPaymentMethod.Text;
            Current.PaymentMethodFixed = chPaymentMethodFixed.Checked;

            Current.T1 = txtT1.Text;
            Current.T1Fixed = chT1Fixed.Checked;

            Current.T2 = txtT2.Text;
            Current.T2Fixed = chT2Fixed.Checked;

            Current.T4 = txtT4.Text;
            Current.T4Fixed = chT4Fixed.Checked;

            Current.T4SubType = txtT4SubType.Text;
            Current.T4SubTypeFixed = chT4SubTypeFixed.Checked;

            Current.T5 = txtT5.Text;
            Current.T5Fixed = chT5Fixed.Checked;

            Current.T6 = txtT6.Text;
            Current.T6Fixed = chT6Fixed.Checked;

            Current.T8 = txtT8.Text;
            Current.T8Fixed = chT8Fixed.Checked;

            Current.InvoiceType = txtInvoiceType.Text;
            Current.InvoiceTypeFixed = chInvoiceTypeFixed.Checked;

            Current.ReferenceOldUUID = txtReferenceOldUUID.Text;
            Current.ReferenceOldUUIDFixed = chReferenceOldUUIDFixed.Checked;

            await Session.UnitOfWork.SendSetting.Update(Current);
            Session.SendSetting = Current;
            Msg.Alart(AlartType.Update);
            //#warning BackgroundWorkerAutoSend
            BackgroundWorkerAutoSend.AutoSend();
        }

        private void GetData()
        {
            chAutoSendExcel.Checked = Current.AutoSendExcel;
            chAutoSendERP.Checked = Current.AutoSendERP;
            cbAutoSendType.SelectedIndex = Current.AutoSendType.ToInt();
            txtEachTimeForSendERP.Value = Current.EachTimeForSendERP;
            txtFoledPathExcel.Text = Current.FoledPathExcel;
            cbTokenSignatureType.SelectedIndex = Current.TokenSignatureType.ToInt();
            txtTokenSerialNumber.Text = Current.TokenSerialNumber;
            txtCountOfSendOneRequst.Value = Current.CountOfSendOneRequst;
            chSaveAfterSend.Checked = Current.SaveAfterSend;
            chShowResultAfterSend.Checked = Current.ShowResultAfterSend;
            txtMaximumCustomerPerson.Value = Current.MaximumCustomerPerson;

            txtInvoiceId.Text = Current.InvoiceId;
            txtDate.Text = Current.Date;

            txtCustomer.Text = Current.Customer;
            chCustomerFixed.Checked = Current.CustomerFixed;

            txtCustomerTaxRegistration.Text = Current.CustomerTaxRegistration;
            chCustomerTaxRegistrationFixed.Checked = Current.CustomerTaxRegistrationFixed;

            txtCurrency.Text = Current.Currency;
            chCurrencyFixed.Checked = Current.CurrencyFixed;

            txtExchangeRate.Text = Current.ExchangeRate;
            chExchangeRateFixed.Checked = Current.ExchangeRateFixed;

            txtItemName.Text = Current.ItemName;
            chItemNameFixed.Checked = Current.ItemNameFixed;

            txtItemCode.Text = Current.ItemCode;
            chItemCodeFixed.Checked = Current.ItemCodeFixed;

            txtItemId.Text = Current.ItemId;
            chItemIdFixed.Checked = Current.ItemIdFixed;

            txtPurchaseOrderDescription.Text = Current.PurchaseOrderDescription;
            chPurchaseOrderDescriptionFixed.Checked = Current.PurchaseOrderDescriptionFixed;

            txtPurchaseOrderReference.Text = Current.PurchaseOrderReference;
            chPurchaseOrderReferenceFixed.Checked = Current.PurchaseOrderReferenceFixed;

            txtSalesOrderDescription.Text = Current.SalesOrderDescription;
            chSalesOrderDescriptionFixed.Checked = Current.SalesOrderDescriptionFixed;

            txtSalesOrderReference.Text = Current.SalesOrderReference;
            chSalesOrderReferenceFixed.Checked = Current.SalesOrderReferenceFixed;

            txtQty.Text = Current.Qty;
            chQtyFixed.Checked = Current.QtyFixed;

            txtSalesPrice.Text = Current.SalesPrice;
            chSalesPriceFixed.Checked = Current.SalesPriceFixed;

            txtExtraInvoiceDiscount.Text = Current.ExtraInvoiceDiscount;
            chExtraInvoiceDiscountFixed.Checked = Current.ExtraInvoiceDiscountFixed;

            txtDiscountPercent.Text = Current.DiscountPercent;
            chDiscountPercentFixed.Checked = Current.DiscountPercentFixed;

            txtDiscountAmount.Text = Current.DiscountAmount;
            chDiscountAmountFixed.Checked = Current.DiscountAmountFixed;

            txtPaymentMethod.Text = Current.PaymentMethod;
            chPaymentMethodFixed.Checked = Current.PaymentMethodFixed;

            txtT1.Text = Current.T1;
            chT1Fixed.Checked = Current.T1Fixed;

            txtT2.Text = Current.T2;
            chT2Fixed.Checked = Current.T2Fixed;

            txtT4.Text = Current.T4;
            chT4Fixed.Checked = Current.T4Fixed;

            txtT4SubType.Text = Current.T4SubType;
            chT4SubTypeFixed.Checked = Current.T4SubTypeFixed;

            txtT5.Text = Current.T5;
            chT5Fixed.Checked = Current.T5Fixed;

            txtT6.Text = Current.T6;
            chT6Fixed.Checked = Current.T6Fixed;

            txtT8.Text = Current.T8;
            chT8Fixed.Checked = Current.T8Fixed;

            txtInvoiceType.Text = Current.InvoiceType;
            chInvoiceTypeFixed.Checked = Current.InvoiceTypeFixed;

            txtReferenceOldUUID.Text = Current.ReferenceOldUUID;
            chReferenceOldUUIDFixed.Checked = Current.ReferenceOldUUIDFixed;
        }

        private void frmSendSetting_Load(object sender, EventArgs e)
        {
            cbAutoSendType.FillCompoBoxFromEunm<AutoSendType>();
            cbTokenSignatureType.FillCompoBoxFromEunm<TokenSignatureType>();
            Current = Session.SendSetting;
        }

        private void btnGetPath_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
            if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
            {
                txtFoledPathExcel.Text = folderBrowserDialog.SelectedPath;
            }
            else
            {
                txtFoledPathExcel.Text = null;
            }
        }

        private void splitContainer1_Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            await Save();
        }
    }
}
