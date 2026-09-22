using Bank.Core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bank.Core.Configurations;

public class AccountCustomerConfiguration : IEntityTypeConfiguration<AccountCustomer>
{
    public void Configure(EntityTypeBuilder<AccountCustomer> builder)
    {
        builder.ToTable("AccountCustomers");

        // Composite Primary Key
        builder.HasKey(ac => new { ac.AccountNumber, ac.CustomerId });

        // Constraints
        builder.Property(ac => ac.AccountNumber)
               .HasMaxLength(20);

        builder.Property(ac => ac.OwnershipType)
               .IsRequired()
               .HasConversion<string>()
               .HasMaxLength(20);

        builder.Property(ac => ac.OwnershipStartDate)
               .IsRequired()
               .HasColumnType("date");

        builder.Property(ac => ac.AccountStatus)
               .IsRequired()
               .HasConversion<string>()
               .HasMaxLength(20);

        // Relationship: Account 1 : M AccountCustomer
        builder.HasOne(ac => ac.Account)
               .WithMany(a => a.AccountCustomers)
               .HasForeignKey(ac => ac.AccountNumber)
               .IsRequired()
               .OnDelete(DeleteBehavior.Restrict);

        // Relationship: Customer 1 : M AccountCustomer
        builder.HasOne(ac => ac.Customer)
               .WithMany(c => c.AccountCustomers)
               .HasForeignKey(ac => ac.CustomerId)
               .IsRequired()
               .OnDelete(DeleteBehavior.Restrict);
    }
}