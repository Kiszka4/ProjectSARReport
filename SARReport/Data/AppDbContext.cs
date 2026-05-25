using Microsoft.EntityFrameworkCore;
using ProjectSARReport.Models;

namespace ProjectSARReport.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<TransactionAnomaly> TransactionAnomalies { get; set; }

        public DbSet<SARReport> SARReports { get; set; }
    

    protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<TransactionAnomaly>()
                .Property(t => t.Amount)
                .HasPrecision(18, 8);
        }
    }
}
