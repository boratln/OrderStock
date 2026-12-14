using System;
using System.Collections.Generic;
using System.Text;

namespace OrderStock.Application.Stocks.Dtos
{
    public record StockDto(Guid ProductId, int Quantity);
}
