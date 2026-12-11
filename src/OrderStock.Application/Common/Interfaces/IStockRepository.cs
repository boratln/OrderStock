using OrderStock.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderStock.Application.Common.Interfaces
{
    public interface IStockRepository
    {
        Task<StockItem?>GetByProductIdAsync(Guid ProductId,CancellationToken cancellationToken=default);
        Task AddAsync(StockItem stockItem,CancellationToken cancellationToken=default);
    }
}
