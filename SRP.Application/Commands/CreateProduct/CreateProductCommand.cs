using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
using SRP.Application.Dto;
using SRP.Shared.ApiResponses;

namespace SRP.Application.Commands.CreateProduct
{
    public class CreateProductCommand : IRequest<BaseResponseGeneric<CreateProductResponse>>
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public int InitialStock { get; set; }
        public decimal Price { get; set; }
    }
}