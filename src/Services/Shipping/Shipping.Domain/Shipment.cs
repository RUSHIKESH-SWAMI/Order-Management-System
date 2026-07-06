using BuildingBlocks.Domain;

namespace Shipping.Domain;

public class Shipment : AggregateRoot
{
    public Guid OrderId { get; private set; }
    public string ShippingAddress { get; private set; } = string.Empty;
    public List<ShipmentItem> Items { get; private set; } = [];
    public ShipmentStatus Status { get; private set; } = ShipmentStatus.Pending;
    public string? TrackingNumber { get; private set; }
    public DateTime? DispatchedAt { get; private set; }
    public DateTime? DeliveredAt { get; private set; }

    public static Shipment Create(Guid orderId, string shippingAddress)
    {
        return new Shipment
        {
            OrderId = orderId,
            ShippingAddress = shippingAddress,
            CreatedAt = DateTime.UtcNow,
            Status = ShipmentStatus.Pending
        };
    }

    public void AddItem(string sku, string productName, int quantity)
    {
        var item = new ShipmentItem { Sku = sku, ProductName = productName, Quantity = quantity };
        Items.Add(item);
    }

    public void Dispatch(string trackingNumber)
    {
        Status = ShipmentStatus.Dispatched;
        TrackingNumber = trackingNumber;
        DispatchedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Deliver()
    {
        Status = ShipmentStatus.Delivered;
        DeliveredAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }
}

public class ShipmentItem
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Sku { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
}

public enum ShipmentStatus
{
    Pending = 0,
    Dispatched = 1,
    Delivered = 2,
    Cancelled = 3
}
