using Bank.Core.Sevices;
using Bank.Core.Enums;
using Bank.Core.Models;
using System.Text.RegularExpressions;
namespace Bank.Core.UI;
public class BankMenu
{
    private readonly BankServices _bankService;

    public BankMenu(BankServices service)
    {
        _bankService = service;
    }

    public async Task Run()
    {
       while (true)
       {
            Console.Clear();
            PrintMenu();

            var choice = ConsoleHelper.ReadChoice(0, 5, "  Enter Choice: ");
            if (choice == 0)
                break;

            Console.Clear();

            try
            {
                switch (choice)
                {
                    case 1: await AddCustomer(); break;
                    case 2: await OpenAccount(); break;
                    case 3: await UpdateAccountStatus(); break;
                    case 4: await RemoveAccountFromCustomer(); break;
                    case 5: await ListCustomers(); break;
                }
            }
            catch (Exception ex)
            {
                ConsoleHelper.Error($"Something went wrong: {ex.GetBaseException().Message}");
            }

            ConsoleHelper.PressAnyKey();
       }

       Console.WriteLine();
       Console.WriteLine("Goodbye!");
    }

    private static void PrintMenu()
    {
        Console.WriteLine("==========================================");
        Console.WriteLine("    National Bank - Management");
        Console.WriteLine("==========================================");
        Console.WriteLine("  1) Add a new Customer");
        Console.WriteLine("  2) Open a new Account for a Customer");
        Console.WriteLine("  3) Update Account Status (Active / Closed)");
        Console.WriteLine("  4) Remove an Account from a Customer");
        Console.WriteLine("  5) List all Customers (with accounts)");
        Console.WriteLine("  0) Exit");
        Console.WriteLine("------------------------------------------");
    }

    // 1- Add Customer
    private async Task AddCustomer()
    {
        Console.WriteLine("--- Add New Customer ---");

        var fullName = ConsoleHelper.ReadString("Full Name",
            f => f.Length is >= 3 and <= 100,
            "Full name must be between 3 and 100 characters");

        var nationalId = ConsoleHelper.ReadString("National ID",
            n => Regex.IsMatch(n, @"^\d{10,20}$"),
            "National ID must be contain 10 to 20 digits only.");

        var dateOfBirth = ConsoleHelper.ReadDate("Date of Birth",
            d => d.Date <= DateTime.Today && d.Year >= 1900,
            "Date of birth must be a past date (after 1900).");


        var email = ConsoleHelper.ReadString("Email",
            e => e.Length <= 150 && Regex.IsMatch(e, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"),
            "Please enter a valid email address (e.g. name@example.com).");

        var phone = ConsoleHelper.ReadString("Phone",
            p => Regex.IsMatch(p, @"^\+?\d{7,20}$"),
            "Phone must contain 7 to 20 digits (an optional leading + is allowed).");

        var address = ConsoleHelper.ReadString("Address",
            a => a.Length is >= 3 and <= 200,
            "Address must be between 3 and 200 characters.");

        Console.WriteLine("Customer Type:");
        Console.WriteLine("      1)Individual");
        Console.WriteLine("      2)Business");
        var customerTpe = (CustomerType)ConsoleHelper.ReadChoice(1, 2);

        Console.WriteLine();

        var Result = await _bankService.AddCustomerAsync(new Customer
        {
            FullName = fullName,
            NationalId = nationalId,
            DateOfBirth = dateOfBirth,
            Email = email,
            PhoneNumber = phone,
            Address = address,
            CustomerType = customerTpe
        });

        PrintResult(Result);
    }

    // 2- Open Account
    private async Task OpenAccount()
    {
        Console.WriteLine("--- Open New Account ---");

        var accountNumber = ReadAccountNumber();

        Console.WriteLine("Account Type:");
        Console.WriteLine("      1)Saving");
        Console.WriteLine("      2)Current");
        Console.WriteLine("      3)Business");
        var accountType = (AccountType)ConsoleHelper.ReadChoice(1, 3);

        var branchCode = ConsoleHelper.ReadString("Branch Code",
           b => Regex.IsMatch(b, @"^[A-Za-z0-9\-]{1,20}$"),
           "Branch code must be 1 to 20 letters, digits or dashes (no spaces).");

        var customerId = ConsoleHelper.ReadPositiveInt("Customer Id");

        Console.WriteLine("Ownership Role:");
        Console.WriteLine("      1)Priamry");
        Console.WriteLine("      2)CoHolder");
        var role = (OwnerShipType)ConsoleHelper.ReadChoice(1, 2);

        ConsoleHelper.Info($"Validation branch '{branchCode}' and customer #{customerId}...");

        var Result = await _bankService.OpenNewAccountAsync(accountNumber, accountType, branchCode, customerId, role);
        PrintResult(Result);
    }

    // 3- Update Account Status
    private async Task UpdateAccountStatus()
    {
        Console.WriteLine("--- Update Account Status ---");

        var accountNumber = ReadAccountNumber();
        var customerId = ConsoleHelper.ReadPositiveInt("Customer Id");

        Console.WriteLine("New Status:");
        Console.WriteLine("      1)Active");
        Console.WriteLine("      2)Closed");
        var newStatus = (AccountStatus)ConsoleHelper.ReadChoice(1, 2);

        var Result = await _bankService.UpdateAccountStatusAsync(accountNumber, customerId, newStatus);
        PrintResult(Result);
    }

    // 4- Remove Account from Cusotmer
    private async Task RemoveAccountFromCustomer()
    {
        Console.WriteLine("--- Remove Account From Customer ---");

        var accountNumber = ReadAccountNumber();
        var customerId = ConsoleHelper.ReadPositiveInt("Customer Id");

        Console.WriteLine();

        var Result = await _bankService.RemoveAccountFromCustomerAsync(accountNumber, customerId);
        PrintResult(Result);
    }

    // 5- List Customers
    private async Task ListCustomers()
    {
        Console.WriteLine("--- All Customers ---");
        Console.WriteLine();

        var customers = await _bankService.GetCustomerWithAccountAsync();

        if(customers.Count == 0)
        {
            Console.WriteLine("     (no customers yet)");
            return;
        }

        foreach (var customer in customers)
        {
            Console.WriteLine($"  #{customer.Id} {customer.FullName} ({customer.CustomerType})");

            if(customer.AccountCustomers.Count == 0)
            {
                Console.WriteLine("     (no accounts)");
                continue;
            }

            foreach(var Link in customer.AccountCustomers.OrderBy(ac=>ac.AccountNumber))
            {
                var account = Link.Account;

                Console.WriteLine(
                    $"     {account.AccountNumber,-10} {account.AccountType,-9} " +
                    $"Balance: {account.CurrentBalance,12:N2} " +
                    $"{Link.OwnershipType,-8} {Link.AccountStatus,-7} @ {account.Branch.Name}");
            }
        }
    }

    private static string ReadAccountNumber()
    {
        return ConsoleHelper.ReadString("AccountNumber",
            ac => Regex.IsMatch(ac, @"^[A-Za-z0-9\-]{1,20}$"),
            "Account number must be 1 to 20 letters, digits or dashes (no spaces).");
    }

    private static void PrintResult(OperationResult result)
    {
        if(result.Success) 
            ConsoleHelper.Success(result.Message);
        else 
            ConsoleHelper.Error(result.Message);

        if(result.Note is not null)
            ConsoleHelper.Info(result.Note);
    }

}
