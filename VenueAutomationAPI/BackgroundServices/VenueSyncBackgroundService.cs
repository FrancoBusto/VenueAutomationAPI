using VenueAutomationAPI.Services;
using Microsoft.Extensions.Hosting;

namespace VenueAutomationAPI.BackgroundServices;

public class VenueSyncBackgroundService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;

    public VenueSyncBackgroundService(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            Console.WriteLine("BACKGROUND SERVICE INICIADO");

            using var scope = _serviceProvider.CreateScope();

            var ingestionService = scope.ServiceProvider.GetRequiredService<IVenueIngestionService>();

            var processed = await ingestionService.SyncAsync();

            Console.WriteLine($"Sincronizacion ejecutada. Nuevos eventos procesados: {processed}");

            await Task.Delay(TimeSpan.FromHours(24), stoppingToken);
        }
    }


}
