using MediatR;
using OrderStock.Application.Common.Interfaces;
using OrderStock.Application.Common.Models;
using OrderStock.Application.Products.Dtos;
using OrderStock.Application.Products.Queries;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderStock.Application.Products.Handlers
{
    public class GetProductsQueryHandler : IRequestHandler<GetProductsQuery, PagedResult<ProductDto>>
    {
        private readonly IProductRepository _productRepository;

        public GetProductsQueryHandler(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<PagedResult<ProductDto>> Handle(GetProductsQuery request, CancellationToken cancellationToken)
        {
           var (items,totalCount)=await _productRepository.GetPagedAsync(request.page,request.pagesize,cancellationToken);
            var dto = items.Select(x => new ProductDto(x.Id, x.Name, x.Sku, x.Price, x.IsActive)).ToList();
            return new PagedResult<ProductDto>(dto, request.page, request.pagesize, totalCount);
        }
    }
}
