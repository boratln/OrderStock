using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OrderStock.Application.Stocks.Commands;
using OrderStock.Application.Stocks.Dtos;
using OrderStock.Application.Stocks.Queries;

namespace OrderStock.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StockController : ControllerBase
    {
        private readonly ISender _sender;

        public StockController(ISender sender)
        {
            _sender = sender;
        }
        [HttpGet("{ProductId:guid}")]

        public async Task<ActionResult<StockDto>>Get(Guid ProductId,CancellationToken cancellationToken)
        {
            var stock = await _sender.Send(new GetStockByProductIdQuery(ProductId), cancellationToken);
            return Ok(stock);
        }
        [HttpPost("Create")]

        public async Task<IActionResult> Create(StockDto request,CancellationToken cancellationToken)
        {
            var quantity = await _sender.Send(new AddStockCommand(request.ProductId, request.Quantity), cancellationToken);
            return Ok(new StockDto(request.ProductId, quantity));
        }
        [HttpGet("{ProductId:Guid}/movements")]
        public async Task<IActionResult>GetMovements(Guid ProductId, CancellationToken cancellationToken)
        {
            var movements=await _sender.Send(new GetStockMovementsQuery(ProductId), cancellationToken);
            return Ok(movements);
        }
    }
}
