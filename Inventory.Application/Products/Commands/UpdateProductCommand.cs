using Inventory.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Inventory.Application.Products.Commands
{
    public record UpdateProductRequest(
        int Id,
        string? Name,
        string? Description,
        decimal? Price,
        int? Stock,
        string? Status
    );

    public class UpdateProductCommand
    {
        private readonly IProductRepository _productRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IAuditService _auditService; // Agregar

        public UpdateProductCommand(
            IProductRepository productRepository,
            IUnitOfWork unitOfWork,
            IAuditService auditService) // Agregar
        {
            _productRepository = productRepository;
            _unitOfWork = unitOfWork;
            _auditService = auditService;
        }

        public async Task<bool> ExecuteAsync(UpdateProductRequest request)
        {
            var product = await _productRepository.GetByIdAsync(request.Id);
            if (product == null) return false;

            // Guardar valores antiguos para auditoría
            var oldPrice = product.Price;
            var oldStock = product.Stock;
            var oldName = product.Name;

            if (request.Name != null)
            {
                product.Name = request.Name;
                await _auditService.LogProductChangeAsync(product.Id, "UPDATE", "Name", oldName, request.Name);
            }
            if (request.Price.HasValue)
            {
                product.Price = request.Price.Value;
                await _auditService.LogProductChangeAsync(product.Id, "UPDATE", "Price", oldPrice.ToString(), request.Price.Value.ToString());
            }
            if (request.Stock.HasValue)
            {
                product.Stock = request.Stock.Value;
                await _auditService.LogProductChangeAsync(product.Id, "UPDATE", "Stock", oldStock.ToString(), request.Stock.Value.ToString());
            }
            if (request.Description != null)
            {
                var oldDesc = product.Description;
                product.Description = request.Description;
                await _auditService.LogProductChangeAsync(product.Id, "UPDATE", "Description", oldDesc, request.Description);
            }
            if (request.Status != null)
            {
                var oldStatus = product.Status;
                product.Status = request.Status;
                await _auditService.LogProductChangeAsync(product.Id, "UPDATE", "Status", oldStatus, request.Status);
            }

            await _productRepository.UpdateAsync(product);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }
    }
}
