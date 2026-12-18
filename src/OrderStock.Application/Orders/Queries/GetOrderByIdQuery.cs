using MediatR;
using OrderStock.Application.Orders.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderStock.Application.Orders.Queries
{
    public record GetOrderByIdQuery(Guid id) : IRequest<OrderDto>;
}
