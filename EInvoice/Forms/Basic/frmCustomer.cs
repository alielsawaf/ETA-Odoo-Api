using EInvoice.SDK;
using EInvoice.SDK.Models.Response;
using Global.BaseForms;
using InternalDatabase.Models;
using System;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EInvoice.Forms.Basic
{
    public partial class frmCustomer : frmBaseAdd<Customer>
    {
        public bool IsUpdate { get; set; }
        public Customer Customer { get; set; }
        public frmCustomer()
        {
            InitializeComponent();
        }
        public override async Task Save()
        {


            var entity = new Customer
            {
                InternalId = txtInternalid.Text,
                Country = cbCountries.SelectedValue.ToString(),
                CustomerType = cbCustomerType.GetValueEunm<CustomerType>(),
                Governate = txtGovernate.Text,
                BuildingNumber = txtBuildingNumber.Text,
                RegionCity = txtRegionCity.Text,
                Street = txtStreet.Text??".",
                Phone = txtPhone.Text,
                RegistrationNumber = txtRegistrationNumber.Text,
                Name = txtName.Text,
                Email=txtEmail.Text,
            };
            await Session.UnitOfWork.Customer.Add(entity);
            Session.Customers.Add(entity);
            if (IsUpdate)
            {
                Customer = entity;
                this.Close();
            }
          await  base.Save();
        }
        public override async Task Update()
        {
            Current.InternalId = txtInternalid.Text;
            Current.Name = txtName.Text;
            Current.RegistrationNumber = txtRegistrationNumber.Text;
            Current.CustomerType = cbCustomerType.GetValueEunm<CustomerType>();
            Current.Governate = txtGovernate.Text;
            Current.BuildingNumber = txtBuildingNumber.Text;
            Current.Country = cbCountries.SelectedValue.ToString();
            Current.RegionCity = txtRegionCity.Text;
            Current.Street = txtStreet.Text;
            Current.Phone = txtPhone.Text;
            Current.Email = txtEmail.Text;
            await Session.UnitOfWork.Customer.Update(Current);
            var cus = await Session.UnitOfWork.Customer.GetAll();
            Session.Customers = cus.ToList();
            if (IsUpdate)
            {
                Customer = Current;
                this.Close();
                return;
            }
            await base.Update();
        }
        public override async Task LoadData()
        {
           await base.LoadData();
            cbCustomerType.FillCompoBoxFromEunm<CustomerType>(false);
            cbCountries.DataSource = Session.Countries;
            cbCountries.DisplayMember = "Desc_ar";
            cbCountries.ValueMember = "Code";
            
            var lst = await Session.UnitOfWork.Customer.GetAll();
            Session.Customers = lst.ToList();
            lstOfEntity = new BindingList<Customer>(lst.ToList());
            dgv.DataSource = lstOfEntity;
            dgv.Columns.Add(new DataGridViewColumn { CellTemplate = new DataGridViewTextBoxCell(), DataPropertyName = nameof(Current.Name), HeaderText = "الاسم" });
            dgv.Columns.Add(new DataGridViewColumn { CellTemplate = new DataGridViewTextBoxCell(), DataPropertyName = nameof(Current.RegistrationNumber), HeaderText = "الرقم الضريبي" });

            txtName.Focus();
        }
        public override void GetData()
        {
            base.GetData();
            txtName.Text = Current.Name;
            txtInternalid.Text = Current.InternalId;
            txtRegistrationNumber.Text = Current.RegistrationNumber;
            cbCustomerType.SelectedIndex = Current.CustomerType.ToInt();
            txtPhone.Text = Current.Phone;
            cbCountries.SelectedValue = Current.Country;
            txtGovernate.Text = Current.Governate;
            txtBuildingNumber.Text = Current.BuildingNumber;
            txtRegionCity.Text = Current.RegionCity;
            txtStreet.Text = Current.Street;
            txtEmail.Text = Current.Email;
        }
        public override void Validation()
        {
            if (cbCustomerType.SelectedIndex == CustomerType.Business.ToInt())
            {
                if (!string.IsNullOrWhiteSpace(txtRegistrationNumber.Text))
                {
                    if (txtRegistrationNumber.Text.Length != 9)
                    {
                        throw new Exception("يجب ادخل الرقم الضريبي للعميل بشكل صحيح");
                    }
                }
                else
                {
                    throw new Exception("يجب ادخل الرقم الضريبي للعميل  بشكل صحيح");

                }
            }
            else if (cbCustomerType.SelectedIndex == CustomerType.Person.ToInt())
            {
                if (!string.IsNullOrWhiteSpace(txtRegistrationNumber.Text))
                {
                    if (txtRegistrationNumber.Text.Length != 14)
                    {
                        throw new Exception("يجب ادخال الرقم القومي للعميل بشكل صحيح");
                    }
                }
            }
            else
            {

            }
            txtName.IsEmpty();
            cbCountries.IsEmpty();
            base.Validation();
        }
        public override  void New()
        {
            base.New();
            var last =  Session.Customers.LastOrDefault();
            int internaid = 1;
            if (last != null)
                internaid = last.Id + 1;

            txtInternalid.Text = internaid.ToString();
            cbCountries.SelectedValue = "EG";
            txtName.Focus();
        }
        public override void Search()
        {
            dgv.DataSource = lstOfEntity.Where(x => x.Name.ToLower().Contains(txtSearch.Text.ToLower()) || x.RegistrationNumber.ToLower().Contains(txtSearch.Text.ToLower())).ToList();
            base.Search();
        }
        public async override Task ImportFromTaxAuthority()
        {
            API aPI = new API();
            var GetRecentDocumentsModel = await aPI.GetRecentDocuments("1");
           await AddList(GetRecentDocumentsModel);
            if (GetRecentDocumentsModel.metadata.totalPages > 1)
                for (int i = 2; i <= GetRecentDocumentsModel.metadata.totalPages; i++)
                {
                    GetRecentDocumentsModel = await aPI.GetRecentDocuments(i.ToString());
                  await  AddList(GetRecentDocumentsModel);
                }


           
           await base.ImportFromTaxAuthority();
        }

        private async Task AddList(GetRecentDocumentsModel getRecentDocumentsModel)
        {
            if (getRecentDocumentsModel == null) return;
            var newlstProducts = getRecentDocumentsModel.result.Where(x => x.receiverId != StaticData.Configuration.IssuerId).DistinctBy(x => x.receiverName).Select(x => new Customer { InternalId = x.receiverId, Name = x.receiverName, RegistrationNumber = x.receiverId, Country = "EG", Governate = "Cairo", CustomerType = string.IsNullOrWhiteSpace(x.receiverId)? CustomerType.Person: CustomerType.Business, RegionCity = "Cairo" }).ToList();
            var lst = newlstProducts.Where(x => !Session.Customers.Any(d => d.Name == x.Name ||d.RegistrationNumber==x.RegistrationNumber)).ToList();
            if (lst.Count == 0) return;
            await Session.UnitOfWork.Customer.Add(lst);
            var customers = await Session.UnitOfWork.Customer.GetAll();
            Session.Customers = customers.ToList();
        }

        private void splitContainer1_Panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
