using Inventory.Application.Interfaces;
using Inventory.Domain.Entities;
using Inventory.Infrastructure.Persistence;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Inventory.Infrastructure.Repositories
{
    public class ProductQueryRepository : IProductQueryRepository
    {
        private readonly ApplicationDbContext _context;

        public ProductQueryRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Product>> GetByStatusAsync(string status)
        {
            var statusParam = new SqlParameter("@Status", SqlDbType.NVarChar, 50)
            {
                Value = status
            };

            return await _context.Products
                .FromSqlRaw("EXEC sp_GetProductsByStatus @Status", statusParam)
                .ToListAsync();
        }
    }
}
