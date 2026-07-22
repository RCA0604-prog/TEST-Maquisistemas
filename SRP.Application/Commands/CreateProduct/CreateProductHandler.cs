using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using MediatR;
using SRP.Application.Dto;
using SRP.Application.Interfaces;
using SRP.Domain.Entities;
using SRP.Domain.Enums;
using SRP.Shared.ApiResponses;

namespace SRP.Application.Commands.CreateProduct
{
    public class CreateProductHandler : IRequestHandler<CreateProductCommand, BaseResponseGeneric<CreateProductResponse>>
    {
        private readonly IProductRepository _productRepository;

        public CreateProductHandler(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<BaseResponseGeneric<CreateProductResponse>> Handle(CreateProductCommand request, CancellationToken cancellationToken)
        {

            BaseResponseGeneric<CreateProductResponse> response = new BaseResponseGeneric<CreateProductResponse>();

            if (string.IsNullOrEmpty(request.Name))
            {
                throw new ArgumentException("Error: Es necesario escribir el nombre del producto.");
            }

            var product = new Product
            (
                request.Name,
                request.Description,
                (int)StatusProduct.Active,
                request.InitialStock,
                request.Price
            );

            await _productRepository.AddAsync(product);

            CreateProductResponse newProduct = new CreateProductResponse()
            {
                ProductId = product.ProductId,
                ProductName = product.Name,
                CreatedAt = product.CreatedAt,
                StatusName = Enum.GetName(typeof(StatusProduct), product.StatusCode)
            };

            response = new BaseResponseGeneric<CreateProductResponse>
            {
                Data = newProduct,
                Success = true,
                StatusCode = (int)HttpStatusCode.Created,
                Message = "Producto creado exitosamente."
            };

            return response;
        }
    }
}
