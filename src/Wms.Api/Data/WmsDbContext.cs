using Microsoft.EntityFrameworkCore;
using Wms.Api.Domain;

namespace Wms.Api.Data;

public class WmsDbContext(DbContextOptions<WmsDbContext> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();
    public DbSet<StockMovement> StockMovements => Set<StockMovement>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(p => p.Id);
            entity.HasIndex(p => p.Sku).IsUnique();
            entity.Property(p => p.Sku).HasMaxLength(64).IsRequired();
            entity.Property(p => p.Name).HasMaxLength(200).IsRequired();
            entity.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Product_Quantity_NonNegative", "\"Quantity\" >= 0");
                t.HasCheckConstraint("CK_Product_ReorderLevel_NonNegative", "\"ReorderLevel\" >= 0");
            });
        });

        modelBuilder.Entity<StockMovement>(entity =>
        {
            entity.HasKey(m => m.Id);
            entity.HasIndex(m => m.ProductId);
            entity.ToTable(t =>
            {
                t.HasCheckConstraint("CK_StockMovement_Quantity_Positive", "\"Quantity\" > 0");
            });
        });
    }
}