using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
using SRP.Application.Dto;
using SRP.Shared.ApiResponses;

namespace SRP.Application.Commands.UpdateProduct
{
    public class UpdateProductCommand : IRequest<BaseResponseGeneric<UpdateProductResponse>>
    {
        public int ProductId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int Status { get; set; }
        public int Stock { get; set; }
        public decimal Price { get; set; }
    }
}
