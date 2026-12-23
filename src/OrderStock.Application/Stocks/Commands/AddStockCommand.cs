using MediatR;
using OrderStock.Application.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderStock.Application.Stocks.Commands
{
    public record AddStockCommand(Guid ProductId, int Quantity)
        : IRequest<int>, IRetryOnConcurrency;
}
