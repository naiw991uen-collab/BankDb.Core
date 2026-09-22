using Bank.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace Bank.Core.Contexts;
public class BankDbContexts : DbContext
{
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer("Server=NASR\\SQLEXPRESS;Database=Bank;Trusted_Connection=True;TrustServerCertificate=True");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(BankDbContexts).Assembly);

    }

    public DbSet<Branch> Branches { get; set; }
    public DbSet<Manager> Managers { get; set; }
    public DbSet<Account> Accounts { get; set; }
    public DbSet<Customer> Customers { get; set; }
    public DbSet<AccountCustomer> AccountCustomers { get; set; }
    public DbSet<Transaction> Transactions { get; set; }
}
