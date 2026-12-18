using OrderStock.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderStock.Application.Orders.Dtos
{
    public record OrderDto(Guid Id,Guid CustomerId,string Status,DateTime CreatedAt,decimal totalAmount,List<OrderItemDto> items);
    public record OrderItemDto(Guid ProductId, int Quantity, decimal UnitPrice, decimal LineTotal);
}
