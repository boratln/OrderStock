using Shouldly;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http.Json;
using System.Text;

namespace OrderStock.API.IntegrationTests
{
    public sealed record IdResponse(Guid Id);

    public static class ApiClientExtensions
    {
        public static async Task<Guid> CreateCustomerAsync(this HttpClient client)
        {
            var response = await client.PostAsJsonAsync("/api/customer/Create", new
            {
                name = "Test Müşteri",
                email = $"{Guid.NewGuid():N}@test.com"
            });

            response.StatusCode.ShouldBe(HttpStatusCode.Created);
            return (await response.Content.ReadFromJsonAsync<IdResponse>())!.Id;
        }

        public static async Task<Guid> CreateProductAsync(this HttpClient client)
        {
            var response = await client.PostAsJsonAsync("/api/product/Create", new
            {
                name = "Kalem",
                sku = $"SKU-{Guid.NewGuid():N}",
                price = 25
            });

            response.StatusCode.ShouldBe(HttpStatusCode.Created);
            return (await response.Content.ReadFromJsonAsync<IdResponse>())!.Id;
        }

        public static Task<HttpResponseMessage> AddStockAsync(
            this HttpClient client, Guid productId, int quantity)
            => client.PostAsJsonAsync("/api/stock/Create", new { productId, quantity });

        public static Task<HttpResponseMessage> PlaceOrderAsync(
            this HttpClient client, Guid customerId, Guid productId, int quantity)
            => client.PostAsJsonAsync("/api/order", new
            {
                customerId,
                items = new[] { new { productId, quantity } }
            });
    }
}
