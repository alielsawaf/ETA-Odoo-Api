using Global.BaseForms;
using InternalDatabase.Models;
using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EInvoice.Forms.Basic
{
    public partial class frmBranch : frmBaseAdd<Branch>
    {
        public frmBranch()
        {
            InitializeComponent();
        }
        public override async Task Save()
        {
            await DeActiveAllBranch();
            var entity = new Branch
            {
                Name = txtName.Text,
                TaxNumber = txtTaxNumber.Text,
                Logo = picLogo.Image.ImageToArrByte(),
                Phone1 = txtPhone1.Text,
                Phone2 = txtPhone2.Text,
                Phone3 = txtPhone3.Text,
                Address = txtAdderss.Text,
                Email = txtEmail.Text,
                Fax = txtFax.Text,
                AccountNo = txtAccountNo.Text,
                BankName = txtBankName.Text,
                IBANNumber = txtIBANNumber.Text,
                BankAddress = txtBankAddress.Text,
                RegistrationNumber = txtRegistrationNumber.Text,
                BranchID = txtBranchId.Text,
                Governate = txtGovernate.Text,
                RegionCity = txtRegionCity.Text,
                BuildingNumber = txtBuildingNumber.Text,
                Street = txtStreet.Text,
                Active = chActive.Checked,
            };
            await Session.UnitOfWork.Branch.Add(entity);
            Session.Branch = entity;
            lstOfEntity.Add(entity);
            await base.Save();
        }

        private async Task DeActiveAllBranch()
        {
            if (chActive.Checked)
            {
                var lst = await Session.UnitOfWork.Branch.GetAll();
                foreach (var item in lst)
                {
                    item.Active = false;
                }
                await Session.UnitOfWork.Branch.Update(lst.ToList());

            }
        }

        public override async Task Update()
        {
            await DeActiveAllBranch();
            Current.Name = txtName.Text;
            Current.TaxNumber = txtTaxNumber.Text;
            Current.Logo = picLogo.Image.ImageToArrByte();
            Current.Phone1 = txtPhone1.Text;
            Current.Phone2 = txtPhone2.Text;
            Current.Phone3 = txtPhone3.Text;
            Current.Address = txtAdderss.Text;
            Current.Email = txtEmail.Text;
            Current.Fax = txtFax.Text;
            Current.AccountNo = txtAccountNo.Text;
            Current.BankName = txtBankName.Text;
            Current.IBANNumber = txtIBANNumber.Text;
            Current.BankAddress = txtBankAddress.Text;
            Current.RegistrationNumber = txtRegistrationNumber.Text;
            Current.BranchID = txtBranchId.Text;
            Current.Governate = txtGovernate.Text;
            Current.RegionCity = txtRegionCity.Text;
            Current.Street = txtStreet.Text;
            Current.BuildingNumber = txtBuildingNumber.Text;
            Current.Active = chActive.Checked;
            await Session.UnitOfWork.Branch.Update(Current);
            Session.Branch = Current;
            lstOfEntity.ResetBindings();
            await base.Update();
        }
        public override async Task LoadData()
        {

            await base.LoadData();
            var lst = await Session.UnitOfWork.Branch.GetAll();
            lstOfEntity = new BindingList<Branch>(lst.ToList());
            dgv.DataSource = lstOfEntity;
            dgv.Columns.Add(new DataGridViewColumn { CellTemplate = new DataGridViewTextBoxCell(), DataPropertyName = nameof(Current.Name), HeaderText = "الاسم" });
            dgv.Columns.Add(new DataGridViewColumn { CellTemplate = new DataGridViewTextBoxCell(), DataPropertyName = nameof(Current.Phone1), HeaderText = "رقم الهاتف" });
            dgv.Columns.Add(new DataGridViewColumn { CellTemplate = new DataGridViewTextBoxCell(), DataPropertyName = nameof(Current.RegistrationNumber), HeaderText = "الرقم الضريبي" });
            Session.Branches = lst.ToList();
            txtName.Focus();
        }
        public override void GetData()
        {
            base.GetData();
            if (Current == null) return;
            txtName.Text = Current.Name;
            txtName.Text = Current.Name;
            txtTaxNumber.Text = Current.TaxNumber;
            picLogo.Image = Current.Logo.ArrByteToImage();
            txtPhone1.Text = Current.Phone1;
            txtPhone2.Text = Current.Phone2;
            txtPhone3.Text = Current.Phone3;
            txtAdderss.Text = Current.Address;
            txtEmail.Text = Current.Email;
            txtFax.Text = Current.Fax;
            txtAccountNo.Text = Current.AccountNo;
            txtBankName.Text = Current.BankName;
            txtIBANNumber.Text = Current.IBANNumber;
            txtBankAddress.Text = Current.BankAddress;
            txtRegistrationNumber.Text = Current.RegistrationNumber;
            txtBranchId.Text = Current.BranchID;
            txtGovernate.Text = Current.Governate;
            txtRegionCity.Text = Current.RegionCity;
            txtStreet.Text = Current.Street;
            txtBuildingNumber.Text = Current.BuildingNumber;
            chActive.Checked = Current.Active;
            txtName.Focus();
        }
        public override void Validation()
        {
            txtName.IsEmpty();

            base.Validation();
        }
        public override void New()
        {
            base.New();
            txtRegistrationNumber.Text = StaticData.Configuration.IssuerId;
        }
        public override void Search()
        {
            dgv.DataSource = lstOfEntity.Where(x => x.Name.ToLower().Contains(txtSearch.Text.ToLower()) || x.TaxNumber.ToLower().Contains(txtSearch.Text.ToLower())).ToList();
            base.Search();
        }

        private void greenButton2_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd1 = new OpenFileDialog();
            ofd1.Filter = "ملفات الصور|*.JPG;*.JPEG;*.PNG;*.GIF;*.BMP";
            if (ofd1.ShowDialog() == DialogResult.OK)
            {
                picLogo.Image = Image.FromFile(ofd1.FileName);
            }
        }

        private void greenButton1_Click(object sender, EventArgs e)
        {
            picLogo.Image = null;
        }

        private void splitContainer1_Panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
