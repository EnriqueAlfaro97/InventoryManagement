using Inventory.Application.Interfaces;
using Inventory.Application.Products.Commands;
using Inventory.Domain.Entities;
using Moq;
using System;
using System.Collections.Generic;
using System.Text;

namespace Inventory.Tests.Products
{
    public class UpdateProductCommandTests
    {
        private readonly Mock<IProductRepository> _productRepoMock;
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly Mock<IAuditService> _auditMock;
        private readonly UpdateProductCommand _command;

        public UpdateProductCommandTests()
        {
            _productRepoMock = new Mock<IProductRepository>();
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _auditMock = new Mock<IAuditService>();
            _command = new UpdateProductCommand(_productRepoMock.Object, _unitOfWorkMock.Object, _auditMock.Object);
        }

        [Fact]
        public async Task ExecuteAsync_ProductNotFound_ReturnsFalse()
        {
            _productRepoMock.Setup(x => x.GetByIdAsync(1)).ReturnsAsync((Product?)null);

            var result = await _command.ExecuteAsync(new UpdateProductRequest(1, null, null, null, null, null));

            Assert.False(result);
        }

        [Fact]
        public async Task ExecuteAsync_UpdatePrice_CallsAudit()
        {
            var product = new Product { Id = 1, Name = "Test", Price = 10m, Stock = 5 };
            _productRepoMock.Setup(x => x.GetByIdAsync(1)).ReturnsAsync(product);
            _unitOfWorkMock.Setup(x => x.SaveChangesAsync()).ReturnsAsync(1);

            await _command.ExecuteAsync(new UpdateProductRequest(1, null, null, 20m, null, null));

            _auditMock.Verify(x => x.LogProductChangeAsync(1, "UPDATE", "Price", "10", "20"), Times.Once);
        }
    }
}
