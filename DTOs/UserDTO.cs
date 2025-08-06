using System;
using System.ComponentModel.DataAnnotations;

namespace OnlineBankingFinal.DTOs
{
    public class UserDTO
    {
        public int UserID { get; set; }

        [Required]
        [StringLength(100, MinimumLength = 3)]
        public string Title { get; set; }

        [Required]
        [StringLength(200, MinimumLength = 5)]
        public string FullName { get; set; }

        [Required]
        [Phone]  // Validates that the phone number is a valid phone number
        public string MobileNumber { get; set; }

        [Required]
        [EmailAddress]  // Validates that the email is in a correct email format
        public string EmailID { get; set; }

        [Required]
        [StringLength(12, MinimumLength = 12)]  // Assuming Aadhar card number is exactly 12 digits
        public string AadharCardNumber { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime DateOfBirth { get; set; }

        [Required]
        [StringLength(500)]  // Assuming the address can be up to 500 characters
        public string Address { get; set; }

        [Required]
        [StringLength(100)]
        public string OccupationType { get; set; }

        [Required]
        [StringLength(100)]
        public string SourceOfIncome { get; set; }

        [Required]
        [Range(0, double.MaxValue, ErrorMessage = "Gross annual income must be a positive number.")]
        public decimal GrossAnnualIncome { get; set; }

        // Password and ConfirmPassword are used for validation but aren't stored in the database
        [Required]
        [StringLength(100, MinimumLength = 6)]  // Ensure password is at least 6 characters
        public string Password { get; set; }

        [Required]
        [Compare("Password", ErrorMessage = "Password and Confirm Password must match.")]
        public string ConfirmPassword { get; set; }
    }
}
