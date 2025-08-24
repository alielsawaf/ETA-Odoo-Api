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
    public partial class frmUser : frmBaseAdd<User>
    {
        public frmUser()
        {
            InitializeComponent();
        }
        public override async Task Save()
        {


            var entity = new User
            {
                
                Password = txtPassword.Text.Encrypt(),
                Name = txtName.Text,

            };
            await Session.UnitOfWork.User.Add(entity);
           await base.Save();
        }
        public override async Task Update()
        {
            Current.Name = txtName.Text;
            Current.Password = txtPassword.Text.Encrypt();
            
            await Session.UnitOfWork.User.Update(Current);
            var cus = await Session.UnitOfWork.User.GetAll();
           await base.Update();
        }
        public override async Task LoadData()
        {
           await base.LoadData();
           
            var lst = await Session.UnitOfWork.User.GetAll();
            lstOfEntity = new BindingList<User>(lst.ToList());
            dgv.DataSource = lstOfEntity;
            dgv.Columns.Add(new DataGridViewColumn { CellTemplate = new DataGridViewTextBoxCell(), DataPropertyName = nameof(Current.Name), HeaderText = "الاسم" });
            dgv.Columns.Add(new DataGridViewColumn { CellTemplate = new DataGridViewTextBoxCell(), DataPropertyName = nameof(Current.Password), HeaderText = "كلمةالمرور" ,Name=nameof(Current.Password)});
            dgv.Columns[nameof(Current.Password)].Visible = false;
            txtName.Focus();
        }
        public override void GetData()
        {
            base.GetData();
            txtName.Text = Current.Name;
            txtPassword.Text = Current.Password.Decrypt();
        }
        public override void Validation()
        {
           
            txtName.IsEmpty();
            txtPassword.IsEmpty();
            base.Validation();
        }
        public override  void New()
        {
            base.New();
           
            txtName.Focus();
        }
        public override void Search()
        {
            dgv.DataSource = lstOfEntity.Where(x => x.Name.ToLower().Contains(txtSearch.Text.ToLower()) ).ToList();
            base.Search();
        }
        public  override async Task ImportFromTaxAuthority()
        {


            await Task.CompletedTask;
        }

       
    }
}
