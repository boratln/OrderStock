using OrderStock.Domain.Common;
using OrderStock.Domain.Entities;
using Shouldly;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderStock.Domain.UnitTests
{
    public class StockItemTests
    {
        [Fact]
        public void Decrease_WhenStockIsSufficient_ShouldReduceQuantity()
        {
            var stock = new StockItem(Guid.NewGuid(), 10);
            stock.Decrease(3);
            stock.Quantity.ShouldBe(7);
        }
        [Fact]
        public void Decrease_WhenQuantityExceedsStock_ShouldThrowAndKeepStock()
        {
            var stock=new StockItem(Guid.NewGuid(), 5);
            Should.Throw<DomainException>(() => stock.Decrease(6));
            stock.Quantity.ShouldBe(5);
        }
        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void Decrease_WhenQuantityIsNotPositive_ShouldThrow(int quantity)
        {
            var stock = new StockItem(Guid.NewGuid(), 5);

            Should.Throw<DomainException>(() => stock.Decrease(quantity));
        }

        [Fact]
        public void Increase_ShouldAddToQuantity()
        {
            var stock = new StockItem(Guid.NewGuid(), 5);

            stock.Increase(4);

            stock.Quantity.ShouldBe(9);
        }



    }
}
