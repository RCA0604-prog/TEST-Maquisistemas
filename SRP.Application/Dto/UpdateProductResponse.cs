using System;
using System.Collections.Generic;
using System.Text;

namespace SRP.Application.Dto
{
    public class UpdateProductResponse
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}