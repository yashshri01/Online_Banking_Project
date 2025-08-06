using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OnlineBankingFinal.Models
{
    public class Transaction
    {
        public int TransactionID { get; set; }

        [ForeignKey("Account")] // Explicitly reference the Account navigation property
        public int AccountNumber { get; set; }  // Foreign key for Account

        public int TransactionTypeID { get; set; }

        [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than zero.")]
        public decimal Amount { get; set; }

        public DateTime TransactionDate { get; set; }

        public int ReceiverAccountNumber { get; set; }

        // Navigation properties
        public Account Account { get; set; }  // Navigation to Account table
        public TransactionType TransactionType { get; set; }
    }
}
