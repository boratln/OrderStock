using FluentValidation;
using OrderStock.Application.Stocks.Commands;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderStock.Application.Stocks.Validators
{
    public class AddStockCommandValidator:AbstractValidator<AddStockCommand>
    {
        public AddStockCommandValidator() {
            RuleFor(x => x.ProductId).NotEmpty();
            RuleFor(x => x.Quantity).GreaterThan(0);
        
        }
    }
}
