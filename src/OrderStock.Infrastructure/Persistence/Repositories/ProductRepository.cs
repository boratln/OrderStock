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

        public async Task<(List<Product> Items, int TotalCount)> GetPagedAsync(int page, int pageSize, CancellationToken cancellationToken = default)
        {
            var query =  _context.Products
                .AsNoTracking()
                .OrderBy(x => x.Name)
                .ThenBy(x => x.Id);
            var totalcount=await query.CountAsync(cancellationToken);
            var items=
                await query.Skip((page-1)*pageSize).Take(pageSize).ToListAsync(cancellationToken);
            return (items, totalcount);
                
        }

        public async Task<bool> IsSkuExist(string sku, CancellationToken cancellationToken = default)
        {
            var value = await _context.Products.AnyAsync(x => x.Sku == sku, cancellationToken);
            return value;
        }
    }
}
