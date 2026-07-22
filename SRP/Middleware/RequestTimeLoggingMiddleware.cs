using System.Diagnostics;
using System.Text;

namespace SRP.Api.Middleware
{
    public class RequestTimeLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<RequestTimeLoggingMiddleware> _logger;
        private readonly string _logFilePath;

        public RequestTimeLoggingMiddleware(RequestDelegate next, ILogger<RequestTimeLoggingMiddleware> logger, IWebHostEnvironment environment)
        {
            _next = next;
            _logger = logger;

            var logsFolder = Path.Combine(environment.ContentRootPath, "Logs");

            if (!Directory.Exists(logsFolder))
            {
                Directory.CreateDirectory(logsFolder);
            }

            _logFilePath = Path.Combine(logsFolder, "RequestTimes.txt");
        }

        public async Task InvokeAsync(HttpContext context)
        {
            if (context.Request.Path.StartsWithSegments("/swagger"))
            {
                await _next(context);
                return;
            }

            var stopwatch = Stopwatch.StartNew();
            var method = context.Request.Method;
            var path = context.Request.Path;
            var queryString = context.Request.QueryString.HasValue ? context.Request.QueryString.Value : string.Empty;

            await _next(context);
            stopwatch.Stop();

            var elapsedMs = stopwatch.ElapsedMilliseconds;
            var statusCode = context.Response.StatusCode;

            await LogToFileAsync(method, path, queryString, statusCode, elapsedMs);

            _logger.LogInformation($"Request: {method} {path} - Status: {statusCode} - Duration: {elapsedMs}ms");
        }

        private async Task LogToFileAsync(string method, string path, string queryString, int statusCode, long elapsedMs)
        {
            try
            {
                var logEntry = new StringBuilder();
                logEntry.Append($"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | ");
                logEntry.Append($"{method} ");
                logEntry.Append($"{path}");
                if (!string.IsNullOrEmpty(queryString))
                {
                    logEntry.Append($"{queryString}");
                }
                logEntry.Append($" | Status: {statusCode}");
                logEntry.Append($" | {elapsedMs}ms");

                await File.AppendAllTextAsync(_logFilePath, logEntry.ToString() + Environment.NewLine);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al escribir en el archivo de logs");
            }
        }
    }
}