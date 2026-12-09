using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configuration;

public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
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

        builder.Property(c => c.Phone)
            .HasColumnName("phone")
            .HasMaxLength(15);

        // Address is an owned type: Street/PostalCode/City become columns
        // in the customers table instead of a separate addresses table.
        builder.OwnsOne(c => c.Address);

        // TODO (Yan): the Customer 1 -> many Cars relation with DeleteBehavior.SetNull
        // goes in CarsConfiguration (write it there, not here).
    }
}
