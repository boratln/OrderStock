using NSubstitute;
using OrderStock.Application.Common.Exceptions;
using OrderStock.Application.Common.Interfaces;
using OrderStock.Application.Orders.Commands;
using OrderStock.Application.Orders.Handlers;
using OrderStock.Domain.Entities;
using Shouldly;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderStock.Application.UnitTests.Orders
{
    public class CreateOrderCommandHandlerTests
    {
        private readonly ICustomerRepository _customerRepository = Substitute.For<ICustomerRepository>();
        private readonly IStockRepository _stockRepository=Substitute.For<IStockRepository>();
        private readonly IProductRepository _productRepository=Substitute.For<IProductRepository>();
        private readonly IOrderRepository _orderRepository=Substitute.For<IOrderRepository>();
        private readonly IUnitOfWork _unitOfWork=Substitute.For<IUnitOfWork>();
        private readonly IStockMovementRepository _stockMovementRepository = Substitute.For<IStockMovementRepository>();
        private readonly CreateOrderCommandHandler _handler;
        private readonly Customer _customer = new("Bora", "boratulan123@gmail.com");
        private readonly Product _product = new("Kalem-1", "KLM-1", 25m);
        public CreateOrderCommandHandlerTests()
        {
            _handler = new(_customerRepository, _unitOfWork, _stockRepository, _orderRepository, _productRepository,_stockMovementRepository);
            _customerRepository.GetByIdAsync(_customer.Id, Arg.Any<CancellationToken>()).Returns(_customer);
            _productRepository.GetByIdAsync(_product.Id,Arg.Any<CancellationToken>()).Returns(_product);
        }
        [Fact]
        public async Task Handle_WhenStockIsSufficient_ShouldDecreaseStockAndSaveOrder()
        {
            //eğer ürünün stoğu varsa stoktan düşme başarılıysa
            var stock = new StockItem(_product.Id, 10);
            _stockRepository.GetByProductIdAsync(_product.Id, Arg.Any<CancellationToken>()).Returns(stock);
            var command = new CreateOrderCommand(_customer.Id, [new OrderLineRequest(_product.Id, 3)]);
            var orderId = await _handler.Handle(command, CancellationToken.None);
            orderId.ShouldNotBe(Guid.Empty);
            stock.Quantity.ShouldBe(7);
            await _orderRepository.Received(1).AddAsync(Arg.Is<Order>
                (x => x.CustomerId == _customer.Id && x.TotalAmount == 75m && x.Items.Count == 1), Arg.Any<CancellationToken>());
            await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>()
                );
        }
        [Fact]
        public async Task Handle_WhenStockIsInsufficient_ShouldThrowConflictAndNotSave()
        {
            var stock = new StockItem(_product.Id, 2);
            _stockRepository.GetByProductIdAsync(_product.Id, Arg.Any<CancellationToken>()).Returns(stock);
            var command = new CreateOrderCommand(_customer.Id, [new OrderLineRequest(_product.Id, 3)]);
            await Should.ThrowAsync<ConflictException>(() => _handler.Handle(command, CancellationToken.None));
            stock.Quantity.ShouldBe(2);
            await _orderRepository.DidNotReceive().AddAsync(Arg.Any<Order>(), Arg.Any<CancellationToken>());
            await _unitOfWork.SaveChangesAsync(Arg.Any<CancellationToken>());
        }


    }
}
