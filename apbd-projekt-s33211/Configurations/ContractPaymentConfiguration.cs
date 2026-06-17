using apbd_projekt_s33211.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace apbd_projekt_s33211.Configurations;

public class ContractPaymentConfiguration : IEntityTypeConfiguration<ContractPayment>
{
    public void Configure(EntityTypeBuilder<ContractPayment> builder)
    {
        builder.ToTable("ContractPayments");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Amount)
            .IsRequired()
            .HasColumnType("decimal(18,2)");

        builder.Property(p => p.IsRefunded)
            .IsRequired();

        builder.HasOne(p => p.Contract)
            .WithMany(c => c.Payments)
            .HasForeignKey(p => p.ContractId)
            .OnDelete(DeleteBehavior.Restrict);
        
        builder.HasData(
            new ContractPayment 
            { 
                Id = 1, 
                ContractId = 1, 
                Amount = 17000m, 
                DatePaid = new DateTime(2026, 5, 20), 
                IsRefunded = false 
            }
        );
    }
}