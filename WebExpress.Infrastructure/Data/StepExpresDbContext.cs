
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using WebExpress.Domane.Models.Entities;

namespace WebExpress.Infrastructure.Data
{
    //public class StepExpresDbContext : DbContext
    public class StepExpresDbContext : IdentityDbContext<ApplicationUser>
    {
        public StepExpresDbContext(DbContextOptions<StepExpresDbContext> options) : base(options)
        {
        }

        public DbSet<Route> Routes { get; set; }
        public DbSet<Truck> Trucks { get; set; }
        public DbSet<Driver> Drivers { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Map Truck properties to existing database columns
            builder.Entity<Truck>()
                .Property(t => t.Model)
                .HasColumnName("Modeli");

            builder.Entity<Truck>()
                .Property(t => t.GrossWaight)
                .HasColumnName("GrossWaite");

            builder.Entity<Truck>()
                .Property(t => t.IsAvailable)
                .HasColumnName("IsActive");
        }
    }
}
