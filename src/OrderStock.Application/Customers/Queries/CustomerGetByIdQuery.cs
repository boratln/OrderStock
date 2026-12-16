using MediatR;
using OrderStock.Application.Customers.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderStock.Application.Customers.Queries
{
    public record CustomerGetByIdQuery(Guid id) : IRequest<CustomerDto>;
}
