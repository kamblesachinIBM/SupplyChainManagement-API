using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SupplyChain.Application.DTOs;
using SupplyChain.Application.Features.Inventory.Commands;
using SupplyChain.Application.Features.Inventory.Queries;

namespace SupplyChain.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class InventoryController : ControllerBase
{
    private readonly IMediator _mediator;

    public InventoryController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<InventoryDto>>> GetAll() =>
        Ok(await _mediator.Send(new GetInventoryQuery()));

    [HttpGet("warehouse/{warehouseId:guid}")]
    public async Task<ActionResult<IEnumerable<InventoryDto>>> GetByWarehouse(Guid warehouseId) =>
        Ok(await _mediator.Send(new GetInventoryByWarehouseQuery(warehouseId)));

    [HttpPost]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> Create([FromBody] CreateInventoryCommand command)
    {
        await _mediator.Send(command);
        return Ok(new { message = "Inventory updated successfully." });
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateInventoryCommand command)
    {
        if (id != command.Id) return BadRequest();
        var ok = await _mediator.Send(command);
        return ok ? NoContent() : NotFound();
    }
}
