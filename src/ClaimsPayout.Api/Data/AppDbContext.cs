using ClaimsPayout.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace ClaimsPayout.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Claim> Claims => Set<Claim>();
    public DbSet<Payout> Payouts => Set<Payout>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Claim>(e =>
        {
            e.Property(x => x.PolicyNumber).HasMaxLength(30);
            e.Property(x => x.ClaimedAmount).HasPrecision(18, 2);
            e.Property(x => x.ApprovedAmount).HasPrecision(18, 2);
            e.Property(x => x.PaidAmount).HasPrecision(18, 2);
            e.Property(x => x.Version).IsConcurrencyToken();
        });
        b.Entity<Payout>(e =>
        {
            e.Property(x => x.Reference).HasMaxLength(40);
            e.Property(x => x.Amount).HasPrecision(18, 2);
            e.HasIndex(x => x.Reference).IsUnique();
        });
    }
}