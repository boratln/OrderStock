using OrderStock.Domain.Common;
using OrderStock.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderStock.Domain.Entities
{
    public class Order:Entity
    {
        private readonly List<OrderItem> _items = new();
        public Guid CustomerId { get; private set; }
        public OrderStatus Status { get; private set; } = OrderStatus.Pending;
        public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
        public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();
        public decimal TotalAmount => _items.Sum(x => x.LineTotal);
        private Order() { }

        public Order(Guid customerId)
        {
            if (customerId == Guid.Empty)
                throw new DomainException("Geçerli bir müşteri girilmeli");
            CustomerId = customerId;
        }
        public void AddItem(Guid productId,int quantity,decimal unitPrice)
        {
            if (Status != OrderStatus.Pending)
                throw new DomainException("Sadece bekleyen siparişe ürün eklenebilir");
            if (quantity <= 0)
                throw new DomainException("Miktar sıfırdan büyük olmalı");
            if (unitPrice <= 0)
                throw new DomainException("Birim Fiyat sıfırdan büyük olmalı");
            var existing=_items.FirstOrDefault(x=>x.ProductId== productId);
            if(existing is not null)
                existing.IncreaseQuantity(quantity);
            else 
                _items.Add(new OrderItem(Id,productId,quantity, unitPrice));
        }
        //Sipariş Durumları
        public void Confirm()
        {
            if (Status != OrderStatus.Pending)
                throw new DomainException("Sadece bekleyen sipariş onaylanabilir.");
            if (_items.Count == 0)
                throw new DomainException("Ürünü olmayan sipariş onaylanamaz.");

            Status = OrderStatus.Confirmed;
        }

        public void Ship()
        {
            if (Status != OrderStatus.Confirmed)
                throw new DomainException("Sadece onaylı sipariş kargoya verilebilir.");

            Status = OrderStatus.Shipped;
        }

        public void Deliver()
        {
            if (Status != OrderStatus.Shipped)
                throw new DomainException("Sadece kargodaki sipariş teslim edilebilir.");

            Status = OrderStatus.Delivered;
        }

        public void Cancel()
        {
            if (Status is OrderStatus.Shipped or OrderStatus.Delivered or OrderStatus.Cancelled)
                throw new DomainException("Bu durumdaki sipariş iptal edilemez.");

            Status = OrderStatus.Cancelled;
        }

    }
}
