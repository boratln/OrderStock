using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using OrderStock.Application.Common.Behaviors;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderStock.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services) { 
        var assembly=typeof(DependencyInjection).Assembly;
            services.AddMediatR(cfg =>
            {
                cfg.RegisterServicesFromAssembly(assembly);
                cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
                cfg.AddOpenBehavior(typeof(ConcurrencyRetryBehavior<,>));
            });
            services.AddValidatorsFromAssembly(assembly);
            return services;
        
        
        }
    }
}
