using MediatR;
using Microsoft.AspNetCore.Mvc;
using Shipping.Application.Features.CreateShipment;
using Shipping.Application.Features.GetShipment;
using Shipping.Application.Features.DispatchShipment;

namespace Shipping.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ShipmentsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ShipmentsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    [ProducesResponseType(typeof(CreateShipmentResponse), StatusCodes.Status201Created)]
    public async Task<ActionResult<CreateShipmentResponse>> CreateShipment(
        [FromBody] CreateShipmentRequest request,
        CancellationToken cancellationToken)
    {
        var command = new CreateShipmentCommand(
            request.OrderId,
            request.ShippingAddress,
            request.Items.Select(i => new ShipmentItemDto(i.Sku, i.ProductName, i.Quantity)).ToList());

        var result = await _mediator.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetShipment), new { shipmentId = result.ShipmentId }, result);
    }

    [HttpGet("{shipmentId}")]
    [ProducesResponseType(typeof(GetShipmentResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<GetShipmentResponse>> GetShipment(
        [FromRoute] Guid shipmentId,
        CancellationToken cancellationToken)
    {
        var query = new GetShipmentQuery(shipmentId);
        var result = await _mediator.Send(query, cancellationToken);
        return Ok(result);
    }

    [HttpPost("{shipmentId}/dispatch")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DispatchShipment(
        [FromRoute] Guid shipmentId,
        [FromBody] DispatchShipmentRequest request,
        CancellationToken cancellationToken)
    {
        var command = new DispatchShipmentCommand(shipmentId, request.TrackingNumber);
        await _mediator.Send(command, cancellationToken);
        return NoContent();
    }
}

public record CreateShipmentRequest(Guid OrderId, string ShippingAddress, List<ShipmentItemRequest> Items);
public record ShipmentItemRequest(string Sku, string ProductName, int Quantity);
public record DispatchShipmentRequest(string TrackingNumber);
