using MediatR;
using OrderStock.Application.Common.Models;
using OrderStock.Application.Products.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderStock.Application.Products.Queries
{
    public record GetProductsQuery(int page = 1, int pagesize = 20) : IRequest<PagedResult<ProductDto>>;
}
