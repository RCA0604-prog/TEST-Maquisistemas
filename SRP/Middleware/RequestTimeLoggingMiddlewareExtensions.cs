namespace SRP.Api.Middleware
{
    public static class RequestTimeLoggingMiddlewareExtensions
    {
        public static IApplicationBuilder UseRequestTimeLogging(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<RequestTimeLoggingMiddleware>();
        }
    }
}
