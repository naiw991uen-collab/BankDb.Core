using Bank.Core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bank.Core.Configurations;

public class AccountConfiguration : IEntityTypeConfiguration<Account>
{
    public void Configure(EntityTypeBuilder<Account> builder)
    {
        builder.ToTable("Accounts", t =>
            t.HasCheckConstraint("CK_Accounts_CurrentBalance", "[CurrentBalance] >= 0"));

        // Primary Key
        builder.HasKey(a => a.AccountNumber);

        // Constraints
        builder.Property(a => a.AccountNumber)
               .HasMaxLength(20)
               .ValueGeneratedNever();

        builder.Property(a => a.CurrentBalance)
               .IsRequired()
               .HasColumnType("decimal(18,2)")
               .HasDefaultValue(0m);

        builder.Property(a => a.AccountType)
               .IsRequired()
               .HasConversion<string>()
               .HasMaxLength(20);

        builder.Property(a => a.OpeningDate)
               .IsRequired();

        builder.Property(a => a.BranchCode)
               .IsRequired()
               .HasMaxLength(20);

        // Relationship: Branch 1 : M Account (Belong)
        builder.HasOne(a => a.Branch)
               .WithMany(b => b.Accounts)
               .HasForeignKey(a => a.BranchCode)
               .IsRequired()
               .OnDelete(DeleteBehavior.Restrict);
    }
}