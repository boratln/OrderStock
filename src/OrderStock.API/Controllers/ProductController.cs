using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OrderStock.Application.Products.Commands;
using OrderStock.Application.Products.Dtos;
using OrderStock.Application.Products.Queries;

namespace OrderStock.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {

        private readonly ISender _sender;

        public ProductController(ISender sender)
        {
            _sender = sender;
        }
        [HttpPost("Create")]
        public async Task <IActionResult> Create(CreateProductCommand command,CancellationToken cancellationToken)
        {
            var id=await _sender.Send(command, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id }, new { id });
        }
        [HttpGet("Id:Guid")]
        public async Task<ActionResult<ProductDto>> GetById(Guid Id,CancellationToken cancellationToken)
        {
            var product=await _sender.Send(new GetByProductIdQuery(Id), cancellationToken);
            return Ok(product);
        }
    }
}
