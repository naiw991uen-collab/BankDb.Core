using Bank.Core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bank.Core.Configurations;

public class ManagerConfiguration : IEntityTypeConfiguration<Manager>
{
    public void Configure(EntityTypeBuilder<Manager> builder)
    {
        builder.ToTable("Managers");

        // Primary Key
        builder.HasKey(m => m.Id);

        builder.Property(b => b.Id)
              .ValueGeneratedNever();

        builder.Property(b => b.FullName)
               .IsRequired()
               .HasMaxLength(100);

        builder.Property(b=>b.Email)
               .IsRequired()
               .HasMaxLength(150);

        builder.Property(b=>b.PhoneNumber)
               .IsRequired()
               .HasMaxLength(20);

        builder.Property(b=>b.HireDate)
               .HasDefaultValueSql("GETDATE()");

        builder.Property(m => m.BranchCode)      
               .IsRequired()
               .HasMaxLength(20);

        // Relationship: Branch 1 : 1 Manager (Manage)
        builder.HasOne(m => m.Branch)
               .WithOne(b => b.Manager)
               .HasForeignKey<Manager>(m => m.BranchCode)
               .IsRequired()
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasData(
               new Manager { Id = 1, FullName = "Ahmed Hassan", Email = "ahmed.hassan@nationalbank.com", PhoneNumber = "01001234567", HireDate = new DateTime(2018, 3, 1), BranchCode = "BR001" },
               new Manager { Id = 2, FullName = "Mona Ibrahim", Email = "mona.ibrahim@nationalbank.com", PhoneNumber = "01112345678", HireDate = new DateTime(2020, 7, 15), BranchCode = "BR002" },
               new Manager { Id = 3, FullName = "Khaled Mostafa", Email = "khaled.mostafa@nationalbank.com", PhoneNumber = "01223456789", HireDate = new DateTime(2019, 1, 10), BranchCode = "BR003" }
               );
    }
}
