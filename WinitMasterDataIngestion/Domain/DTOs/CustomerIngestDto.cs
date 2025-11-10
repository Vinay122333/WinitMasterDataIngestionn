using System.ComponentModel.DataAnnotations;

namespace WinitMasterDataIngestion.Domain.DTOs;

public class CustomerIngestDto : IValidatableObject
{
    [Required, MinLength(1)] public string customerCode { get; set; } = string.Empty;
    [Required, MinLength(1)] public string customerName { get; set; } = string.Empty;
    [Required, MinLength(1)] public string contactNo { get; set; } = string.Empty;
    [Required, EmailAddress] public string email { get; set; } = string.Empty;

    [Required, MinLength(1)] public string cityCode { get; set; } = string.Empty;
    [Required, MinLength(1)] public string cityName { get; set; } = string.Empty;
    [Required, MinLength(1)] public string regionCode { get; set; } = string.Empty;
    [Required, MinLength(1)] public string regionName { get; set; } = string.Empty;

    [Required, MinLength(1)] public string customerType { get; set; } = string.Empty;
    [Required] public bool? isActive { get; set; }
    [Required] public bool? isBlocked { get; set; }
    [Required] public decimal? creditLimit { get; set; }
    [Required] public int? creditDays { get; set; }

    public string? paymentTermCode { get; set; }
    public string? paymentTermName { get; set; }
    public string? channelCode { get; set; }
    public string? channelName { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext ctx)
    {
        if (!string.Equals(customerType, "CASH", StringComparison.OrdinalIgnoreCase))
        {
            if ((creditLimit ?? 0) <= 0)
                yield return new ValidationResult("creditLimit must be > 0 when customerType != 'CASH'", [nameof(creditLimit)]);
            if ((creditDays ?? 0) <= 0)
                yield return new ValidationResult("creditDays must be > 0 when customerType != 'CASH'", [nameof(creditDays)]);
        }
    }
}
