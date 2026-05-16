using Microsoft.EntityFrameworkCore;
using SMS_MT5.Models;

namespace SMS_MT5.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        // Tables
        public DbSet<User> Users { get; set; }
        public DbSet<Contact> Contacts { get; set; }
        public DbSet<Message> Messages { get; set; }
        public DbSet<Service> Services { get; set; }
        public DbSet<UserService> UserServices { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            
            modelBuilder.Entity<Service>()
                .Property(s => s.Price)
                .HasColumnType("decimal(18,2)");

         
            modelBuilder.Entity<Service>().HasData(
                new Service { Id = 1, Name = "1 Month Subscription", Price = 300, Description = "Enjoy Premium Online SSMS Site For 1 Month." },
                new Service { Id = 2, Name = "6 Month Subscription", Price = 600, Description = "Enjoy Premium Online SSMS Site For 6 Months." },
                new Service { Id = 3, Name = "1 Year Subscription", Price = 1000, Description = "Enjoy Premium Online SSMS Site For 1 Year." }
            );
        }
    }
}
