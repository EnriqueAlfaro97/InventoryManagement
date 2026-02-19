using Inventory.Application.Interfaces;
using Inventory.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Inventory.Application.Products.Queries
{
    public class GetProductsByStatusQuery
    {
        private readonly IProductQueryRepository _repository;

        public GetProductsByStatusQuery(IProductQueryRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<Product>> ExecuteAsync(string status)
        {
            return await _repository.GetByStatusAsync(status);
        }
    }
}
