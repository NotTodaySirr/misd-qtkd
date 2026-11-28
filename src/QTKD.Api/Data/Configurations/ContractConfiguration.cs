using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QTKD.Api.Entities;

namespace QTKD.Api.Data.Configurations;

public class ContractConfiguration : IEntityTypeConfiguration<Contract>
{
    private static readonly DateTime SeedCreatedAt = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    public void Configure(EntityTypeBuilder<Contract> builder)
    {
        builder.ToTable("Contracts", t =>
        {
            t.HasCheckConstraint(
                "CK_Contracts_Dates",
                "(\"StartDate\" IS NULL AND \"EndDate\" IS NULL) OR (\"StartDate\" IS NOT NULL AND \"EndDate\" IS NOT NULL AND \"StartDate\" <= \"EndDate\")");
            t.HasCheckConstraint(
                "CK_Contracts_Value",
                "\"Value\" IS NULL OR \"Value\" >= 0");
        });

        builder.HasKey(c => c.Id);

        builder.Property(c => c.ContractNo)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(c => c.ContractNo)
            .IsUnique();

        builder.Property(c => c.CustomerId)
            .IsRequired();

        builder.HasOne(c => c.Customer)
            .WithMany(cu => cu.Contracts)
            .HasForeignKey(c => c.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(c => c.Value)
            .HasPrecision(18, 2);

        builder.Property(c => c.PaymentTerms)
            .HasMaxLength(1000);

        builder.Property(c => c.ServiceTerms)
            .HasMaxLength(2000);

        builder.Property(c => c.AttachmentRef)
            .HasMaxLength(500);

        builder.Property(c => c.Status)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(30)
            .HasDefaultValue(ContractStatus.Draft)
            .ValueGeneratedNever();

        builder.Property(c => c.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.HasData(
            new Contract
            {
                Id = Guid.Parse("33333333-3333-3333-3333-333333333333"),
                ContractNo = "HD-2026-018",
                CustomerId = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                StartDate = new DateOnly(2026, 4, 1),
                EndDate = new DateOnly(2026, 12, 31),
                Value = 500_000_000m,
                PaymentTerms = "Thanh toán trong vòng 30 ngày sau khi xuất hóa đơn",
                ServiceTerms = "Dịch vụ bốc xếp container và lưu kho bãi cảng",
                AttachmentRef = "docs/hd-2026-018-draft.pdf",
                Status = ContractStatus.Draft,
                CreatedAt = SeedCreatedAt,
                UpdatedAt = null
            }
        );
    }
}
