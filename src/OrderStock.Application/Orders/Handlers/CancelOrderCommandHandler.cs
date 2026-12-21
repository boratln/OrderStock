using MediatR;
using OrderStock.Application.Common.Exceptions;
using OrderStock.Application.Common.Interfaces;
using OrderStock.Application.Orders.Commands;
using OrderStock.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderStock.Application.Orders.Handlers
{
    public class CancelOrderCommandHandler : IRequestHandler<CancelOrderCommand>
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStockRepository _stockRepository;
        private readonly IStockMovementRepository _movementRepository;
        public CancelOrderCommandHandler(IOrderRepository orderRepository, IUnitOfWork unitOfWork, IStockRepository stockRepository, IStockMovementRepository movementRepository)
        {
            _orderRepository = orderRepository;
            _unitOfWork = unitOfWork;
            _stockRepository = stockRepository;
            _movementRepository = movementRepository;
        }

        public async Task Handle(CancelOrderCommand request, CancellationToken cancellationToken)
        {
            var order = await _orderRepository.GetByIdAsync(request.OrderId, cancellationToken)
                ?? throw new NotFoundException("Sipariş bulunamadı");
            order.Cancel();
            //İptal sonrası ürünlerin sipariş stokunu arttırma
            foreach(var item in order.Items)
            {
                var stock = await _stockRepository.GetByProductIdAsync(item.ProductId, cancellationToken)
                    ?? throw new NotFoundException("Stok kaydı bulunamadı");
                stock.Increase(item.Quantity);
                await _movementRepository.AddAsync(StockMovement.ForOrderCancelled(item.ProductId, item.Quantity, item.OrderId),cancellationToken);
            }
           
            await _unitOfWork.SaveChangesAsync(cancellationToken);
              
        }
    }
}
