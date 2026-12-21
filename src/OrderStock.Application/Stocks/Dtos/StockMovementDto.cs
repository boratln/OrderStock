using System;
using System.Collections.Generic;
using System.Text;

namespace OrderStock.Application.Stocks.Dtos
{
    public record StockMovementDto(
        Guid Id, string Type, int QuantityChange, Guid? OrderId, DateTime CreatedAt);
}
