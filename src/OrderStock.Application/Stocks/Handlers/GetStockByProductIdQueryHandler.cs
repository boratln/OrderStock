using MediatR;
using OrderStock.Application.Common.Exceptions;
using OrderStock.Application.Common.Interfaces;
using OrderStock.Application.Products.Queries;
using OrderStock.Application.Stocks.Dtos;
using OrderStock.Application.Stocks.Queries;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderStock.Application.Stocks.Handlers
{
    public class GetStockByProductIdQueryHandler : IRequestHandler<GetStockByProductIdQuery, StockDto>
    {
        private readonly IProductRepository _productRepository;
        private readonly IStockRepository _stockRepository;

        public GetStockByProductIdQueryHandler(IProductRepository productRepository, IStockRepository stockRepository)
        {
            _productRepository = productRepository;
            _stockRepository = stockRepository;
        }

        public async Task<StockDto> Handle(GetStockByProductIdQuery request, CancellationToken cancellationToken)
        {
            var product = await _productRepository.GetByIdAsync(request.ProductId, cancellationToken)
                ?? throw new NotFoundException($"Ürün bulunamadı. Id:{request.ProductId}");
            var stock = await _stockRepository.GetByProductIdAsync(product.Id, cancellationToken);
            var stockDto = new StockDto(product.Id, stock?.Quantity ?? 0);
            return stockDto;

        }
    }
}
