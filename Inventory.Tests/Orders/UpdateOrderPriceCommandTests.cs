using Inventory.Application.Interfaces;
using Inventory.Application.Orders.Commands;
using Inventory.Domain.Entities;
using Moq;
using System;
using System.Collections.Generic;
using System.Text;

namespace Inventory.Tests.Orders
{
    public class UpdateOrderPriceCommandTests
    {
        private readonly Mock<IOrderRepository> _orderRepoMock;
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly UpdateOrderPriceCommand _command;

        public UpdateOrderPriceCommandTests()
        {
            _orderRepoMock = new Mock<IOrderRepository>();
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _command = new UpdateOrderPriceCommand(_orderRepoMock.Object, _unitOfWorkMock.Object);
        }

        [Fact]
        public async Task ExecuteAsync_OrderDelivered_ReturnsError()
        {
            var order = new Order { Id = 1, Status = "Delivered", Total = 100 };
            _orderRepoMock.Setup(x => x.GetByIdAsync(1)).ReturnsAsync(order);

            var (success, message) = await _command.ExecuteAsync(new UpdateOrderPriceRequest(1, 150));

            Assert.False(success);
            Assert.Contains("No se puede modificar", message);
        }

        [Fact]
        public async Task ExecuteAsync_NegativePrice_ReturnsError()
        {
            var order = new Order { Id = 1, Status = "Pending", Total = 100 };
            _orderRepoMock.Setup(x => x.GetByIdAsync(1)).ReturnsAsync(order);

            var (success, message) = await _command.ExecuteAsync(new UpdateOrderPriceRequest(1, -50));

            Assert.False(success);
            Assert.Contains("no puede ser negativo", message);
        }
    }
}
