using Microsoft.EntityFrameworkCore;
using Shipping.Domain;
using Shipping.Application;

namespace Shipping.Infrastructure.Persistence;

public class ShipmentRepository : IShipmentRepository
{
    private readonly ShippingDbContext _context;

    public IUnitOfWork UnitOfWork => _context;

    public ShipmentRepository(ShippingDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Shipment shipment, CancellationToken cancellationToken = default)
    {
        await _context.Shipments.AddAsync(shipment, cancellationToken);
    }

    public async Task<Shipment?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Shipments.Include(s => s.Items)
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
    }

    public async Task<Shipment?> GetByOrderIdAsync(Guid orderId, CancellationToken cancellationToken = default)
    {
        return await _context.Shipments.Include(s => s.Items)
            .FirstOrDefaultAsync(s => s.OrderId == orderId, cancellationToken);
    }

    public async Task UpdateAsync(Shipment shipment, CancellationToken cancellationToken = default)
    {
        _context.Shipments.Update(shipment);
        await UnitOfWork.SaveChangesAsync(cancellationToken);
    }
}
