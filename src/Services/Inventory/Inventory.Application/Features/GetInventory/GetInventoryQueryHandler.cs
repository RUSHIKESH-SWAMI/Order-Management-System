using MediatR;
using Inventory.Application;

namespace Inventory.Application.Features.GetInventory;

public class GetInventoryQueryHandler : IRequestHandler<GetInventoryQuery, GetInventoryResponse>
{
    private readonly IInventoryRepository _repository;

    public GetInventoryQueryHandler(IInventoryRepository repository)
    {
        _repository = repository;
    }

    public async Task<GetInventoryResponse> Handle(GetInventoryQuery request, CancellationToken cancellationToken)
    {
        var item = await _repository.GetBySkuAsync(request.Sku, cancellationToken);
        if (item == null)
            throw new InvalidOperationException($"Inventory item with SKU {request.Sku} not found");

        return new GetInventoryResponse(
            item.Sku,
            item.ProductName,
            item.QuantityOnHand,
            item.QuantityReserved,
            item.AvailableQuantity);
    }
}
