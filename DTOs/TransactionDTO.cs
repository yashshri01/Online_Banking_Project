using System.ComponentModel.DataAnnotations;

namespace OnlineBankingFinal.DTOs
{
    public class TransactionDTO
    {
        public int TransactionID { get; set; }

        public int AccountNumber { get; set; }

        public int TransactionTypeID { get; set; }

        [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than zero.")]
        public decimal Amount { get; set; }

        public DateTime TransactionDate { get; set; }

        public int ReceiverAccountNumber { get; set; }
    }
}
