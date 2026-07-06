using MediatR;
using Shipping.Application;

namespace Shipping.Application.Features.GetShipment;

public class GetShipmentQueryHandler : IRequestHandler<GetShipmentQuery, GetShipmentResponse>
{
    private readonly IShipmentRepository _repository;

    public GetShipmentQueryHandler(IShipmentRepository repository)
    {
        _repository = repository;
    }

    public async Task<GetShipmentResponse> Handle(GetShipmentQuery request, CancellationToken cancellationToken)
    {
        var shipment = await _repository.GetByIdAsync(request.ShipmentId, cancellationToken);
        if (shipment == null)
            throw new InvalidOperationException($"Shipment {request.ShipmentId} not found");

        return new GetShipmentResponse(
            shipment.Id,
            shipment.OrderId,
            shipment.ShippingAddress,
            shipment.Status.ToString(),
            shipment.TrackingNumber,
            shipment.Items.Select(i => new ShipmentItemDetailsDto(i.Sku, i.ProductName, i.Quantity)).ToList());
    }
}
