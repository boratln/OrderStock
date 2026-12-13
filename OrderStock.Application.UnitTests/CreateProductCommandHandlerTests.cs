using NSubstitute;
using OrderStock.Application.Common.Exceptions;
using OrderStock.Application.Common.Interfaces;
using OrderStock.Application.Products.Commands;
using OrderStock.Application.Products.Handlers;
using OrderStock.Domain.Entities;
using Shouldly;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderStock.Application.UnitTests
{
    public class CreateProductCommandHandlerTests
    {
        private readonly IProductRepository _productRepository=Substitute.For<IProductRepository>();
        private readonly IUnitOfWork _unitOfWork =Substitute.For<IUnitOfWork>();
        private readonly CreateProductCommandHandler _handler;

        public CreateProductCommandHandlerTests()
        {
            _handler = new CreateProductCommandHandler(_productRepository,_unitOfWork);
        }
        [Fact]
        public async Task Handle_WhenSkuIsNew_ShouldCreateProductAndSave()
        {
            _productRepository.IsSkuExist("SKU-1", Arg.Any<CancellationToken>()).Returns(false);
            var command = new CreateProductCommand("Kalem", "SKU-1", 25m);

            var id = await _handler.Handle(command, CancellationToken.None);

            id.ShouldNotBe(Guid.Empty);
            await _productRepository.Received(1).AddAsync(
                Arg.Is<Product>(p => p.Sku == "SKU-1" && p.Price == 25m),
                Arg.Any<CancellationToken>());
            await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Handle_WhenSkuAlreadyExists_ShouldThrowConflictAndNotSave()
        {
            _productRepository.IsSkuExist("SKU-1", Arg.Any<CancellationToken>()).Returns(true);
            var command = new CreateProductCommand("Kalem", "SKU-1", 25m);

            await Should.ThrowAsync<ConflictException>(
                () => _handler.Handle(command, CancellationToken.None));

            await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
        }
    }
}
