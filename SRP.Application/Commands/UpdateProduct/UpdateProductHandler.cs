using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using MediatR;
using SRP.Application.Dto;
using SRP.Application.Interfaces;
using SRP.Shared.ApiResponses;

namespace SRP.Application.Commands.UpdateProduct
{
    public class UpdateProductHandler : IRequestHandler<UpdateProductCommand, BaseResponseGeneric<UpdateProductResponse>>
    {
        private readonly IProductRepository _productRepository;

        public UpdateProductHandler(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<BaseResponseGeneric<UpdateProductResponse>> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
        {
            var product = await _productRepository.GetByIdAsync(request.ProductId);
            
            if (product == null)
            {
                return new BaseResponseGeneric<UpdateProductResponse>
                {
                    Success = false,
                    Message = "Producto no encontrado.",
                    StatusCode = (int)HttpStatusCode.NotFound
                };
            }

            try
            {
                product.Update(request.Name, request.Description, request.Status, request.Stock, request.Price);
            }
            catch (Exception ex)
            {
                return new BaseResponseGeneric<UpdateProductResponse>
                {
                    Success = false,
                    Message = ex.Message,
                    StatusCode = (int)HttpStatusCode.BadRequest
                };

            }

            await _productRepository.UpdateAsync(product);
            
            var response = new UpdateProductResponse
            {
                ProductId = product.ProductId,
                ProductName = product.Name,
                UpdatedAt = DateTime.UtcNow
            };
            return new BaseResponseGeneric<UpdateProductResponse>
            {
                Success = true,
                Data = response,
                Message = $"Producto {product.Name} actualizado correctamente.",
                StatusCode = (int)HttpStatusCode.OK
            };
        }

    }
}
