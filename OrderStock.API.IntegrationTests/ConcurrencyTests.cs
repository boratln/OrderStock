using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using OrderStock.Infrastructure.Persistence;
using Shouldly;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace OrderStock.API.IntegrationTests
{
    public class ConcurrencyTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;
        private readonly HttpClient _client;

        public ConcurrencyTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task ConcurrentOrders_ShouldNeverOversellStock()
        {
            const int initialStock = 10;
            const int requestCount = 20;

            var customerId = await _client.CreateCustomerAsync();
            var productId = await _client.CreateProductAsync();
            (await _client.AddStockAsync(productId, initialStock)).StatusCode.ShouldBe(HttpStatusCode.OK);

            var responses = await Task.WhenAll(
                Enumerable.Range(0, requestCount)
                    .Select(_ => _client.PlaceOrderAsync(customerId, productId, 1)));

            var created = responses.Count(r => r.StatusCode == HttpStatusCode.Created);
            var conflicts = responses.Count(r => r.StatusCode == HttpStatusCode.Conflict);

            created.ShouldBeGreaterThan(0);
            created.ShouldBeLessThanOrEqualTo(initialStock);
            (created + conflicts).ShouldBe(requestCount);

            using var scope = _factory.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            var stock = await db.StockItems.AsNoTracking().SingleAsync(s => s.ProductId == productId);
            stock.Quantity.ShouldBe(initialStock - created);
            stock.Quantity.ShouldBeGreaterThanOrEqualTo(0);

            (await db.Orders.CountAsync(o => o.CustomerId == customerId)).ShouldBe(created);

            var movementSum = await db.StockMovements
                .Where(m => m.ProductId == productId)
                .SumAsync(m => m.QuantityChange);
            movementSum.ShouldBe(stock.Quantity);
        }

        [Fact]
        public async Task ConcurrentFirstStockEntries_ShouldNotLoseAnyAcceptedEntry()
        {
            const int requestCount = 10;
            const int quantityPerEntry = 5;

            var productId = await _client.CreateProductAsync();

            var responses = await Task.WhenAll(
                Enumerable.Range(0, requestCount)
                    .Select(_ => _client.AddStockAsync(productId, quantityPerEntry)));

            var accepted = responses.Count(r => r.StatusCode == HttpStatusCode.OK);
            var conflicts = responses.Count(r => r.StatusCode == HttpStatusCode.Conflict);

            var statuses = string.Join(", ", responses.Select(r => (int)r.StatusCode));
            var firstBody = await responses[0].Content.ReadAsStringAsync();
            accepted.ShouldBeGreaterThan(0, $"Kodlar: {statuses} | İlk yanıt: {firstBody}"); (accepted + conflicts).ShouldBe(requestCount);

            using var scope = _factory.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            var stockItems = await db.StockItems.AsNoTracking().Where(s => s.ProductId == productId).ToListAsync();
            stockItems.Count.ShouldBe(1);
            stockItems[0].Quantity.ShouldBe(accepted * quantityPerEntry);

            var movementSum = await db.StockMovements
                .Where(m => m.ProductId == productId)
                .SumAsync(m => m.QuantityChange);
            movementSum.ShouldBe(stockItems[0].Quantity);
        }
    }
}
