using System.ComponentModel.DataAnnotations;

namespace OnlineBankingFinal.DTOs
{
    public class AccountCreateDTO
    {
        [Required]
        public int UserID { get; set; }  // The ID of the user requesting the account creation

        [Required]
        public int AccountTypeID { get; set; }  // The type of account the user wants to create

        [Range(0.01, double.MaxValue, ErrorMessage = "Balance must be greater than zero.")]
        public decimal Balance { get; set; }

        [Required]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "Transaction Password must be at least 8 characters long.")]
        public string TransactionPassword { get; set; }
    }
}
