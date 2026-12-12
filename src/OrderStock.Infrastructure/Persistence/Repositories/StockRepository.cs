using Microsoft.EntityFrameworkCore;
using OrderStock.Application.Common.Interfaces;
using OrderStock.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderStock.Infrastructure.Persistence.Repositories
{
    public class StockRepository : IStockRepository
    {
        private readonly AppDbContext _context;

        public StockRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(StockItem stockItem, CancellationToken cancellationToken = default)
        {
           await _context.StockItems.AddAsync(stockItem, cancellationToken);
        }

        public async Task<StockItem?> GetByProductIdAsync(Guid ProductId, CancellationToken cancellationToken = default)
        {
            var stockItems = await _context.StockItems.FirstOrDefaultAsync(x => x.ProductId == ProductId, cancellationToken);
            return stockItems;
        }
    }
}
