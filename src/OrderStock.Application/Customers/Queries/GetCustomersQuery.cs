using MediatR;
using OrderStock.Application.Common.Models;
using OrderStock.Application.Customers.Dtos;
using OrderStock.Application.Products.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderStock.Application.Customers.Queries
{
    public record GetCustomersQuery(int page = 1, int pagesize = 20) : IRequest<PagedResult<CustomerDto>>;

}
