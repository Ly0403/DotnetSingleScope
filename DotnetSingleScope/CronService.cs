namespace DotnetSingletonScoped;

public sealed class CronService(
    // Can not inject scoped service directly
    // ICustomService customService
    IServiceProvider serviceProvider
    )
    : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            Console.WriteLine("Scope and singleton");

            using var scope = serviceProvider.CreateScope();

            var customService = scope.ServiceProvider.GetRequiredService<ICustomService>();

            Console.WriteLine($"Custom service ID: {customService.GetOperationID()}");
            await Task.Delay(TimeSpan.FromSeconds(10), stoppingToken);
        }
    }
}