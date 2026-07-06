using MediatR;

namespace Shipping.Application.Features.DispatchShipment;

public record DispatchShipmentCommand(Guid ShipmentId, string TrackingNumber) : IRequest<Unit>;
