using MediatR;
using OrderStock.Application.Common.Exceptions;
using OrderStock.Application.Common.Interfaces;
using OrderStock.Application.Customers.Commands;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderStock.Application.Customers.Handlers
{
    public class UpdateCustomerCommandHandler : IRequestHandler<UpdateCustomerCommand>
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly IUnitOfWork _unitofwork;

        public UpdateCustomerCommandHandler(ICustomerRepository customerRepository, IUnitOfWork unitofwork)
        {
            _customerRepository = customerRepository;
            _unitofwork = unitofwork;
        }

        public async Task Handle(UpdateCustomerCommand request, CancellationToken cancellationToken)
        {
            var customer = await _customerRepository.GetByIdAsync(request.id, cancellationToken)
                ?? throw new NotFoundException("Müşteri bulunamadı");
            customer.Update(request.name, request.email, request.phone);
            await _unitofwork.SaveChangesAsync(cancellationToken);
        }
    }
}
