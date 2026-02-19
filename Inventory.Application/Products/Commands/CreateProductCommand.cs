using Inventory.Application.Interfaces;
using Inventory.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Inventory.Application.Products.Commands
{
    public record CreateProductRequest(
       string Code,
       string Name,
       string? Description,
       decimal Price,
       int Stock,
       string Status = "Active"
   );

    public class CreateProductCommand
    {
        private readonly IProductRepository _productRepository;
        private readonly IUnitOfWork _unitOfWork;

        public CreateProductCommand(IProductRepository productRepository, IUnitOfWork unitOfWork)
        {
            _productRepository = productRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Product> ExecuteAsync(CreateProductRequest request)
        {
            var product = new Product
            {
                Code = request.Code,
                Name = request.Name,
                Description = request.Description,
                Price = request.Price,
                Stock = request.Stock,
                Status = request.Status
            };

            await _productRepository.AddAsync(product);
            await _unitOfWork.SaveChangesAsync();

            return product;
        }
    }
}
