using System;
using System.Collections.Generic;
using System.Text;

namespace SRP.Shared.ApiResponses
{
    public class BaseResponseGeneric<T> : BaseResponse
    {
        public T? Data { get; set; }
    }
}
