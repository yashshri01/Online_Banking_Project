using System.ComponentModel.DataAnnotations;

namespace OnlineBankingFinal.DTOs
{
    public class LoginDTO
    {
        [Required]
        public string UserID { get; set; }

        [Required]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "Password must be at least 8 characters long.")]
        public string Password { get; set; }

        [EmailAddress]
        [Required]
        public string EmailID { get; set; }
    }
}
