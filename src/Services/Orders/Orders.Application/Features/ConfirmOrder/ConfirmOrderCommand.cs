using MediatR;

namespace Orders.Application.Features.ConfirmOrder;

public record ConfirmOrderCommand(Guid OrderId) : IRequest<Unit>;
