namespace WinitMasterDataIngestion.Domain.Entities;

public class T_CUSTOMER
{
    public string CustomerCode { get; set; } = null!;
    public string CustomerName { get; set; } = null!;
    public string ContactNo { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string CityCode { get; set; } = null!;
    public string RegionCode { get; set; } = null!;
    public string CustomerType { get; set; } = null!;
    public bool IsActive { get; set; }
    public bool IsBlocked { get; set; }
    public decimal CreditLimit { get; set; }
    public int CreditDays { get; set; }
    public string? PaymentTermCode { get; set; }
    public string? ChannelCode { get; set; }
}

public class T_ITEM
{
    public string ItemCode { get; set; } = null!;
    public string ItemName { get; set; } = null!;
    public string SalesOrgCode { get; set; } = null!;
    public string BaseUOM { get; set; } = null!;
    public string BrandCode { get; set; } = null!;
    public string CategoryCode { get; set; } = null!;
    public bool IsBatchEnabled { get; set; }
    public bool IsActive { get; set; }
}

public class T_ITEM_UOM_CONVERSION
{
    public string ItemCode { get; set; } = null!;
    public string Uom { get; set; } = null!;
    public decimal ConversionFactor { get; set; }
}
