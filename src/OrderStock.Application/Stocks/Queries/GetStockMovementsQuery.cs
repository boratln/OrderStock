using MediatR;
using OrderStock.Application.Stocks.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderStock.Application.Stocks.Queries
{
    public record GetStockMovementsQuery(Guid ProductId):IRequest<List<StockMovementDto>>;
}
