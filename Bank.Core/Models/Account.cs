using Bank.Core.Enums;

namespace Bank.Core.Models;
public class Account
{
    public string AccountNumber { get; set; } = null!;
    public decimal CurrentBalance { get; set; }
    public AccountType AccountType { get; set; }
    public DateTime OpeningDate { get; set; }
    public string BranchCode { get; set; } = string.Empty;
    public Branch Branch { get; set; } = null!;
    public ICollection<AccountCustomer> AccountCustomers { get; set; } = new List<AccountCustomer>();
    public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
}
