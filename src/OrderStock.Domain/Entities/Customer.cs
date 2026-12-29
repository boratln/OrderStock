using OrderStock.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderStock.Domain.Entities
{
    public class Customer:Entity
    {
        public string Name { get; private set; } = String.Empty;
        public string Email { get; private set; } = String.Empty;
        public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
        public string? Phone { get; private set;  }
        private Customer() { }
        public Customer(string name, string email, string? phone = null)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new DomainException("Ad alanı girilmeli.");
            if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
                throw new DomainException("Geçerli bir e-posta adresi girilmeli.");

            Name = name.Trim();
            Email = email.Trim().ToLowerInvariant();
            Phone = string.IsNullOrWhiteSpace(phone) ? null : phone.Trim();
        }
        public void Update(string name,string email,string? phone = null)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new DomainException("Ad alanı girilmeli.");
            if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
                throw new DomainException("Geçerli bir e-posta adresi girilmeli.");
            Name = name.Trim();
            Email = email.Trim().ToLowerInvariant();
            Phone = string.IsNullOrWhiteSpace(phone) ? "" : phone.Trim();

        }


    }
}
