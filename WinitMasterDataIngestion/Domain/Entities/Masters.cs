namespace WinitMasterDataIngestion.Domain.Entities;

public class M_REGION { public string RegionCode { get; set; } = null!; public string RegionName { get; set; } = null!; }
public class M_CITY { public string CityCode { get; set; } = null!; public string CityName { get; set; } = null!; public string RegionCode { get; set; } = null!; public M_REGION? Region { get; set; } }
public class M_PAYMENT_TERM { public string PaymentTermCode { get; set; } = null!; public string PaymentTermName { get; set; } = null!; public int CreditDays { get; set; } }
public class M_CHANNEL { public string ChannelCode { get; set; } = null!; public string ChannelName { get; set; } = null!; }

public class M_BRAND { public string BrandCode { get; set; } = null!; public string BrandName { get; set; } = null!; }
public class M_CATEGORY { public string CategoryCode { get; set; } = null!; public string CategoryName { get; set; } = null!; }
public class M_UOM { public string Uom { get; set; } = null!; }
