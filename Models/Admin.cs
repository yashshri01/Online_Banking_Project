using System.ComponentModel.DataAnnotations;

namespace OnlineBankingFinal.Models
{
    public class Admin
    {
        public int AdminID { get; set; }
        public string Name { get; set; }

        [EmailAddress]
        public string EmailID { get; set; }
        
        [Required]
        public string Password { get; set; }
    }
}
