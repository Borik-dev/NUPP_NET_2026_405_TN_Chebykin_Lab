using System;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;


namespace ElectronicsOnlineStore.Infrastructure
{
    public class ElectronicOnlineStoreContext : DbContext
    {
        public ElectronicOnlineStoreContext()
            : base("name=ElectronicOnlineStoreContext")
        {
        }

        public DbSet<ProductModel> Products { get; set; }
        public DbSet<ComputerModel> Computers { get; set; }
        public DbSet<SmartphoneModel> Smartphones { get; set; }
        public DbSet<CustomerModel> Customers { get; set; }
        public DbSet<CustomerProfileModel> CustomerProfiles { get; set; }
        public DbSet<OrderModel> Orders { get; set; }
        public DbSet<OrderItemModel> OrderItems { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {

            //конфігуруванн сутностей до таблиць бд
            modelBuilder.Entity<ProductModel>().ToTable("Products");
            modelBuilder.Entity<SmartphoneModel>().ToTable("Smartphones");
            modelBuilder.Entity<ComputerModel>().ToTable("Computers");
            modelBuilder.Entity<OrderModel>().ToTable("Orders");
            modelBuilder.Entity<CustomerModel>().ToTable("Customers");
            modelBuilder.Entity<CustomerProfileModel>().ToTable("CustomerProfiles");
            modelBuilder.Entity<OrderItemModel>().ToTable("OrderItems");

            //опис схеми бд для таблиці Замовлень до таблиці Клієнтів 
            modelBuilder.Entity<OrderModel>()
            .HasRequired(o => o.Customer)
            .WithMany(c => c.Orders)
            .HasForeignKey(o => o.CustomerId);

            //опис схеми бд для таблиці Клієнтів
            modelBuilder.Entity<CustomerModel>()
            .HasRequired(c => c.CustomerProfile)
            .WithRequiredPrincipal(cp => cp.Customer);

            //опис схеми бд для таблиці Замовлень до таблиці Продуктів Замовлення
            modelBuilder.Entity<OrderItemModel>()
            .HasRequired(oi => oi.Product)
            .WithMany(p => p.OrderItems)
            .HasForeignKey(oi => oi.ProductId);

            // Order -> OrderItem
            modelBuilder.Entity<OrderItemModel>()
            .HasRequired(oi => oi.Order)
            .WithMany(o => o.Items)
            .HasForeignKey(oi => oi.OrderId);

            base.OnModelCreating(modelBuilder);


        }

    }

} 

