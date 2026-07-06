using Microsoft.EntityFrameworkCore;
using Inventory.Domain;
using Inventory.Application;

namespace Inventory.Infrastructure.Persistence;

public class InventoryDbContext : DbContext, IUnitOfWork
{
    public DbSet<InventoryItem> InventoryItems { get; set; } = null!;

    public InventoryDbContext(DbContextOptions<InventoryDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<InventoryItem>(builder =>
        {
            builder.HasKey(i => i.Id);
            builder.HasIndex(i => i.Sku).IsUnique();
            builder.Property(i => i.Sku).IsRequired().HasMaxLength(64);
            builder.Property(i => i.ProductName).IsRequired().HasMaxLength(256);
            builder.Property(i => i.QuantityOnHand);
            builder.Property(i => i.QuantityReserved);
            builder.Property(i => i.ReorderLevel);
            builder.ToTable("InventoryItems");
        });
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await base.SaveChangesAsync(cancellationToken);
    }
}
