using FluentValidation.TestHelper;
using OrderStock.Application.Orders.Commands;
using OrderStock.Application.Orders.Validators;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderStock.Application.UnitTests.Orders
{
    public class CreateOrderCommandValidatorTests
    {
        private readonly CreateOrderCommandValidator _validator = new();

        private static CreateOrderCommand ValidCommand() =>
            new(Guid.NewGuid(), [new OrderLineRequest(Guid.NewGuid(), 2)]);

        [Fact]
        public void Validate_WhenCommandIsValid_ShouldHaveNoErrors()
        {
            var result = _validator.TestValidate(ValidCommand());

            result.ShouldNotHaveAnyValidationErrors();
        }

        [Fact]
        public void Validate_WhenCustomerIdIsEmpty_ShouldHaveError()
        {
            var command = ValidCommand() with { CustomerId = Guid.Empty };

            _validator.TestValidate(command).ShouldHaveValidationErrorFor(x => x.CustomerId);
        }

        [Fact]
        public void Validate_WhenItemsAreEmpty_ShouldHaveError()
        {
            var command = ValidCommand() with { items = [] };

            _validator.TestValidate(command).ShouldHaveValidationErrorFor(x => x.items);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void Validate_WhenItemQuantityIsNotPositive_ShouldHaveError(int quantity)
        {
            var command = ValidCommand() with
            {
                items = [new OrderLineRequest(Guid.NewGuid(), quantity)]
            };

            _validator.TestValidate(command).ShouldHaveValidationErrorFor("Items[0].Quantity");
        }
    }
}
