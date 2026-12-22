using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OrderStock.Application.Customers.Commands;
using OrderStock.Application.Customers.Queries;

namespace OrderStock.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        private readonly ISender _sender;

        public CustomerController(ISender sender)
        {
            _sender = sender;
        }
        [HttpPost("Create")]
        public async Task<IActionResult>Create(CreateCustomerCommand command,CancellationToken cancellationToken)
        {
            var id = await _sender.Send(new CreateCustomerCommand(command.Name, command.Email, command.Phone), cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id }, new { id });

        }
        [HttpGet("{id:guid}")]
        public async Task<IActionResult>GetById(Guid id,CancellationToken cancellationToken)
        {
            var customer=await _sender.Send(new CustomerGetByIdQuery(id), cancellationToken);
            return Ok(customer);
        }
    }
}
