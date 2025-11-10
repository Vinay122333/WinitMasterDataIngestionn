using System.ComponentModel.DataAnnotations;

namespace WinitMasterDataIngestion.Domain.DTOs;

public class ItemIngestWrapper
{
    [Required] public MaterialDto material { get; set; } = new();
}

public class MaterialDto : IValidatableObject
{
    [Required, MinLength(1)] public string itemCode { get; set; } = string.Empty;
    [Required, MinLength(1)] public string itemName { get; set; } = string.Empty;
    [Required, MinLength(1)] public string salesOrgCode { get; set; } = string.Empty;
    [Required, MinLength(1)] public string baseUOM { get; set; } = string.Empty;
    [Required, MinLength(1)] public string brandCode { get; set; } = string.Empty;
    [Required, MinLength(1)] public string brandName { get; set; } = string.Empty;
    [Required, MinLength(1)] public string categoryCode { get; set; } = string.Empty;
    [Required, MinLength(1)] public string categoryName { get; set; } = string.Empty;
    [Required] public bool? isBatchEnabled { get; set; }

   
    [Required, RegularExpression("^(0|1)$", ErrorMessage = "isActive must be '0' or '1'")]
    public string isActive { get; set; } = "1";

    [Required] public List<UomEntry> uomList { get; set; } = new();

    public IEnumerable<ValidationResult> Validate(ValidationContext ctx)
    {
        if (uomList == null || uomList.Count == 0)
            yield return new ValidationResult("uomList must be a non-empty array", [nameof(uomList)]);

        for (int i = 0; i < (uomList?.Count ?? 0); i++)
        {
            var u = uomList![i];
            if (string.IsNullOrWhiteSpace(u.uom))
                yield return new ValidationResult($"uomList[{i}].uom is required", [$"uomList[{i}].uom"]);
            if (u.conversionFactor <= 0)
                yield return new ValidationResult($"uomList[{i}].conversionFactor must be > 0", [$"uomList[{i}].conversionFactor"]);
        }
    }
}

public class UomEntry
{
    public string uom { get; set; } = string.Empty;
    public decimal conversionFactor { get; set; }
}
