using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QTKD.Api.Entities;

namespace QTKD.Api.Data.Configurations;

public class PriceListConfiguration : IEntityTypeConfiguration<PriceList>
{
    private static readonly DateTime SeedCreatedAt = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    public void Configure(EntityTypeBuilder<PriceList> builder)
    {
        builder.ToTable("PriceLists", t =>
        {
            t.HasCheckConstraint(
                "CK_PriceLists_Dates",
                "\"ExpiryDate\" IS NULL OR \"EffectiveDate\" <= \"ExpiryDate\"");
        });

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(p => p.EffectiveDate)
            .IsRequired();

        builder.Property(p => p.Status)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(30)
            .HasDefaultValue(PriceListStatus.Draft)
            .ValueGeneratedNever();

        builder.Property(p => p.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.HasData(
            new PriceList
            {
                Id = Guid.Parse("44444444-4444-4444-4444-444444444444"),
                Name = "Bảng giá dịch vụ logistics Q2/2026",
                EffectiveDate = new DateOnly(2026, 4, 1),
                ExpiryDate = new DateOnly(2026, 12, 31),
                Status = PriceListStatus.Effective,
                CreatedAt = SeedCreatedAt
            }
        );
    }
}
