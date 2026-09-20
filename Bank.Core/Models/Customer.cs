using Bank.Core.Enums;

namespace Bank.Core.Models;
public class Customer
{
    public int Id { get; set; }
    public string FullName { get; set; } = null!;
    public string NationalId { get; set; } = null!;
    public string Address { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string PhoneNumber { get; set; } = null!;
    public DateTime DateOfBirth { get; set; }
    public CustomerType CustomerType { get; set; }
    public ICollection<AccountCustomer> AccountCustomers { get; set; } = new List<AccountCustomer>();
}
