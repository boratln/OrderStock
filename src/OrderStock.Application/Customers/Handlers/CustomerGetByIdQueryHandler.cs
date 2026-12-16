using MediatR;
using OrderStock.Application.Common.Exceptions;
using OrderStock.Application.Common.Interfaces;
using OrderStock.Application.Customers.Dtos;
using OrderStock.Application.Customers.Queries;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderStock.Application.Customers.Handlers
{
    public class CustomerGetByIdQueryHandler : IRequestHandler<CustomerGetByIdQuery, CustomerDto>
    {
        private readonly ICustomerRepository _customerRepository;

        public CustomerGetByIdQueryHandler(ICustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }

        public async Task<CustomerDto> Handle(CustomerGetByIdQuery request, CancellationToken cancellationToken)
        {
            var value = await _customerRepository.GetByIdAsync(request.id, cancellationToken);
            if (value is null)
                throw new NotFoundException("Müşteri bulunamadı");
            var customer = new CustomerDto(value.Id, value.Name,value.Email, value.Phone, value.CreatedAt);
            return customer;
        }
    }
}
