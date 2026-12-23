using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using OrderStock.Application.Common.Exceptions;
using OrderStock.Application.Common.Interfaces;
using OrderStock.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderStock.Infrastructure.Persistence
{
    public class AppDbContext : DbContext, IUnitOfWork
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Product> Products { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<StockItem> StockItems { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<StockMovement> StockMovements { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        }
        public void ClearTrackedEntities() => ChangeTracker.Clear();

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                return await base.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateConcurrencyException)
            {
                throw new ConcurrencyConflictException("Kayıt başka bir istek tarafından değiştirildi.");
            }
            catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 })
            {
                throw new ConcurrencyConflictException("Aynı kayıt eş zamanlı olarak başka bir istek tarafından oluşturuldu.");
            }
        }
    }
}
