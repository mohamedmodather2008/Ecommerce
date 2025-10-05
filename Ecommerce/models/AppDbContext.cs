using Microsoft.EntityFrameworkCore;

namespace Ecommerce.models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Customer> Customers { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Proudct> Proudcts { get; set; }
        public DbSet<CustomerProfile> customerProfiles { get; set; }

        public DbSet<Order> orders { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Customer>().HasKey(x => x.Id);
            modelBuilder.Entity<Customer>().HasData(
                new Customer { Id = 1, Name = "Omar", EmailAddress = "omar.0523025@gmail.com", PhoneNumber = 01229045863, Password = "123aaa", ConfirmPassword = "123aaa" },
                new Customer { Id=2,Name="mohamed" , EmailAddress ="mohamed0523081@gmail.com " ,PhoneNumber=01202320516 ,Password="mohamed",ConfirmPassword="mohamed"}
                
                );

            modelBuilder.Entity<CustomerProfile>().HasKey(x => x.Id);
            modelBuilder.Entity<Proudct>().HasKey(x => x.Id);
            modelBuilder.Entity<Category>().HasKey(x => x.Id);
            modelBuilder.Entity<Order>().HasKey(x => x.Id);


            modelBuilder.Entity<CustomerProfile>().HasOne(x => x.Customer).WithOne(x => x.CustomerProfile).HasForeignKey<CustomerProfile>(x => x.CustomerID);
            
            modelBuilder.Entity<Customer>().HasMany(x=>x.Orders).WithOne(x=>x.Customer).HasForeignKey(x=>x.CustomerId);
            modelBuilder.Entity<Proudct>().HasMany(x => x.Orders).WithMany(e => e.Proudct);
            modelBuilder.Entity<Category>().HasMany(x => x.Proudcts).WithOne(x => x.Category).HasForeignKey(x => x.categoryId);
        }
    }
}
