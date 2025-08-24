using InternalDatabase.Models;

namespace InternalDatabase.DataAccess
{
    public class UnitOfWork : IUnitOfWork
    {
        public static ApplicationDBContext db { get; set; }

        private ICmd<Product> _Product;
        private ICmd<Order> _Order;
        private ICmd<OrderDetail> _OrderDetail;
        private ICmd<Setting> _Setting;
        private ICmd<User> _User;
        private ICmd<Customer> _Customer;
        private ICmd<Branch> _Branch;
        private ICmd<SendSetting> _SendSetting;



        public ICmd<Product> Product { get { if (_Product == null) _Product = new Cmd<Product>(db); return _Product; } }

        public ICmd<Order> Order { get { if (_Order == null) _Order = new Cmd<Order>(db); return _Order; } }

        public ICmd<OrderDetail> OrderDetail { get { if (_OrderDetail == null) _OrderDetail = new Cmd<OrderDetail>(db); return _OrderDetail; } }
        public ICmd<Setting> Setting { get { if (_Setting == null) _Setting = new Cmd<Setting>(db); return _Setting; } }
        public ICmd<User> User { get { if (_User == null) _User = new Cmd<User>(db); return _User; } }

        public ICmd<Customer> Customer { get { if (_Customer == null) _Customer = new Cmd<Customer>(db); return _Customer; } }
        public ICmd<Branch> Branch { get { if (_Branch == null) _Branch = new Cmd<Branch>(db); return _Branch; } }
        public ICmd<SendSetting> SendSetting { get { if (_SendSetting == null) _SendSetting = new Cmd<SendSetting>(db); return _SendSetting; } }




    }
}
