using GoldRateAPI.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace GoldRateAPI.Data
{
    public class AppDbContext : IdentityDbContext<ApplicationUser>
    {
        public DbSet<OtpVerification> OtpVerifications { get; set; }
        public DbSet<GoldRate> GoldRates { get; set; }
        public DbSet<EditRequest> EditRequests { get; set; }
        public DbSet<Purchase> Purchases { get; set; }
        public DbSet<Commission> Commissions { get; set; }
        public DbSet<PerformanceBonus> PerformanceBonuses { get; set; }
        public DbSet<WalletTransaction> WalletTransactions { get; set; }


        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.Entity<ApplicationUser>().ToTable("Users");

            // ─── Decimal precision settings ───

            // ApplicationUser
            builder.Entity<ApplicationUser>()
                .Property(u => u.WalletBalance)
                .HasPrecision(18, 4);

            // GoldRate
            builder.Entity<GoldRate>()
                .Property(g => g.RatePerGram)
                .HasPrecision(18, 2);

            // Purchase
            builder.Entity<Purchase>()
                .Property(p => p.AmountPaid)
                .HasPrecision(18, 2);

            builder.Entity<Purchase>()
                .Property(p => p.GoldGrams)
                .HasPrecision(18, 4);  

            // Commission
            builder.Entity<Commission>()
                .Property(c => c.Amount)
                .HasPrecision(18, 2);

            builder.Entity<Commission>()
                .Property(c => c.Percentage)
                .HasPrecision(5, 2);

            // PerformanceBonus
            builder.Entity<PerformanceBonus>()
                .Property(p => p.TotalTeamBusiness)
                .HasPrecision(18, 2);

            builder.Entity<PerformanceBonus>()
                .Property(p => p.BonusAmount)
                .HasPrecision(18, 2);

            builder.Entity<PerformanceBonus>()
                .Property(p => p.BonusPercentage)
                .HasPrecision(5, 2);

            // WalletTransaction
            builder.Entity<WalletTransaction>()
                .Property(w => w.Amount)
                .HasPrecision(18, 2);

            builder.Entity<WalletTransaction>()
                .Property(w => w.BalanceAfter)
                .HasPrecision(18, 4);
        }
    }
}