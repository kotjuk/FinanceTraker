using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace FinanceTraker
{
    public class FinanceTrakerContext : DbContext
    {
        public DbSet<Wallet> Wallets { get; set; }

        public FinanceTrakerContext()
        {
            try
            {
                Database.EnsureCreated();
                Console.WriteLine("База данных PostgreSQL создана/подключена успешно");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка подключения к PostgreSQL: {ex.Message}");
            }
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json")
                .Build();

            var connectionString = configuration.GetConnectionString("DefaultConnection");
            optionsBuilder.UseNpgsql(connectionString);
        }
    }
}
