using System;
using System.Collections.Generic;
using System.Text;

namespace OrderStock.Application.Customers.Dtos
{
    public record CustomerDto(Guid Id, string Name, string Email, string? Phone, DateTime CreatedAt);
    
}
