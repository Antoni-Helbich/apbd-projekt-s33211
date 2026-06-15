using apbd_projekt_s33211.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace apbd_projekt_s33211.Configurations;

public class IndividualCustomerConfiguration : IEntityTypeConfiguration<IndividualCustomer>
{
    public void Configure(EntityTypeBuilder<IndividualCustomer> builder)
    {
        builder.ToTable("IndividualCustomers");

        builder.Property(i => i.FirstName).IsRequired().HasMaxLength(50);
        builder.Property(i => i.LastName).IsRequired().HasMaxLength(50);
        builder.Property(i => i.PESEL).IsRequired().HasMaxLength(11);
        builder.HasIndex(i => i.PESEL).IsUnique().HasFilter("IsDeleted = 0");
        builder.Property(i => i.IsDeleted).IsRequired();
    }
}