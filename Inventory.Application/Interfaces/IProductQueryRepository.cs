using Inventory.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Inventory.Application.Interfaces
{
    public interface IProductQueryRepository
    {
        Task<List<Product>> GetByStatusAsync(string status);
    }
}
