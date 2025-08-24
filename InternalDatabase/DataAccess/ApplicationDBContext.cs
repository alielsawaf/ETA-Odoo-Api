using InternalDatabase.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace InternalDatabase.DataAccess
{
    public class ApplicationDBContext : DbContext
    {
        //public static string Password = "Sherif";
        public static  string ConnectionString = "Data Source=E-Invoice-Tax.db";

        public ApplicationDBContext()
        {

            //Database.EnsureCreated();

        }
        public DbSet<Product> Products { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }
        public DbSet<Setting> Settings { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Customer>  Customers { get; set; }
        public DbSet<Branch>  Branches { get; set; }
        public DbSet<SendSetting>   SendSettings { get; set; }


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
           
            optionsBuilder.UseSqlite(ConnectionString);
            base.OnConfiguring(optionsBuilder);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //    var cascadeFKs = modelBuilder.Model.GetEntityTypes()
            //.SelectMany(t => t.GetForeignKeys())
            //.Where(fk =>  fk.DeleteBehavior == DeleteBehavior.Restrict);

            //    foreach (var fk in cascadeFKs)
            //        fk.DeleteBehavior = DeleteBehavior.Cascade;
          
            modelBuilder.Entity<Order>()
                       .HasOne(o => o.Customer)
                       .WithMany(c => c.Orders)
                       .HasForeignKey("CustomerId")
                       .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<OrderDetail>()
                       .HasOne(o => o.Order)
                       .WithMany(c => c.Orderdetails)
                       .HasForeignKey(x => x.OrderId)
                       .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<OrderDetail>()
                       .HasOne(o => o.Product)
                       .WithMany(c => c.OrderDetails)
                       .HasForeignKey("ProductId")
                       .OnDelete(DeleteBehavior.NoAction);

             modelBuilder.Entity<TaxableItem>()
                       .HasOne(o => o.OrderDetail)
                       .WithMany(c => c.TaxableItems)
                       .HasForeignKey("OrderDetailId")
                       .OnDelete(DeleteBehavior.Cascade);

            base.OnModelCreating(modelBuilder);

        }
        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var selectedEntityList = ChangeTracker.Entries()
                                    .Where(x => x.Entity is Base &&
                                    (x.State == EntityState.Added || x.State == EntityState.Modified));


            foreach (var entity in selectedEntityList)
            {
                if (entity.State == EntityState.Added)
                {
                    ((Base)entity.Entity).RowStatus = RowStatus.Active;
                    ((Base)entity.Entity).RegistrationTaxFlag = Info.RegistrationTaxFlag;
                    ((Base)entity.Entity).UserId = Info.User==null?1:Info.User.Id;
                }
            }
            return base.SaveChangesAsync(cancellationToken);
        }
    }
}
