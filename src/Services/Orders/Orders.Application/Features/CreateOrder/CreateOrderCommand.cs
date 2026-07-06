using MediatR;

namespace Orders.Application.Features.CreateOrder;

public record CreateOrderCommand(
    string CustomerName,
    string CustomerEmail,
    string ShippingAddress,
    List<CreateOrderLineItemDto> LineItems) : IRequest<CreateOrderResponse>;

public record CreateOrderLineItemDto(string Sku, string ProductName, int Quantity, decimal UnitPrice);

public record CreateOrderResponse(Guid OrderId, decimal TotalAmount);
