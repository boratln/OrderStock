using MediatR;
using OrderStock.Application.Common.Exceptions;
using OrderStock.Application.Common.Interfaces;
using OrderStock.Application.Orders.Dtos;
using OrderStock.Application.Orders.Queries;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderStock.Application.Orders.Handlers
{
    public class GetOrderByIdQueryHandler : IRequestHandler<GetOrderByIdQuery, OrderDto>
    {
        private readonly IOrderRepository _orderRepository;

        public GetOrderByIdQueryHandler(IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository;
        }

        public async Task<OrderDto> Handle(GetOrderByIdQuery request, CancellationToken cancellationToken)
        {
            var value = await _orderRepository.GetByIdAsync(request.id, cancellationToken) ?? throw new NotFoundException("Sipariş bulunamadı");
            var items = value.Items.Select(x => new OrderItemDto(x.ProductId, x.Quantity, x.UnitPrice, x.LineTotal)).ToList();
            return new OrderDto(value.Id, value.CustomerId, value.Status.ToString(), value.CreatedAt, value.TotalAmount, items);
        }
    }
}
