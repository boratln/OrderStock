using FluentValidation;
using OrderStock.Application.Products.Commands;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderStock.Application.Products.Validators
{
    public class CreateProductCommandValidator:AbstractValidator<CreateProductCommand>
    { public CreateProductCommandValidator(){
            RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
            RuleFor(x => x.Sku).NotEmpty().MaximumLength(50);
            RuleFor(x => x.Price).NotEmpty().GreaterThan(0);
        }
    }
}
