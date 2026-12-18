using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderStock.Application.Orders.Commands
{
    public record CreateOrderCommand(Guid CustomerId, List<OrderLineRequest> items) : IRequest<Guid>;

        public record OrderLineRequest(Guid ProductId, int Quantity);
}
