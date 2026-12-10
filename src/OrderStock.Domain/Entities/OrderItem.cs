using OrderStock.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderStock.Domain.Entities
{
    public class OrderItem:Entity
    {
        public Guid OrderId { get; private set; }
        public Guid ProductId {  get; private set; }
        public int Quantity {  get; private set; }
        public decimal UnitPrice {  get; private set; }
        public decimal LineTotal => Quantity * UnitPrice;
        private OrderItem() { }
    internal OrderItem(Guid orderId,Guid productId,int quantity,decimal unitPrice)
        {
            OrderId = orderId;
            ProductId = productId;
            Quantity= quantity;
            UnitPrice = unitPrice;
        }
        internal void IncreaseQuantity(int quantity) => Quantity += quantity; 
    
    
    }
}
