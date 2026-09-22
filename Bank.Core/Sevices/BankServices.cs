using Bank.Core.Contexts;
using Bank.Core.Enums;
using Bank.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace Bank.Core.Sevices;

public class BankServices
{
    private readonly BankDbContexts _bankDbContexts;

    public BankServices(BankDbContexts bankDbContexts)
    {
        _bankDbContexts = bankDbContexts;
    }

    // 1- Add Customer
    public async Task<OperationResult> AddCustomerAsync(Customer customer)
    {
        var IsNationalIdTaken = await _bankDbContexts.Customers
            .AnyAsync(c => c.NationalId == customer.NationalId);

        if (IsNationalIdTaken)
            return new(false, $"A customer with National ID '{customer.NationalId}' already exists.");
        _bankDbContexts.Customers.Add(customer);
        await _bankDbContexts.SaveChangesAsync();

        return new(true, $"Customer created  successfully. CustomerId= {customer.Id}.");
    }

    // 2- Open Account
    public async Task<OperationResult> OpenNewAccountAsync(string accountNumber,
           AccountType accountType, string branchCode,
           int customerId, OwnerShipType role)
    {
        var branch = await _bankDbContexts.Branches
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.Code == branchCode);

        if (branch is null)
            return new(false, $"Branch '{branchCode}' does not exist");

        var CustomerExist = await _bankDbContexts.Customers.AnyAsync(c => c.Id == customerId);

        if (!CustomerExist)
            return new(false, $"Customer #{customerId} does not exist");

        var account = await _bankDbContexts.Accounts
            .FirstOrDefaultAsync(a => a.AccountNumber == accountNumber);

        string MessageSuccess;

        if (account is null)
        {
            account = new Account
            {
                AccountNumber = accountNumber,
                AccountType = accountType,
                BranchCode = branchCode,
                CurrentBalance = 0m,
                OpeningDate = DateTime.Today
            };

            _bankDbContexts.Add(account);

            MessageSuccess = $"Account '{accountNumber}' created and linked to customer {customerId} as {role} owner.";
        }

        else
        {
            if (role != OwnerShipType.CoHolder)
                return new(false, $"Account '{accountNumber}' already exist. To share it, choose CoHolder as the ownership role");

            var AlreadyLinked = await _bankDbContexts.AccountCustomers
                .AnyAsync(ac => ac.AccountNumber == account.AccountNumber && ac.CustomerId == customerId);

            if (AlreadyLinked)
                return new(false, $"Customer {customerId} is already linked to account '{accountNumber}'.");


            MessageSuccess = $"Customer {customerId} linked to existing account {accountNumber} as {role}";
        }

        _bankDbContexts.AccountCustomers.Add(new AccountCustomer
        {
            AccountNumber = account.AccountNumber,
            CustomerId = customerId,
            OwnershipType = role,
            OwnershipStartDate = DateOnly.FromDateTime(DateTime.Today),
            AccountStatus = AccountStatus.Active
        });


        await _bankDbContexts.SaveChangesAsync();
        return new(true, MessageSuccess);
    }

    // 3- Update Account Status
    public async Task<OperationResult> UpdateAccountStatusAsync(
        string accountNumber, int customerId, AccountStatus accountStatus)
    {
        var Link = await _bankDbContexts.AccountCustomers
            .FirstOrDefaultAsync(ac => ac.AccountNumber == accountNumber && ac.CustomerId == customerId);

        if (Link is null)
            return new(false, $"No link found betwwen account '{accountNumber}' and customer #{customerId}.");

        if (Link.AccountStatus == accountStatus)
            return new(false, $"The status is already {accountStatus}.");

        Link.AccountStatus = accountStatus;
        await _bankDbContexts.SaveChangesAsync();

        return new(true, $"Status updated to {accountStatus}");
    }

    // 4- Remove Account from Customer
    public async Task<OperationResult> RemoveAccountFromCustomerAsync(
        string accountNumber, int customerId)
    {
        var link = await _bankDbContexts.AccountCustomers
            .FirstOrDefaultAsync(ac => ac.AccountNumber == accountNumber && ac.CustomerId == customerId);

        if (link is null)
            return new(false, $"No link found between account '{accountNumber}' and customer #{customerId}.");

        _bankDbContexts.AccountCustomers.Remove(link);

        var hasOtherOwners = await _bankDbContexts.AccountCustomers
            .AnyAsync(ac => ac.AccountNumber == link.AccountNumber && ac.CustomerId != customerId);

        if (hasOtherOwners)
        {
            await _bankDbContexts.SaveChangesAsync();
            return new(true, "Ownership link deleted.");
        }

        // Last owner: the account is removed too, unless it has transaction history.
        var hasTransactions = await _bankDbContexts.Transactions
            .AnyAsync(t => t.AccountNumber == link.AccountNumber);

        if (hasTransactions)
        {
            await _bankDbContexts.SaveChangesAsync();
            return new(true, "Ownership link deleted.",
                $"That was the last owner, but account '{link.AccountNumber}' has transaction history, so it was kept.");
        }

        var account = await _bankDbContexts.Accounts
            .FirstAsync(a => a.AccountNumber == link.AccountNumber);

        _bankDbContexts.Accounts.Remove(account);
        await _bankDbContexts.SaveChangesAsync();

        return new(true, "Ownership link deleted.",
            $"That was the last owner — account '{account.AccountNumber}' was also removed.");
    }

    // 5- List all Customers (with accounts)
    public async Task<List<Customer>> GetCustomerWithAccountAsync()
    {
        return await _bankDbContexts.Customers
            .AsNoTracking()
            .Include(c=>c.AccountCustomers)
            .ThenInclude(ac=>ac.Account)
            .ThenInclude(b=>b.Branch)
            .OrderBy(c=>c.Id)
            .ToListAsync();
    }
}
