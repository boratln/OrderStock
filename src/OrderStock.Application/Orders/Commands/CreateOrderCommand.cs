using MediatR;
using OrderStock.Application.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderStock.Application.Orders.Commands
{
    public record CreateOrderCommand(Guid CustomerId, List<OrderLineRequest> items)
        : IRequest<Guid>, IRetryOnConcurrency;
    public record OrderLineRequest(Guid ProductId, int Quantity);
}
