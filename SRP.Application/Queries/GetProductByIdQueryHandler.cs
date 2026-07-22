using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using MediatR;
using Microsoft.Extensions.Caching.Memory;
using SRP.Application.Dto;
using SRP.Application.Interfaces;
using SRP.Domain.Enums;
using SRP.Shared.ApiResponses;

namespace SRP.Application.Queries
{
    public class GetProductByIdQueryHandler : IRequestHandler<GetProductByIdQuery, BaseResponseGeneric<GetProductByIdResponse>>
    {
        private readonly IProductRepository _productRepository;
        private readonly IDiscountServices _discountServices;
        private readonly IMemoryCache _cache;

        public GetProductByIdQueryHandler(IProductRepository productRepository, IDiscountServices discountServices, IMemoryCache cache)
        {
            _productRepository = productRepository;
            _discountServices = discountServices;
            _cache = cache;
        }

        public async Task<BaseResponseGeneric<GetProductByIdResponse>> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
        {
            var product = await _productRepository.GetByIdAsync(request.ProductId);
            
            if (product == null)
            {
                return new BaseResponseGeneric<GetProductByIdResponse>
                {
                    Success = false,
                    Message = $"Producto con ID {request.ProductId} no encontrado.",
                    StatusCode = (int)HttpStatusCode.NotFound
                };
            }

            var statuses = _cache.Get<Dictionary<int, string>>("ProductStatuses");
            var statusName = statuses?.GetValueOrDefault(product.StatusCode) ?? "Desconocido";

            var response = new GetProductByIdResponse
            {
                ProductId = product.ProductId,
                Name = product.Name,
                Description = product.Description,
                StatusName = statusName,
                Stock = product.Stock,
                Price = product.Price,
                CreatedAt = product.CreatedAt,
                UpdatedAt = product.UpdatedAt
            };

            response.Discount = await _discountServices.GetDiscountAsync(product.ProductId);

            return new BaseResponseGeneric<GetProductByIdResponse>
            {
                Success = true,
                Message = "Producto encontrado.",
                Data = response,
                StatusCode = (int)HttpStatusCode.Found
            };
        }

    }
}
