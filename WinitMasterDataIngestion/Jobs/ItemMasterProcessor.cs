using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using WinitMasterDataIngestion.Data;
using WinitMasterDataIngestion.Domain.DTOs;
using WinitMasterDataIngestion.Services;

namespace WinitMasterDataIngestion.Jobs;

public class ItemMasterProcessor : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    public ItemMasterProcessor(IServiceScopeFactory scopeFactory) => _scopeFactory = scopeFactory;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var opts = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

        while (!stoppingToken.IsCancellationRequested)
        {
            using var scope = _scopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var upsert = scope.ServiceProvider.GetRequiredService<IItemUpsertService>();
            var log = scope.ServiceProvider.GetRequiredService<IStagingLogger>();

            var batch = await db.LogItemIngestions
                .Where(x => x.Status == "SUCCESS" && x.ProcessStatus == "PENDING")
                .OrderBy(x => x.RequestTime)
                .Take(50)
                .ToListAsync(stoppingToken);

            foreach (var row in batch)
            {
                try
                {
                    var dto = JsonSerializer.Deserialize<ItemIngestWrapper>(row.RawPayload, opts)!;
                    await upsert.UpsertAsync(dto.material, stoppingToken);
                    await log.MarkProcessedAsync(row.LogId, "Item");
                }
                catch (Exception ex)
                {
                    await log.MarkErrorAsync(row.LogId, "Item", ex.Message);
                }
            }

            await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
        }
    }
}
