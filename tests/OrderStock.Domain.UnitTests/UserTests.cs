using OrderStock.Domain.Common;
using OrderStock.Domain.Entities;
using OrderStock.Domain.Enums;
using Shouldly;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderStock.Domain.UnitTests
{
    public class UserTests
    {
        [Fact]
        public void UserCreatedSuccessfully()
        {
            Customer customer = new Customer("Bora", "boratulan123@gmail.com", null);
           
            var user = new User("boratulan123@gmail.com", "boratulan", Enums.UserRole.Customer, customer.Id);
            user.Email.ShouldBe("boratulan123@gmail.com");
            user.PasswordHash.ShouldBe("boratulan");
            user.Role.ShouldBe(Enums.UserRole.Customer);
            user.CustomerId.ShouldBe(customer.Id);

        }

        [Theory]
        [InlineData("")]
        [InlineData("ali.mail.com")]
        public void InvalidEmailDontCreatedUser(string email)
        {
            Should.Throw<DomainException>(() => new User(email, "şifre", UserRole.Customer, Guid.NewGuid()));
        }
        [Theory]
        [InlineData("")]
        public void InvalidPasswordDontCreateUser(string password)
        {
            Should.Throw<DomainException>(()=>new User("boratulan123@gmail.com",password, UserRole.Customer, Guid.NewGuid()));
        }
        [Fact]
        public void InvalidCustomerIdDontCreateUser()
        {
            Should.Throw<DomainException>(() => new User("boratulan123@gmail.com", "şifre", UserRole.Customer, null));

        }


    }
}
