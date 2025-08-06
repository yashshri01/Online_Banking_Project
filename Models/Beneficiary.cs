namespace OnlineBankingFinal.Models
{
    public class Beneficiary
    {
        public int BeneficiaryID { get; set; }
        public string BeneficiaryName { get; set; }
        public int BeneficiaryAccountType { get; set; }
        public int BeneficiaryAccountNumber { get; set; }
        public int UserID { get; set; }

        // Navigation property
        public AccountType AccountType { get; set; }
        public User User { get; set; }
    }
}
