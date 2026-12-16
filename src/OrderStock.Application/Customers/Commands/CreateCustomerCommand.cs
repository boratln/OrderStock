using MediatR;
using OrderStock.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderStock.Application.Customers.Commands
{
    public record CreateCustomerCommand(string Name, string Email, string? Phone) : IRequest<Guid>;
}
