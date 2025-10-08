using Microsoft.EntityFrameworkCore;
using UthyrningsApp5.Models;

namespace UthyrningsApp5.Data
{
    public class ApplicationDbContext:DbContext
    {
        public DbSet<Car> Cars { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Admin> Admins { get; set; }

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<UthyrningsApp5.Models.Admin> Admin { get; set; } = default!;

        //EFcore sparar url som jsonsträng i nvarchar(max) kolumnen ImageUrls i Car
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Car>(entity =>
            {
                //konverterar List<string> till json
                entity.Property(e => e.ImageUrls)
                    .HasConversion(
                        v => string.Join(',', v), // konverterar till komma-separerad sträng
                        v => v.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList()) //konverterar tillbaka från komma-separerad sträng till List<string>
                    .HasColumnType("nvarchar(max)");
            });
            base.OnModelCreating(modelBuilder);
        }

    }
}
