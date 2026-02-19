using Inventory.Application.Interfaces;
using Inventory.Domain.Entities;
using Inventory.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Inventory.Application.Orders.Commands
{
    public record OrderItemRequest(int ProductId, int Quantity, decimal Price);

    public record CreateOrderRequest(List<OrderItemRequest> Items);

    public class CreateOrderCommand
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IProductRepository _productRepository;
        private readonly IUnitOfWork _unitOfWork;

        public CreateOrderCommand(
            IOrderRepository orderRepository,
            IProductRepository productRepository,
            IUnitOfWork unitOfWork)
        {
            _orderRepository = orderRepository;
            _productRepository = productRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<(bool Success, string Message, Order? Order)> ExecuteAsync(CreateOrderRequest request)
        {
            // Validar stock disponible
            foreach (var item in request.Items)
            {
                var product = await _productRepository.GetByIdAsync(item.ProductId);
                if (product == null)
                    return (false, $"Producto {item.ProductId} no encontrado", null);

                if (product.Stock < item.Quantity)
                    return (false, $"Stock insuficiente para {product.Name}. Disponible: {product.Stock}, Solicitado: {item.Quantity}", null);
            }

            // Crear orden
            var order = new Order
            {
                OrderDate = DateTime.UtcNow,
                Status = OrderStatus.Pending.ToString(),
                Total = request.Items.Sum(i => i.Price * i.Quantity),
                Details = request.Items.Select(i => new OrderDetail
                {
                    ProductId = i.ProductId,
                    Quantity = i.Quantity,
                    Price = i.Price
                }).ToList()
            };

            // Descontar inventario
            foreach (var item in request.Items)
            {
                var product = await _productRepository.GetByIdAsync(item.ProductId);
                product!.Stock -= item.Quantity;
                await _productRepository.UpdateAsync(product);
            }

            await _orderRepository.AddAsync(order);
            await _unitOfWork.SaveChangesAsync();

            return (true, "Orden creada exitosamente", order);
        }
    }
}
