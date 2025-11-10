using WinitMasterDataIngestion.Data;
using WinitMasterDataIngestion.Domain.DTOs;
using WinitMasterDataIngestion.Domain.Entities;

namespace WinitMasterDataIngestion.Services;

public class CustomerUpsertService : ICustomerUpsertService
{
    private readonly AppDbContext _db;
    public CustomerUpsertService(AppDbContext db) => _db = db;

    public async Task UpsertAsync(CustomerIngestDto c, CancellationToken ct = default)
    {
        // Masters
        var region = await _db.Regions.FindAsync([c.regionCode], ct) ?? new M_REGION { RegionCode = c.regionCode, RegionName = c.regionName };
        region.RegionName = c.regionName; _db.Regions.Update(region);

        var city = await _db.Cities.FindAsync([c.cityCode], ct) ?? new M_CITY { CityCode = c.cityCode, CityName = c.cityName, RegionCode = c.regionCode };
        city.CityName = c.cityName; city.RegionCode = c.regionCode; _db.Cities.Update(city);

        if (!string.IsNullOrWhiteSpace(c.paymentTermCode))
        {
            var pt = await _db.PaymentTerms.FindAsync([c.paymentTermCode], ct) ?? new M_PAYMENT_TERM { PaymentTermCode = c.paymentTermCode!, PaymentTermName = c.paymentTermName ?? c.paymentTermCode!, CreditDays = c.creditDays ?? 0 };
            pt.PaymentTermName = c.paymentTermName ?? pt.PaymentTermName;
            pt.CreditDays = c.creditDays ?? pt.CreditDays;
            _db.PaymentTerms.Update(pt);
        }

        if (!string.IsNullOrWhiteSpace(c.channelCode))
        {
            var ch = await _db.Channels.FindAsync([c.channelCode], ct) ?? new M_CHANNEL { ChannelCode = c.channelCode!, ChannelName = c.channelName ?? c.channelCode! };
            ch.ChannelName = c.channelName ?? ch.ChannelName;
            _db.Channels.Update(ch);
        }

        // Transaction
        var cust = await _db.Customers.FindAsync([c.customerCode], ct);
        if (cust == null) { cust = new T_CUSTOMER { CustomerCode = c.customerCode }; _db.Customers.Add(cust); }

        cust.CustomerName = c.customerName;
        cust.ContactNo = c.contactNo;
        cust.Email = c.email;
        cust.CityCode = c.cityCode;
        cust.RegionCode = c.regionCode;
        cust.CustomerType = c.customerType;
        cust.IsActive = c.isActive ?? false;
        cust.IsBlocked = c.isBlocked ?? false;
        cust.CreditLimit = c.creditLimit ?? 0;
        cust.CreditDays = c.creditDays ?? 0;
        cust.PaymentTermCode = c.paymentTermCode;
        cust.ChannelCode = c.channelCode;

        await _db.SaveChangesAsync(ct);
    }
}
