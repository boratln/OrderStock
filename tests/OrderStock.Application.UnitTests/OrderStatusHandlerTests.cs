using NSubstitute;
using OrderStock.Application.Common.Exceptions;
using OrderStock.Application.Common.Interfaces;
using OrderStock.Application.Orders.Commands;
using OrderStock.Application.Orders.Handlers;
using OrderStock.Domain.Common;
using OrderStock.Domain.Entities;
using Shouldly;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderStock.Application.UnitTests
{
    public class OrderStatusHandlerTests
    {
        private IOrderRepository _orderRepository = Substitute.For<IOrderRepository>();
        private IUnitOfWork _unitOfWork= Substitute.For<IUnitOfWork>();
        private static Order CreateItem()
        {
            var order=new Order(Guid.NewGuid());
            order.AddItem(Guid.NewGuid(), 3, 25m);
            return order;
        }
        [Fact]
        public async Task ConfirmOrderWhenPending()
        {
            var order = CreateItem();
            _orderRepository.GetByIdAsync(order.Id, Arg.Any<CancellationToken>()).Returns(order);
            var handler = new ConfirmOrderCommandHandler(_orderRepository, _unitOfWork);
            await handler.Handle(new Orders.Commands.ConfirmOrderCommand(order.Id), CancellationToken.None);
            order.Status.ShouldBe(Domain.Enums.OrderStatus.Confirmed);
            await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
        }
        [Fact]
        public async Task NotConfirmedWhenOrderIsNull()
        {
            var order = Guid.NewGuid();
            _orderRepository.GetByIdAsync(order, Arg.Any<CancellationToken>()).Returns((Order?)null);
            var handler = new ConfirmOrderCommandHandler(_orderRepository, _unitOfWork);
            await Should.ThrowAsync<NotFoundException>(() =>
            handler.Handle(new Orders.Commands.ConfirmOrderCommand(order), CancellationToken.None)
            );
            await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());


        }
        [Fact]
        public async Task NotConfirmedWhenAlreadyConfirmed()
        {
            var order = CreateItem();
            order.Confirm();
            _orderRepository.GetByIdAsync(order.Id, Arg.Any<CancellationToken>()).Returns(order);
            var handler = new ConfirmOrderCommandHandler(_orderRepository, _unitOfWork);

            await Should.ThrowAsync<DomainException>(
                () => handler.Handle(new ConfirmOrderCommand(order.Id), CancellationToken.None));

            await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
        }
    }
}
