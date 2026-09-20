using Bank.Core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bank.Core.Configurations;

public class BranchConfiguration : IEntityTypeConfiguration<Branch>
{
    public void Configure(EntityTypeBuilder<Branch> builder)
    {
        builder.ToTable("Branches");

        // Primary Key
        builder.HasKey(b => b.Code);

        // Constraints
        builder.Property(b=>b.Code)
               .HasMaxLength(20)
               .ValueGeneratedNever();

        builder.Property(b => b.Name)
               .IsRequired()
               .HasMaxLength(100);

        builder.Property(b=>b.Address)
                .IsRequired()
                .HasMaxLength(200);

        builder.Property(b=>b.PhoneNumber)
               .IsRequired()
               .HasMaxLength(20);

        builder.HasData(
               new Branch { Code = "BR001", Name = "Cairo Main Branch", Address = "12 Tahrir Square, Cairo", PhoneNumber = "0225780001" },
               new Branch { Code = "BR002", Name = "Giza Branch", Address = "45 Al Haram St, Giza", PhoneNumber = "0233850002" },
               new Branch { Code = "BR003", Name = "Alexandria Branch", Address = "8 Corniche Rd, Alexandria", PhoneNumber = "0334870003" }
               );
    }
}

