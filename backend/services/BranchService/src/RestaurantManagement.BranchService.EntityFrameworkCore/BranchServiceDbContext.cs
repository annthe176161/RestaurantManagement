using Microsoft.EntityFrameworkCore;
using RestaurantManagement.BranchService.Entities;
using Volo.Abp.Data;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace RestaurantManagement.BranchService.EntityFrameworkCore;

[ConnectionStringName("Default")]
public class BranchServiceDbContext : AbpDbContext<BranchServiceDbContext>
{
    public DbSet<Branch> Branches => Set<Branch>();
    public DbSet<BranchArea> BranchAreas => Set<BranchArea>();
    public DbSet<InvoiceCategory> InvoiceCategories => Set<InvoiceCategory>();
    public DbSet<PurchaseInvoice> PurchaseInvoices => Set<PurchaseInvoice>();
    public DbSet<ChatMessage> ChatMessages => Set<ChatMessage>();
    public DbSet<NewsfeedPost> NewsfeedPosts => Set<NewsfeedPost>();

    public BranchServiceDbContext(DbContextOptions<BranchServiceDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Branch>(b =>
        {
            b.ToTable("Branches");
            b.ConfigureByConvention();
            b.Property(x => x.Code).IsRequired().HasMaxLength(32);
            b.HasIndex(x => x.Code).IsUnique();
            b.Property(x => x.Name).IsRequired().HasMaxLength(200);
            b.Property(x => x.Address).IsRequired().HasMaxLength(500);
            b.Property(x => x.Phone).IsRequired().HasMaxLength(32);
            b.Property(x => x.Email).HasMaxLength(200);
            b.HasMany(x => x.Areas).WithOne().HasForeignKey(x => x.BranchId).OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<BranchArea>(b =>
        {
            b.ToTable("BranchAreas");
            b.ConfigureByConvention();
            b.Property(x => x.Name).IsRequired().HasMaxLength(150);
            b.Property(x => x.Description).HasMaxLength(500);
        });

        builder.Entity<InvoiceCategory>(b =>
        {
            b.ToTable("InvoiceCategories");
            b.ConfigureByConvention();
            b.Property(x => x.Name).IsRequired().HasMaxLength(200);
        });

        builder.Entity<NewsfeedPost>(b =>
        {
            b.ToTable("NewsfeedPosts");
            b.ConfigureByConvention();
            b.Property(x => x.BranchName).IsRequired().HasMaxLength(200);
            b.Property(x => x.AuthorUserId).IsRequired().HasMaxLength(100);
            b.Property(x => x.AuthorName).IsRequired().HasMaxLength(150);
            b.Property(x => x.Category).IsRequired().HasMaxLength(50);
            b.Property(x => x.Title).IsRequired().HasMaxLength(300);
            b.Property(x => x.Content).IsRequired();
            b.Property(x => x.MediaType).HasMaxLength(20);
            b.Property(x => x.MediaUrl).HasMaxLength(500);
        });

        builder.Entity<ChatMessage>(b =>
        {
            b.ToTable("ChatMessages");
            b.ConfigureByConvention();
            b.Property(x => x.RoomKey).IsRequired().HasMaxLength(100);
            b.Property(x => x.RoomType).IsRequired().HasMaxLength(30);
            b.Property(x => x.SenderUserId).IsRequired().HasMaxLength(100);
            b.Property(x => x.SenderName).IsRequired().HasMaxLength(150);
            b.Property(x => x.SenderRole).IsRequired().HasMaxLength(50);
            b.Property(x => x.Content).IsRequired().HasMaxLength(2000);
        });

        builder.Entity<PurchaseInvoice>(b =>
        {
            b.ToTable("PurchaseInvoices");
            b.ConfigureByConvention();
            b.Property(x => x.Category).IsRequired().HasMaxLength(50);
            b.Property(x => x.SupplierName).IsRequired().HasMaxLength(200);
            b.Property(x => x.ItemName).IsRequired().HasMaxLength(250);
            b.Property(x => x.Unit).IsRequired().HasMaxLength(50);
            b.Property(x => x.Source).IsRequired().HasMaxLength(30);
            b.Property(x => x.Note).HasMaxLength(500);
            b.Property(x => x.Quantity).HasPrecision(18, 2);
            b.Property(x => x.UnitPrice).HasPrecision(18, 2);
            b.Property(x => x.TotalAmount).HasPrecision(18, 2);
        });
    }
}
