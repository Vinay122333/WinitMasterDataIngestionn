namespace WinitMasterDataIngestion.Domain.Entities;

public class LogCustomerIngestion
{
    public Guid LogId { get; set; }
    public DateTimeOffset RequestTime { get; set; }
    public string RawPayload { get; set; } = string.Empty;
    public int HttpStatus { get; set; } 
    public string Status { get; set; } = string.Empty; 
    public string? ValidationDetails { get; set; }
    public string ProcessStatus { get; set; } = "PENDING";
    public string? ErrorDetails { get; set; }
    public string Domain { get; set; } = "Customer";
}

public class LogItemIngestion
{
    public Guid LogId { get; set; }
    public DateTimeOffset RequestTime { get; set; }
    public string RawPayload { get; set; } = string.Empty;
    public int HttpStatus { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? ValidationDetails { get; set; }
    public string ProcessStatus { get; set; } = "PENDING";
    public string? ErrorDetails { get; set; }
    public string Domain { get; set; } = "Item";
}
