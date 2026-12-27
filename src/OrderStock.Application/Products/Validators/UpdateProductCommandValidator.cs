using FluentValidation;
using OrderStock.Application.Products.Commands;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderStock.Application.Products.Validators
{
    public class UpdateProductCommandValidator:AbstractValidator<UpdateProductCommand>
    {
        public UpdateProductCommandValidator() {

            RuleFor(x => x.id).NotEmpty();
            RuleFor(x => x.name).NotEmpty().MaximumLength(200);
            RuleFor(x => x.Price).GreaterThan(0);
        }
    }
}
