using apbd_projekt_s33211.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace apbd_projekt_s33211.Configurations;

public class ContractConfiguration : IEntityTypeConfiguration<Contract>
    {
        public void Configure(EntityTypeBuilder<Contract> builder)
        {
            builder.ToTable("Contracts");

            builder.HasKey(c => c.Id);

            builder.Property(c => c.Version)
                   .IsRequired()
                   .HasMaxLength(20);

            builder.Property(c => c.TotalPrice)
                   .IsRequired()
                   .HasColumnType("decimal(18,2)");

            builder.Property(c => c.Status)
                   .IsRequired()
                   .HasConversion<string>();

            builder.Property(c => c.MaxDiscountPercent)
                   .HasColumnType("decimal(5,2)");

            builder.Property(c => c.IsLoyaltyApplied)
                   .IsRequired();

            builder.HasOne(c => c.Customer)
                   .WithMany(cu => cu.Contracts)
                   .HasForeignKey(c => c.CustomerId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(c => c.Software)
                   .WithMany(s => s.Contracts)
                   .HasForeignKey(c => c.SoftwareId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(c => c.Payments)
                   .WithOne(p => p.Contract)
                   .HasForeignKey(p => p.ContractId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasData(
                   new Contract
                   {
                          Id = 1,
                          CustomerId = 2,
                          SoftwareId = 1,
                          Version = "2.1.4",
                          PaymentStartDate = new DateTime(2026, 5, 10),
                          PaymentEndDate = new DateTime(2026, 5, 25),
                          SupportYears = 2,
                          TotalPrice = 17000m,
                          Status = Enums.ContractStatus.Payed,
                          MaxDiscountPercent = 0,
                          IsLoyaltyApplied = false,
                          CreatedAt = new DateTime(2026, 5, 10),
                          UpdatesAvailableUntil = new DateTime(2029, 5, 10)
                   },
                   new Contract
                   {
                          Id = 2,
                          CustomerId = 1,
                          SoftwareId = 2,
                          Version = "1.0.5",
                          PaymentStartDate = new DateTime(2026, 6, 15),
                          PaymentEndDate = new DateTime(2026, 6, 29),
                          SupportYears = 0,
                          TotalPrice = 7200m,
                          Status = Enums.ContractStatus.Pending,
                          MaxDiscountPercent = 10,
                          IsLoyaltyApplied = false,
                          CreatedAt = new DateTime(2026, 6, 15),
                          UpdatesAvailableUntil = new DateTime(2027, 6, 15)
                   }
            );
        }
    }