using OrderStock.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderStock.Application.Common.Interfaces
{
    public interface IStockMovementRepository
    {
        Task AddAsync(StockMovement movement, CancellationToken cancellationToken = default);
        Task<List<StockMovement>> GetByProductIdAsync(Guid productId, CancellationToken cancellationToken = default);
    }
}
