using MediatR;
using Orders.Domain;
using Orders.Application;

namespace Orders.Application.Features.CreateOrder;

public class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, CreateOrderResponse>
{
    private readonly IOrderRepository _orderRepository;

    public CreateOrderCommandHandler(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public async Task<CreateOrderResponse> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        var order = Order.Create(request.CustomerName, request.CustomerEmail, request.ShippingAddress);

        foreach (var lineItem in request.LineItems)
        {
            order.AddLineItem(lineItem.Sku, lineItem.ProductName, lineItem.Quantity, lineItem.UnitPrice);
        }

        await _orderRepository.AddAsync(order, cancellationToken);
        await _orderRepository.UnitOfWork.SaveChangesAsync(cancellationToken);

        return new CreateOrderResponse(order.Id, order.TotalAmount);
    }
}
