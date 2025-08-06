using System.ComponentModel.DataAnnotations;

namespace OnlineBankingFinal.Models
{
    public class User
    {
        public int UserID { get; set; }
        public string Title { get; set; }
        public string FullName { get; set; }
        
        [Phone]
        public string MobileNumber { get; set; }
        
        [EmailAddress]
        public string EmailID { get; set; }
        
        [StringLength(12, MinimumLength = 12)]
        public string AadharCardNumber { get; set; }

        public DateTime DateOfBirth { get; set; }
        public string Address { get; set; }
        public string OccupationType { get; set; }
        public string SourceOfIncome { get; set; }

        [Range(0.01, double.MaxValue, ErrorMessage = "Gross Annual Income must be greater than zero.")]
        public decimal GrossAnnualIncome { get; set; }

        [Required]
        public string Password { get; set; }  // Keep password here
    }
}
