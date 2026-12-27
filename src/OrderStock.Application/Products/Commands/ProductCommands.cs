using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderStock.Application.Products.Commands
{
    public record UpdateProductCommand(Guid id, string name, decimal Price) : IRequest;
    public record ActivateProductCommand(Guid id) : IRequest;
    public record DeactivateProductCommand(Guid id) : IRequest;
}
