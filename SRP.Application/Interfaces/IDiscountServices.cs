using System;
using System.Collections.Generic;
using System.Text;

namespace SRP.Application.Interfaces
{
    public interface IDiscountServices
    {
        Task<int> GetDiscountAsync(int productId);
    }
}
