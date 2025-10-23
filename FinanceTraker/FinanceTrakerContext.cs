using FinanceTraker.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace FinanceTraker
{
    public class FinanceTrakerContext : DbContext
    {
        public DbSet<Wallet> Wallets { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Transaction> Transactions { get; set; }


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

        public decimal GetWalletBalance(Guid walletId)
        {
            var income = Transactions
                .Where(t => t.WalletId == walletId &&
                           t.Date <= DateTime.UtcNow &&
                           t.TransactionType == TransactionType.Income)
                .Sum(t => t.Amount);

            var expense = Transactions
                .Where(t => t.WalletId == walletId &&
                           t.Date <= DateTime.UtcNow &&
                           t.TransactionType == TransactionType.Expense)
                .Sum(t => t.Amount);

            Console.WriteLine($"Доходы: {income} руб., Расходы: {expense} руб.");

            return income + expense;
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

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Transaction>()
                .Property(t => t.Date)
                .HasConversion(
                    v => v.ToUniversalTime(),
                    v => DateTime.SpecifyKind(v, DateTimeKind.Utc)
                );

            modelBuilder.Entity<Transaction>()
                .HasOne(t => t.Wallet)
                .WithMany(w => w.Transactions)
                .HasForeignKey(t => t.WalletId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Transaction>()
                .HasOne(t => t.Category)
                .WithMany(c => c.Transactions)
                .HasForeignKey(t => t.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

        }
    }
}
