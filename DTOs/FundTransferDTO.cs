using System.ComponentModel.DataAnnotations;

namespace OnlineBankingFinal.DTOs
{
    public class FundTransferDTO
    {
        [Required]
        public int AccountNumber { get; set; }  // Sender's account number

       
        public int ReceiverAccountNumber { get; set; }  // Receiver's account number

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than zero.")]
        public decimal Amount { get; set; }

        [Required]
        public int TransactionTypeID { get; set; }  // Type of the transaction (debit/credit etc.)

        [Required]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "Transaction Password must be at least 8 characters long.")]
        public string TransactionPassword { get; set; }  // Transaction password entered by the user

        [Required]
        [Compare("TransactionPassword", ErrorMessage = "Transaction passwords do not match.")]
        public string ConfirmTransactionPassword { get; set; }  // Confirm the transaction password (not stored)
    }
}
