using MediatR;
using OrderStock.Application.Common.Exceptions;
using OrderStock.Application.Common.Interfaces;
using OrderStock.Application.Customers.Commands;
using OrderStock.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderStock.Application.Customers.Handlers
{
    public class CreateCustomerCommandHandler : IRequestHandler<CreateCustomerCommand, Guid>
    {
        private ICustomerRepository _customerRepository;
        private IUnitOfWork _unitofWork;
        public CreateCustomerCommandHandler(ICustomerRepository customerRepository, IUnitOfWork unitofWork)
        {
            _customerRepository = customerRepository;
            _unitofWork = unitofWork;
        }

        public async Task<Guid> Handle(CreateCustomerCommand request, CancellationToken cancellationToken)
        {
            if (await _customerRepository.IsEmail(request.Email, cancellationToken))
                throw new ConflictException("Bu email adresi daha önce sisteme eklenmiş");
            var Customer = new Customer(request.Name, request.Email, request.Phone);
            await _customerRepository.AddAsync(Customer,cancellationToken);
            await _unitofWork.SaveChangesAsync(cancellationToken);
            return Customer.Id;
        }
    }
}
