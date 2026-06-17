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
                Name = "Black Friday - wszystkie produkty",
                Percentage = 10.00m,
                StartDate = new DateTime(2026, 1, 1),
                EndDate = new DateTime(2026, 6, 30),
                SoftwareId = null  
            },
            new Discount { Id = 2, Name = "Wiosenna Promocja", Percentage = 15m, StartDate = new DateTime(2026, 5, 1), EndDate = new DateTime(2026, 7, 30), SoftwareId = 3 },
            new Discount { Id = 3, Name = "30%", Percentage = 30m, StartDate = new DateTime(2025, 11, 1), EndDate = new DateTime(2025, 11, 30), SoftwareId = 1 },
            new Discount { Id = 4, Name = "Start z HR", Percentage = 10m, StartDate = new DateTime(2026, 6, 1), EndDate = new DateTime(2026, 8, 1), SoftwareId = 2 }
        );
    }
}