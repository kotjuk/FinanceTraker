using System;
using FinanceTraker;
using FinanceTraker.Models;
using Microsoft.EntityFrameworkCore;

using (FinanceTrakerContext db = new())
{

    // Создаем категории
    var incomeCategory = new Category
    {
        Id = Guid.NewGuid(),
        Name = "Зарплата",
        Type = CategoryType.Income
    };

    var expenseCategory = new Category
    {
        Id = Guid.NewGuid(),
        Name = "Еда",
        Type = CategoryType.Expense
    };

    db.Categories.Add(incomeCategory);
    db.Categories.Add(expenseCategory);
    db.SaveChanges();

    // Создаем кошелек
    Wallet wallet1 = new Wallet()
    {
        Id = Guid.NewGuid(),
        Name = "Nick",
        Balance = 12412.12m
    };

    db.Wallets.Add(wallet1);
    db.SaveChanges();

    // Добавляем транзакции
    var transaction1 = new Transaction
    {
        Id = Guid.NewGuid(),
        Amount = 50000.00m,
        Date = DateTime.UtcNow,
        Description = "Зарплата за месяц",
        WalletId = wallet1.Id,
        CategoryId = incomeCategory.Id
    };

    var transaction2 = new Transaction
    {
        Id = Guid.NewGuid(),
        Amount = -1500.50m,
        Date = DateTime.UtcNow,
        Description = "Продукты в супермаркете",
        WalletId = wallet1.Id,
        CategoryId = expenseCategory.Id
    };

    db.Transactions.Add(transaction1);
    db.Transactions.Add(transaction2);
    db.SaveChanges();

    // Выводим информацию
    Console.WriteLine("Кошельки:");
    foreach (var item in db.Wallets)
    {
        Console.WriteLine($"Name: {item.Name}\tBalance: {item.Balance}");
    }

    Console.WriteLine("\nКатегории:");
    foreach (var category in db.Categories)
    {
        Console.WriteLine($"Name: {category.Name}\tType: {category.Type}");
    }

    Console.WriteLine("\nТранзакции:");
    foreach (var transaction in db.Transactions.Include(t => t.Category).Include(t => t.Wallet))
    {
        Console.WriteLine($"Amount: {transaction.Amount}\tDate: {transaction.Date.ToShortDateString()}");
        Console.WriteLine($"Description: {transaction.Description}");
        Console.WriteLine($"Wallet: {transaction.Wallet?.Name}\tCategory: {transaction.Category?.Name}");
        Console.WriteLine("---");
    }

}