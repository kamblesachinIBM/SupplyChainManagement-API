using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SupplyChain.Application.DTOs;
using SupplyChain.Application.Features.StockLevels.Queries;

namespace SupplyChain.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class StockLevelsController : ControllerBase
{
    private readonly IMediator _mediator;

    public StockLevelsController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<StockLevelDto>>> GetAll() =>
        Ok(await _mediator.Send(new GetStockLevelsQuery()));

    [HttpGet("low-stock")]
    public async Task<ActionResult<IEnumerable<StockLevelDto>>> GetLowStock([FromQuery] int threshold = 10) =>
        Ok(await _mediator.Send(new GetLowStockQuery(threshold)));
}
