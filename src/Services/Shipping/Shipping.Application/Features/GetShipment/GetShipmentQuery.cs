using MediatR;

namespace Shipping.Application.Features.GetShipment;

public record GetShipmentQuery(Guid ShipmentId) : IRequest<GetShipmentResponse>;

public record GetShipmentResponse(
    Guid Id,
    Guid OrderId,
    string ShippingAddress,
    string Status,
    string? TrackingNumber,
    List<ShipmentItemDetailsDto> Items);

public record ShipmentItemDetailsDto(string Sku, string ProductName, int Quantity);
