using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using WinitMasterDataIngestion.Data;
using WinitMasterDataIngestion.Domain.DTOs;
using WinitMasterDataIngestion.Services;

namespace WinitMasterDataIngestion.Jobs;

public class CustomerMasterProcessor : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    public CustomerMasterProcessor(IServiceScopeFactory scopeFactory) => _scopeFactory = scopeFactory;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var opts = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

        while (!stoppingToken.IsCancellationRequested)
        {
            using var scope = _scopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var upsert = scope.ServiceProvider.GetRequiredService<ICustomerUpsertService>();
            var log = scope.ServiceProvider.GetRequiredService<IStagingLogger>();

            var batch = await db.LogCustomerIngestions
                .Where(x => x.Status == "SUCCESS" && x.ProcessStatus == "PENDING")
                .OrderBy(x => x.RequestTime)
                .Take(50)
                .ToListAsync(stoppingToken);

            foreach (var row in batch)
            {
                try
                {
                    var dto = JsonSerializer.Deserialize<CustomerIngestDto>(row.RawPayload, opts)!;
                    await upsert.UpsertAsync(dto, stoppingToken);
                    await log.MarkProcessedAsync(row.LogId, "Customer");
                }
                catch (Exception ex)
                {
                    await log.MarkErrorAsync(row.LogId, "Customer", ex.Message);
                }
            }

            await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
        }
    }
}



