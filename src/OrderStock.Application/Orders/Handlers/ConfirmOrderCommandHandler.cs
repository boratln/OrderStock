using MediatR;
using OrderStock.Application.Common.Exceptions;
using OrderStock.Application.Common.Interfaces;
using OrderStock.Application.Orders.Commands;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderStock.Application.Orders.Handlers
{
    public class ConfirmOrderCommandHandler : IRequestHandler<ConfirmOrderCommand>
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IUnitOfWork _unitOfWork;

        public ConfirmOrderCommandHandler(IOrderRepository orderRepository, IUnitOfWork unitOfWork)
        {
            _orderRepository = orderRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(ConfirmOrderCommand request, CancellationToken cancellationToken)
        {
            var order = await _orderRepository.GetByIdAsync(request.OrderId, cancellationToken) ??
                throw new NotFoundException("Sipariş bulunamadı");
            order.Confirm();
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
