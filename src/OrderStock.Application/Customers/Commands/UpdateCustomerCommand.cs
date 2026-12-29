using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderStock.Application.Customers.Commands
{
    public record UpdateCustomerCommand(Guid id, string name, string email,string phone) : IRequest;
}
