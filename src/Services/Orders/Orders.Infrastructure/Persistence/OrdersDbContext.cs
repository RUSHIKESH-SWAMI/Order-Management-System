using Microsoft.EntityFrameworkCore;
using Orders.Domain;
using Orders.Application;

namespace Orders.Infrastructure.Persistence;

public class OrdersDbContext : DbContext, IUnitOfWork
{
    public DbSet<Order> Orders { get; set; } = null!;

    public OrdersDbContext(DbContextOptions<OrdersDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Order>(builder =>
        {
            builder.HasKey(o => o.Id);
            builder.Property(o => o.CustomerName).IsRequired().HasMaxLength(256);
            builder.Property(o => o.CustomerEmail).IsRequired().HasMaxLength(256);
            builder.Property(o => o.ShippingAddress).IsRequired().HasMaxLength(512);
            builder.Property(o => o.TotalAmount).HasPrecision(18, 2);
            builder.Property(o => o.Status);

            builder.HasMany(o => o.LineItems)
                .WithOne()
                .HasForeignKey("OrderId");

            builder.ToTable("Orders");
        });

        modelBuilder.Entity<OrderLineItem>(builder =>
        {
            builder.HasKey(li => li.Id);
            builder.Property(li => li.Sku).IsRequired().HasMaxLength(64);
            builder.Property(li => li.ProductName).IsRequired().HasMaxLength(256);
            builder.Property(li => li.UnitPrice).HasPrecision(18, 2);
            builder.ToTable("OrderLineItems");
        });
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await base.SaveChangesAsync(cancellationToken);
    }
}
