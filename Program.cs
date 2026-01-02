using BankSystemWithEF.Controllers;
using BankSystemWithEF.Data;

internal class Program
{
    private static void Main(string[] args)
    {
        try
        {
            using var context = new BankWithEFContext();

            context.Database.EnsureCreated();

            var bankSystem = new BankSystemController(context);
            bankSystem.Start();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Unexpected error: {ex.Message}");
        }
    }
}
