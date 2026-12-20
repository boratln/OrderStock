,using OrderStock.Domain.Common;
using OrderStock.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderStock.Domain.Entities
{
    public class StockMovement:Entity
    {
        public Guid ProductId { get; private set; }
        public int QuantityChange { get; private set; }
        public StockMovementType Type { get; private set; }
        public Guid? OrderId { get; private set; }
        public DateTime? CreatedAt { get; private set; } = DateTime.UtcNow;
        private StockMovement() { }
        private StockMovement(Guid ProductId,int QuantityChange,StockMovementType Type,Guid? OrderId)
        {
            ProductId = this.ProductId;
            QuantityChange= this.QuantityChange;
            Type= this.Type;
            OrderId= this.OrderId;
        }

        public static StockMovement ForStockEntry(Guid productId, int quantity)
        {
            Validate(productId, quantity);
            return new StockMovement(productId, quantity, StockMovementType.StockEntry, null);
        }

        public static StockMovement ForOrderPlaced(Guid productId, int quantity, Guid orderId)
        {
            Validate(productId, quantity);
            ValidateOrder(orderId);
            return new StockMovement(productId, -quantity, StockMovementType.OrderPlaced, orderId);
        }

        public static StockMovement ForOrderCancelled(Guid productId, int quantity, Guid orderId)
        {
            Validate(productId, quantity);
            ValidateOrder(orderId);
            return new StockMovement(productId, quantity, StockMovementType.OrderCancelled, orderId);
        }




        private static void Validate(Guid ProductId,int Quantity)
        {
            if (ProductId == Guid.Empty)
                throw new DomainException("Ürün bulunamadı");
            if (Quantity < 0)
                throw new DomainException("Hareket miktarı 0'dan büyük olmalı");
        }
        private static void ValidateOrder(Guid OrderId)
        {
            if (OrderId == Guid.Empty)

                throw new DomainException("Sipariş bulunamadı");

        }

    }
}
