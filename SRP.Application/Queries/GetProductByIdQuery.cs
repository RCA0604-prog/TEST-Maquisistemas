using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
using SRP.Application.Dto;
using SRP.Shared.ApiResponses;

namespace SRP.Application.Queries
{
    public class GetProductByIdQuery : IRequest<BaseResponseGeneric<GetProductByIdResponse>>
    {
        public int ProductId { get; set; }
    }
}
