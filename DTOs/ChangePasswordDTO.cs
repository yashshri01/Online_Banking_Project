using System.ComponentModel.DataAnnotations;

namespace OnlineBankingFinal.DTOs
{
    public class ChangePasswordDTO
    {
        [Required]
        public int AccountNumber { get; set; } // The account number

        [Required]
        public string OldTransactionPassword { get; set; } // Current transaction password for validation

        [Required]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "New Transaction Password must be at least 8 characters long.")]
        public string NewTransactionPassword { get; set; } // New transaction password

        [Required]
        [Compare("NewTransactionPassword", ErrorMessage = "Transaction passwords do not match.")]
        public string ConfirmNewTransactionPassword { get; set; } // Confirm new transaction password (not stored)
    }
}
