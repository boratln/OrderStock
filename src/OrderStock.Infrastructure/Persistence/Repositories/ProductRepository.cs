using Microsoft.EntityFrameworkCore;
using OrderStock.Application.Common.Interfaces;
using OrderStock.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderStock.Infrastructure.Persistence.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly AppDbContext _context;

        public ProductRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Product product, CancellationToken cancellationToken = default)
        {
            await _context.Products.AddAsync(product, cancellationToken);
        }

        public async Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var value = await _context.Products.Where(x => x.Id == id).FirstOrDefaultAsync(cancellationToken);
            return value;
        }

        public async Task<bool> IsSkuExist(string sku, CancellationToken cancellationToken = default)
        {
            var value = await _context.Products.AnyAsync(x => x.Sku == sku, cancellationToken);
            return value;
        }
    }
}
