using Microsoft.EntityFrameworkCore;
using WarrantRiskMonitor.Api.Models.EF.Data;

namespace WarrantRiskMonitor.Api.Models.EF.DataAccess;

public partial class WarrantDbContext : DbContext
{
    public WarrantDbContext(DbContextOptions<WarrantDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<WarrantMaster> WarrantMasters { get; set; }
    public virtual DbSet<WarrantTrialLog> WarrantTrialLogs { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<WarrantMaster>(entity =>
        {
            entity.ToTable("Warrant_Master", "dbo");
            entity.HasKey(e => e.WarrantId);

            entity.Property(e => e.WarrantId).HasColumnName("Warrant_ID").HasMaxLength(10).IsUnicode(false);
            entity.Property(e => e.StrikePrice).HasColumnName("Strike_Price").HasPrecision(18, 4);
            entity.Property(e => e.ConversionRatio).HasColumnName("Conversion_Ratio").HasPrecision(18, 4);
            entity.Property(e => e.WarrantType).HasColumnName("Warrant_Type").HasMaxLength(4).IsUnicode(false);
            entity.Property(e => e.PositionQty).HasColumnName("Position_Qty").HasDefaultValue(0);
        });

        modelBuilder.Entity<WarrantTrialLog>(entity =>
        {
            entity.ToTable("Warrant_Trial_Log", "dbo");
            entity.HasKey(e => e.LogId);

            entity.Property(e => e.LogId).HasColumnName("Log_ID").ValueGeneratedOnAdd();
            entity.Property(e => e.WarrantId).HasColumnName("Warrant_ID").HasMaxLength(10).IsUnicode(false);
            entity.Property(e => e.MarketPrice).HasColumnName("Market_Price").HasPrecision(18, 4);
            entity.Property(e => e.TheoryPrice).HasColumnName("Theory_Price").HasPrecision(18, 4);
            entity.Property(e => e.HedgeQty).HasColumnName("Hedge_Qty").HasPrecision(18, 2);
            entity.Property(e => e.CreatedTime).HasColumnName("Created_Time").HasDefaultValueSql("GETDATE()");
        });
    }
}
