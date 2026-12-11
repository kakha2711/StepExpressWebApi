
using Microsoft.EntityFrameworkCore;
using WebExpress.Domane.Models.Entities;

namespace WebExpress.Infrastructure.Data
{
    public class StepExpresDbContext : DbContext
    {
        public StepExpresDbContext(DbContextOptions<StepExpresDbContext> options) : base(options)
        {
        }

        public DbSet<Route> Routes { get; set; }
        public DbSet<Truck> Trucks { get; set; }
        public DbSet<Driver> Drivers { get; set; }


    }
}
