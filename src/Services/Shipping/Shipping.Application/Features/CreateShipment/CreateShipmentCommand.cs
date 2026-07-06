using MediatR;

namespace Shipping.Application.Features.CreateShipment;

public record CreateShipmentCommand(
    Guid OrderId,
    string ShippingAddress,
    List<ShipmentItemDto> Items) : IRequest<CreateShipmentResponse>;

public record ShipmentItemDto(string Sku, string ProductName, int Quantity);

public record CreateShipmentResponse(Guid ShipmentId, Guid OrderId);
