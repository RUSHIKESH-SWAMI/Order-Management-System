using MediatR;
using Shipping.Domain;
using Shipping.Application;

namespace Shipping.Application.Features.CreateShipment;

public class CreateShipmentCommandHandler : IRequestHandler<CreateShipmentCommand, CreateShipmentResponse>
{
    private readonly IShipmentRepository _repository;

    public CreateShipmentCommandHandler(IShipmentRepository repository)
    {
        _repository = repository;
    }

    public async Task<CreateShipmentResponse> Handle(CreateShipmentCommand request, CancellationToken cancellationToken)
    {
        var shipment = Shipment.Create(request.OrderId, request.ShippingAddress);

        foreach (var item in request.Items)
        {
            shipment.AddItem(item.Sku, item.ProductName, item.Quantity);
        }

        await _repository.AddAsync(shipment, cancellationToken);
        await _repository.UnitOfWork.SaveChangesAsync(cancellationToken);

        return new CreateShipmentResponse(shipment.Id, shipment.OrderId);
    }
}
