using MediatR;
using OrderStock.Application.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderStock.Application.Orders.Commands
{
    public record ConfirmOrderCommand(Guid OrderId) : IRequest;
    public record DeliverOrderCommand(Guid OrderId) : IRequest;
    public record ShipOrderCommand(Guid OrderId) : IRequest;
    public record CancelOrderCommand(Guid OrderId) : IRequest, IRetryOnConcurrency;
}
