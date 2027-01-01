using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using OrderStock.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderStock.API.IntegrationTests
{
    public class CustomWebApplicationFactory : WebApplicationFactory<Program>
    {
        private readonly string _connectionString = BuildConnectionString();
        private int _disposed;
        protected override void Dispose(bool disposing)
        {
            if (disposing && Interlocked.Exchange(ref _disposed, 1) == 0)
            {
                using var scope = Services.CreateScope();

                scope.ServiceProvider
                    .GetRequiredService<AppDbContext>()
                    .Database
                    .EnsureDeleted();
            }

            base.Dispose(disposing);
        }
        private static string BuildConnectionString()
        {
            var baseConnection = Environment.GetEnvironmentVariable("TEST_DB_CONNECTION")
                ?? "Server=(localdb)\\MSSQLLocalDB;Trusted_Connection=True;TrustServerCertificate=True";

            var builder = new SqlConnectionStringBuilder(baseConnection)
            {
                InitialCatalog = $"OrderStockTests_{Guid.NewGuid():N}"
            };

            return builder.ConnectionString;
        }

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseSetting("ConnectionStrings:DbConnection", _connectionString);
        }

        protected override IHost CreateHost(IHostBuilder builder)
        {
            var host = base.CreateHost(builder);

            using var scope = host.Services.CreateScope();

            var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            dbContext.Database.Migrate();

            return host;
        }

     
    }
}
