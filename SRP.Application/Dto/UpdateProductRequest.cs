using System;
using System.Collections.Generic;
using System.Text;

namespace SRP.Application.Dto
{
    public class UpdateProductRequest
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public int Status { get; set; }
        public int Stock { get; set; }
        public decimal Price { get; set; }
    }
}