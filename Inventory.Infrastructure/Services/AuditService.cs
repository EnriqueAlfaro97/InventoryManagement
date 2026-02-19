using Inventory.Application.Interfaces;
using Inventory.Domain.Entities;
using Inventory.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Text;

namespace Inventory.Infrastructure.Services
{
    public class AuditService : IAuditService
    {
        private readonly ApplicationDbContext _context;

        public AuditService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task LogProductChangeAsync(int productId, string action, string field, string? oldValue, string? newValue)
        {
            var log = new ProductAuditLog
            {
                ProductId = productId,
                Action = action,
                FieldChanged = field,
                OldValue = oldValue,
                NewValue = newValue
            };

            await _context.ProductAuditLogs.AddAsync(log);
            await _context.SaveChangesAsync();
        }
    }
}
