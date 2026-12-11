using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderStock.Application.Products.Commands.CreateProduct
{
    public record CreateProductCommand(string Name, string Sku, decimal Price) : IRequest<Guid>;
}
