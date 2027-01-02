using OrderStock.Domain.Common;
using OrderStock.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderStock.Domain.Entities
{
    public class User:Entity
    {
        public string Email { get; private set; } = String.Empty;
        public string PasswordHash { get; private set; } = String.Empty;
        public UserRole Role { get; private set; }
        public Guid? CustomerId { get; private set; }
        public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
        private User() { }
        public User(string Email,string PasswordHash,UserRole Role,Guid? CustomerId = null)
        {
            if (string.IsNullOrWhiteSpace(Email) || !Email.Contains('@'))
                throw new DomainException("Email alanı boş olamaz!");
            if (string.IsNullOrWhiteSpace(PasswordHash))
                throw new DomainException("Şifre alanı boş olamaz!");
            if (Role == UserRole.Customer && (CustomerId == null || CustomerId == Guid.Empty))
                throw new DomainException("Kullanıcı müşteri kaydına bağlı olmalı");
            this.Email = Email.Trim().ToLowerInvariant();
            this.PasswordHash = PasswordHash;
            this.Role = Role;
            this.CustomerId = CustomerId;
        }
    }
}
