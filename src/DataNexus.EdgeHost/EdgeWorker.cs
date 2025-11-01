using DataNexus.Application;
using DataNexus.Application.Pipeline;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace DataNexus.EdgeHost;

public sealed class EdgeWorker(ILogger<EdgeWorker> logger, IPipeline<string, string> pipeline) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation("EdgeWorker started ({Time})", DateTimeOffset.Now);

        // Demo: cứ mỗi 1s bơm 1 payload vào pipeline
        while (!stoppingToken.IsCancellationRequested)
        {
            await pipeline.ExecuteAsync(stoppingToken);
            await Task.Delay(1000, stoppingToken);
        }
    }
}
