using MediatR;
using OrderStock.Application.Common.Exceptions;
using OrderStock.Application.Common.Interfaces;
using OrderStock.Application.Products.Commands;
using OrderStock.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderStock.Application.Products.Handlers
{
    public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, Guid>
        
    {
        private readonly IProductRepository _productRepository;
        private readonly IUnitOfWork _unitofWork;

        public CreateProductCommandHandler(IProductRepository productRepository, IUnitOfWork unitofWork)
        {
            _productRepository = productRepository;
            _unitofWork = unitofWork;
        }

        public async Task<Guid> Handle(CreateProductCommand request, CancellationToken cancellationToken)
        {
            if (await _productRepository.IsSkuExist(request.Sku, cancellationToken))
                throw new ConflictException($"{request.Sku} SKU'suna sahip bir ürün sistemde mevcut");
            var Product = new Product(request.Name, request.Sku, request.Price);
           await _productRepository.AddAsync(Product, cancellationToken);
            await _unitofWork.SaveChangesAsync(cancellationToken);
            return Product.Id;

        }
    }
}
