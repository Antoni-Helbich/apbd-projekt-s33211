using apbd_projekt_s33211.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace apbd_projekt_s33211.Configurations;

public class CompanyCustomerConfiguration : IEntityTypeConfiguration<CompanyCustomer>
{
    public void Configure(EntityTypeBuilder<CompanyCustomer> builder)
    {
        builder.ToTable("CompanyCustomers");

        builder.Property(c => c.CompanyName).IsRequired().HasMaxLength(100);
        builder.Property(c => c.KRS).IsRequired().HasMaxLength(10);
        builder.HasIndex(c => c.KRS).IsUnique();

        builder.HasData(new CompanyCustomer
        {
            Id = 2,
            Email = "contact@abccorp.pl",
            Phone = "+48221234567",
            Address = "ul. Marszałkowska 100, 00-100 Warszawa",
            CompanyName = "ABC Corp Sp. z o.o.",
            KRS = "0000123456"
        });
    }
}