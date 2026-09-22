using System.Globalization;

namespace Bank.Core.UI;
public static class ConsoleHelper
{
    private const int LabelWidth = 15;

    public static void Success(string message) => WriteLine(message, ConsoleColor.Green);
    public static void Info(string message) => WriteLine(message, ConsoleColor.Cyan);
    public static void Error(string message) => WriteLine(message, ConsoleColor.Red);

    public static void PressAnyKey()
    {
        Console.WriteLine();
        Console.Write("Press any key to return to the menu...");
        Console.ReadKey(intercept: true);
    }

    public static string ReadString(string Label, Func<string, bool> IsValid, string ErrorMessage)
    {
        while (true)
        {
            Console.Write($"{Label.PadRight(LabelWidth)}: ");
            var input = (Console.ReadLine() ?? string.Empty).Trim();

            if(IsValid(input) )
                return input;

            Error(ErrorMessage);
        }
    }

    public static int ReadPositiveInt(string Label)
    {
        while(true)
        {
            Console.Write($"{Label.PadRight(LabelWidth)}: ");

            if(int.TryParse(Console.ReadLine(), out var value) && value > 0) 
                return value;

            Error("Please enter a valid number (digits only, greater than 0).");
        }
    }

    public static DateTime ReadDate(string Label, Func<DateTime, bool> IsValid, string ErrorMessage)
    {
        while(true)
        {
            Console.Write($"{Label.PadRight(LabelWidth)}: (yyyy-MM-dd) ");

            if (!DateTime.TryParseExact(Console.ReadLine(), "yyyy-MM-dd",
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
            {
                Error("Invalid data format, Please use yyyy-MM-dd (e.g. 2000-01-25).");
                continue;
            }

            if (IsValid(date))
                return date;

            Error(ErrorMessage);
        }
    }

    public static int ReadChoice(int min, int max, string prompt = " Choice: ")
    {
        while (true)
        {
            Console.Write(prompt);

            if(int.TryParse(Console.ReadLine(), out var choice) && choice >= min && choice <= max)
                return choice;

            Error($"Invalid choice. Please enter a number between {min} and {max}.");
        }
    }

    private static void WriteLine(string message, ConsoleColor color)
    {
        Console.ForegroundColor = color;
        Console.WriteLine(message);
        Console.ResetColor();
    }
}
