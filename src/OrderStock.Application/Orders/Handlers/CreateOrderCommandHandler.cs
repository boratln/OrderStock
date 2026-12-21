using MediatR;
using OrderStock.Application.Common.Exceptions;
using OrderStock.Application.Common.Interfaces;
using OrderStock.Application.Orders.Commands;
using OrderStock.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderStock.Application.Orders.Handlers
{
    public class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, Guid>
    {
        private readonly IProductRepository _productRepository;
        private readonly IUnitOfWork _unitofwork;
        private readonly ICustomerRepository _customerRepository;
        private readonly IOrderRepository _orderRepository;
        private readonly IStockRepository _stockRepository;
        private readonly IStockMovementRepository _stockMovementRepository;
        public CreateOrderCommandHandler(ICustomerRepository customerRepository, IUnitOfWork unitofwork, IStockRepository stockRepository, IOrderRepository orderRepository, IProductRepository productRepository, IStockMovementRepository stockMovementRepository)
        {
            _customerRepository = customerRepository;
            _unitofwork = unitofwork;
            _stockRepository = stockRepository;
            _orderRepository = orderRepository;
            _productRepository = productRepository;
            _stockMovementRepository = stockMovementRepository;
        }



        public async Task<Guid> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
        {
            var customer = await _customerRepository.GetByIdAsync(request.CustomerId, cancellationToken) ??
                throw new NotFoundException("Müşteri bulunamadı");
            //Müşteri buluyoruz
            var order = new Order(customer.Id);
            
            var lines = request.items.
                GroupBy(x => x.ProductId)
                .Select(x => new { ProductId = x.Key, Quantity = x.Sum(x => x.Quantity) });
            //Sipariş satırlarını buluyoruz
            foreach (var line in lines) {

                //Sipariş satırındaki ürünleri buluyoruz
                var product = await _productRepository.GetByIdAsync(line.ProductId, cancellationToken)
                        ?? throw new NotFoundException("Ürün bulunamadı");
                if (!product.IsActive)
                    throw new ConflictException($"{product.Name} ürünü satışta değil.");
                var stock = await _stockRepository.GetByProductIdAsync(line.ProductId, cancellationToken);
                var avaliable = stock?.Quantity ?? 0;
                //ürünün stoktan düşmesi
                if (stock is null || avaliable < line.Quantity)
                    throw new ConflictException($"{product.Name} için yeterli stok yok. İstenen Stok: {line.Quantity} adet");
                stock.Decrease(line.Quantity);
                order.AddItem(line.ProductId, line.Quantity, product.Price);
                await _stockMovementRepository.AddAsync(StockMovement.ForOrderPlaced(line.ProductId, line.Quantity, order.Id),cancellationToken);

            }
            await _orderRepository.AddAsync(order, cancellationToken);
            await _unitofwork.SaveChangesAsync(cancellationToken);
            return order.Id;
        }
    }
}
