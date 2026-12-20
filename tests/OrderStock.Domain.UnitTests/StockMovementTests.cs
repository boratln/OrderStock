using OrderStock.Domain.Common;
using OrderStock.Domain.Entities;
using Shouldly;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderStock.Domain.UnitTests
{
    public class StockMovementTests
    {
        [Fact]
        public void SuccessfullStockEntry()
        {
            //Başarılı stok girişi
            var movement = StockMovement.ForStockEntry(Guid.NewGuid(), 10);
            movement.QuantityChange.ShouldBe(10);
            movement.Type.ShouldBe(Enums.StockMovementType.StockEntry);
            movement.OrderId.ShouldBeNull();
        }
        [Fact]
        public void ForOrderPlacedSuccessfull()
        {
            var orderId= Guid.NewGuid();
            var movement=StockMovement.ForOrderPlaced(Guid.NewGuid(),3,orderId);
            movement.QuantityChange.ShouldBe(-3);
            movement.Type.ShouldBe(Enums.StockMovementType.OrderPlaced);
            movement.OrderId.ShouldBe(orderId);
        }
        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void ForStockEntryNegativeValueThrow(int quantity)
        {
            Should.Throw<DomainException>(() => StockMovement.ForStockEntry(Guid.NewGuid(), quantity)
            );
        }
        [Fact]
        public void ForOrderCancelledSuccessfull()
        {
            var productId = Guid.NewGuid();
            var orderId = Guid.NewGuid();
            var movement= StockMovement.ForOrderCancelled(productId,3,orderId);
            movement.QuantityChange.ShouldBe(3);
            movement.Type.ShouldBe(Enums.StockMovementType.OrderCancelled);

        }
        [Fact]
        public void ForOrderPlacedNullOrderId()
        {
            Should.Throw<DomainException>(() =>
            StockMovement.ForOrderPlaced(Guid.NewGuid(), 3, Guid.Empty)
            );
        }
        [Fact]
        public void ForOrderCancelledNullOrderId()
        {
            Should.Throw<DomainException>(() =>
            StockMovement.ForOrderCancelled(Guid.NewGuid(), 3, Guid.Empty));
        }
        [Fact]
        public void ForStockEntryNullProductId()
        {
            Should.Throw<DomainException>(() => StockMovement.ForStockEntry(Guid.Empty, 3));
        }
        [Fact]
        public void ForOrderPlacedNullProductId()
        {
            Should.Throw<DomainException>(() => StockMovement.ForOrderPlaced(Guid.Empty, 3, Guid.NewGuid()));
        }
        [Fact]
        public void ForOrderCancelledNullProductId()
        {
            Should.Throw<DomainException>(() => StockMovement.ForOrderCancelled(Guid.Empty, 3, Guid.NewGuid()));
        }
    }
}
