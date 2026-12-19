using MediatR;
using OrderStock.Application.Common.Exceptions;
using OrderStock.Application.Common.Interfaces;
using OrderStock.Application.Orders.Commands;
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

        public CancelOrderCommandHandler(IOrderRepository orderRepository, IUnitOfWork unitOfWork, IStockRepository stockRepository)
        {
            _orderRepository = orderRepository;
            _unitOfWork = unitOfWork;
            _stockRepository = stockRepository;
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
            }
            await _unitOfWork.SaveChangesAsync(cancellationToken);
              
        }
    }
}
