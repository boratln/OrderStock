using MediatR;
using OrderStock.Application.Stocks.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderStock.Application.Stocks.Queries
{
    public record GetStockByProductIdQuery(Guid ProductId) : IRequest<StockDto>;

}
