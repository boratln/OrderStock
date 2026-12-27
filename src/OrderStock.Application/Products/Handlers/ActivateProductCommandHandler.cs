using MediatR;
using OrderStock.Application.Common.Exceptions;
using OrderStock.Application.Common.Interfaces;
using OrderStock.Application.Products.Commands;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderStock.Application.Products.Handlers
{
    public class ActivateProductCommandHandler : IRequestHandler<ActivateProductCommand>
    {
        private readonly IProductRepository _productRepository;
        private readonly IUnitOfWork _unitOfWork;

        public ActivateProductCommandHandler(IProductRepository productRepository, IUnitOfWork unitOfWork)
        {
            _productRepository = productRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(ActivateProductCommand request, CancellationToken cancellationToken)
        {
            var product = await _productRepository.GetByIdAsync(request.id, cancellationToken) ??
                 throw new NotFoundException("Ürün bulunamadı");
            product.Activate();
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
