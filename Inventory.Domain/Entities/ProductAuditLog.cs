using System;
using System.Collections.Generic;
using System.Text;

namespace Inventory.Domain.Entities
{
    public class ProductAuditLog
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string Action { get; set; } = string.Empty; // CREATE, UPDATE, DELETE
        public string FieldChanged { get; set; } = string.Empty;
        public string? OldValue { get; set; }
        public string? NewValue { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
        public string? UserId { get; set; }
    }
}
