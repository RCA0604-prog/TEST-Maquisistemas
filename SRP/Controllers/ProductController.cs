using MediatR;
using Microsoft.AspNetCore.Mvc;
using SRP.Application.Commands.CreateProduct;
using SRP.Application.Commands.UpdateProduct;
using SRP.Application.Dto;
using SRP.Application.Queries;
using SRP.Shared.ApiResponses;

namespace SRP.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : Controller
    {
        private readonly IMediator _mediator;

        public ProductController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<BaseResponseGeneric<CreateProductResponse>> Insert(CreateProductCommand command)
        {
            var result = await _mediator.Send(command);

            return result;
        }

        [HttpPut("{id}")]
        public async Task<BaseResponseGeneric<UpdateProductResponse>> Update(int id, [FromBody] UpdateProductRequest request)
        {
            var command = new UpdateProductCommand
            {
                ProductId = id,
                Name = request.Name,
                Description = request.Description,
                Status = request.Status,
                Stock = request.Stock,
                Price = request.Price
            };
            var result = await _mediator.Send(command);
            return result;
        }

        [HttpGet("{id}")]
        public async Task<BaseResponseGeneric<GetProductByIdResponse>> GetById(int id)
        {
            var query = new GetProductByIdQuery { ProductId = id };
            var result = await _mediator.Send(query);
            return result;
        }
    }
}