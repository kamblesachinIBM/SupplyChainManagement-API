using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SupplyChain.Application.DTOs;
using SupplyChain.Application.Features.Transfers.Commands;
using SupplyChain.Application.Features.Transfers.Queries;

namespace SupplyChain.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TransfersController : ControllerBase
{
    private readonly IMediator _mediator;

    public TransfersController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProductTransferDto>>> GetAll() =>
        Ok(await _mediator.Send(new GetTransfersQuery()));

    [HttpGet("warehouse/{warehouseId:guid}")]
    public async Task<ActionResult<IEnumerable<ProductTransferDto>>> GetByWarehouse(Guid warehouseId) =>
        Ok(await _mediator.Send(new GetTransfersByWarehouseQuery(warehouseId)));

    [HttpPost]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<ProductTransferDto>> Create([FromBody] CreateTransferCommand command)
    {
        try
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
