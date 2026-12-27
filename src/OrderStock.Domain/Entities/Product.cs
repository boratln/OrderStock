using OrderStock.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderStock.Domain.Entities
{
    public class Product:Entity
    {
        public string Name { get; private set; } = String.Empty;
        public string Sku { get; private set; } = String.Empty;
        public decimal Price { get; private set; }
        public bool IsActive { get; private set; } = true;
        private Product() { }

        public Product(string name, string sku, decimal price)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new DomainException("Ürün adı boş olamaz!");
            }
            if (string.IsNullOrWhiteSpace(sku))
            {
                throw new DomainException("SKU alanı boş olamaz!");
            }
            if (price <= 0) {
                throw new DomainException("Ürünün fiyatı 0 veya daha düşük olamaz!");
            }
            Name = name;
            Sku = sku;
            Price = price;
        }
        public void Update(string name,decimal price)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new DomainException("Ad boş olamaz");
            if (price <= 0)
                throw new DomainException("Fiyat 0 dan küçük veya eşit olamaz");
            Name = name.Trim();
            Price = price;

                    }
        public void Deactivate() => IsActive = false;
        public void Activate()=>IsActive = true;
    }
}
