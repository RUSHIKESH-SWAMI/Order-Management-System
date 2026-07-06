using MediatR;
using Shipping.Application;

namespace Shipping.Application.Features.DispatchShipment;

public class DispatchShipmentCommandHandler : IRequestHandler<DispatchShipmentCommand>
{
    private readonly IShipmentRepository _repository;

    public DispatchShipmentCommandHandler(IShipmentRepository repository)
    {
        _repository = repository;
    }

    public async Task Handle(DispatchShipmentCommand request, CancellationToken cancellationToken)
    {
        var shipment = await _repository.GetByIdAsync(request.ShipmentId, cancellationToken);
        if (shipment == null)
            throw new InvalidOperationException($"Shipment {request.ShipmentId} not found");

        shipment.Dispatch(request.TrackingNumber);
        await _repository.UpdateAsync(shipment, cancellationToken);
    }
}
