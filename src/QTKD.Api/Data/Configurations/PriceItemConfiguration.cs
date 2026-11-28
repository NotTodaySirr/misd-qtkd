using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QTKD.Api.Entities;

namespace QTKD.Api.Data.Configurations;

public class PriceItemConfiguration : IEntityTypeConfiguration<PriceItem>
{
    public void Configure(EntityTypeBuilder<PriceItem> builder)
    {
        builder.ToTable("PriceItems", t =>
        {
            t.HasCheckConstraint("CK_PriceItems_UnitPrice", "\"UnitPrice\" > 0");
        });

        builder.HasKey(i => i.Id);

        builder.Property(i => i.PriceListId)
            .IsRequired();

        builder.HasOne(i => i.PriceList)
            .WithMany(p => p.Items)
            .HasForeignKey(i => i.PriceListId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Property(i => i.ServiceCode)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(i => new { i.PriceListId, i.ServiceCode })
            .IsUnique();

        builder.Property(i => i.ServiceName)
            .HasMaxLength(200);

        builder.Property(i => i.Unit)
            .HasMaxLength(50);

        builder.Property(i => i.UnitPrice)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.HasData(
            new PriceItem
            {
                Id = Guid.Parse("55555555-5555-5555-5555-555555555551"),
                PriceListId = Guid.Parse("44444444-4444-4444-4444-444444444444"),
                ServiceCode = "SVC-LOAD-20",
                ServiceName = "Bốc xếp container 20ft",
                Unit = "Container",
                UnitPrice = 1_500_000m
            },
            new PriceItem
            {
                Id = Guid.Parse("55555555-5555-5555-5555-555555555552"),
                PriceListId = Guid.Parse("44444444-4444-4444-4444-444444444444"),
                ServiceCode = "SVC-STORE-DAY",
                ServiceName = "Lưu kho bãi cảng",
                Unit = "Ngày/Container",
                UnitPrice = 250_000m
            }
        );
    }
}
