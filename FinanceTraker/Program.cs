using System;
using FinanceTraker;
using FinanceTraker.Models;
using Microsoft.EntityFrameworkCore;

using (FinanceTrakerContext db = new())
{
    var incomeCategory = new Category
    {
        Id = Guid.NewGuid(),
        Name = "Оклад",
        Type = CategoryType.Income
    };

    var expenseCategory = new Category
    {
        Id = Guid.NewGuid(),
        Name = "Еда",
        Type = CategoryType.Expense
    };

    //db.Categories.Add(incomeCategory);
    //db.Categories.Add(expenseCategory);
    //db.SaveChanges();

    Wallet wallet1 = new Wallet()
    {
        Id = Guid.NewGuid(),
        Name = "Nick",
    };

    //db.Wallets.Add(wallet1);
    //db.SaveChanges();

    var transaction1 = new Transaction
    {
        Id = Guid.NewGuid(),
        Amount = 214520.00m,
        Date = DateTime.UtcNow,
        Description = "Зарплата за месяц",
        TransactionType = TransactionType.Income,
        WalletId = Guid.Parse("da5ef3bd-9859-41b8-9f5c-9c62055e790d"),
        CategoryId = incomeCategory.Id
    };

    var transaction2 = new Transaction
    {
        Id = Guid.NewGuid(),
        Amount = -5500.50m,
        Date = DateTime.UtcNow,
        Description = "Покупка продуктов",
        TransactionType = TransactionType.Expense,
        WalletId = Guid.Parse("da5ef3bd-9859-41b8-9f5c-9c62055e790d"),
        CategoryId = expenseCategory.Id
    };

    //db.Transactions.Add(transaction1);
    //db.Transactions.Add(transaction2);
    //db.SaveChanges();


    Console.WriteLine("Кошельки:");
    foreach (var item in db.Wallets)
    {
        Console.WriteLine($"Name: {item.Name}\t");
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
    Console.WriteLine(db.GetWalletBalance(Guid.Parse("da5ef3bd-9859-41b8-9f5c-9c62055e790d")));

}