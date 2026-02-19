using System;
using System.Collections.Generic;
using System.Text;

namespace Inventory.Domain.Enums
{
    public enum OrderStatus
    {
        Pending = 1,      // Pendiente
        Processing = 2,   // En proceso
        Shipped = 3,      // Enviado
        Delivered = 4,    // Entregado
        Cancelled = 5,    // Cancelado
        Rejected = 6      // Rechazado
    }
}
