using NSubstitute;
using OrderStock.Application.Common.Exceptions;
using OrderStock.Application.Common.Interfaces;
using OrderStock.Application.Products.Commands;
using OrderStock.Application.Products.Handlers;
using OrderStock.Application.Products.Validators;
using OrderStock.Domain.Common;
using OrderStock.Domain.Entities;
using Shouldly;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderStock.Application.UnitTests.Products
{
    public class UpdateProductCommandHandlerTests
    {
        private readonly IProductRepository _productRepository = Substitute.For<IProductRepository>();
        private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
        private readonly UpdateProductCommandHandler _handler;

        public UpdateProductCommandHandlerTests(UpdateProductCommandHandler handler)
        {
            _handler = new UpdateProductCommandHandler(_productRepository, _unitOfWork);
        }

        private readonly UpdateProductCommandValidator _validator = new();

        private Product CreateItem()
        {
            Product product = new Product("Kalem", "KLM-01", 20);
            return product;
        }
        [Fact]
        public async Task ProductSuccessfullyUpdated()
        {
            var entity = CreateItem();
             _productRepository.GetByIdAsync(entity.Id, Arg.Any<CancellationToken>()).Returns(entity);
            await _handler.Handle(new UpdateProductCommand(entity.Id, "Yeni Kalem", 30),CancellationToken.None);
            entity.Name.ShouldBe("Yeni Kalem");
            entity.Price.ShouldBe(30);
            await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
        }
        [Fact]
        public async Task ProductNullDontUpdated()
        {
            var product = Guid.NewGuid();
            _productRepository
                .GetByIdAsync(product, Arg.Any<CancellationToken>())
                .Returns((Product?)null);
            await Should.ThrowAsync<NotFoundException>(async () =>
     await _handler.Handle(
         new UpdateProductCommand(product, "Yeni Kalem", 30),
         CancellationToken.None));

            await _unitOfWork
                .DidNotReceive()
                .SaveChangesAsync(Arg.Any<CancellationToken>());
        }

    }
}
