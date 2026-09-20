using Bank.Core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bank.Core.Configurations
{
    public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
    {
        public void Configure(EntityTypeBuilder<Customer> builder)
        {
            builder.ToTable("Customers");

            // Primary Key
            builder.HasKey(c => c.Id);

            // Constraints
            builder.Property(c=>c.FullName)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(c=>c.Email)
                   .IsRequired()
                   .HasMaxLength(150);

            builder.Property(c=>c.Address)
                   .IsRequired()
                   .HasMaxLength(200);

            builder.Property(c=>c.DateOfBirth)
                   .HasDefaultValueSql("GETDATE()");

            builder.Property(c=>c.PhoneNumber)
                   .IsRequired()
                   .HasMaxLength(20);

            builder.Property(c => c.CustomerType)
                   .IsRequired()
                   .HasConversion<string>()
                   .HasMaxLength(20);

            builder.Property(c=>c.NationalId)
                   .IsRequired()
                   .HasMaxLength(20);

             builder.HasIndex(c => c.NationalId).IsUnique();
             builder.HasIndex(c => c.Email).IsUnique();
        }
    }
}
