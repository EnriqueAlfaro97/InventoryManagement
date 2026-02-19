using Inventory.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Inventory.Application.Orders.Commands
{
    public record UpdateOrderPriceRequest(int OrderId, decimal NewTotal);

    public class UpdateOrderPriceCommand
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateOrderPriceCommand(IOrderRepository orderRepository, IUnitOfWork unitOfWork)
        {
            _orderRepository = orderRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<(bool Success, string Message)> ExecuteAsync(UpdateOrderPriceRequest request)
        {
            var order = await _orderRepository.GetByIdAsync(request.OrderId);

            if (order == null)
                return (false, "Orden no encontrada");

            // Validar que la orden esté en estado permitido para modificar precio
            var allowedStatuses = new[] { "Pending", "Processing" };
            if (!allowedStatuses.Contains(order.Status))
                return (false, $"No se puede modificar el precio de una orden en estado: {order.Status}");

            if (request.NewTotal < 0)
                return (false, "El precio no puede ser negativo");

            var oldTotal = order.Total;
            order.Total = request.NewTotal;

            await _unitOfWork.SaveChangesAsync();

            return (true, $"Precio actualizado de {oldTotal} a {request.NewTotal}");
        }
    }
}
