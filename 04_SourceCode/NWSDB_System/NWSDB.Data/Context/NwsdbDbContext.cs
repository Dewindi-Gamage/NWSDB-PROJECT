using Microsoft.EntityFrameworkCore;
using NWSDB.Models.Entities;

namespace NWSDB.Data.Context
{
    public class NwsdbDbContext : DbContext
    {
        public NwsdbDbContext(DbContextOptions<NwsdbDbContext> options)
            : base(options)
        {
        }

        public DbSet<Role> Roles { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Bill> Bills { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<WaterUsage> WaterUsages { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Decimal precision
            modelBuilder.Entity<Bill>()
                .Property(b => b.Amount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Payment>()
                .Property(p => p.Amount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<WaterUsage>()
                .Property(w => w.UsageValue)
                .HasPrecision(18, 2);

            // Prevent multiple cascade path error
            modelBuilder.Entity<Payment>()
                .HasOne(p => p.Customer)
                .WithMany()
                .HasForeignKey(p => p.CustomerId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Payment>()
                .HasOne(p => p.Bill)
                .WithMany()
                .HasForeignKey(p => p.BillId)
                .OnDelete(DeleteBehavior.Cascade);

            // Default roles
            modelBuilder.Entity<Role>().HasData(
                new Role
                {
                    RoleId = 1,
                    RoleName = "Administrator"
                },
                new Role
                {
                    RoleId = 2,
                    RoleName = "Customer"
                }
            );
        }
    }
}