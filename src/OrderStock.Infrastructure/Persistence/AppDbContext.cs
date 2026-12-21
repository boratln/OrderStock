using Microsoft.EntityFrameworkCore;
using OrderStock.Application.Common.Interfaces;
using OrderStock.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderStock.Infrastructure.Persistence
{
    public class AppDbContext:DbContext,IUnitOfWork
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Product> Products{ get; set; }
        public DbSet<OrderItem> OrderItems{ get; set; }
        public DbSet<StockItem> StockItems{ get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<StockMovement> StockMovements { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        }
    }
}
