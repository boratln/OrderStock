using MediatR;
using OrderStock.Application.Common.Exceptions;
using OrderStock.Application.Common.Interfaces;
using OrderStock.Application.Stocks.Commands;
using OrderStock.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderStock.Application.Stocks.Handlers
{
    public class AddStockCommandHandler : IRequestHandler<AddStockCommand, int>
    {
        private readonly IStockRepository _stockRepository;
        private readonly IProductRepository _productRepository;
        private readonly IUnitOfWork _unitOfWork;
        public AddStockCommandHandler(IStockRepository stockRepository, IProductRepository productRepository, IUnitOfWork unitOfWork)
        {
            _stockRepository = stockRepository;
            _productRepository = productRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<int> Handle(AddStockCommand request, CancellationToken cancellationToken)
        {
            var product = await _productRepository.GetByIdAsync(request.ProductId, cancellationToken) ??
                  throw new NotFoundException($"Ürün bulunamadı Id:{request.ProductId}");
            var stock = await _stockRepository.GetByProductIdAsync(product.Id, cancellationToken);
            if (stock is null)
            {
                var stockItem = new StockItem(product.Id, request.Quantity);
                await _stockRepository.AddAsync(stockItem);
            }
            else
                stock.Increase(request.Quantity);

            await _unitOfWork.SaveChangesAsync();
            return stock.Quantity;
        }
    }
}
