namespace BuildingBlocks.Messaging;

public record OrderCreatedEvent(Guid OrderId, string CustomerName, decimal TotalAmount, DateTime CreatedAt);
public record OrderConfirmedEvent(Guid OrderId, DateTime ConfirmedAt);
public record OrderShippingInitiatedEvent(Guid OrderId, string Address, DateTime InitiatedAt);
public record OrderCompletedEvent(Guid OrderId, DateTime CompletedAt);

public record InventoryReservedEvent(Guid OrderId, List<InventoryItem> Items, DateTime ReservedAt);
public record InventoryReservationFailedEvent(Guid OrderId, string Reason, DateTime FailedAt);

public record ShipmentCreatedEvent(Guid OrderId, string Address, DateTime CreatedAt);
public record ShipmentDispatchedEvent(Guid ShipmentId, DateTime DispatchedAt);
public record ShipmentDeliveredEvent(Guid ShipmentId, DateTime DeliveredAt);

public record InventoryItem(string Sku, int Quantity);
