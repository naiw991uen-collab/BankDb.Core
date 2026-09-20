using Bank.Core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bank.Core.Configurations
{
    public class TransactionConfiguration : IEntityTypeConfiguration<Transaction>
    {
        public void Configure(EntityTypeBuilder<Transaction> builder)
        {
            builder.ToTable("Transactions", t =>
                t.HasCheckConstraint("CK_Transactions_Amount", "[Amount] > 0"));

            // Primary Key
            builder.HasKey(t => t.TransactionNumber);

            // Constraints
            builder.Property(t => t.TransactionNumber)
                   .HasMaxLength(20)
                   .ValueGeneratedNever();

            builder.Property(t => t.TransactionDate)
                   .IsRequired()
                   .HasDefaultValueSql("GETDATE()");

            builder.Property(t => t.Amount)
                   .IsRequired()
                   .HasColumnType("decimal(10,2)");

            builder.Property(t => t.TransactionType)
                   .IsRequired()
                   .HasConversion<string>()
                   .HasMaxLength(50);

            builder.Property(t => t.Note)
                   .HasMaxLength(300);

            builder.Property(t => t.AccountNumber)
                   .IsRequired()
                   .HasMaxLength(20);

            // Relationship: Account 1 : M Transaction (Related)
            builder.HasOne(t => t.Account)
                   .WithMany(a => a.Transactions)
                   .HasForeignKey(t => t.AccountNumber)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}