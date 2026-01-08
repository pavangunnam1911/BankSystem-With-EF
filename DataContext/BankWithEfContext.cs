using BankSystemWithEF.Models;
using Microsoft.EntityFrameworkCore;


namespace BankSystemWithEF.Data
{
    public class BankWithEFContext : DbContext
    {
        public DbSet<Bank> Banks { get; set; } = null!;
        public DbSet<Account> Accounts { get; set; } = null!;
        public DbSet<Transaction> Transactions { get; set; } = null!;
        public DbSet<Staff> Staffs { get; set; } = null!;
        public DbSet<Currency> Currencies { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                "Server=(localdb)\\MSSQLLocalDB;Database=BankWithEFDB;Trusted_Connection=True;MultipleActiveResultSets=true"
            );

        }

    }
}
