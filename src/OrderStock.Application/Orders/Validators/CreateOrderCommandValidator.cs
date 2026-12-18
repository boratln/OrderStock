using FluentValidation;
using OrderStock.Application.Orders.Commands;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderStock.Application.Orders.Validators
{
    public class CreateOrderCommandValidator:AbstractValidator<CreateOrderCommand>
    {
        public CreateOrderCommandValidator()
        {

            RuleFor(x => x.CustomerId).NotEmpty();
            RuleFor(x => x.items).NotEmpty().WithMessage("Sipariş en az bir ürün içermeli");
            RuleForEach(x => x.items).ChildRules(item =>
            {
                item.RuleFor(x => x.ProductId).NotEmpty();
                item.RuleFor(x => x.Quantity).NotEmpty().GreaterThan(0);
            });

        
        
        }
    }
}
