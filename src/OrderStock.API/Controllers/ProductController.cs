using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OrderStock.Application.Products.Dtos;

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
        [HttpGet("Id:Guid")]
        public async Task<ProductDto> GetById(Guid Id,CancellationToken cancellationToken)
        {

        }
    }
}
