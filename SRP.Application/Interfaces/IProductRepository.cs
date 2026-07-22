using System;
using System.Collections.Generic;
using System.Text;
using SRP.Domain.Entities;

namespace SRP.Application.Interfaces
{
    public interface IProductRepository
    {
        Task AddAsync(Product product);

        Task<Product> GetByIdAsync(int id);

        Task UpdateAsync(Product product);
    }
}