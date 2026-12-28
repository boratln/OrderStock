using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OrderStock.Application.Common.Models;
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
        [HttpGet]
        public async Task<ActionResult<PagedResult<ProductDto>>> GetAll(
    [FromQuery] GetProductsQuery query, CancellationToken cancellationToken)
        {
            var result = await _sender.Send(query, cancellationToken);
            return Ok(result);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(
            Guid id, UpdateProductRequest request, CancellationToken cancellationToken)
        {
            await _sender.Send(new UpdateProductCommand(id, request.Name, request.Price), cancellationToken);
            return NoContent();
        }

        [HttpPost("{id:guid}/deactivate")]
        public async Task<IActionResult> Deactivate(Guid id, CancellationToken cancellationToken)
        {
            await _sender.Send(new DeactivateProductCommand(id), cancellationToken);
            return NoContent();
        }

        [HttpPost("{id:guid}/activate")]
        public async Task<IActionResult> Activate(Guid id, CancellationToken cancellationToken)
        {
            await _sender.Send(new ActivateProductCommand(id), cancellationToken);
            return NoContent();
        }
        public record UpdateProductRequest(string Name, decimal Price);
    }
}
