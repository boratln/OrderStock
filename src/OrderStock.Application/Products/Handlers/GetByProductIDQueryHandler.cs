using MediatR;
using OrderStock.Application.Common.Exceptions;
using OrderStock.Application.Common.Interfaces;
using OrderStock.Application.Products.Dtos;
using OrderStock.Application.Products.Queries;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderStock.Application.Products.Handlers
{
    public class GetByProductQueryHandler : IRequestHandler<GetByProductIdQuery, ProductDto>
    {
        private IProductRepository _productRepository;

        public GetByProductQueryHandler(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<ProductDto> Handle(GetByProductIdQuery request, CancellationToken cancellationToken)
        {
            var value = await _productRepository.GetByIdAsync(request.Id, cancellationToken) ??
                throw new NotFoundException($"Ürün bulunamadı. Id:{request.Id}");
            var product = new ProductDto(value.Id, value.Name, value.Sku, value.Price, value.IsActive);
            return product;
        }
    }
}
