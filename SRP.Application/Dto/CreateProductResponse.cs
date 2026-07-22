using System;
using System.Collections.Generic;
using System.Text;

namespace SRP.Application.Dto
{
    public class CreateProductResponse
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string StatusName { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
