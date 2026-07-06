using MediatR;

namespace Orders.Application.Features.GetOrder;

public record GetOrderQuery(Guid OrderId) : IRequest<GetOrderResponse>;

public record GetOrderResponse(
    Guid Id,
    string CustomerName,
    string CustomerEmail,
    decimal TotalAmount,
    string Status,
    List<OrderLineItemDto> LineItems);

public record OrderLineItemDto(string Sku, string ProductName, int Quantity, decimal UnitPrice);
