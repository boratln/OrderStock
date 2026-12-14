using System;
using System.Collections.Generic;
using System.Text;

namespace OrderStock.Application.Products.Dtos
{
    public record ProductDto(Guid Id, string Name, string Sku, decimal Price, bool isActive);
}
