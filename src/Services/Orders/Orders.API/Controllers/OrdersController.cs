using MediatR;
using Microsoft.AspNetCore.Mvc;
using Orders.Application.Features.CreateOrder;
using Orders.Application.Features.GetOrder;
using Orders.Application.Features.ConfirmOrder;

namespace Orders.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IMediator _mediator;

    public OrdersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    [ProducesResponseType(typeof(CreateOrderResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<CreateOrderResponse>> CreateOrder(
        [FromBody] CreateOrderRequest request,
        CancellationToken cancellationToken)
    {
        var command = new CreateOrderCommand(
            request.CustomerName,
            request.CustomerEmail,
            request.ShippingAddress,
            request.LineItems
                .Select(li => new CreateOrderLineItemDto(li.Sku, li.ProductName, li.Quantity, li.UnitPrice))
                .ToList());

        var result = await _mediator.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetOrder), new { orderId = result.OrderId }, result);
    }

    [HttpGet("{orderId}")]
    [ProducesResponseType(typeof(GetOrderResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<GetOrderResponse>> GetOrder(
        [FromRoute] Guid orderId,
        CancellationToken cancellationToken)
    {
        var query = new GetOrderQuery(orderId);
        var result = await _mediator.Send(query, cancellationToken);
        return Ok(result);
    }

    [HttpPost("{orderId}/confirm")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ConfirmOrder(
        [FromRoute] Guid orderId,
        CancellationToken cancellationToken)
    {
        var command = new ConfirmOrderCommand(orderId);
        await _mediator.Send(command, cancellationToken);
        return NoContent();
    }
}

public record CreateOrderRequest(
    string CustomerName,
    string CustomerEmail,
    string ShippingAddress,
    List<CreateOrderLineItemRequest> LineItems);

public record CreateOrderLineItemRequest(
    string Sku,
    string ProductName,
    int Quantity,
    decimal UnitPrice);
