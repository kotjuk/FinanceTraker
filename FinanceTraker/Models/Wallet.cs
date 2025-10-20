using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinanceTraker.Models
{
    public class Wallet
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public virtual ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();

        public decimal Balance => Transactions?
            .Where(t => t.Date <= DateTime.Now)
            .Sum(t => t.TransactionType == TransactionType.Income ? t.Amount : -t.Amount) ?? 0;
    }
}
