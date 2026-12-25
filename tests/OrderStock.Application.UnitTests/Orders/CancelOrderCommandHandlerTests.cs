using NSubstitute;
using OrderStock.Application.Common.Interfaces;
using OrderStock.Application.Orders.Commands;
using OrderStock.Application.Orders.Handlers;
using OrderStock.Domain.Common;
using OrderStock.Domain.Entities;
using OrderStock.Domain.Enums;
using Shouldly;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderStock.Application.UnitTests.Orders
{
    public class CancelOrderCommandHandlerTests
    {
        private readonly IOrderRepository _orderRepository = Substitute.For<IOrderRepository>();
        private readonly IStockRepository _stockRepository=Substitute.For<IStockRepository>();
        private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
        private readonly IStockMovementRepository _stockMovementRepository=Substitute.For<IStockMovementRepository>();
        private readonly CancelOrderCommandHandler _handler;

        public CancelOrderCommandHandlerTests( )
        {
            _handler = new CancelOrderCommandHandler(_orderRepository, _unitOfWork, _stockRepository,_stockMovementRepository);
        }
        [Fact]
        public async Task HandleCancelOrderSuccessfull()
        {
            var ProductId = Guid.NewGuid();
            var order = new Order(Guid.NewGuid());
            order.AddItem(ProductId, 3, 25m);
            var stock = new StockItem(ProductId, 7);
             _orderRepository.GetByIdAsync(order.Id, Arg.Any<CancellationToken>()).Returns(order);
            _stockRepository.GetByProductIdAsync(ProductId, Arg.Any<CancellationToken>()).Returns(stock);
            await _handler.Handle(new CancelOrderCommand(order.Id), CancellationToken.None);
            order.Status.ShouldBe(OrderStatus.Cancelled);
            stock.Quantity.ShouldBe(10);
            await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
        }
        [Fact]
        public async  Task ShippedOrderNotBeCancelledThrow()
        {
            var ProductId = Guid.NewGuid();
            var order = new Order(Guid.NewGuid());
            order.AddItem(ProductId, 3, 25m);
            order.Confirm();
            order.Ship();
            var stock = new StockItem(ProductId, 7);
            _orderRepository.GetByIdAsync(order.Id, Arg.Any<CancellationToken>()).Returns(order);
            _stockRepository.GetByProductIdAsync(ProductId, Arg.Any<CancellationToken>()).Returns(stock);
            await Should.ThrowAsync<DomainException>(() => _handler.Handle(new CancelOrderCommand(order.Id),
                CancellationToken.None));
            stock.Quantity.ShouldBe(7);
            await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
        }
       
    }
}
