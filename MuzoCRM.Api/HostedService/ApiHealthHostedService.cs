using System.Text;
using Microsoft.EntityFrameworkCore;
using MuzoCRM.Infrastructure;

namespace MuzoCRM.WebApi.HostedService;

public class ApiHealthHostedService : IHostedService, IDisposable
{
    private Timer _timer;
    private readonly IServiceProvider _serviceProvider;
    private readonly string _logFilePath = "api_health.log";

    public ApiHealthHostedService(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public Task StartAsync(CancellationToken cancellationToken)
    {
        _timer = new Timer(async _ => await CheckHealth(), null, 
            TimeSpan.Zero, 
            TimeSpan.FromMinutes(5));

        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        _timer?.Change(Timeout.Infinite, 0);
        return Task.CompletedTask;
    }

    public void Dispose()
    {
        _timer?.Dispose();
    }

    private async Task CheckHealth()
    {
        var sb = new StringBuilder();
        var time = DateTime.Now;

        sb.AppendLine($"[{time:yyyy-MM-dd HH:mm:ss}] Health check:");

        try
        {
            using var scope = _serviceProvider.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<DataContext>();

            await db.Database.ExecuteSqlRawAsync("SELECT 1");
            sb.AppendLine("  DB: OK");
        }
        catch (Exception ex)
        {
            sb.AppendLine($"  DB: ERROR - {ex.Message}");
        }

        var memoryBytes = GC.GetTotalMemory(false);
        var memoryMb = memoryBytes / 1024.0 / 1024.0;
        sb.AppendLine($"  Memory: {memoryMb:F2} MB");

        var cpuTime = Environment.TickCount64 / 1000;
        sb.AppendLine($"  Uptime: {cpuTime} sec");

        sb.AppendLine();

        await File.AppendAllTextAsync(_logFilePath, sb.ToString());
    }
}