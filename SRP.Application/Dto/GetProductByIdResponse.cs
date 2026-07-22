using System;
using System.Collections.Generic;
using System.Text;

namespace SRP.Application.Dto
{
    public class GetProductByIdResponse
    {
        public int ProductId { get; set; }
        public string Name { get; set; }
        public string StatusName { get; set; }
        public int Stock { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public decimal? Discount { get; set; }

        public decimal FinalPrice
        {
            get
            {
                if (!Discount.HasValue || Discount.Value == 0)
                    return Price;

                return Price * (100 - Discount.Value) / 100;
            }
        }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }
    }
}