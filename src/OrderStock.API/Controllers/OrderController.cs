using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OrderStock.Application.Orders.Commands;
using OrderStock.Application.Orders.Dtos;
using OrderStock.Application.Orders.Queries;

namespace OrderStock.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly ISender _sender;
public OrderController(ISender sender)
        {
            _sender = sender;
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateOrderCommand command,CancellationToken cancellationToken)
        {
          var id=  await _sender.Send(command, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id }, new { id });
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<OrderDto>> GetById(Guid id, CancellationToken cancellationToken)
        {
            var order = await _sender.Send(new GetOrderByIdQuery(id), cancellationToken);
            return Ok(order);
        }

        //Sipariş yaşam döngüsü

        [HttpPost("{id:guid}/ship")]
        public async Task<IActionResult> ShipOrder(Guid id,CancellationToken cancellationToken)
        {
            await _sender.Send(new ShipOrderCommand(id), cancellationToken);
            return NoContent();
        }
        [HttpPost("{id:guid/deliver}")]
        public async Task<IActionResult> DeliverOrder(Guid id, CancellationToken cancellationToken) { 
        
        await _sender.Send(new DeliverOrderCommand(id), cancellationToken);
            return NoContent();
        
        }
        [HttpPost("{id:guid/confirm}")]
        public async Task<IActionResult> ConfirmOrder(Guid id, CancellationToken cancellationToken) {
            await _sender.Send(new ConfirmOrderCommand(id), cancellationToken);
            return NoContent();
        
        }
        [HttpPost("{id:guid}/cancel")]
        public async Task<IActionResult> CancelOrder(Guid id, CancellationToken cancellationToken) {

            await _sender.Send(new CancelOrderCommand(id), cancellationToken);
            return NoContent();
        });
    }
}
