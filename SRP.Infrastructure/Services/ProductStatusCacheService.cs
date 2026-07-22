using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace SRP.Infrastructure.Services
{
    public class ProductStatusCacheService : IHostedService, IDisposable
    {
        private readonly IMemoryCache _cache;
        private readonly ILogger<ProductStatusCacheService> _logger;
        private Timer _timer;
        private readonly TimeSpan _cacheDuration = TimeSpan.FromMinutes(5);

        private static readonly Dictionary<int, string> Statuses = new Dictionary<int, string>
        {
            { 0, "Active" },
            { 1, "Inactive" }
        };

        public ProductStatusCacheService(IMemoryCache cache, ILogger<ProductStatusCacheService> logger)
        {
            _cache = cache;
            _logger = logger;
        }

        public Task StartAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Servicio de Cache ProductState iniciado.");
            RefreshCache();

            _timer = new Timer(RefreshCache, null, _cacheDuration, _cacheDuration);
            return Task.CompletedTask;
        }

        private void RefreshCache(object? state = null)
        {
            try
            {
                _cache.Set("ProductStatuses", Statuses, _cacheDuration);
                _logger.LogInformation($"Caché de ProductState actualizado.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al refrescar el caché de estados.");
            }
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Servicio de Cache ProductState detenido.");
            _timer?.Change(Timeout.Infinite, 0);
            return Task.CompletedTask;
        }

        public void Dispose()
        {
            _timer?.Dispose();
        }
    }
}