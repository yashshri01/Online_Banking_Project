using System.ComponentModel.DataAnnotations;

namespace OnlineBankingFinal.DTOs
{
    public class RegisterDTO
    {
        [Required]
        public string Title { get; set; }

        [Required]
        public string FullName { get; set; }

        [Required]
        [Phone]
        public string MobileNumber { get; set; }

        [Required]
        [EmailAddress]
        public string EmailID { get; set; }

        [Required]
        [StringLength(12, MinimumLength = 12)]
        public string AadharCardNumber { get; set; }

        public DateTime DateOfBirth { get; set; }

        [Required]
        public string Address { get; set; }

        [Required]
        public string OccupationType { get; set; }

        [Required]
        public string SourceOfIncome { get; set; }

        [Required]
        [Range(0.01, double.MaxValue)]
        public decimal GrossAnnualIncome { get; set; }

        [Required]
        [StringLength(100, MinimumLength = 8)]
        public string Password { get; set; }

        [Required]
        [Compare("Password", ErrorMessage = "Passwords do not match.")]
        public string ConfirmPassword { get; set; }
    }
}
