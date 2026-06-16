using apbd_projekt_s33211.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace apbd_projekt_s33211.Configurations;

public class DiscountConfiguration : IEntityTypeConfiguration<Discount>
{
    public void Configure(EntityTypeBuilder<Discount> builder)
    {
        builder.ToTable("Discounts");

        builder.HasKey(d => d.Id);

        builder.Property(d => d.Name)
            .IsRequired()
            .HasMaxLength(100);



        builder.Property(d => d.Percentage)
            .IsRequired()
            .HasColumnType("decimal(5,2)");

        builder.HasData(
            new Discount
            {
                Id = 1,
                Name = "Black Friday Discount",
                Percentage = 10.00m,
                StartDate = new DateTime(2025, 1, 1),
                EndDate = new DateTime(2025, 3, 3)
            }
        );
    }
}