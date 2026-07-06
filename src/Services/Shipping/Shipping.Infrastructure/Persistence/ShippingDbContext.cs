using Microsoft.EntityFrameworkCore;
using Shipping.Domain;
using Shipping.Application;

namespace Shipping.Infrastructure.Persistence;

public class ShippingDbContext : DbContext, IUnitOfWork
{
    public DbSet<Shipment> Shipments { get; set; } = null!;

    public ShippingDbContext(DbContextOptions<ShippingDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Shipment>(builder =>
        {
            builder.HasKey(s => s.Id);
            builder.Property(s => s.OrderId).IsRequired();
            builder.Property(s => s.ShippingAddress).IsRequired().HasMaxLength(512);
            builder.Property(s => s.Status);
            builder.Property(s => s.TrackingNumber).HasMaxLength(64);

            builder.HasMany(s => s.Items)
                .WithOne()
                .HasForeignKey("ShipmentId");

            builder.ToTable("Shipments");
        });

        modelBuilder.Entity<ShipmentItem>(builder =>
        {
            builder.HasKey(i => i.Id);
            builder.Property(i => i.Sku).IsRequired().HasMaxLength(64);
            builder.Property(i => i.ProductName).IsRequired().HasMaxLength(256);
            builder.ToTable("ShipmentItems");
        });
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await base.SaveChangesAsync(cancellationToken);
    }
}
