using apbd_projekt_s33211.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace apbd_projekt_s33211.Configurations;

public class SoftwareConfiguration : IEntityTypeConfiguration<Software>
{
    public void Configure(EntityTypeBuilder<Software> builder)
    {
        builder.ToTable("Softwares");

        builder.HasKey(s => s.Id);

        builder.Property(s => s.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(s => s.Description)
            .HasMaxLength(500);

        builder.Property(s => s.CurrentVersion)
            .HasMaxLength(20);

        builder.Property(s => s.Category)
            .HasConversion<string>();

        builder.Property(s => s.BasePrice)
            .IsRequired()
            .HasColumnType("decimal(18,2)");

        builder.HasMany(s => s.Contracts)
            .WithOne(c => c.Software)
            .HasForeignKey(c => c.SoftwareId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasData(
            new Software
            {
                Id = 1,
                Name = "FinancePro",
                Description = "Kompleksowy system zarządzania finansami",
                CurrentVersion = "2.3.1",
                Category = Enums.SoftwareCategory.Finance,
                BasePrice = 5000.00m
            },
            new Software
            {
                Id = 2,
                Name = "EduLearn",
                Description = "Platforma e-learningowa dla szkół i uczelni",
                CurrentVersion = "4.0.0",
                Category = Enums.SoftwareCategory.Education,
                BasePrice = 3500.00m
            },
            new Software
            { 
                Id = 3,
                Name = "Data Analytics Studio", 
                Description = "Narzędzie BI do analizy danych.", 
                CurrentVersion = "3.2.0", 
                Category = Enums.SoftwareCategory.Other,
                BasePrice = 12000m
            }
        );
    }
}
