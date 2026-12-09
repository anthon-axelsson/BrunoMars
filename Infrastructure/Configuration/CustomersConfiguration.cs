using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configuration;

public class CustomersConfiguration : IEntityTypeConfiguration<Customers>
{
    public void Configure(EntityTypeBuilder<Customers> builder)
    {
        builder.ToTable("customers");

        builder.Property(c => c.Id)
            .HasColumnName("id");

        builder.Property(c => c.FirstName)
            .HasColumnName("firstname")
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(c => c.LastName)
            .HasColumnName("lastname")
            .IsRequired()
            .HasMaxLength(40);

        builder.Property(c => c.Email)
            .HasColumnName("email")
            .IsRequired()
            .HasMaxLength(128);

        builder.HasIndex(c => c.Email).IsUnique();

        builder.Property(c => c.PhoneNumber)
            .HasColumnName("phone")
            .HasMaxLength(15);

        // Address is an owned type: Street/PostalCode/City become columns
        // in the customers table instead of a separate addresses table.
        builder.OwnsOne(c => c.Address);

        // TODO (Yan): the Customers 1 -> many Vehicles relation with DeleteBehavior.SetNull
        // goes in VehiclesConfiguration (write it there, not here).
    }
}
