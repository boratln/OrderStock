using FluentValidation;
using OrderStock.Application.Products.Queries;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderStock.Application.Products.Validators
{
    public class GetProductsQueryValidator:AbstractValidator<GetProductsQuery>
    {
       public GetProductsQueryValidator() {
            RuleFor(x => x.page).GreaterThanOrEqualTo(1);
            RuleFor(x => x.pagesize).InclusiveBetween(1, 100);
        
        }
    }
}
