using MediatR;
using Orders.Domain;
using Orders.Application;

namespace Orders.Application.Features.GetOrder;

public class GetOrderQueryHandler : IRequestHandler<GetOrderQuery, GetOrderResponse>
{
    private readonly IOrderRepository _orderRepository;

    public GetOrderQueryHandler(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public async Task<GetOrderResponse> Handle(GetOrderQuery request, CancellationToken cancellationToken)
    {
        var order = await _orderRepository.GetByIdAsync(request.OrderId, cancellationToken);

        if (order == null)
            throw new InvalidOperationException($"Order {request.OrderId} not found");

        return new GetOrderResponse(
            order.Id,
            order.CustomerName,
            order.CustomerEmail,
            order.TotalAmount,
            order.Status.ToString(),
            order.LineItems.Select(li => new OrderLineItemDto(
                li.Sku, li.ProductName, li.Quantity, li.UnitPrice)).ToList());
    }
}
