using Bank.Core.Enums;

namespace Bank.Core.Models;
public class AccountCustomer
{
    public string AccountNumber { get; set; } = null!;
    public int CustomerId { get; set; }
    public DateOnly OwnershipStartDate { get; set; }
    public OwnerShipType OwnershipType { get; set; }
    public AccountStatus AccountStatus { get; set; }
    public Account Account { get; set; } = null!;
    public Customer Customer { get; set; } = null!;

}
