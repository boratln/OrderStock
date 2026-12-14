using MediatR;
using OrderStock.Application.Products.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderStock.Application.Products.Queries
{
    public record GetByProductIdQuery(Guid Id) : IRequest<ProductDto>;
    
}
