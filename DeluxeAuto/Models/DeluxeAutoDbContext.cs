using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace DeluxeAuto.Models
{
    public class DeluxeAutoDbContext : IdentityDbContext
    {
        public DeluxeAutoDbContext(DbContextOptions<DeluxeAutoDbContext> options) : base(options)
        {
        }

        public DbSet<CarClass> CarClasses { get; set; }
        public DbSet<Car> Cars { get; set; }
        public DbSet<BookingCartItem> BookingCartItems { get; set; }
        public DbSet<Rental> Rentals { get; set; }
        public DbSet<RentalDetail> RentalDetails { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Car>().Property(c => c.Transmission).HasConversion<string>().HasMaxLength(20);
            builder.Entity<Car>().Property(c => c.FuelType).HasConversion<string>().HasMaxLength(20);

            builder.Entity<Rental>().Property(r => r.Status).HasConversion<string>().HasMaxLength(20).IsConcurrencyToken();

            builder.Entity<Car>().Property(c => c.Brand).HasMaxLength(50);
            builder.Entity<Car>().Property(c => c.Model).HasMaxLength(50);
            builder.Entity<CarClass>().Property(c => c.Name).HasMaxLength(50);

            builder.Entity<RentalDetail>().HasIndex(d => new { d.CarId, d.StartDate, d.EndDate });
        }
    }
}
