using BuildingBlocks.Domain;

namespace Inventory.Domain;

public class InventoryItem : AggregateRoot
{
    public string Sku { get; private set; } = string.Empty;
    public string ProductName { get; private set; } = string.Empty;
    public int QuantityOnHand { get; private set; }
    public int QuantityReserved { get; private set; }
    public int ReorderLevel { get; private set; }

    public int AvailableQuantity => QuantityOnHand - QuantityReserved;

    public static InventoryItem Create(string sku, string productName, int quantity, int reorderLevel)
    {
        return new InventoryItem
        {
            Sku = sku,
            ProductName = productName,
            QuantityOnHand = quantity,
            ReorderLevel = reorderLevel,
            CreatedAt = DateTime.UtcNow
        };
    }

    public bool CanReserve(int quantity) => AvailableQuantity >= quantity;

    public void Reserve(int quantity)
    {
        if (!CanReserve(quantity))
            throw new InvalidOperationException($"Cannot reserve {quantity} units. Available: {AvailableQuantity}");

        QuantityReserved += quantity;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Release(int quantity)
    {
        QuantityReserved -= quantity;
        UpdatedAt = DateTime.UtcNow;
    }

    public void AddStock(int quantity)
    {
        QuantityOnHand += quantity;
        UpdatedAt = DateTime.UtcNow;
    }
}
