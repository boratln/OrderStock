using Microsoft.EntityFrameworkCore;
using OrderStock.Application.Common.Interfaces;
using OrderStock.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderStock.Infrastructure.Persistence.Repositories
{
    public class StockMovementRepository : IStockMovementRepository
    {
        private readonly AppDbContext _context;

        public StockMovementRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(StockMovement movement, CancellationToken cancellationToken = default)
        {
          await _context.StockMovements.AddAsync(movement, cancellationToken);
        }

        public async Task<List<StockMovement>> GetByProductIdAsync(Guid productId, CancellationToken cancellationToken = default)
        {
            var value = await _context.StockMovements.Where(x => x.ProductId == productId)
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync(cancellationToken);
            return value;
        }
    }
}
