using FluentValidation;
using OrderStock.Application.Customers.Commands;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderStock.Application.Customers.Validators
{
    public class CreateCustomerCommandValidator:AbstractValidator<CreateCustomerCommand>
    {
        public CreateCustomerCommandValidator() {
            RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
            RuleFor(x=>x.Email).NotEmpty().MaximumLength(200);
            RuleFor(x => x.Phone).MaximumLength(11);
        
        
        }
    }
}
