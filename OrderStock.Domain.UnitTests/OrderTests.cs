using OrderStock.Domain.Common;
using OrderStock.Domain.Entities;
using OrderStock.Domain.Enums;
using Shouldly;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderStock.Domain.UnitTests
{
    public class OrderTests
    {
        private static Order CreateOrderWithItem()
        {
            var order = new Order(Guid.NewGuid());
            order.AddItem(Guid.NewGuid(), 2, 50m);
            return order;
        }

        [Fact]
        public void AddItem_WhenSameProductAddedTwice_ShouldMergeQuantities()
        {
            var order = new Order(Guid.NewGuid());
            var productId = Guid.NewGuid();

            order.AddItem(productId, 2, 10m);
            order.AddItem(productId, 3, 10m);

            order.Items.Count.ShouldBe(1);
            order.Items.Single().Quantity.ShouldBe(5);
        }

        [Fact]
        public void TotalAmount_ShouldSumAllLineTotals()
        {
            var order = new Order(Guid.NewGuid());
            order.AddItem(Guid.NewGuid(), 2, 50m);
            order.AddItem(Guid.NewGuid(), 1, 30m);

            order.TotalAmount.ShouldBe(130m);
        }

        [Fact]
        public void Confirm_WhenOrderHasNoItems_ShouldThrow()
        {
            var order = new Order(Guid.NewGuid());

            Should.Throw<DomainException>(() => order.Confirm());
        }

        [Fact]
        public void Confirm_WhenPending_ShouldBecomeConfirmed()
        {
            var order = CreateOrderWithItem();

            order.Confirm();

            order.Status.ShouldBe(OrderStatus.Confirmed);
        }

        [Fact]
        public void Cancel_WhenPending_ShouldBecomeCancelled()
        {
            var order = CreateOrderWithItem();

            order.Cancel();

            order.Status.ShouldBe(OrderStatus.Cancelled);
        }

        [Fact]
        public void Cancel_WhenShipped_ShouldThrow()
        {
            var order = CreateOrderWithItem();
            order.Confirm();
            order.Ship();

            Should.Throw<DomainException>(() => order.Cancel());
        }

        [Fact]
        public void AddItem_WhenOrderIsConfirmed_ShouldThrow()
        {
            var order = CreateOrderWithItem();
            order.Confirm();

            Should.Throw<DomainException>(() => order.AddItem(Guid.NewGuid(), 1, 10m));
        }
    }
}
