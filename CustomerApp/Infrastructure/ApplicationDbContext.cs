using Microsoft.EntityFrameworkCore;
using CustomerApp.Domain.Model;

namespace CustomerApp.Infrastructure
{
    public class ApplicationDbContext: DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        public DbSet<Customer> Customers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Customer>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired();
                entity.Property(e => e.Address).IsRequired();
                entity.Property(e => e.Age).IsRequired();
            });
            modelBuilder.Entity<Customer>().HasData(
                new Customer { 
                    Id=new Guid("e92ac3f3-6f45-40a7-abdf-f507c741079a"), 
                    Address="3 John Street, Pretoria", 
                    Age=23,
                    Name="Thabo Moshotho"
                },
                new Customer
                {
                    Id = new Guid("d7e1c16b-d699-4cfc-862f-46cff8f9d404"),
                    Address = "4 George Street, Pretoria",
                    Age = 24,
                    Name = "Thabiso Moshotho"
                }, new Customer
                {
                    Id = new Guid("170bbf86-1e4b-41a8-8d62-e67b2948f759"),
                    Address = "3 John Street, Pretoria",
                    Age = 33,
                    Name = "Tom Bradwin"
                }
                );
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
            base.OnModelCreating(modelBuilder);
        }
    }
}
