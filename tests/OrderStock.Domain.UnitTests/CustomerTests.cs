using OrderStock.Domain.Common;
using OrderStock.Domain.Entities;
using Shouldly;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderStock.Domain.UnitTests
{
    public class CustomerTests
    {
        [Fact]
        public void Constructor_WithValidData_ShouldNormalizeNameAndEmail()
        {
            var customer = new Customer("  Ali Veli  ", "  Ali@Mail.COM ");

            customer.Name.ShouldBe("Ali Veli");
            customer.Email.ShouldBe("ali@mail.com");
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        public void Constructor_WhenNameIsEmpty_ShouldThrow(string name)
        {
            Should.Throw<DomainException>(() => new Customer(name, "ali@mail.com"));
        }

        [Theory]
        [InlineData("")]
        [InlineData("ali.mail.com")]
        public void Constructor_WhenEmailIsInvalid_ShouldThrow(string email)
        {
            Should.Throw<DomainException>(() => new Customer("Ali", email));
        }

    }
}
