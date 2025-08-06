using System.ComponentModel.DataAnnotations;

namespace OnlineBankingFinal.Models
{
    public class Account
    {
        [Key]
        public int AccountNumber { get; set; }
        
        public int UserID { get; set; }
        
        [Range(0.01, double.MaxValue, ErrorMessage = "Balance must be greater than zero.")]
        public decimal Balance { get; set; }
        
        public int AccountTypeID { get; set; }

        public bool IsApproved { get; set; }

        [Required]
        public string TransactionPassword { get; set; }  // Moved from User model

        // Navigation properties
        public User User { get; set; }
        public AccountType AccountType { get; set; }
    }
}
