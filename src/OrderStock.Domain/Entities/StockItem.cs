using OrderStock.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderStock.Domain.Entities
{
    public class StockItem:Entity
    {
        public Guid ProductId { get; private set; }
        public int Quantity { get; private set;  }
        public byte[] RowVersion { get; private set; } = [];
        private StockItem() { }
         public StockItem(Guid productId, int quantity)
        {
            if (productId == Guid.Empty)
                throw new DomainException("Geçerli bir ürün belirtilebilmeli!");
            if (quantity <= 0)
                throw new DomainException("Miktar 0 veya daha düşük olamaz!");
            ProductId = productId;
            Quantity = quantity;
           
        }
        public void Increase(int quantity)
        {
            if (quantity <= 0)
                throw new DomainException("Eklenecek miktar 0'dan büyük olmalı!");
            Quantity += quantity;
        }
        public void Decrease(int quantity)
        {
            if(quantity <= 0)
            
                throw new DomainException("Düşülecek miktar 0'dan büyük olmalı");
            if (quantity > Quantity)
                throw new DomainException("Yetersiz stok");
            Quantity-= quantity;
        }
    }
}
