using MediatR;
using OrderStock.Application.Common.Interfaces;
using OrderStock.Application.Common.Models;
using OrderStock.Application.Customers.Dtos;
using OrderStock.Application.Customers.Queries;
using OrderStock.Application.Products.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderStock.Application.Customers.Handlers
{
    public class GetCustomersQueryHandler : IRequestHandler<GetCustomersQuery, PagedResult<CustomerDto>>
    {
        private readonly ICustomerRepository _customerRepository;

        public GetCustomersQueryHandler(ICustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }

        public async Task<PagedResult<CustomerDto>> Handle(GetCustomersQuery request, CancellationToken cancellationToken)
        {
            var (items, totalCount) = await _customerRepository.GetPagedAsync(request.page, request.pagesize, cancellationToken);
            var dto = items.Select(x => new CustomerDto(x.Id,x.Name,x.Email,x.Phone,x.CreatedAt)).ToList();
            return new PagedResult<CustomerDto>(dto, request.page, request.pagesize, totalCount);
        }
    }
}
