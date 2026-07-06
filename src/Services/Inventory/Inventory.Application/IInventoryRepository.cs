using Inventory.Domain;

namespace Inventory.Application;

public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

public interface IInventoryRepository
{
    IUnitOfWork UnitOfWork { get; }
    Task AddAsync(InventoryItem item, CancellationToken cancellationToken = default);
    Task<InventoryItem?> GetBySkuAsync(string sku, CancellationToken cancellationToken = default);
    Task<InventoryItem?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task UpdateAsync(InventoryItem item, CancellationToken cancellationToken = default);
}
