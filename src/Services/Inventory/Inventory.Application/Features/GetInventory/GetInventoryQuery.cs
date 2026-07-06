using MediatR;

namespace Inventory.Application.Features.GetInventory;

public record GetInventoryQuery(string Sku) : IRequest<GetInventoryResponse>;

public record GetInventoryResponse(
    string Sku,
    string ProductName,
    int QuantityOnHand,
    int QuantityReserved,
    int AvailableQuantity);
