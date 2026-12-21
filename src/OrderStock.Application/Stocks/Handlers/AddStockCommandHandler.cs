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
        private readonly IStockMovementRepository _movementRepository;
        public AddStockCommandHandler(IStockRepository stockRepository, IProductRepository productRepository, IUnitOfWork unitOfWork, IStockMovementRepository movementRepository)
        {
            _stockRepository = stockRepository;
            _productRepository = productRepository;
            _unitOfWork = unitOfWork;
            _movementRepository = movementRepository;
        }

        public async Task<int> Handle(AddStockCommand request, CancellationToken cancellationToken)
        {
            var product = await _productRepository.GetByIdAsync(request.ProductId, cancellationToken) ??
                  throw new NotFoundException($"Ürün bulunamadı Id:{request.ProductId}");
            var stock = await _stockRepository.GetByProductIdAsync(product.Id, cancellationToken);
            if (stock is null)
            {
               stock = new StockItem(product.Id, request.Quantity);
                await _stockRepository.AddAsync(stock);
            }
            else
                stock.Increase(request.Quantity);

            await _movementRepository.AddAsync(StockMovement.ForStockEntry(product.Id, request.Quantity), cancellationToken);
            await _unitOfWork.SaveChangesAsync();
            return stock.Quantity;
        }
    }
}
