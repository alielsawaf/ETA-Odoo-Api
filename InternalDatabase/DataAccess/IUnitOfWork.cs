using InternalDatabase.Models;

namespace InternalDatabase.DataAccess
{
    public interface IUnitOfWork
    {
       
        ICmd<Product> Product { get;  }
        ICmd<Order> Order { get;  } 
        ICmd<OrderDetail> OrderDetail { get; }
        ICmd<Setting> Setting { get; }
        ICmd<Customer> Customer { get; }
        ICmd<User>  User { get; }
        ICmd<Branch>  Branch { get; }
        ICmd<SendSetting> SendSetting { get; }
       

    }
}
