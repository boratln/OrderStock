using MediatR;
using OrderStock.Application.Common.Exceptions;
using OrderStock.Application.Common.Interfaces;
using OrderStock.Application.Stocks.Dtos;
using OrderStock.Application.Stocks.Queries;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderStock.Application.Stocks.Handlers
{
    public class GetStockMovementsQueryHandler : IRequestHandler<GetStockMovementsQuery, List<StockMovementDto>>
    {
        private readonly IProductRepository _productRepository;
        private readonly IStockMovementRepository _stockMovementRepository;

        public GetStockMovementsQueryHandler(IProductRepository productRepository, IStockMovementRepository stockMovementRepository)
        {
            _productRepository = productRepository;
            _stockMovementRepository = stockMovementRepository;
        }

        public async Task<List<StockMovementDto>> Handle(GetStockMovementsQuery request, CancellationToken cancellationToken)
        {
            var product = await _productRepository.GetByIdAsync(request.ProductId, cancellationToken) ??
                throw new NotFoundException("Ürün bulunamadı");
            var movement = await _stockMovementRepository.GetByProductIdAsync(request.ProductId, cancellationToken);
            return movement.Select(x=>new StockMovementDto(x.Id,x.Type.ToString(),x.QuantityChange,x.OrderId,x.CreatedAt)).ToList();
        }
    }
}
