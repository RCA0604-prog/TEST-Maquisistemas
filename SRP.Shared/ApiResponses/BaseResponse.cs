using System;
using System.Collections.Generic;
using System.Text;

namespace SRP.Shared.ApiResponses
{
    public class BaseResponse
    {
        public bool Success { get; set; }
        public int StatusCode { get; set; }
        public string? Message { get; set; }
    }
}
