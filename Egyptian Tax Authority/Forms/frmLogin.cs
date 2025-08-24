using EInvoice.Services;
using InternalDatabase.DataAccess;
using InternalDatabase.Models;
using License.Core.Helper;
using Licenses;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Egyptian_Tax_Authority.Forms
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {


            InitializeComponent();
        }


        private async void frmLogin_Load(object sender, EventArgs e)
        {
            UnitOfWork.db = new ApplicationDBContext();

            Session.GetAllForms();
            var productId = ComputerInfo.ProductId();
            KeyManger km = new KeyManger(productId);
        sh:
            Setting setting = null;
            try
            {
                 setting = await Session.UnitOfWork.Setting.GetFirstWithoutFilter(x => x.ProductId == productId);

            }
            catch (Exception)
            {
                UnitOfWork.db.Database.Migrate();
            }

            //#warning افتح الاعدادات
            //            Setting setting = await Session.UnitOfWork.Setting.GetFirstWithoutFilter(x => true);

            if (setting == null)
            {
                var frm = new frmLicense();
                frm.ShowDialog();
                goto sh;
            }
            else
            {
                string key = setting.LicenseKey;
                Info.Setting = setting;
                if (string.IsNullOrWhiteSpace(Info.Setting.CustomerConfiguration))
                {
                    var lst = km.UnCode(key);
                    var customerConfiguration = lst.CustomerConfigurations.FirstOrDefault();
                    if (customerConfiguration != null)
                    {

                        var json = JsonConvert.SerializeObject(customerConfiguration).Encrypt();
                        setting.CustomerConfiguration = json;
                        await Session.UnitOfWork.Setting.Update(setting);
                    }
                }
                StaticData.Configuration = JsonConvert.DeserializeObject<CustomerConfiguration>(setting.CustomerConfiguration.Decrypt());
                Info.RegistrationTaxFlag = StaticData.Configuration.IssuerId;


                if (!km.Valid(key))
                {
                    MessageBox.Show("هذا التطبيق غير مرخص");
                    var frm = new frmLicense();
                    frm.ShowDialog();
                    goto sh;
                }
                else
                {
                    Session.KeyInfo = km.UnCode(key);
                    StaticData.EnvironmentPortal = StaticData.Configuration.EnvironmentPortal;
                }
            }

            try
            {

                UnitOfWork.db.Database.Migrate();
            }
            catch (Exception)
            {
                UpdatesNewVersions.Updates.CheckNewUpdate();
                UnitOfWork.db.Database.Migrate();
            }
            txtVersion.Text = $"Version: {Info.Setting.DatabaseVersion}";


            //txtName.Text = "admin";
            //txtPassword.Text = "admin";
            //btnLogin.PerformClick();

        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {

            //this.Hide();
            try
            {
                var one = await Session.UnitOfWork.User.GetFirst();
                if (one == null)
                {
                    one = new User
                    {
                        Name = "admin",
                        Password = "admin".Encrypt(),
                        RegistrationTaxFlag = StaticData.Configuration.IssuerId,
                    };
                    await Session.UnitOfWork.User.Add(one);
                }



                txtPassword.IsEmpty();
                txtName.IsEmpty();

                string password = txtPassword.Text.Encrypt();
                var user = await Session.UnitOfWork.User.GetFirst(x => x.Name == txtName.Text && x.Password == password);
                if (user == null)
                {
                    Msg.Alart(AlartType.Error, "هذا المستخدم غير موجود");
                    return;
                }
                this.Hide();

                await GetStaticData(user);
                if (StaticData.Configuration.InvoiceLicenseType == InvoiceLicenseType.EInvoice)
                {
                    var th = new Thread(() => Application.Run(new EInvoice.Forms.frmMainEInvoice()));

                    th.SetApartmentState(ApartmentState.STA);
                    th.Start();
                }
                else if (StaticData.Configuration.InvoiceLicenseType == InvoiceLicenseType.ERecepit)
                {
                    var th = new Thread(() => Application.Run(new EReceipt.Forms.frmMainEReceipt()));
                    th.SetApartmentState(ApartmentState.STA);
                    th.Start();

                }
                else
                {
                    var th = new Thread(() => Application.Run(new frmMain()));
                    th.SetApartmentState(ApartmentState.STA);
                    th.Start();
                }

                Application.ExitThread();
                //this.Hide();
                //frmMain frm = new frmMain();
                //frm.ShowDialog();

            }
            catch (Exception ex)
            {

                if (ex is ArgumentNullException)
                {

                    Msg.Alart(AlartType.Error, "بعض الحقول فارغة");
                }
            }
        }
        public async Task GetStaticData(User user)
        {

            var branch = await Session.UnitOfWork.Branch.GetFirst();
            if (branch == null)
            {
                branch = new Branch
                {
                    Name = StaticData.Configuration.IssuerName,
                    RegistrationNumber = StaticData.Configuration.IssuerId,
                    RegionCity = ".",
                    Governate = "القاهرة",
                    Address = "",
                    BranchID = "0",
                    Street = "",
                     BuildingNumber = "0",
                    Active = true,

                };
                await Session.UnitOfWork.Branch.Add(branch);
            }
            Session.Branch = branch;
            Info.User = user;
            var cus = await Session.UnitOfWork.Customer.GetAll();
            Session.Customers = cus.ToList();
            var prod = await Session.UnitOfWork.Product.GetAll();
            Session.Products = prod.Where(x => !string.IsNullOrWhiteSpace(x.Name) && !string.IsNullOrWhiteSpace(x.ItemCode)).ToList();
            Info.RegistrationTaxFlag = StaticData.Configuration.IssuerId;
            var sendSetting = await Session.UnitOfWork.SendSetting.GetFirst();
            if (sendSetting == null)
            {

                sendSetting = AddDefualSendSetting();
                await Session.UnitOfWork.SendSetting.Add(sendSetting);
            }
            Session.SendSetting = sendSetting;

            var branches = await Session.UnitOfWork.Branch.GetAll();
            Session.Branches = branches.ToList();   
            BackgroundWorkerAutoSend.AutoSend();
        }

        public SendSetting AddDefualSendSetting()
        {
            SendSetting sendSetting;
            sendSetting = new SendSetting
            {
                AutoSendERP = false,
                AutoSendExcel = false,
                EachTimeForSendERP = 1,
                FoledPathExcel = null,
                AutoSendType = AutoSendType.Hour,
                CountOfSendOneRequst = 100,
                SaveAfterSend = true,
                ShowResultAfterSend = true,
                 MaximumCustomerPerson=50000M,
                Currency = nameof(sendSetting.Currency),
                Customer = nameof(sendSetting.Customer),
                CustomerTaxRegistration = nameof(sendSetting.CustomerTaxRegistration),
                Date = nameof(sendSetting.Date),
                DiscountAmount = nameof(sendSetting.DiscountAmount),
                DiscountPercent = nameof(sendSetting.DiscountPercent),
                ExchangeRate = nameof(sendSetting.ExchangeRate),
                ExtraInvoiceDiscount = nameof(sendSetting.ExtraInvoiceDiscount),
                InvoiceId = nameof(sendSetting.InvoiceId),
                InvoiceType = nameof(sendSetting.InvoiceType),
                ItemCode = nameof(sendSetting.ItemCode),
                ItemId = nameof(sendSetting.ItemId),
                PurchaseOrderDescription = nameof(sendSetting.PurchaseOrderDescription),
                ItemName = nameof(sendSetting.ItemName),
                PaymentMethod = nameof(sendSetting.PaymentMethod),
                Qty = nameof(sendSetting.Qty),
                PurchaseOrderReference = nameof(sendSetting.PurchaseOrderReference),
                SalesPrice = nameof(sendSetting.SalesPrice),
                SalesOrderReference = nameof(sendSetting.SalesOrderReference),
                ReferenceOldUUID = nameof(sendSetting.ReferenceOldUUID),
                SalesOrderDescription = nameof(sendSetting.SalesOrderDescription),
                T1 = nameof(sendSetting.T1),
                T2 = nameof(sendSetting.T2),
                T4 = nameof(sendSetting.T4),
                T5 = nameof(sendSetting.T5),
                T6 = nameof(sendSetting.T6),
                T8 = nameof(sendSetting.T8),
                T4SubType = nameof(sendSetting.T4SubType),

            };

            return sendSetting;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        #region FormMove
        bool drag;
        int mousex, mousey;

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            drag = true;// 'Sets the variable drag to true.

            mousex = Cursor.Position.X - this.Left; //'Sets variable mousex

            mousey = Cursor.Position.Y - this.Top; //'Sets variable mousey

        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);

            if (drag)
            {
                this.Top = Cursor.Position.Y - mousey;
                this.Left = Cursor.Position.X - mousex;
            }

        }


        private void txtName_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtPassword.Focus();
            }
        }

        private void txtPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnLogin.PerformClick();
            }
        }

        private void btnWhatsapp_Click(object sender, EventArgs e)
        {
            
        }

        private void btnYoutube_Click(object sender, EventArgs e)
        {
           

        }

        private void btnFacebook_Click(object sender, EventArgs e)
        {
           

        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            drag = false;
        }
        #endregion
    }
}

