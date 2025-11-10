
using WinitMasterDataIngestion.Data;
using WinitMasterDataIngestion.Domain.DTOs;
using WinitMasterDataIngestion.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace WinitMasterDataIngestion.Services;

public class ItemUpsertService : IItemUpsertService
{
    private readonly AppDbContext _db;
    public ItemUpsertService(AppDbContext db) => _db = db;

    public async Task UpsertAsync(MaterialDto m, CancellationToken ct = default)
    {
        // Masters
        var brand = await _db.Brands.FindAsync([m.brandCode], ct) ?? new M_BRAND { BrandCode = m.brandCode, BrandName = m.brandName };
        brand.BrandName = m.brandName; _db.Brands.Update(brand);

        var cat = await _db.Categories.FindAsync([m.categoryCode], ct) ?? new M_CATEGORY { CategoryCode = m.categoryCode, CategoryName = m.categoryName };
        cat.CategoryName = m.categoryName; _db.Categories.Update(cat);

        foreach (var u in m.uomList)
            if (await _db.Uoms.FindAsync([u.uom], ct) is null) _db.Uoms.Add(new M_UOM { Uom = u.uom });

        // Item
        var item = await _db.Items.FindAsync([m.itemCode], ct);
        if (item == null) { item = new T_ITEM { ItemCode = m.itemCode }; _db.Items.Add(item); }

        item.ItemName = m.itemName;
        item.SalesOrgCode = m.salesOrgCode;
        item.BaseUOM = m.baseUOM;
        item.BrandCode = m.brandCode;
        item.CategoryCode = m.categoryCode;
        item.IsBatchEnabled = m.isBatchEnabled ?? false;
        item.IsActive = m.isActive == "1";

        // UOM conversions (replace all for this item)
        var existing = _db.ItemUomConversions.Where(x => x.ItemCode == m.itemCode);
        _db.ItemUomConversions.RemoveRange(existing);
        foreach (var u in m.uomList)
            _db.ItemUomConversions.Add(new T_ITEM_UOM_CONVERSION { ItemCode = m.itemCode, Uom = u.uom, ConversionFactor = u.conversionFactor });

        await _db.SaveChangesAsync(ct);
    }
}
