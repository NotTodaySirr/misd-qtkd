using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QTKD.Api.Entities;

namespace QTKD.Api.Data.Configurations;

public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    private static readonly DateTime SeedCreatedAt = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.ToTable("Customers");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.CustomerCode)
            .IsRequired()
            .HasMaxLength(30);

        builder.HasIndex(c => c.CustomerCode)
            .IsUnique();

        builder.Property(c => c.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(c => c.Address)
            .IsRequired()
            .HasMaxLength(300);

        builder.Property(c => c.TaxCode)
            .HasMaxLength(30);

        builder.HasIndex(c => c.TaxCode)
            .IsUnique()
            .HasFilter("\"TaxCode\" IS NOT NULL");

        builder.Property(c => c.Representative)
            .HasMaxLength(150);

        builder.Property(c => c.ContactInfo)
            .HasMaxLength(250);

        builder.Property(c => c.Status)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(30)
            .HasDefaultValue(CustomerStatus.Active)
            .ValueGeneratedNever();

        builder.Property(c => c.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.HasData(
            new Customer
            {
                Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                CustomerCode = "KH-2026-001",
                Name = "Công ty Minh Phát",
                Address = "123 Nguyễn Văn Linh, Quận 7, TP.HCM",
                TaxCode = "0312345678",
                Representative = "Nguyễn Văn An",
                ContactInfo = "contact@minhphat.vn",
                Status = CustomerStatus.Active,
                CreatedAt = SeedCreatedAt
            },
            new Customer
            {
                Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                CustomerCode = "KH-2026-002",
                Name = "Công ty TNHH Vận Tải Biển Đông",
                Address = "45 Lê Lợi, Quận 1, TP.HCM",
                TaxCode = "0398765432",
                Representative = "Trần Thị Bình",
                ContactInfo = "ops@biendonglogistics.vn",
                Status = CustomerStatus.Active,
                CreatedAt = SeedCreatedAt
            }
        );
    }
}
