using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinanceTraker.Models
{
    public enum TransactionType
    {
        Income,
        Expense
    }

    public class Transaction
    {
        public Guid Id { get; set; }

        [Required]
        public decimal Amount { get; set; }

        [Required]
        public DateTime Date { get; set; }
        public string? Description { get; set; }
        public TransactionType TransactionType { get; set; }
        public Guid WalletId {  get; set; }
        public virtual Wallet? Wallet { get; set; }
        public Guid CategoryId { get; set; }
        public virtual Category? Category { get; set; }

    }
}
