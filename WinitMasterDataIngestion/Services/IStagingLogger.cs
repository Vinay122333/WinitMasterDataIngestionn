

namespace WinitMasterDataIngestion.Services;

public interface IStagingLogger
{
    Task<Guid> LogCustomerAsync(string rawJson, int httpStatus, string status, string? validationJson = null);
    Task<Guid> LogItemAsync(string rawJson, int httpStatus, string status, string? validationJson = null);
    Task MarkProcessedAsync(Guid logId, string domain);
    Task MarkErrorAsync(Guid logId, string domain, string errorDetails);
}

