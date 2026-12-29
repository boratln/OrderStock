using Microsoft.EntityFrameworkCore;
using OrderStock.Application.Common.Interfaces;
using OrderStock.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderStock.Infrastructure.Persistence.Repositories
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly AppDbContext _context;

        public CustomerRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Customer customer, CancellationToken cancellationToken = default)
        {
            await _context.Customers.AddAsync(customer,cancellationToken);
        }

        public async Task<Customer?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var value = await _context.Customers.Where(x => x.Id == id).FirstOrDefaultAsync(cancellationToken);
            return value;
        }

        public async Task<(List<Customer> Items, int TotalCount)> GetPagedAsync(int page, int pageSize, CancellationToken cancellationToken = default)
        {
            var query = _context.Customers
                 .AsNoTracking()
                 .OrderBy(x => x.Id)
                 .ThenBy(x => x.Name);
            var count=await query.CountAsync(cancellationToken);
            var items =
                 await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(cancellationToken);
            return (items, count);
        }

        public async Task<bool> IsEmail(string email, CancellationToken cancellationToken = default)
        {
            var value=await _context.Customers.AnyAsync(x=>x.Email==email,cancellationToken);
            return value;
        }
    }
}
