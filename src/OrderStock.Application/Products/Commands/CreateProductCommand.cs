using MediatR;
using OrderStock.Application.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderStock.Application.Products.Commands
{
    public record CreateProductCommand(string Name, string Sku, decimal Price)
        : IRequest<Guid>, IRetryOnConcurrency;
}
