using Inventory.Application.Interfaces;
using Inventory.Domain.Entities;
using Inventory.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Inventory.Application.Orders.Commands
{
    public record UpdateOrderStatusRequest(int OrderId, OrderStatus NewStatus);

    public class UpdateOrderStatusCommand
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IProductRepository _productRepository;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateOrderStatusCommand(
            IOrderRepository orderRepository,
            IProductRepository productRepository,
            IUnitOfWork unitOfWork)
        {
            _orderRepository = orderRepository;
            _productRepository = productRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<(bool Success, string Message)> ExecuteAsync(UpdateOrderStatusRequest request)
        {
            var order = await _orderRepository.GetByIdAsync(request.OrderId);
            if (order == null)
                return (false, "Orden no encontrada");

            // Validar transición de estado
            var currentStatus = Enum.Parse<OrderStatus>(order.Status);

            if (!IsValidStatusTransition(currentStatus, request.NewStatus))
                return (false, $"Transición de estado inválida: {currentStatus} -> {request.NewStatus}");

            // Si se cancela o rechaza, devolver stock
            if ((request.NewStatus == OrderStatus.Cancelled || request.NewStatus == OrderStatus.Rejected)
                && currentStatus != OrderStatus.Cancelled
                && currentStatus != OrderStatus.Rejected)
            {
                await ReturnStockToInventory(order);
            }

            order.Status = request.NewStatus.ToString();
            await _unitOfWork.SaveChangesAsync();

            return (true, $"Estado actualizado a {request.NewStatus}");
        }

        private bool IsValidStatusTransition(OrderStatus current, OrderStatus next)
        {
            return (current, next) switch
            {
                (OrderStatus.Pending, OrderStatus.Processing) => true,
                (OrderStatus.Pending, OrderStatus.Cancelled) => true,
                (OrderStatus.Processing, OrderStatus.Shipped) => true,
                (OrderStatus.Processing, OrderStatus.Cancelled) => true,
                (OrderStatus.Shipped, OrderStatus.Delivered) => true,
                (OrderStatus.Shipped, OrderStatus.Rejected) => true,
                _ => false
            };
        }

        private async Task ReturnStockToInventory(Order order)
        {
            foreach (var detail in order.Details)
            {
                var product = await _productRepository.GetByIdAsync(detail.ProductId);
                if (product != null)
                {
                    product.Stock += detail.Quantity;
                    await _productRepository.UpdateAsync(product);
                }
            }
        }
    }
}
