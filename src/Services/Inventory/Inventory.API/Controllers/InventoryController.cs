using MediatR;
using Microsoft.AspNetCore.Mvc;
using Inventory.Application.Features.ReserveInventory;
using Inventory.Application.Features.GetInventory;

namespace Inventory.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InventoryController : ControllerBase
{
    private readonly IMediator _mediator;

    public InventoryController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("reserve")]
    [ProducesResponseType(typeof(ReserveInventoryResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ReserveInventoryResponse>> ReserveInventory(
        [FromBody] ReserveInventoryRequest request,
        CancellationToken cancellationToken)
    {
        var command = new ReserveInventoryCommand(
            request.OrderId,
            request.Items.Select(i => new ReserveInventoryItem(i.Sku, i.Quantity)).ToList());

        var result = await _mediator.Send(command, cancellationToken);
        return result.IsReserved ? Ok(result) : BadRequest(result);
    }

    [HttpGet("{sku}")]
    [ProducesResponseType(typeof(GetInventoryResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<GetInventoryResponse>> GetInventory(
        [FromRoute] string sku,
        CancellationToken cancellationToken)
    {
        var query = new GetInventoryQuery(sku);
        var result = await _mediator.Send(query, cancellationToken);
        return Ok(result);
    }
}

public record ReserveInventoryRequest(Guid OrderId, List<ReserveInventoryItemRequest> Items);
public record ReserveInventoryItemRequest(string Sku, int Quantity);
