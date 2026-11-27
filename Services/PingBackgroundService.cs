namespace WebApplication5.Services;

public class PingBackgroundService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<PingBackgroundService> _logger;

    public PingBackgroundService(
        IServiceScopeFactory scopeFactory,
        ILogger<PingBackgroundService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        _logger.LogInformation("Ping monitoring started.");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();

                var pingService = scope.ServiceProvider
                    .GetRequiredService<IPingService>();

                await pingService.CheckAllAsync(stoppingToken);

                _logger.LogInformation(
                    "All ping checks completed at {Time}",
                    DateTime.UtcNow);
            }
            catch (OperationCanceledException)
                when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error during automatic ping monitoring.");
            }

            try
            {
                await Task.Delay(
                    TimeSpan.FromSeconds(30),
                    stoppingToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }
        }

        _logger.LogInformation("Ping monitoring stopped.");
    }
}