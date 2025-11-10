using Microsoft.EntityFrameworkCore;
using WinitMasterDataIngestion.Domain.Entities;

namespace WinitMasterDataIngestion.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

   
    public DbSet<LogCustomerIngestion> LogCustomerIngestions => Set<LogCustomerIngestion>();
    public DbSet<LogItemIngestion> LogItemIngestions => Set<LogItemIngestion>();

   
    public DbSet<M_REGION> Regions => Set<M_REGION>();
    public DbSet<M_CITY> Cities => Set<M_CITY>();
    public DbSet<M_PAYMENT_TERM> PaymentTerms => Set<M_PAYMENT_TERM>();
    public DbSet<M_CHANNEL> Channels => Set<M_CHANNEL>();
    public DbSet<M_BRAND> Brands => Set<M_BRAND>();
    public DbSet<M_CATEGORY> Categories => Set<M_CATEGORY>();
    public DbSet<M_UOM> Uoms => Set<M_UOM>();

    
    public DbSet<T_CUSTOMER> Customers => Set<T_CUSTOMER>();
    public DbSet<T_ITEM> Items => Set<T_ITEM>();
    public DbSet<T_ITEM_UOM_CONVERSION> ItemUomConversions => Set<T_ITEM_UOM_CONVERSION>();

    protected override void OnModelCreating(ModelBuilder b)
    {
       
        b.Entity<LogCustomerIngestion>().HasKey(x => x.LogId);
        b.Entity<LogItemIngestion>().HasKey(x => x.LogId);
        b.Entity<LogCustomerIngestion>().HasIndex(x => x.ProcessStatus);
        b.Entity<LogItemIngestion>().HasIndex(x => x.ProcessStatus);

      
        b.Entity<M_REGION>().HasKey(x => x.RegionCode);
        b.Entity<M_CITY>().HasKey(x => x.CityCode);
        b.Entity<M_CITY>().HasOne(x => x.Region).WithMany().HasForeignKey(x => x.RegionCode);
        b.Entity<M_PAYMENT_TERM>().HasKey(x => x.PaymentTermCode);
        b.Entity<M_CHANNEL>().HasKey(x => x.ChannelCode);
        b.Entity<M_BRAND>().HasKey(x => x.BrandCode);
        b.Entity<M_CATEGORY>().HasKey(x => x.CategoryCode);
        b.Entity<M_UOM>().HasKey(x => x.Uom);

      
        b.Entity<T_CUSTOMER>().HasKey(x => x.CustomerCode);
        b.Entity<T_ITEM>().HasKey(x => x.ItemCode);
        b.Entity<T_ITEM_UOM_CONVERSION>().HasKey(x => new { x.ItemCode, x.Uom });
    }
}
