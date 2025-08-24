using Global.BaseForms;
using System;

namespace EInvoice.Forms.Basic
{
    public partial class frmChangePassword : frmMaster
    {
        public frmChangePassword()
        {
            InitializeComponent();
           
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                txtName.IsEmpty();
                txtOldPassword.IsEmpty();
                txtNewPassword.IsEmpty();
                txtConfimPassword.IsEmpty();
                if (txtNewPassword.Text.Trim() != txtConfimPassword.Text.Trim())
                {
                    Msg.Alart(AlartType.Error, "كلمة المرورو الجديدة غير مطابقة");
                    return;
                }
                var user = Info.User;
               
                if (user.Password.Decrypt() != txtOldPassword.Text)
                {
                    Msg.Alart(AlartType.Error, "كلمة المرورو القديمة غير مطابقة");
                    return;
                }
                user.Password = txtNewPassword.Text.Encrypt();
                user.Name = txtName.Text;
                Session.UnitOfWork.User.Update(user);
                Info.User = user;
                Msg.Alart(AlartType.Save, "تم الحفظ بنجاح");
                this.Close();
            }
            catch (Exception ex)
            {

                if (ex is ArgumentNullException)
                {

                    Msg.Alart(AlartType.Error, "بعض الحقول فارغة");
                }
            }
        }

        private void frmChangePassword_Load(object sender, EventArgs e)
        {
            txtName.Text = Info.User.Name;
        }
    }
}
