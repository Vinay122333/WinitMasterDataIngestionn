
using Microsoft.EntityFrameworkCore;
using WinitMasterDataIngestion.Data;
using WinitMasterDataIngestion.Domain.Entities;

namespace WinitMasterDataIngestion.Services;

public class StagingLogger : IStagingLogger
{
    private readonly AppDbContext _db;
    public StagingLogger(AppDbContext db) => _db = db;

    public async Task<Guid> LogCustomerAsync(string rawJson, int httpStatus, string status, string? validationJson = null)
    {
        var row = new LogCustomerIngestion
        {
            LogId = Guid.NewGuid(),
            RequestTime = DateTimeOffset.UtcNow,
            RawPayload = rawJson,
            HttpStatus = httpStatus,
            Status = status,
            ValidationDetails = validationJson,
            ProcessStatus = "PENDING",
            Domain = "Customer"
        };
        _db.LogCustomerIngestions.Add(row);
        await _db.SaveChangesAsync();
        return row.LogId;
    }

    public async Task<Guid> LogItemAsync(string rawJson, int httpStatus, string status, string? validationJson = null)
    {
        var row = new LogItemIngestion
        {
            LogId = Guid.NewGuid(),
            RequestTime = DateTimeOffset.UtcNow,
            RawPayload = rawJson,
            HttpStatus = httpStatus,
            Status = status,
            ValidationDetails = validationJson,
            ProcessStatus = "PENDING",
            Domain = "Item"
        };
        _db.LogItemIngestions.Add(row);
        await _db.SaveChangesAsync();
        return row.LogId;
    }

    public async Task MarkProcessedAsync(Guid logId, string domain)
    {
        if (domain == "Customer")
        {
            var row = await _db.LogCustomerIngestions.FirstAsync(x => x.LogId == logId);
            row.ProcessStatus = "PROCESSED";
        }
        else
        {
            var row = await _db.LogItemIngestions.FirstAsync(x => x.LogId == logId);
            row.ProcessStatus = "PROCESSED";
        }
        await _db.SaveChangesAsync();
    }

    public async Task MarkErrorAsync(Guid logId, string domain, string errorDetails)
    {
        if (domain == "Customer")
        {
            var row = await _db.LogCustomerIngestions.FirstAsync(x => x.LogId == logId);
            row.ProcessStatus = "ERROR";
            row.ErrorDetails = errorDetails;
        }
        else
        {
            var row = await _db.LogItemIngestions.FirstAsync(x => x.LogId == logId);
            row.ProcessStatus = "ERROR";
            row.ErrorDetails = errorDetails;
        }
        await _db.SaveChangesAsync();
    }
    //__
   

}
