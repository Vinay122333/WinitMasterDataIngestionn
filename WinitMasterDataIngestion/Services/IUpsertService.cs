using WinitMasterDataIngestion.Domain.DTOs;

namespace WinitMasterDataIngestion.Services;

public interface ICustomerUpsertService { Task UpsertAsync(CustomerIngestDto dto, CancellationToken ct = default); }
public interface IItemUpsertService { Task UpsertAsync(MaterialDto dto, CancellationToken ct = default); }
