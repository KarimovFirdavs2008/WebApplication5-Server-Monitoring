namespace WebApplication5.Services;

public class TelnetBackgroundService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<TelnetBackgroundService> _logger;

    public TelnetBackgroundService(
        IServiceScopeFactory scopeFactory,
        ILogger<TelnetBackgroundService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        _logger.LogInformation("Telnet monitoring started.");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();

                var telnetService =
                    scope.ServiceProvider.GetRequiredService<ITelnetService>();

                await telnetService.CheckAllAsync(stoppingToken);

                _logger.LogInformation(
                    "All Telnet checks completed at {Time}",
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
                    "Error during automatic Telnet monitoring.");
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

        _logger.LogInformation("Telnet monitoring stopped.");
    }
}