using MediatR;
using Inventory.Domain;
using Inventory.Application;

namespace Inventory.Application.Features.ReserveInventory;

public class ReserveInventoryCommandHandler : IRequestHandler<ReserveInventoryCommand, ReserveInventoryResponse>
{
    private readonly IInventoryRepository _repository;

    public ReserveInventoryCommandHandler(IInventoryRepository repository)
    {
        _repository = repository;
    }

    public async Task<ReserveInventoryResponse> Handle(ReserveInventoryCommand request, CancellationToken cancellationToken)
    {
        try
        {
            foreach (var item in request.Items)
            {
                var inventoryItem = await _repository.GetBySkuAsync(item.Sku, cancellationToken);
                if (inventoryItem == null)
                    return new ReserveInventoryResponse(request.OrderId, false);

                inventoryItem.Reserve(item.Quantity);
                await _repository.UpdateAsync(inventoryItem, cancellationToken);
            }

            await _repository.UnitOfWork.SaveChangesAsync(cancellationToken);
            return new ReserveInventoryResponse(request.OrderId, true);
        }
        catch (InvalidOperationException)
        {
            return new ReserveInventoryResponse(request.OrderId, false);
        }
    }
}
