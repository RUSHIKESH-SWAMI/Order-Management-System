using MediatR;

namespace Inventory.Application.Features.ReserveInventory;

public record ReserveInventoryCommand(
    Guid OrderId,
    List<ReserveInventoryItem> Items) : IRequest<ReserveInventoryResponse>;

public record ReserveInventoryItem(string Sku, int Quantity);

public record ReserveInventoryResponse(Guid OrderId, bool IsReserved);
