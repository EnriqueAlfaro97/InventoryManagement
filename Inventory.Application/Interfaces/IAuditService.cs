using System;
using System.Collections.Generic;
using System.Text;

namespace Inventory.Application.Interfaces
{
    public interface IAuditService
    {
        Task LogProductChangeAsync(int productId, string action, string field, string? oldValue, string? newValue);
    }
}
