using MediatR;
using Orders.Domain;
using Orders.Application;

namespace Orders.Application.Features.ConfirmOrder;

public class ConfirmOrderCommandHandler : IRequestHandler<ConfirmOrderCommand>
{
    private readonly IOrderRepository _orderRepository;

    public ConfirmOrderCommandHandler(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public async Task Handle(ConfirmOrderCommand request, CancellationToken cancellationToken)
    {
        var order = await _orderRepository.GetByIdAsync(request.OrderId, cancellationToken);
        if (order == null) throw new InvalidOperationException($"Order {request.OrderId} not found");

        order.Confirm();
        await _orderRepository.UpdateAsync(order, cancellationToken);
    }
}
