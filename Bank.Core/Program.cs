using Bank.Core.Contexts;
using Bank.Core.UI;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using System.Text;

namespace Bank.Core;
public class Program
{
    static async Task Main(string[] args)
    {
        await using var context = new BankDbContexts();

        if(!await context.Database.CanConnectAsync())
        {
            ConsoleHelper.Error("Cannot connect to the database. Make sure you ran  Update-Database.");
            return;
        }

        var menu = new BankMenu(new Sevices.BankServices(context));
        await menu.Run();

        await context.Database.CloseConnectionAsync();
    }
}
