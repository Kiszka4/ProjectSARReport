
using Microsoft.EntityFrameworkCore;
using ProjectSARReport.Models;

namespace ProjectSARReport.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<TransactionAnomaly> TransactionAnomalies { get; set; }
        public DbSet<SARReport> SARReports { get; set; }
        public DbSet<RiskFinding> RiskFindings { get; set; }
        public DbSet<WatchlistedAddress> WatchlistedAddresses { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Precyzja kwot
            modelBuilder.Entity<TransactionAnomaly>()
                .Property(t => t.Amount)
                .HasPrecision(38, 18);

            modelBuilder.Entity<TransactionAnomaly>()
                .Property(t => t.AmountUsd)
                .HasPrecision(18, 2);

            modelBuilder.Entity<SARReport>()
                .Property(x => x.Amount)
                .HasPrecision(38, 18);

            modelBuilder.Entity<SARReport>()
                .Property(x => x.AmountUsd)
                .HasPrecision(18, 2);

            // Relacja RiskFinding -> TransactionAnomaly
            modelBuilder.Entity<RiskFinding>()
                .HasOne<TransactionAnomaly>()
                .WithMany()
                .HasForeignKey(x => x.TransactionAnomalyId)
                .OnDelete(DeleteBehavior.Cascade);

            // Relacja SARReport -> TransactionAnomaly
            modelBuilder.Entity<SARReport>()
                .HasOne<TransactionAnomaly>()
                .WithMany()
                .HasForeignKey(x => x.TransactionAnomalyId)
                .OnDelete(DeleteBehavior.Restrict);

            // Indeksy
            modelBuilder.Entity<TransactionAnomaly>()
                .HasIndex(x => x.TransactionHash)
                .IsUnique();

            modelBuilder.Entity<WatchlistedAddress>()
                .HasIndex(x => x.Address)
                .IsUnique();

            modelBuilder.Entity<SARReport>()
                .HasIndex(x => x.ReportNumber)
                .IsUnique();
        }
    }
}
